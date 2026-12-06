// Sirenix.OdinInspector.Attributes.dll (150 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Sirenix.OdinInspector
{
  // token 0x02000002
  public sealed class AssetListAttribute : System.Attribute
  {
    // 0x04000001
    bool AutoPopulate;
    // 0x04000002
    string Tags;
    // 0x04000003
    string LayerNames;
    // 0x04000004
    string AssetNamePrefix;
    // 0x04000005
    string Path;
    // 0x04000006
    string CustomFilterMethod;
    // 0x06000001  slot 65535  RVA 0x04EDEF40
    public void .ctor();
  }
}

  // token 0x02000004
  private sealed class <>c
  {
    // 0x04000012
    <>c <>9;
    // 0x04000013
    System.Func<string, string> <>9__12_0;
    // 0x06000005  slot 65535  RVA 0x04EE3504
    private static void .cctor();
    // 0x06000006  slot 65535  RVA 0x04EE3564
    public void .ctor();
    // 0x06000007  slot 65535  RVA 0x04EE356C
    internal string <set_Paths>b__12_0(string x);
  }

namespace Sirenix.OdinInspector
{
  // token 0x02000003
  public class AssetSelectorAttribute : System.Attribute
  {
    // 0x04000007
    bool IsUniqueList;
    // 0x04000008
    bool DrawDropdownForListElements;
    // 0x04000009
    bool DisableListAddButtonBehaviour;
    // 0x0400000A
    bool ExcludeExistingValuesInList;
    // 0x0400000B
    bool ExpandAllMenuItems;
    // 0x0400000C
    bool FlattenTreeView;
    // 0x0400000D
    int DropdownWidth;
    // 0x0400000E
    int DropdownHeight;
    // 0x0400000F
    string DropdownTitle;
    // 0x04000010
    string[] SearchInFolders;
    // 0x04000011
    string Filter;
    // 0x06000002  slot 65535  RVA 0x04EDEF74
    public void set_Paths(string value);
    // 0x06000003  slot 65535  RVA 0x04EDF124
    public string get_Paths();
    // 0x06000004  slot 65535  RVA 0x04EDF188
    public void .ctor();
    // 0x17000001
    public T Paths { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000005
  public sealed class AssetsOnlyAttribute : System.Attribute
  {
    // 0x06000008  slot 65535  RVA 0x04EDF1A0
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000006
  public class BoxGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x04000014
    bool ShowLabel;
    // 0x04000015
    bool CenterLabel;
    // 0x04000016
    string LabelText;
    // 0x06000009  slot 65535  RVA 0x04EDF1A8
    public void .ctor(string group, bool showLabel, bool centerLabel, float order);
    // 0x0600000A  slot 65535  RVA 0x04EDF270
    public void .ctor();
    // 0x0600000B  slot 7  RVA 0x04EDF2C8
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000007
  public class ButtonAttribute : Sirenix.OdinInspector.ShowInInspectorAttribute
  {
    // 0x04000017
    int ButtonHeight;
    // 0x04000018
    string Name;
    // 0x04000019
    Sirenix.OdinInspector.ButtonStyle Style;
    // 0x0400001A
    bool Expanded;
    // 0x0400001B
    bool DisplayParameters;
    // 0x0400001C
    bool DirtyOnClick;
    // 0x0400001D
    bool drawResult;
    // 0x0400001E
    bool drawResultIsSet;
    // 0x0600000C  slot 65535  RVA 0x04EDF38C
    public void set_DrawResult(bool value);
    // 0x0600000D  slot 65535  RVA 0x04EDF3A0
    public bool get_DrawResult();
    // 0x0600000E  slot 65535  RVA 0x04EDF3A8
    public bool get_DrawResultIsSet();
    // 0x0600000F  slot 65535  RVA 0x04EDF3B0
    public void .ctor();
    // 0x06000010  slot 65535  RVA 0x04EDF3EC
    public void .ctor(Sirenix.OdinInspector.ButtonSizes size);
    // 0x06000011  slot 65535  RVA 0x04EDF424
    public void .ctor(int buttonSize);
    // 0x06000012  slot 65535  RVA 0x04EDF45C
    public void .ctor(string name);
    // 0x06000013  slot 65535  RVA 0x04EDF494
    public void .ctor(string name, Sirenix.OdinInspector.ButtonSizes buttonSize);
    // 0x06000014  slot 65535  RVA 0x04EDF4D8
    public void .ctor(string name, int buttonSize);
    // 0x06000015  slot 65535  RVA 0x04EDF51C
    public void .ctor(Sirenix.OdinInspector.ButtonStyle parameterBtnStyle);
    // 0x06000016  slot 65535  RVA 0x04EDF558
    public void .ctor(int buttonSize, Sirenix.OdinInspector.ButtonStyle parameterBtnStyle);
    // 0x06000017  slot 65535  RVA 0x04EDF5A0
    public void .ctor(Sirenix.OdinInspector.ButtonSizes size, Sirenix.OdinInspector.ButtonStyle parameterBtnStyle);
    // 0x06000018  slot 65535  RVA 0x04EDF5E8
    public void .ctor(string name, Sirenix.OdinInspector.ButtonStyle parameterBtnStyle);
    // 0x06000019  slot 65535  RVA 0x04EDF630
    public void .ctor(string name, Sirenix.OdinInspector.ButtonSizes buttonSize, Sirenix.OdinInspector.ButtonStyle parameterBtnStyle);
    // 0x0600001A  slot 65535  RVA 0x04EDF67C
    public void .ctor(string name, int buttonSize, Sirenix.OdinInspector.ButtonStyle parameterBtnStyle);
    // 0x17000002
    public T DrawResult { get; set; }
    // 0x17000003
    public T DrawResultIsSet { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000008
  public class ButtonGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x0600001B  slot 65535  RVA 0x04EDF6C8
    public void .ctor(string group, float order);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000009
  public sealed enum ButtonStyle
  {
    // 0x0400001F
    int value__;
    // 0x04000020
    Sirenix.OdinInspector.ButtonStyle CompactBox;
    // 0x04000021
    Sirenix.OdinInspector.ButtonStyle FoldoutButton;
    // 0x04000022
    Sirenix.OdinInspector.ButtonStyle Box;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200000A
  public class ChildGameObjectsOnlyAttribute : System.Attribute
  {
    // 0x04000023
    bool IncludeSelf;
    // 0x04000024
    bool IncludeInactive;
    // 0x0600001C  slot 65535  RVA 0x04EDF6CC
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200000B
  public sealed class ColorPaletteAttribute : System.Attribute
  {
    // 0x04000025
    string PaletteName;
    // 0x04000026
    bool ShowAlpha;
    // 0x0600001D  slot 65535  RVA 0x04EDF6DC
    public void .ctor();
    // 0x0600001E  slot 65535  RVA 0x04EDF70C
    public void .ctor(string paletteName);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200000C
  public sealed class CustomContextMenuAttribute : System.Attribute
  {
    // 0x04000027
    string MenuItem;
    // 0x04000028
    string Action;
    // 0x0600001F  slot 65535  RVA 0x04EDF740
    public string get_MethodName();
    // 0x06000020  slot 65535  RVA 0x04EDF748
    public void set_MethodName(string value);
    // 0x06000021  slot 65535  RVA 0x04EDF750
    public void .ctor(string menuItem, string action);
    // 0x17000004
    public T MethodName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200000D
  public class CustomValueDrawerAttribute : System.Attribute
  {
    // 0x04000029
    string Action;
    // 0x06000022  slot 65535  RVA 0x04EDF788
    public string get_MethodName();
    // 0x06000023  slot 65535  RVA 0x04EDF790
    public void set_MethodName(string value);
    // 0x06000024  slot 65535  RVA 0x04EDF798
    public void .ctor(string action);
    // 0x17000005
    public T MethodName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200000E
  public class DelayedPropertyAttribute : System.Attribute
  {
    // 0x06000025  slot 65535  RVA 0x04EDF7C4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200000F
  public class DetailedInfoBoxAttribute : System.Attribute
  {
    // 0x0400002A
    string Message;
    // 0x0400002B
    string Details;
    // 0x0400002C
    Sirenix.OdinInspector.InfoMessageType InfoMessageType;
    // 0x0400002D
    string VisibleIf;
    // 0x06000026  slot 65535  RVA 0x04EDF7CC
    public void .ctor(string message, string details, Sirenix.OdinInspector.InfoMessageType infoMessageType, string visibleIf);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000010
  public sealed class DictionaryDrawerSettings : System.Attribute
  {
    // 0x0400002E
    string KeyLabel;
    // 0x0400002F
    string ValueLabel;
    // 0x04000030
    Sirenix.OdinInspector.DictionaryDisplayOptions DisplayMode;
    // 0x04000031
    bool IsReadOnly;
    // 0x04000032
    float KeyColumnWidth;
    // 0x06000027  slot 65535  RVA 0x04EDF81C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000011
  public sealed class DisableContextMenuAttribute : System.Attribute
  {
    // 0x04000033
    bool DisableForMember;
    // 0x04000034
    bool DisableForCollectionElements;
    // 0x06000028  slot 65535  RVA 0x04EDF894
    public void .ctor(bool disableForMember, bool disableCollectionElements);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000012
  public sealed class DisableIfAttribute : System.Attribute
  {
    // 0x04000035
    string Condition;
    // 0x04000036
    object Value;
    // 0x06000029  slot 65535  RVA 0x04EDF8D8
    public string get_MemberName();
    // 0x0600002A  slot 65535  RVA 0x04EDF8E0
    public void set_MemberName(string value);
    // 0x0600002B  slot 65535  RVA 0x04EDF8E8
    public void .ctor(string condition);
    // 0x0600002C  slot 65535  RVA 0x04EDF914
    public void .ctor(string condition, object optionalValue);
    // 0x17000006
    public T MemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000013
  public class DisableInAttribute : System.Attribute
  {
    // 0x04000037
    Sirenix.OdinInspector.PrefabKind PrefabKind;
    // 0x0600002D  slot 65535  RVA 0x04EDF94C
    public void .ctor(Sirenix.OdinInspector.PrefabKind prefabKind);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000014
  public class DisableInEditorModeAttribute : System.Attribute
  {
    // 0x0600002E  slot 65535  RVA 0x04EDF978
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000015
  public class DisableInInlineEditorsAttribute : System.Attribute
  {
    // 0x0600002F  slot 65535  RVA 0x04EDF980
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000016
  public class DisableInNonPrefabsAttribute : System.Attribute
  {
    // 0x06000030  slot 65535  RVA 0x04EDF988
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000017
  public class DisableInPlayModeAttribute : System.Attribute
  {
    // 0x06000031  slot 65535  RVA 0x04EDF990
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000018
  public class DisableInPrefabAssetsAttribute : System.Attribute
  {
    // 0x06000032  slot 65535  RVA 0x04EDF998
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000019
  public class DisableInPrefabInstancesAttribute : System.Attribute
  {
    // 0x06000033  slot 65535  RVA 0x04EDF9A0
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200001A
  public class DisableInPrefabsAttribute : System.Attribute
  {
    // 0x06000034  slot 65535  RVA 0x04EDF9A8
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200001B
  public sealed class DisallowModificationsInAttribute : System.Attribute
  {
    // 0x04000038
    Sirenix.OdinInspector.PrefabKind PrefabKind;
    // 0x06000035  slot 65535  RVA 0x04EDF9B0
    public void .ctor(Sirenix.OdinInspector.PrefabKind kind);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200001C
  public sealed class DisplayAsStringAttribute : System.Attribute
  {
    // 0x04000039
    bool Overflow;
    // 0x06000036  slot 65535  RVA 0x04EDF9DC
    public void .ctor();
    // 0x06000037  slot 65535  RVA 0x04EDFA08
    public void .ctor(bool overflow);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200001D
  public sealed class DoNotDrawAsReferenceAttribute : System.Attribute
  {
    // 0x06000038  slot 65535  RVA 0x04EDFA38
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200001E
  public sealed class DontApplyToListElementsAttribute : System.Attribute
  {
    // 0x06000039  slot 65535  RVA 0x04EDFA40
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200001F
  public class DontValidateAttribute : System.Attribute
  {
    // 0x0600003A  slot 65535  RVA 0x04EDFA48
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000020
  public class DrawWithUnityAttribute : System.Attribute
  {
    // 0x0600003B  slot 65535  RVA 0x04EDFA50
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000021
  public class EnableGUIAttribute : System.Attribute
  {
    // 0x0600003C  slot 65535  RVA 0x04EDFA58
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000022
  public sealed class EnableIfAttribute : System.Attribute
  {
    // 0x0400003A
    string Condition;
    // 0x0400003B
    object Value;
    // 0x0600003D  slot 65535  RVA 0x04EDFA60
    public string get_MemberName();
    // 0x0600003E  slot 65535  RVA 0x04EDFA68
    public void set_MemberName(string value);
    // 0x0600003F  slot 65535  RVA 0x04EDFA70
    public void .ctor(string condition);
    // 0x06000040  slot 65535  RVA 0x04EDFA9C
    public void .ctor(string condition, object optionalValue);
    // 0x17000007
    public T MemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000023
  public class EnableInAttribute : System.Attribute
  {
    // 0x0400003C
    Sirenix.OdinInspector.PrefabKind PrefabKind;
    // 0x06000041  slot 65535  RVA 0x04EDFAD4
    public void .ctor(Sirenix.OdinInspector.PrefabKind prefabKind);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000024
  public class EnumPagingAttribute : System.Attribute
  {
    // 0x06000042  slot 65535  RVA 0x04EDFB00
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000025
  public class EnumToggleButtonsAttribute : System.Attribute
  {
    // 0x06000043  slot 65535  RVA 0x04EDFB08
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000026
  public sealed class FilePathAttribute : System.Attribute
  {
    // 0x0400003D
    bool AbsolutePath;
    // 0x0400003E
    string Extensions;
    // 0x0400003F
    string ParentFolder;
    // 0x04000040
    bool RequireValidPath;
    // 0x04000041
    bool RequireExistingPath;
    // 0x04000042
    bool UseBackslashes;
    // 0x04000043
    bool <ReadOnly>k__BackingField;
    // 0x06000044  slot 65535  RVA 0x04EDFB10
    public bool get_ReadOnly();
    // 0x06000045  slot 65535  RVA 0x04EDFB18
    public void set_ReadOnly(bool value);
    // 0x06000046  slot 65535  RVA 0x04EDFB24
    public void .ctor();
    // 0x17000008
    public T ReadOnly { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000027
  public sealed class FolderPathAttribute : System.Attribute
  {
    // 0x04000044
    bool AbsolutePath;
    // 0x04000045
    string ParentFolder;
    // 0x04000046
    bool RequireValidPath;
    // 0x04000047
    bool RequireExistingPath;
    // 0x04000048
    bool UseBackslashes;
    // 0x06000047  slot 65535  RVA 0x04EDFB2C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000028
  public class FoldoutGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x04000049
    bool expanded;
    // 0x0400004A
    bool <HasDefinedExpanded>k__BackingField;
    // 0x06000048  slot 65535  RVA 0x04EDFB34
    public bool get_Expanded();
    // 0x06000049  slot 65535  RVA 0x04EDFB3C
    public void set_Expanded(bool value);
    // 0x0600004A  slot 65535  RVA 0x04EDFB50
    public bool get_HasDefinedExpanded();
    // 0x0600004B  slot 65535  RVA 0x04EDFB58
    private void set_HasDefinedExpanded(bool value);
    // 0x0600004C  slot 65535  RVA 0x04EDFB64
    public void .ctor(string groupName, float order);
    // 0x0600004D  slot 65535  RVA 0x04EDFB68
    public void .ctor(string groupName, bool expanded, float order);
    // 0x0600004E  slot 7  RVA 0x04EDFB9C
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
    // 0x17000009
    public T Expanded { get; set; }
    // 0x1700000A
    public T HasDefinedExpanded { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000029
  public class GUIColorAttribute : System.Attribute
  {
    // 0x0400004B
    UnityEngine.Color Color;
    // 0x0400004C
    string GetColor;
    // 0x0600004F  slot 65535  RVA 0x04EDFC5C
    public void .ctor(float r, float g, float b, float a);
    // 0x06000050  slot 65535  RVA 0x04EDFCD0
    public void .ctor(string getColor);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200002A
  public class HideDuplicateReferenceBoxAttribute : System.Attribute
  {
    // 0x06000051  slot 65535  RVA 0x04EDFCFC
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200002B
  public sealed class HideIfAttribute : System.Attribute
  {
    // 0x0400004D
    string Condition;
    // 0x0400004E
    object Value;
    // 0x0400004F
    bool Animate;
    // 0x06000052  slot 65535  RVA 0x04EDFD04
    public string get_MemberName();
    // 0x06000053  slot 65535  RVA 0x04EDFD0C
    public void set_MemberName(string value);
    // 0x06000054  slot 65535  RVA 0x04EDFD14
    public void .ctor(string condition, bool animate);
    // 0x06000055  slot 65535  RVA 0x04EDFD54
    public void .ctor(string condition, object optionalValue, bool animate);
    // 0x1700000B
    public T MemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200002C
  public class HideIfGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x04000050
    object Value;
    // 0x06000056  slot 65535  RVA 0x04EDFD98
    public bool get_Animate();
    // 0x06000057  slot 65535  RVA 0x04EDFDA0
    public void set_Animate(bool value);
    // 0x06000058  slot 65535  RVA 0x04EDFDAC
    public string get_MemberName();
    // 0x06000059  slot 65535  RVA 0x04EDFE24
    public void set_MemberName(string value);
    // 0x0600005A  slot 65535  RVA 0x04EDFDE8
    public string get_Condition();
    // 0x0600005B  slot 65535  RVA 0x04EDFE2C
    public void set_Condition(string value);
    // 0x0600005C  slot 65535  RVA 0x04EDFE34
    public void .ctor(string path, bool animate);
    // 0x0600005D  slot 65535  RVA 0x04EDFE6C
    public void .ctor(string path, object value, bool animate);
    // 0x0600005E  slot 7  RVA 0x04EDFEAC
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
    // 0x1700000C
    public T Animate { get; set; }
    // 0x1700000D
    public T MemberName { get; set; }
    // 0x1700000E
    public T Condition { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200002D
  public class HideInAttribute : System.Attribute
  {
    // 0x04000051
    Sirenix.OdinInspector.PrefabKind PrefabKind;
    // 0x0600005F  slot 65535  RVA 0x04EDFF48
    public void .ctor(Sirenix.OdinInspector.PrefabKind prefabKind);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200002E
  public class HideInEditorModeAttribute : System.Attribute
  {
    // 0x06000060  slot 65535  RVA 0x04EDFF74
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200002F
  public class HideInInlineEditorsAttribute : System.Attribute
  {
    // 0x06000061  slot 65535  RVA 0x04EDFF7C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000030
  public class HideInNonPrefabsAttribute : System.Attribute
  {
    // 0x06000062  slot 65535  RVA 0x04EDFF84
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000031
  public class HideInPlayModeAttribute : System.Attribute
  {
    // 0x06000063  slot 65535  RVA 0x04EDFF8C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000032
  public class HideInPrefabAssetsAttribute : System.Attribute
  {
    // 0x06000064  slot 65535  RVA 0x04EDFF94
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000033
  public class HideInPrefabInstancesAttribute : System.Attribute
  {
    // 0x06000065  slot 65535  RVA 0x04EDFF9C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000034
  public class HideInPrefabsAttribute : System.Attribute
  {
    // 0x06000066  slot 65535  RVA 0x04EDFFA4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000035
  public class HideInTablesAttribute : System.Attribute
  {
    // 0x06000067  slot 65535  RVA 0x04EDFFAC
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000036
  public class HideLabelAttribute : System.Attribute
  {
    // 0x06000068  slot 65535  RVA 0x04EDFFB4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000037
  public sealed class HideMonoScriptAttribute : System.Attribute
  {
    // 0x06000069  slot 65535  RVA 0x04EDFFBC
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000038
  public sealed class HideNetworkBehaviourFieldsAttribute : System.Attribute
  {
    // 0x0600006A  slot 65535  RVA 0x04EDFFC4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000039
  public class HideReferenceObjectPickerAttribute : System.Attribute
  {
    // 0x0600006B  slot 65535  RVA 0x04EDFFCC
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200003A
  public class HorizontalGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x04000052
    float Width;
    // 0x04000053
    float MarginLeft;
    // 0x04000054
    float MarginRight;
    // 0x04000055
    float PaddingLeft;
    // 0x04000056
    float PaddingRight;
    // 0x04000057
    float MinWidth;
    // 0x04000058
    float MaxWidth;
    // 0x04000059
    string Title;
    // 0x0400005A
    float LabelWidth;
    // 0x0600006C  slot 65535  RVA 0x04EDFFD4
    public void .ctor(string group, float width, int marginLeft, int marginRight, float order);
    // 0x0600006D  slot 65535  RVA 0x04EE0024
    public void .ctor(float width, int marginLeft, int marginRight, float order);
    // 0x0600006E  slot 7  RVA 0x04EE00A8
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200003B
  public sealed class IndentAttribute : System.Attribute
  {
    // 0x0400005B
    int IndentLevel;
    // 0x0600006F  slot 65535  RVA 0x04EE01D0
    public void .ctor(int indentLevel);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200003C
  public sealed class InfoBoxAttribute : System.Attribute
  {
    // 0x0400005C
    string Message;
    // 0x0400005D
    Sirenix.OdinInspector.InfoMessageType InfoMessageType;
    // 0x0400005E
    string VisibleIf;
    // 0x0400005F
    bool GUIAlwaysEnabled;
    // 0x06000070  slot 65535  RVA 0x04EE01FC
    public void .ctor(string message, Sirenix.OdinInspector.InfoMessageType infoMessageType, string visibleIfMemberName);
    // 0x06000071  slot 65535  RVA 0x04EE0240
    public void .ctor(string message, string visibleIfMemberName);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200003D
  public sealed class InlineButtonAttribute : System.Attribute
  {
    // 0x04000060
    string Action;
    // 0x04000061
    string Label;
    // 0x04000062
    string ShowIf;
    // 0x06000072  slot 65535  RVA 0x04EE0284
    public string get_MemberMethod();
    // 0x06000073  slot 65535  RVA 0x04EE028C
    public void set_MemberMethod(string value);
    // 0x06000074  slot 65535  RVA 0x04EE0294
    public void .ctor(string action, string label);
    // 0x1700000F
    public T MemberMethod { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200003E
  public class InlineEditorAttribute : System.Attribute
  {
    // 0x04000063
    bool expanded;
    // 0x04000064
    bool DrawHeader;
    // 0x04000065
    bool DrawGUI;
    // 0x04000066
    bool DrawPreview;
    // 0x04000067
    float MaxHeight;
    // 0x04000068
    float PreviewWidth;
    // 0x04000069
    float PreviewHeight;
    // 0x0400006A
    bool IncrementInlineEditorDrawerDepth;
    // 0x0400006B
    Sirenix.OdinInspector.InlineEditorObjectFieldModes ObjectFieldMode;
    // 0x0400006C
    bool DisableGUIForVCSLockedAssets;
    // 0x0400006D
    bool <ExpandedHasValue>k__BackingField;
    // 0x06000075  slot 65535  RVA 0x04EE02CC
    public bool get_Expanded();
    // 0x06000076  slot 65535  RVA 0x04EE02D4
    public void set_Expanded(bool value);
    // 0x06000077  slot 65535  RVA 0x04EE02E8
    public bool get_ExpandedHasValue();
    // 0x06000078  slot 65535  RVA 0x04EE02F0
    private void set_ExpandedHasValue(bool value);
    // 0x06000079  slot 65535  RVA 0x04EE02FC
    public void .ctor(Sirenix.OdinInspector.InlineEditorModes inlineEditorMode, Sirenix.OdinInspector.InlineEditorObjectFieldModes objectFieldMode);
    // 0x0600007A  slot 65535  RVA 0x04EE03FC
    public void .ctor(Sirenix.OdinInspector.InlineEditorObjectFieldModes objectFieldMode);
    // 0x17000010
    public T Expanded { get; set; }
    // 0x17000011
    public T ExpandedHasValue { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200003F
  public class InlinePropertyAttribute : System.Attribute
  {
    // 0x0400006E
    int LabelWidth;
    // 0x0600007B  slot 65535  RVA 0x04EE044C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000040
  public class LabelTextAttribute : System.Attribute
  {
    // 0x0400006F
    string Text;
    // 0x04000070
    bool NicifyText;
    // 0x0600007C  slot 65535  RVA 0x04EE0454
    public void .ctor(string text);
    // 0x0600007D  slot 65535  RVA 0x04EE0480
    public void .ctor(string text, bool nicifyText);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000041
  public class LabelWidthAttribute : System.Attribute
  {
    // 0x04000071
    float Width;
    // 0x0600007E  slot 65535  RVA 0x04EE04C0
    public void .ctor(float width);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000042
  public sealed class ListDrawerSettingsAttribute : System.Attribute
  {
    // 0x04000072
    bool HideAddButton;
    // 0x04000073
    bool HideRemoveButton;
    // 0x04000074
    string ListElementLabelName;
    // 0x04000075
    string CustomAddFunction;
    // 0x04000076
    string CustomRemoveIndexFunction;
    // 0x04000077
    string CustomRemoveElementFunction;
    // 0x04000078
    string OnBeginListElementGUI;
    // 0x04000079
    string OnEndListElementGUI;
    // 0x0400007A
    bool AlwaysAddDefaultValue;
    // 0x0400007B
    bool AddCopiesLastElement;
    // 0x0400007C
    string ElementColor;
    // 0x0400007D
    string onTitleBarGUI;
    // 0x0400007E
    int numberOfItemsPerPage;
    // 0x0400007F
    bool paging;
    // 0x04000080
    bool draggable;
    // 0x04000081
    bool isReadOnly;
    // 0x04000082
    bool showItemCount;
    // 0x04000083
    bool pagingHasValue;
    // 0x04000084
    bool draggableHasValue;
    // 0x04000085
    bool isReadOnlyHasValue;
    // 0x04000086
    bool showItemCountHasValue;
    // 0x04000087
    bool expanded;
    // 0x04000088
    bool expandedHasValue;
    // 0x04000089
    bool numberOfItemsPerPageHasValue;
    // 0x0400008A
    bool showIndexLabels;
    // 0x0400008B
    bool showIndexLabelsHasValue;
    // 0x0600007F  slot 65535  RVA 0x04EE04F4
    public bool get_ShowPaging();
    // 0x06000080  slot 65535  RVA 0x04EE04FC
    public void set_ShowPaging(bool value);
    // 0x06000081  slot 65535  RVA 0x04EE0510
    public bool get_DraggableItems();
    // 0x06000082  slot 65535  RVA 0x04EE0518
    public void set_DraggableItems(bool value);
    // 0x06000083  slot 65535  RVA 0x04EE052C
    public int get_NumberOfItemsPerPage();
    // 0x06000084  slot 65535  RVA 0x04EE0534
    public void set_NumberOfItemsPerPage(int value);
    // 0x06000085  slot 65535  RVA 0x04EE0544
    public bool get_IsReadOnly();
    // 0x06000086  slot 65535  RVA 0x04EE054C
    public void set_IsReadOnly(bool value);
    // 0x06000087  slot 65535  RVA 0x04EE0560
    public bool get_ShowItemCount();
    // 0x06000088  slot 65535  RVA 0x04EE0568
    public void set_ShowItemCount(bool value);
    // 0x06000089  slot 65535  RVA 0x04EE057C
    public bool get_Expanded();
    // 0x0600008A  slot 65535  RVA 0x04EE0584
    public void set_Expanded(bool value);
    // 0x0600008B  slot 65535  RVA 0x04EE0598
    public bool get_ShowIndexLabels();
    // 0x0600008C  slot 65535  RVA 0x04EE05A0
    public void set_ShowIndexLabels(bool value);
    // 0x0600008D  slot 65535  RVA 0x04EE05B4
    public string get_OnTitleBarGUI();
    // 0x0600008E  slot 65535  RVA 0x04EE05BC
    public void set_OnTitleBarGUI(string value);
    // 0x0600008F  slot 65535  RVA 0x04EE05C4
    public bool get_PagingHasValue();
    // 0x06000090  slot 65535  RVA 0x04EE05CC
    public bool get_ShowItemCountHasValue();
    // 0x06000091  slot 65535  RVA 0x04EE05D4
    public bool get_NumberOfItemsPerPageHasValue();
    // 0x06000092  slot 65535  RVA 0x04EE05DC
    public bool get_DraggableHasValue();
    // 0x06000093  slot 65535  RVA 0x04EE05E4
    public bool get_IsReadOnlyHasValue();
    // 0x06000094  slot 65535  RVA 0x04EE05EC
    public bool get_ExpandedHasValue();
    // 0x06000095  slot 65535  RVA 0x04EE05F4
    public bool get_ShowIndexLabelsHasValue();
    // 0x06000096  slot 65535  RVA 0x04EE05FC
    public void .ctor();
    // 0x17000012
    public T ShowPaging { get; set; }
    // 0x17000013
    public T DraggableItems { get; set; }
    // 0x17000014
    public T NumberOfItemsPerPage { get; set; }
    // 0x17000015
    public T IsReadOnly { get; set; }
    // 0x17000016
    public T ShowItemCount { get; set; }
    // 0x17000017
    public T Expanded { get; set; }
    // 0x17000018
    public TProcessor ShowIndexLabels { get; set; }
    // 0x17000019
    public FieldType OnTitleBarGUI { get; set; }
    // 0x1700001A
    public ReturnType PagingHasValue { get; set; }
    // 0x1700001B
    public FieldType ShowItemCountHasValue { get; set; }
    // 0x1700001C
    public FieldType NumberOfItemsPerPageHasValue { get; set; }
    // 0x1700001D
    public FieldType DraggableHasValue { get; set; }
    // 0x1700001E
    public FieldType IsReadOnlyHasValue { get; set; }
    // 0x1700001F
    public ReturnType ExpandedHasValue { get; set; }
    // 0x17000020
    public ReturnType ShowIndexLabelsHasValue { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000043
  public sealed class MaxValueAttribute : System.Attribute
  {
    // 0x0400008C
    double MaxValue;
    // 0x0400008D
    string Expression;
    // 0x06000097  slot 65535  RVA 0x04EE0604
    public void .ctor(double maxValue);
    // 0x06000098  slot 65535  RVA 0x04EE0638
    public void .ctor(string expression);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000044
  public sealed class MinMaxSliderAttribute : System.Attribute
  {
    // 0x0400008E
    float MinValue;
    // 0x0400008F
    float MaxValue;
    // 0x04000090
    string MinValueGetter;
    // 0x04000091
    string MaxValueGetter;
    // 0x04000092
    string MinMaxValueGetter;
    // 0x04000093
    bool ShowFields;
    // 0x06000099  slot 65535  RVA 0x04EE0664
    public string get_MinMember();
    // 0x0600009A  slot 65535  RVA 0x04EE066C
    public void set_MinMember(string value);
    // 0x0600009B  slot 65535  RVA 0x04EE0674
    public string get_MaxMember();
    // 0x0600009C  slot 65535  RVA 0x04EE067C
    public void set_MaxMember(string value);
    // 0x0600009D  slot 65535  RVA 0x04EE0684
    public string get_MinMaxMember();
    // 0x0600009E  slot 65535  RVA 0x04EE068C
    public void set_MinMaxMember(string value);
    // 0x0600009F  slot 65535  RVA 0x04EE0694
    public void .ctor(float minValue, float maxValue, bool showFields);
    // 0x060000A0  slot 65535  RVA 0x04EE06D8
    public void .ctor(string minValueGetter, float maxValue, bool showFields);
    // 0x060000A1  slot 65535  RVA 0x04EE0728
    public void .ctor(float minValue, string maxValueGetter, bool showFields);
    // 0x060000A2  slot 65535  RVA 0x04EE0778
    public void .ctor(string minValueGetter, string maxValueGetter, bool showFields);
    // 0x060000A3  slot 65535  RVA 0x04EE07BC
    public void .ctor(string minMaxValueGetter, bool showFields);
    // 0x17000021
    public T MinMember { get; set; }
    // 0x17000022
    public T MaxMember { get; set; }
    // 0x17000023
    public T MinMaxMember { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000045
  public sealed class MinValueAttribute : System.Attribute
  {
    // 0x04000094
    double MinValue;
    // 0x04000095
    string Expression;
    // 0x060000A4  slot 65535  RVA 0x04EE07FC
    public void .ctor(double minValue);
    // 0x060000A5  slot 65535  RVA 0x04EE0830
    public void .ctor(string expression);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000046
  public sealed class MultiLinePropertyAttribute : System.Attribute
  {
    // 0x04000096
    int Lines;
    // 0x060000A6  slot 65535  RVA 0x04EE085C
    public void .ctor(int lines);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000047
  public sealed class OnCollectionChangedAttribute : System.Attribute
  {
    // 0x04000097
    string Before;
    // 0x04000098
    string After;
    // 0x060000A7  slot 65535  RVA 0x04EE0990
    public void .ctor();
    // 0x060000A8  slot 65535  RVA 0x04EE0998
    public void .ctor(string after);
    // 0x060000A9  slot 65535  RVA 0x04EE09C4
    public void .ctor(string before, string after);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000048
  public class OnInspectorDisposeAttribute : Sirenix.OdinInspector.ShowInInspectorAttribute
  {
    // 0x04000099
    string Action;
    // 0x060000AA  slot 65535  RVA 0x04EE09FC
    public void .ctor();
    // 0x060000AB  slot 65535  RVA 0x04EE0A04
    public void .ctor(string action);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000049
  public sealed class OnInspectorGUIAttribute : Sirenix.OdinInspector.ShowInInspectorAttribute
  {
    // 0x0400009A
    string Prepend;
    // 0x0400009B
    string Append;
    // 0x0400009C
    string PrependMethodName;
    // 0x0400009D
    string AppendMethodName;
    // 0x060000AC  slot 65535  RVA 0x04EE0A30
    public void .ctor();
    // 0x060000AD  slot 65535  RVA 0x04EE0A38
    public void .ctor(string action, bool append);
    // 0x060000AE  slot 65535  RVA 0x04EE0A80
    public void .ctor(string prepend, string append);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200004A
  public class OnInspectorInitAttribute : Sirenix.OdinInspector.ShowInInspectorAttribute
  {
    // 0x0400009E
    string Action;
    // 0x060000AF  slot 65535  RVA 0x04EE0AB8
    public void .ctor();
    // 0x060000B0  slot 65535  RVA 0x04EE0AC0
    public void .ctor(string action);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200004B
  public sealed class OnStateUpdateAttribute : System.Attribute
  {
    // 0x0400009F
    string Action;
    // 0x060000B1  slot 65535  RVA 0x04EE0AEC
    public void .ctor(string action);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200004C
  public sealed class OnValueChangedAttribute : System.Attribute
  {
    // 0x040000A0
    string Action;
    // 0x040000A1
    bool IncludeChildren;
    // 0x040000A2
    bool InvokeOnUndoRedo;
    // 0x040000A3
    bool InvokeOnInitialize;
    // 0x060000B2  slot 65535  RVA 0x04EE0B18
    public string get_MethodName();
    // 0x060000B3  slot 65535  RVA 0x04EE0B20
    public void set_MethodName(string value);
    // 0x060000B4  slot 65535  RVA 0x04EE0B28
    public void .ctor(string action, bool includeChildren);
    // 0x17000024
    public T MethodName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200004D
  public class OptionalAttribute : System.Attribute
  {
    // 0x060000B5  slot 65535  RVA 0x04EE0B70
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200004E
  public class PreviewFieldAttribute : System.Attribute
  {
    // 0x040000A4
    Sirenix.OdinInspector.ObjectFieldAlignment alignment;
    // 0x040000A5
    bool alignmentHasValue;
    // 0x040000A6
    float Height;
    // 0x060000B6  slot 65535  RVA 0x04EE0B78
    public Sirenix.OdinInspector.ObjectFieldAlignment get_Alignment();
    // 0x060000B7  slot 65535  RVA 0x04EE0B80
    public void set_Alignment(Sirenix.OdinInspector.ObjectFieldAlignment value);
    // 0x060000B8  slot 65535  RVA 0x04EE0B90
    public bool get_AlignmentHasValue();
    // 0x060000B9  slot 65535  RVA 0x04EE0B98
    public void .ctor();
    // 0x060000BA  slot 65535  RVA 0x04EE0BC0
    public void .ctor(float height);
    // 0x060000BB  slot 65535  RVA 0x04EE0BF4
    public void .ctor(float height, Sirenix.OdinInspector.ObjectFieldAlignment alignment);
    // 0x060000BC  slot 65535  RVA 0x04EE0C38
    public void .ctor(Sirenix.OdinInspector.ObjectFieldAlignment alignment);
    // 0x17000025
    public T Alignment { get; set; }
    // 0x17000026
    public T AlignmentHasValue { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200004F
  public sealed class ProgressBarAttribute : System.Attribute
  {
    // 0x040000A7
    double Min;
    // 0x040000A8
    double Max;
    // 0x040000A9
    string MinGetter;
    // 0x040000AA
    string MaxGetter;
    // 0x040000AB
    float R;
    // 0x040000AC
    float G;
    // 0x040000AD
    float B;
    // 0x040000AE
    int Height;
    // 0x040000AF
    string ColorGetter;
    // 0x040000B0
    string BackgroundColorGetter;
    // 0x040000B1
    bool Segmented;
    // 0x040000B2
    string CustomValueStringGetter;
    // 0x040000B3
    bool drawValueLabel;
    // 0x040000B4
    UnityEngine.TextAlignment valueLabelAlignment;
    // 0x040000B5
    bool <DrawValueLabelHasValue>k__BackingField;
    // 0x040000B6
    bool <ValueLabelAlignmentHasValue>k__BackingField;
    // 0x060000BD  slot 65535  RVA 0x04EE0C6C
    public string get_MinMember();
    // 0x060000BE  slot 65535  RVA 0x04EE0C74
    public void set_MinMember(string value);
    // 0x060000BF  slot 65535  RVA 0x04EE0C7C
    public string get_MaxMember();
    // 0x060000C0  slot 65535  RVA 0x04EE0C84
    public void set_MaxMember(string value);
    // 0x060000C1  slot 65535  RVA 0x04EE0C8C
    public string get_ColorMember();
    // 0x060000C2  slot 65535  RVA 0x04EE0C94
    public void set_ColorMember(string value);
    // 0x060000C3  slot 65535  RVA 0x04EE0C9C
    public string get_BackgroundColorMember();
    // 0x060000C4  slot 65535  RVA 0x04EE0CA4
    public void set_BackgroundColorMember(string value);
    // 0x060000C5  slot 65535  RVA 0x04EE0CAC
    public string get_CustomValueStringMember();
    // 0x060000C6  slot 65535  RVA 0x04EE0CB4
    public void set_CustomValueStringMember(string value);
    // 0x060000C7  slot 65535  RVA 0x04EE0CBC
    public void .ctor(double min, double max, float r, float g, float b);
    // 0x060000C8  slot 65535  RVA 0x04EE0D34
    public void .ctor(string minGetter, double max, float r, float g, float b);
    // 0x060000C9  slot 65535  RVA 0x04EE0DA8
    public void .ctor(double min, string maxGetter, float r, float g, float b);
    // 0x060000CA  slot 65535  RVA 0x04EE0E1C
    public void .ctor(string minGetter, string maxGetter, float r, float g, float b);
    // 0x060000CB  slot 65535  RVA 0x04EE0E94
    public bool get_DrawValueLabel();
    // 0x060000CC  slot 65535  RVA 0x04EE0E9C
    public void set_DrawValueLabel(bool value);
    // 0x060000CD  slot 65535  RVA 0x04EE0EB0
    public bool get_DrawValueLabelHasValue();
    // 0x060000CE  slot 65535  RVA 0x04EE0EB8
    private void set_DrawValueLabelHasValue(bool value);
    // 0x060000CF  slot 65535  RVA 0x04EE0EC4
    public UnityEngine.TextAlignment get_ValueLabelAlignment();
    // 0x060000D0  slot 65535  RVA 0x04EE0ECC
    public void set_ValueLabelAlignment(UnityEngine.TextAlignment value);
    // 0x060000D1  slot 65535  RVA 0x04EE0EDC
    public bool get_ValueLabelAlignmentHasValue();
    // 0x060000D2  slot 65535  RVA 0x04EE0EE4
    private void set_ValueLabelAlignmentHasValue(bool value);
    // 0x060000D3  slot 65535  RVA 0x04EE0EF0
    public UnityEngine.Color get_Color();
    // 0x17000027
    public T MinMember { get; set; }
    // 0x17000028
    public T MaxMember { get; set; }
    // 0x17000029
    public T ColorMember { get; set; }
    // 0x1700002A
    public T BackgroundColorMember { get; set; }
    // 0x1700002B
    public T CustomValueStringMember { get; set; }
    // 0x1700002C
    public FieldType DrawValueLabel { get; set; }
    // 0x1700002D
    public ReturnType DrawValueLabelHasValue { get; set; }
    // 0x1700002E
    public FieldType ValueLabelAlignment { get; set; }
    // 0x1700002F
    public FieldType ValueLabelAlignmentHasValue { get; set; }
    // 0x17000030
    public ReturnType Color { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000050
  public interface PropertyGroupAttribute : System.Attribute
  {
    // 0x040000B7
    string GroupID;
    // 0x040000B8
    string GroupName;
    // 0x040000B9
    float Order;
    // 0x040000BA
    bool HideWhenChildrenAreInvisible;
    // 0x040000BB
    string VisibleIf;
    // 0x040000BC
    bool AnimateVisibility;
    // 0x060000D4  slot 65535  RVA 0x04EDF1E8
    public void .ctor(string groupId, float order);
    // 0x060000D5  slot 65535  RVA 0x04EDFE64
    public void .ctor(string groupId);
    // 0x060000D6  slot 65535  RVA 0x04EE0F2C
    public Sirenix.OdinInspector.PropertyGroupAttribute Combine(Sirenix.OdinInspector.PropertyGroupAttribute other);
    // 0x060000D7  slot 7  RVA 0x04EE114C
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000051
  public class PropertyOrderAttribute : System.Attribute
  {
    // 0x040000BD
    float Order;
    // 0x060000D8  slot 65535  RVA 0x04EE1150
    public void .ctor();
    // 0x060000D9  slot 65535  RVA 0x04EE1158
    public void .ctor(float order);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000052
  public sealed class PropertyRangeAttribute : System.Attribute
  {
    // 0x040000BE
    double Min;
    // 0x040000BF
    double Max;
    // 0x040000C0
    string MinGetter;
    // 0x040000C1
    string MaxGetter;
    // 0x060000DA  slot 65535  RVA 0x04EE118C
    public string get_MinMember();
    // 0x060000DB  slot 65535  RVA 0x04EE1194
    public void set_MinMember(string value);
    // 0x060000DC  slot 65535  RVA 0x04EE119C
    public string get_MaxMember();
    // 0x060000DD  slot 65535  RVA 0x04EE11A4
    public void set_MaxMember(string value);
    // 0x060000DE  slot 65535  RVA 0x04EE11AC
    public void .ctor(double min, double max);
    // 0x060000DF  slot 65535  RVA 0x04EE11F8
    public void .ctor(string minGetter, double max);
    // 0x060000E0  slot 65535  RVA 0x04EE1234
    public void .ctor(double min, string maxGetter);
    // 0x060000E1  slot 65535  RVA 0x04EE1270
    public void .ctor(string minGetter, string maxGetter);
    // 0x17000031
    public T MinMember { get; set; }
    // 0x17000032
    public T MaxMember { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000053
  public class PropertySpaceAttribute : System.Attribute
  {
    // 0x040000C2
    float SpaceBefore;
    // 0x040000C3
    float SpaceAfter;
    // 0x060000E2  slot 65535  RVA 0x04EE12A8
    public void .ctor();
    // 0x060000E3  slot 65535  RVA 0x04EE12D8
    public void .ctor(float spaceBefore);
    // 0x060000E4  slot 65535  RVA 0x04EE1310
    public void .ctor(float spaceBefore, float spaceAfter);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000054
  public sealed class PropertyTooltipAttribute : System.Attribute
  {
    // 0x040000C4
    string Tooltip;
    // 0x060000E5  slot 65535  RVA 0x04EE1348
    public void .ctor(string tooltip);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000055
  public sealed class ReadOnlyAttribute : System.Attribute
  {
    // 0x060000E6  slot 65535  RVA 0x04EE1374
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000056
  public sealed class RequiredAttribute : System.Attribute
  {
    // 0x040000C5
    string ErrorMessage;
    // 0x040000C6
    Sirenix.OdinInspector.InfoMessageType MessageType;
    // 0x060000E7  slot 65535  RVA 0x04EE137C
    public void .ctor();
    // 0x060000E8  slot 65535  RVA 0x04EE13A8
    public void .ctor(string errorMessage, Sirenix.OdinInspector.InfoMessageType messageType);
    // 0x060000E9  slot 65535  RVA 0x04EE13E4
    public void .ctor(string errorMessage);
    // 0x060000EA  slot 65535  RVA 0x04EE1418
    public void .ctor(Sirenix.OdinInspector.InfoMessageType messageType);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000057
  public class RequiredInAttribute : System.Attribute
  {
    // 0x040000C7
    string ErrorMessage;
    // 0x040000C8
    Sirenix.OdinInspector.PrefabKind PrefabKind;
    // 0x060000EB  slot 65535  RVA 0x04EE1444
    public void .ctor(Sirenix.OdinInspector.PrefabKind kind);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000058
  public sealed class RequiredInPrefabAssetsAttribute : System.Attribute
  {
    // 0x040000C9
    string ErrorMessage;
    // 0x040000CA
    Sirenix.OdinInspector.InfoMessageType MessageType;
    // 0x060000EC  slot 65535  RVA 0x04EE1470
    public void .ctor();
    // 0x060000ED  slot 65535  RVA 0x04EE149C
    public void .ctor(string errorMessage, Sirenix.OdinInspector.InfoMessageType messageType);
    // 0x060000EE  slot 65535  RVA 0x04EE14D8
    public void .ctor(string errorMessage);
    // 0x060000EF  slot 65535  RVA 0x04EE150C
    public void .ctor(Sirenix.OdinInspector.InfoMessageType messageType);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000059
  public sealed class RequiredInPrefabInstancesAttribute : System.Attribute
  {
    // 0x040000CB
    string ErrorMessage;
    // 0x040000CC
    Sirenix.OdinInspector.InfoMessageType MessageType;
    // 0x060000F0  slot 65535  RVA 0x04EE1538
    public void .ctor();
    // 0x060000F1  slot 65535  RVA 0x04EE1564
    public void .ctor(string errorMessage, Sirenix.OdinInspector.InfoMessageType messageType);
    // 0x060000F2  slot 65535  RVA 0x04EE15A0
    public void .ctor(string errorMessage);
    // 0x060000F3  slot 65535  RVA 0x04EE15D4
    public void .ctor(Sirenix.OdinInspector.InfoMessageType messageType);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200005A
  public class ResponsiveButtonGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x040000CD
    Sirenix.OdinInspector.ButtonSizes DefaultButtonSize;
    // 0x040000CE
    bool UniformLayout;
    // 0x060000F4  slot 65535  RVA 0x04EE1600
    public void .ctor(string group);
    // 0x060000F5  slot 7  RVA 0x04EE1610
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200005B
  public sealed class SceneObjectsOnlyAttribute : System.Attribute
  {
    // 0x060000F6  slot 65535  RVA 0x04EE16D0
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200005C
  public class SearchableAttribute : System.Attribute
  {
    // 0x040000CF
    bool FuzzySearch;
    // 0x040000D0
    Sirenix.OdinInspector.SearchFilterOptions FilterOptions;
    // 0x040000D1
    bool Recursive;
    // 0x060000F7  slot 65535  RVA 0x04EE16D8
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200005D
  public class ShowDrawerChainAttribute : System.Attribute
  {
    // 0x060000F8  slot 65535  RVA 0x04EE24D4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200005E
  public sealed class ShowIfAttribute : System.Attribute
  {
    // 0x040000D2
    string Condition;
    // 0x040000D3
    object Value;
    // 0x040000D4
    bool Animate;
    // 0x060000F9  slot 65535  RVA 0x04EE24DC
    public string get_MemberName();
    // 0x060000FA  slot 65535  RVA 0x04EE24E4
    public void set_MemberName(string value);
    // 0x060000FB  slot 65535  RVA 0x04EE24EC
    public void .ctor(string condition, bool animate);
    // 0x060000FC  slot 65535  RVA 0x04EE252C
    public void .ctor(string condition, object optionalValue, bool animate);
    // 0x17000033
    public T MemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200005F
  public class ShowIfGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x040000D5
    object Value;
    // 0x060000FD  slot 65535  RVA 0x04EE2570
    public bool get_Animate();
    // 0x060000FE  slot 65535  RVA 0x04EE2578
    public void set_Animate(bool value);
    // 0x060000FF  slot 65535  RVA 0x04EE2584
    public string get_MemberName();
    // 0x06000100  slot 65535  RVA 0x04EE25FC
    public void set_MemberName(string value);
    // 0x06000101  slot 65535  RVA 0x04EE25C0
    public string get_Condition();
    // 0x06000102  slot 65535  RVA 0x04EE2604
    public void set_Condition(string value);
    // 0x06000103  slot 65535  RVA 0x04EE260C
    public void .ctor(string path, bool animate);
    // 0x06000104  slot 65535  RVA 0x04EE263C
    public void .ctor(string path, object value, bool animate);
    // 0x06000105  slot 7  RVA 0x04EE267C
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
    // 0x17000034
    public T Animate { get; set; }
    // 0x17000035
    public T MemberName { get; set; }
    // 0x17000036
    public T Condition { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000060
  public class ShowInAttribute : System.Attribute
  {
    // 0x040000D6
    Sirenix.OdinInspector.PrefabKind PrefabKind;
    // 0x06000106  slot 65535  RVA 0x04EE2718
    public void .ctor(Sirenix.OdinInspector.PrefabKind prefabKind);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000061
  public class ShowInInlineEditorsAttribute : System.Attribute
  {
    // 0x06000107  slot 65535  RVA 0x04EE2744
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000062
  public class ShowInInspectorAttribute : System.Attribute
  {
    // 0x06000108  slot 65535  RVA 0x04EDF3E4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000063
  public class ShowOdinSerializedPropertiesInInspectorAttribute : System.Attribute
  {
    // 0x06000109  slot 65535  RVA 0x04EE274C
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000064
  public class ShowPropertyResolverAttribute : System.Attribute
  {
    // 0x0600010A  slot 65535  RVA 0x04EE2754
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000065
  public sealed class SuffixLabelAttribute : System.Attribute
  {
    // 0x040000D7
    string Label;
    // 0x040000D8
    bool Overlay;
    // 0x0600010B  slot 65535  RVA 0x04EE275C
    public void .ctor(string label, bool overlay);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000066
  public sealed class SuppressInvalidAttributeErrorAttribute : System.Attribute
  {
    // 0x0600010C  slot 65535  RVA 0x04EE279C
    public void .ctor();
  }
}

  // token 0x02000068
  public class TabSubGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x06000114  slot 65535  RVA 0x04EE2C64
    public void .ctor(string groupId, float order);
  }

namespace Sirenix.OdinInspector
{
  // token 0x02000067
  public class TabGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x040000D9
    string DEFAULT_NAME;
    // 0x040000DA
    string TabName;
    // 0x040000DB
    bool UseFixedHeight;
    // 0x040000DC
    bool Paddingless;
    // 0x040000DD
    bool HideTabGroupIfTabGroupOnlyHasOneTab;
    // 0x040000DE
    System.Collections.Generic.List<string> <Tabs>k__BackingField;
    // 0x0600010D  slot 65535  RVA 0x04EE27A4
    public void .ctor(string tab, bool useFixedHeight, float order);
    // 0x0600010E  slot 65535  RVA 0x04EE2818
    public void .ctor(string group, string tab, bool useFixedHeight, float order);
    // 0x0600010F  slot 65535  RVA 0x04EE2910
    public System.Collections.Generic.List<string> get_Tabs();
    // 0x06000110  slot 65535  RVA 0x04EE2918
    private void set_Tabs(System.Collections.Generic.List<string> value);
    // 0x06000111  slot 7  RVA 0x04EE2920
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
    // 0x06000112  slot 8  RVA 0x04EE2A54
    private virtual sealed System.Collections.Generic.IList<Sirenix.OdinInspector.PropertyGroupAttribute> Sirenix.OdinInspector.Internal.ISubGroupProviderAttribute.GetSubGroupAttributes();
    // 0x06000113  slot 9  RVA 0x04EE2C68
    private virtual sealed string Sirenix.OdinInspector.Internal.ISubGroupProviderAttribute.RepathMemberAttribute(Sirenix.OdinInspector.PropertyGroupAttribute attr);
    // 0x17000037
    public T Tabs { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000069
  public class TableColumnWidthAttribute : System.Attribute
  {
    // 0x040000DF
    int Width;
    // 0x040000E0
    bool Resizable;
    // 0x06000115  slot 65535  RVA 0x04EE2D18
    public void .ctor(int width, bool resizable);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200006A
  public class TableListAttribute : System.Attribute
  {
    // 0x040000E1
    int NumberOfItemsPerPage;
    // 0x040000E2
    bool IsReadOnly;
    // 0x040000E3
    int DefaultMinColumnWidth;
    // 0x040000E4
    bool ShowIndexLabels;
    // 0x040000E5
    bool DrawScrollView;
    // 0x040000E6
    int MinScrollViewHeight;
    // 0x040000E7
    int MaxScrollViewHeight;
    // 0x040000E8
    bool AlwaysExpanded;
    // 0x040000E9
    bool HideToolbar;
    // 0x040000EA
    int CellPadding;
    // 0x040000EB
    bool showPagingHasValue;
    // 0x040000EC
    bool showPaging;
    // 0x06000116  slot 65535  RVA 0x04EE2D60
    public bool get_ShowPaging();
    // 0x06000117  slot 65535  RVA 0x04EE2D68
    public void set_ShowPaging(bool value);
    // 0x06000118  slot 65535  RVA 0x04EE2D7C
    public bool get_ShowPagingHasValue();
    // 0x06000119  slot 65535  RVA 0x04EE2D84
    public int get_ScrollViewHeight();
    // 0x0600011A  slot 65535  RVA 0x04EE2DF0
    public void set_ScrollViewHeight(int value);
    // 0x0600011B  slot 65535  RVA 0x04EE2DF8
    public void .ctor();
    // 0x17000038
    public T ShowPaging { get; set; }
    // 0x17000039
    public T ShowPagingHasValue { get; set; }
    // 0x1700003A
    public T ScrollViewHeight { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200006B
  public class TableMatrixAttribute : System.Attribute
  {
    // 0x040000ED
    bool IsReadOnly;
    // 0x040000EE
    bool ResizableColumns;
    // 0x040000EF
    string VerticalTitle;
    // 0x040000F0
    string HorizontalTitle;
    // 0x040000F1
    string DrawElementMethod;
    // 0x040000F2
    int RowHeight;
    // 0x040000F3
    bool SquareCells;
    // 0x040000F4
    bool HideColumnIndices;
    // 0x040000F5
    bool HideRowIndices;
    // 0x040000F6
    bool RespectIndentLevel;
    // 0x040000F7
    bool Transpose;
    // 0x0600011C  slot 65535  RVA 0x04EE2E20
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200006C
  public class TitleAttribute : System.Attribute
  {
    // 0x040000F8
    string Title;
    // 0x040000F9
    string Subtitle;
    // 0x040000FA
    bool Bold;
    // 0x040000FB
    bool HorizontalLine;
    // 0x040000FC
    Sirenix.OdinInspector.TitleAlignments TitleAlignment;
    // 0x0600011D  slot 65535  RVA 0x04EE2E34
    public void .ctor(string title, string subtitle, Sirenix.OdinInspector.TitleAlignments titleAlignment, bool horizontalLine, bool bold);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200006D
  public sealed class TitleGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x040000FD
    string Subtitle;
    // 0x040000FE
    Sirenix.OdinInspector.TitleAlignments Alignment;
    // 0x040000FF
    bool HorizontalLine;
    // 0x04000100
    bool BoldTitle;
    // 0x04000101
    bool Indent;
    // 0x0600011E  slot 65535  RVA 0x04EE2EDC
    public void .ctor(string title, string subtitle, Sirenix.OdinInspector.TitleAlignments alignment, bool horizontalLine, bool boldTitle, bool indent, float order);
    // 0x0600011F  slot 7  RVA 0x04EE2F40
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200006E
  public sealed class ToggleAttribute : System.Attribute
  {
    // 0x04000102
    string ToggleMemberName;
    // 0x04000103
    bool CollapseOthersOnExpand;
    // 0x06000120  slot 65535  RVA 0x04EE3034
    public void .ctor(string toggleMemberName);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200006F
  public sealed class ToggleGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x04000104
    string ToggleGroupTitle;
    // 0x04000105
    bool CollapseOthersOnExpand;
    // 0x04000106
    string <TitleStringMemberName>k__BackingField;
    // 0x06000121  slot 65535  RVA 0x04EE3068
    public void .ctor(string toggleMemberName, float order, string groupTitle);
    // 0x06000122  slot 65535  RVA 0x04EE3098
    public void .ctor(string toggleMemberName, string groupTitle);
    // 0x06000123  slot 65535  RVA 0x04EE30CC
    public void .ctor(string toggleMemberName, float order, string groupTitle, string titleStringMemberName);
    // 0x06000124  slot 65535  RVA 0x04EE30FC
    public string get_ToggleMemberName();
    // 0x06000125  slot 65535  RVA 0x04EE3104
    public string get_TitleStringMemberName();
    // 0x06000126  slot 65535  RVA 0x04EE310C
    public void set_TitleStringMemberName(string value);
    // 0x06000127  slot 7  RVA 0x04EE3114
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
    // 0x1700003B
    public T ToggleMemberName { get; set; }
    // 0x1700003C
    public T TitleStringMemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000070
  public sealed class ToggleLeftAttribute : System.Attribute
  {
    // 0x06000128  slot 65535  RVA 0x04EE31AC
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000071
  public class TypeFilterAttribute : System.Attribute
  {
    // 0x04000107
    string FilterGetter;
    // 0x04000108
    string DropdownTitle;
    // 0x04000109
    bool DrawValueNormally;
    // 0x06000129  slot 65535  RVA 0x04EE31B4
    public string get_MemberName();
    // 0x0600012A  slot 65535  RVA 0x04EE31BC
    public void set_MemberName(string value);
    // 0x0600012B  slot 65535  RVA 0x04EE31C4
    public void .ctor(string filterGetter);
    // 0x1700003D
    public T MemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000072
  public class TypeInfoBoxAttribute : System.Attribute
  {
    // 0x0400010A
    string Message;
    // 0x0600012C  slot 65535  RVA 0x04EE31F0
    public void .ctor(string message);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000073
  public sealed class ValidateInputAttribute : System.Attribute
  {
    // 0x0400010B
    string DefaultMessage;
    // 0x0400010C
    string Condition;
    // 0x0400010D
    Sirenix.OdinInspector.InfoMessageType MessageType;
    // 0x0400010E
    bool IncludeChildren;
    // 0x0400010F
    bool ContinuousValidationCheck;
    // 0x0600012D  slot 65535  RVA 0x04EE321C
    public string get_MemberName();
    // 0x0600012E  slot 65535  RVA 0x04EE3224
    public void set_MemberName(string value);
    // 0x0600012F  slot 65535  RVA 0x04EE322C
    public bool get_ContiniousValidationCheck();
    // 0x06000130  slot 65535  RVA 0x04EE3234
    public void set_ContiniousValidationCheck(bool value);
    // 0x06000131  slot 65535  RVA 0x04EE3240
    public void .ctor(string condition, string defaultMessage, Sirenix.OdinInspector.InfoMessageType messageType);
    // 0x06000132  slot 65535  RVA 0x04EE3288
    public void .ctor(string condition, string message, Sirenix.OdinInspector.InfoMessageType messageType, bool rejectedInvalidInput);
    // 0x1700003E
    public T MemberName { get; set; }
    // 0x1700003F
    public T ContiniousValidationCheck { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000074
  public class ValueDropdownAttribute : System.Attribute
  {
    // 0x04000110
    string ValuesGetter;
    // 0x04000111
    int NumberOfItemsBeforeEnablingSearch;
    // 0x04000112
    bool IsUniqueList;
    // 0x04000113
    bool DrawDropdownForListElements;
    // 0x04000114
    bool DisableListAddButtonBehaviour;
    // 0x04000115
    bool ExcludeExistingValuesInList;
    // 0x04000116
    bool ExpandAllMenuItems;
    // 0x04000117
    bool AppendNextDrawer;
    // 0x04000118
    bool DisableGUIInAppendedDrawer;
    // 0x04000119
    bool DoubleClickToConfirm;
    // 0x0400011A
    bool FlattenTreeView;
    // 0x0400011B
    int DropdownWidth;
    // 0x0400011C
    int DropdownHeight;
    // 0x0400011D
    string DropdownTitle;
    // 0x0400011E
    bool SortDropdownItems;
    // 0x0400011F
    bool HideChildProperties;
    // 0x04000120
    bool CopyValues;
    // 0x04000121
    bool OnlyChangeValueOnConfirm;
    // 0x06000133  slot 65535  RVA 0x04EE32D0
    public string get_MemberName();
    // 0x06000134  slot 65535  RVA 0x04EE32D8
    public void set_MemberName(string value);
    // 0x06000135  slot 65535  RVA 0x04EE32E0
    public void .ctor(string valuesGetter);
    // 0x17000040
    public T MemberName { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000075
  public interface IValueDropdownItem
  {
    // 0x06000136  slot 0  no body
    public virtual string GetText();
    // 0x06000137  slot 1  no body
    public virtual object GetValue();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000076
  public class ValueDropdownList`1 : System.Collections.Generic.List<Sirenix.OdinInspector.ValueDropdownItem<T>>
  {
    // 0x06000138  slot 65535  no body
    public void Add(string text, T value);
    // 0x06000139  slot 65535  no body
    public void Add(T value);
    // 0x0600013A  slot 65535  no body
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000077
  public sealed struct ValueDropdownItem
  {
    // 0x04000122
    string Text;
    // 0x04000123
    object Value;
    // 0x0600013B  slot 65535  RVA 0x04EE3328
    public void .ctor(string text, object value);
    // 0x0600013C  slot 3  RVA 0x04EE3330
    public virtual string ToString();
    // 0x0600013D  slot 4  RVA 0x04EE339C
    private virtual sealed string Sirenix.OdinInspector.IValueDropdownItem.GetText();
    // 0x0600013E  slot 5  RVA 0x04EE33A4
    private virtual sealed object Sirenix.OdinInspector.IValueDropdownItem.GetValue();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000078
  public sealed struct ValueDropdownItem`1
  {
    // 0x04000124
    string Text;
    // 0x04000125
    T Value;
    // 0x0600013F  slot 65535  no body
    public void .ctor(string text, T value);
    // 0x06000140  slot 4  no body
    private virtual sealed string Sirenix.OdinInspector.IValueDropdownItem.GetText();
    // 0x06000141  slot 5  no body
    private virtual sealed object Sirenix.OdinInspector.IValueDropdownItem.GetValue();
    // 0x06000142  slot 3  no body
    public virtual string ToString();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000079
  public class VerticalGroupAttribute : Sirenix.OdinInspector.PropertyGroupAttribute
  {
    // 0x04000126
    float PaddingTop;
    // 0x04000127
    float PaddingBottom;
    // 0x06000143  slot 65535  RVA 0x04EE33AC
    public void .ctor(string groupId, float order);
    // 0x06000144  slot 65535  RVA 0x04EE33B0
    public void .ctor(float order);
    // 0x06000145  slot 7  RVA 0x04EE340C
    protected virtual void CombineValuesWith(Sirenix.OdinInspector.PropertyGroupAttribute other);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200007A
  public sealed class WrapAttribute : System.Attribute
  {
    // 0x04000128
    double Min;
    // 0x04000129
    double Max;
    // 0x06000146  slot 65535  RVA 0x04EE34B8
    public void .ctor(double min, double max);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200007B
  public sealed interface AttributeTargetFlags
  {
    // 0x0400012A
    System.AttributeTargets Default;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200007C
  public sealed enum ButtonSizes
  {
    // 0x0400012B
    int value__;
    // 0x0400012C
    Sirenix.OdinInspector.ButtonSizes Small;
    // 0x0400012D
    Sirenix.OdinInspector.ButtonSizes Medium;
    // 0x0400012E
    Sirenix.OdinInspector.ButtonSizes Large;
    // 0x0400012F
    Sirenix.OdinInspector.ButtonSizes Gigantic;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200007D
  public sealed enum DictionaryDisplayOptions
  {
    // 0x04000130
    int value__;
    // 0x04000131
    Sirenix.OdinInspector.DictionaryDisplayOptions OneLine;
    // 0x04000132
    Sirenix.OdinInspector.DictionaryDisplayOptions Foldout;
    // 0x04000133
    Sirenix.OdinInspector.DictionaryDisplayOptions CollapsedFoldout;
    // 0x04000134
    Sirenix.OdinInspector.DictionaryDisplayOptions ExpandedFoldout;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200007E
  public class IncludeMyAttributesAttribute : System.Attribute
  {
    // 0x06000147  slot 65535  RVA 0x04EE01C8
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200007F
  public sealed enum InfoMessageType
  {
    // 0x04000135
    int value__;
    // 0x04000136
    Sirenix.OdinInspector.InfoMessageType None;
    // 0x04000137
    Sirenix.OdinInspector.InfoMessageType Info;
    // 0x04000138
    Sirenix.OdinInspector.InfoMessageType Warning;
    // 0x04000139
    Sirenix.OdinInspector.InfoMessageType Error;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000080
  public sealed enum InlineEditorModes
  {
    // 0x0400013A
    int value__;
    // 0x0400013B
    Sirenix.OdinInspector.InlineEditorModes GUIOnly;
    // 0x0400013C
    Sirenix.OdinInspector.InlineEditorModes GUIAndHeader;
    // 0x0400013D
    Sirenix.OdinInspector.InlineEditorModes GUIAndPreview;
    // 0x0400013E
    Sirenix.OdinInspector.InlineEditorModes SmallPreview;
    // 0x0400013F
    Sirenix.OdinInspector.InlineEditorModes LargePreview;
    // 0x04000140
    Sirenix.OdinInspector.InlineEditorModes FullEditor;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000081
  public sealed enum InlineEditorObjectFieldModes
  {
    // 0x04000141
    int value__;
    // 0x04000142
    Sirenix.OdinInspector.InlineEditorObjectFieldModes Boxed;
    // 0x04000143
    Sirenix.OdinInspector.InlineEditorObjectFieldModes Foldout;
    // 0x04000144
    Sirenix.OdinInspector.InlineEditorObjectFieldModes Hidden;
    // 0x04000145
    Sirenix.OdinInspector.InlineEditorObjectFieldModes CompletelyHidden;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000082
  public interface ISearchFilterable
  {
    // 0x06000148  slot 0  no body
    public virtual bool IsMatch(string searchString);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000083
  public interface ISelfValidator
  {
    // 0x06000149  slot 0  no body
    public virtual void Validate(Sirenix.OdinInspector.SelfValidationResult result);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000084
  public sealed enum ValidatorSeverity
  {
    // 0x04000146
    int value__;
    // 0x04000147
    Sirenix.OdinInspector.ValidatorSeverity Error;
    // 0x04000148
    Sirenix.OdinInspector.ValidatorSeverity Warning;
    // 0x04000149
    Sirenix.OdinInspector.ValidatorSeverity Ignore;
  }
}

  // token 0x02000086
  private sealed class <>c__DisplayClass6_0
  {
    // 0x0400014A
    string path;
    // 0x0400014B
    System.Action onClick;
    // 0x06000157  slot 65535  RVA 0x04EE1F94
    public void .ctor();
    // 0x06000158  slot 65535  RVA 0x04EE3618
    internal System.Collections.Generic.IEnumerable<ContextMenuItem> <WithContextClick>b__0();
  }

  // token 0x02000087
  private sealed class <>c__DisplayClass7_0
  {
    // 0x0400014C
    string path;
    // 0x0400014D
    bool on;
    // 0x0400014E
    System.Action onClick;
    // 0x06000159  slot 65535  RVA 0x04EE2088
    public void .ctor();
    // 0x0600015A  slot 65535  RVA 0x04EE3690
    internal System.Collections.Generic.IEnumerable<ContextMenuItem> <WithContextClick>b__0();
  }

  // token 0x02000088
  private sealed class <>c__DisplayClass8_0
  {
    // 0x0400014F
    ContextMenuItem onContextClick;
    // 0x0600015B  slot 65535  RVA 0x04EE2184
    public void .ctor();
    // 0x0600015C  slot 65535  RVA 0x04EE3758
    internal System.Collections.Generic.IEnumerable<ContextMenuItem> <WithContextClick>b__0();
  }

namespace Sirenix.OdinInspector
{
  // token 0x02000085
  public sealed interface SelfValidationResultItemExtensions
  {
    // 0x0600014A  slot 65535  RVA 0x04EE1CA8
    public static ResultItem WithFix(ResultItem item, string title, System.Action fix, bool offerInInspector);
    // 0x0600014B  slot 65535  no body
    public static ResultItem WithFix(ResultItem item, string title, System.Action<T> fix, bool offerInInspector);
    // 0x0600014C  slot 65535  RVA 0x04EE1D54
    public static ResultItem WithFix(ResultItem item, System.Action fix, bool offerInInspector);
    // 0x0600014D  slot 65535  no body
    public static ResultItem WithFix(ResultItem item, System.Action<T> fix, bool offerInInspector);
    // 0x0600014E  slot 65535  RVA 0x04EE1E20
    public static ResultItem WithFix(ResultItem item, Sirenix.OdinInspector.SelfFix fix);
    // 0x0600014F  slot 65535  RVA 0x04EE1EB8
    public static ResultItem WithContextClick(ResultItem item, System.Func<System.Collections.Generic.IEnumerable<ContextMenuItem>> onContextClick);
    // 0x06000150  slot 65535  RVA 0x04EE1EC0
    public static ResultItem WithContextClick(ResultItem item, string path, System.Action onClick);
    // 0x06000151  slot 65535  RVA 0x04EE1F9C
    public static ResultItem WithContextClick(ResultItem item, string path, bool on, System.Action onClick);
    // 0x06000152  slot 65535  RVA 0x04EE2090
    public static ResultItem WithContextClick(ResultItem item, ContextMenuItem onContextClick);
    // 0x06000153  slot 65535  RVA 0x04EE218C
    public static ResultItem WithSceneGUI(ResultItem item, System.Action onSceneGUI);
    // 0x06000154  slot 65535  RVA 0x04EE2194
    public static ResultItem WithMetaData(ResultItem resultItem, string name, object value, System.Attribute[] attributes);
    // 0x06000155  slot 65535  RVA 0x04EE227C
    public static ResultItem WithMetaData(ResultItem resultItem, object value, System.Attribute[] attributes);
    // 0x06000156  slot 65535  RVA 0x04EE2358
    public static ResultItem WithButton(ResultItem resultItem, string name, System.Action onClick);
  }
}

  // token 0x0200008A
  public sealed struct ContextMenuItem
  {
    // 0x04000153
    string Path;
    // 0x04000154
    bool On;
    // 0x04000155
    bool AddSeparatorBefore;
    // 0x04000156
    System.Action OnClick;
  }

  // token 0x0200008B
  public sealed enum ResultType
  {
    // 0x04000157
    int value__;
    // 0x04000158
    ResultType Error;
    // 0x04000159
    ResultType Warning;
    // 0x0400015A
    ResultType Valid;
  }

  // token 0x0200008C
  public sealed struct ResultItem
  {
    // 0x0400015B
    string Message;
    // 0x0400015C
    ResultType ResultType;
    // 0x0400015D
    System.Nullable<Sirenix.OdinInspector.SelfFix> Fix;
    // 0x0400015E
    ResultItemMetaData[] MetaData;
    // 0x0400015F
    System.Func<System.Collections.Generic.IEnumerable<ContextMenuItem>> OnContextClick;
    // 0x04000160
    System.Action OnSceneGUI;
  }

  // token 0x0200008D
  public sealed struct ResultItemMetaData
  {
    // 0x04000161
    string Name;
    // 0x04000162
    object Value;
    // 0x04000163
    System.Attribute[] Attributes;
    // 0x06000164  slot 65535  RVA 0x04EE18A8
    public void .ctor(string name, object value, System.Attribute[] attributes);
  }

namespace Sirenix.OdinInspector
{
  // token 0x02000089
  public class SelfValidationResult
  {
    // 0x04000150
    ResultItem NoResultItem;
    // 0x04000151
    ResultItem[] items;
    // 0x04000152
    int itemsCount;
    // 0x0600015D  slot 65535  RVA 0x04EE192C
    public int get_Count();
    // 0x0600015E  slot 65535  RVA 0x04EE1934
    public ResultItem get_Item(int index);
    // 0x0600015F  slot 65535  RVA 0x04EE1974
    public ResultItem AddError(string error);
    // 0x06000160  slot 65535  RVA 0x04EE1B64
    public ResultItem AddWarning(string warning);
    // 0x06000161  slot 65535  RVA 0x04EE1BB0
    public ResultItem Add(Sirenix.OdinInspector.ValidatorSeverity severity, string message);
    // 0x06000162  slot 65535  RVA 0x04EE19BC
    public ResultItem Add(ResultItem item);
    // 0x06000163  slot 65535  RVA 0x04EE1CA0
    public void .ctor();
    // 0x17000041
    public T Count { get; set; }
    // 0x17000042
    public T Item { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200008E
  public class SelfMetaData : System.Collections.Generic.List<ResultItemMetaData>
  {
    // 0x06000165  slot 65535  RVA 0x04EE1794
    public void Add(string key, object value);
    // 0x06000166  slot 65535  RVA 0x04EE18B4
    public void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x0200008F
  public sealed struct SelfFix
  {
    // 0x04000164
    string Title;
    // 0x04000165
    System.Delegate Action;
    // 0x04000166
    bool OfferInInspector;
    // 0x06000167  slot 65535  RVA 0x04EE16F4
    public void .ctor(string name, System.Action action, bool offerInInspector);
    // 0x06000168  slot 65535  RVA 0x04EE1704
    public void .ctor(string name, System.Delegate action, bool offerInInspector);
    // 0x06000169  slot 65535  RVA 0x04EE1714
    public static Sirenix.OdinInspector.SelfFix Create(System.Action action, bool offerInInspector);
    // 0x0600016A  slot 65535  RVA 0x04EE1780
    public static Sirenix.OdinInspector.SelfFix Create(string title, System.Action action, bool offerInInspector);
    // 0x0600016B  slot 65535  no body
    public static Sirenix.OdinInspector.SelfFix Create(System.Action<T> action, bool offerInInspector);
    // 0x0600016C  slot 65535  no body
    public static Sirenix.OdinInspector.SelfFix Create(string title, System.Action<T> action, bool offerInInspector);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000090
  public sealed enum ObjectFieldAlignment
  {
    // 0x04000167
    int value__;
    // 0x04000168
    Sirenix.OdinInspector.ObjectFieldAlignment Left;
    // 0x04000169
    Sirenix.OdinInspector.ObjectFieldAlignment Center;
    // 0x0400016A
    Sirenix.OdinInspector.ObjectFieldAlignment Right;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000091
  public class OdinRegisterAttributeAttribute : System.Attribute
  {
    // 0x0400016B
    System.Type AttributeType;
    // 0x0400016C
    string Categories;
    // 0x0400016D
    string Description;
    // 0x0400016E
    string DocumentationUrl;
    // 0x0400016F
    bool IsEnterprise;
    // 0x0600016D  slot 65535  RVA 0x04EE08E4
    public void .ctor(System.Type attributeType, string category, string description, bool isEnterprise);
    // 0x0600016E  slot 65535  RVA 0x04EE0938
    public void .ctor(System.Type attributeType, string category, string description, bool isEnterprise, string url);
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000092
  public sealed enum PrefabKind
  {
    // 0x04000170
    int value__;
    // 0x04000171
    Sirenix.OdinInspector.PrefabKind None;
    // 0x04000172
    Sirenix.OdinInspector.PrefabKind InstanceInScene;
    // 0x04000173
    Sirenix.OdinInspector.PrefabKind InstanceInPrefab;
    // 0x04000174
    Sirenix.OdinInspector.PrefabKind Regular;
    // 0x04000175
    Sirenix.OdinInspector.PrefabKind Variant;
    // 0x04000176
    Sirenix.OdinInspector.PrefabKind NonPrefabInstance;
    // 0x04000177
    Sirenix.OdinInspector.PrefabKind PrefabInstance;
    // 0x04000178
    Sirenix.OdinInspector.PrefabKind PrefabAsset;
    // 0x04000179
    Sirenix.OdinInspector.PrefabKind PrefabInstanceAndNonPrefabInstance;
    // 0x0400017A
    Sirenix.OdinInspector.PrefabKind All;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000093
  public sealed enum SdfIconType
  {
    // 0x0400017B
    int value__;
    // 0x0400017C
    Sirenix.OdinInspector.SdfIconType None;
    // 0x0400017D
    Sirenix.OdinInspector.SdfIconType AlarmFill;
    // 0x0400017E
    Sirenix.OdinInspector.SdfIconType Alarm;
    // 0x0400017F
    Sirenix.OdinInspector.SdfIconType AlignBottom;
    // 0x04000180
    Sirenix.OdinInspector.SdfIconType AlignCenter;
    // 0x04000181
    Sirenix.OdinInspector.SdfIconType AlignEnd;
    // 0x04000182
    Sirenix.OdinInspector.SdfIconType AlignMiddle;
    // 0x04000183
    Sirenix.OdinInspector.SdfIconType AlignStart;
    // 0x04000184
    Sirenix.OdinInspector.SdfIconType AlignTop;
    // 0x04000185
    Sirenix.OdinInspector.SdfIconType Alt;
    // 0x04000186
    Sirenix.OdinInspector.SdfIconType AppIndicator;
    // 0x04000187
    Sirenix.OdinInspector.SdfIconType App;
    // 0x04000188
    Sirenix.OdinInspector.SdfIconType ArchiveFill;
    // 0x04000189
    Sirenix.OdinInspector.SdfIconType Archive;
    // 0x0400018A
    Sirenix.OdinInspector.SdfIconType Arrow90degDown;
    // 0x0400018B
    Sirenix.OdinInspector.SdfIconType Arrow90degLeft;
    // 0x0400018C
    Sirenix.OdinInspector.SdfIconType Arrow90degRight;
    // 0x0400018D
    Sirenix.OdinInspector.SdfIconType Arrow90degUp;
    // 0x0400018E
    Sirenix.OdinInspector.SdfIconType ArrowBarDown;
    // 0x0400018F
    Sirenix.OdinInspector.SdfIconType ArrowBarLeft;
    // 0x04000190
    Sirenix.OdinInspector.SdfIconType ArrowBarRight;
    // 0x04000191
    Sirenix.OdinInspector.SdfIconType ArrowBarUp;
    // 0x04000192
    Sirenix.OdinInspector.SdfIconType ArrowClockwise;
    // 0x04000193
    Sirenix.OdinInspector.SdfIconType ArrowCounterclockwise;
    // 0x04000194
    Sirenix.OdinInspector.SdfIconType ArrowDownCircleFill;
    // 0x04000195
    Sirenix.OdinInspector.SdfIconType ArrowDownCircle;
    // 0x04000196
    Sirenix.OdinInspector.SdfIconType ArrowDownLeftCircleFill;
    // 0x04000197
    Sirenix.OdinInspector.SdfIconType ArrowDownLeftCircle;
    // 0x04000198
    Sirenix.OdinInspector.SdfIconType ArrowDownLeftSquareFill;
    // 0x04000199
    Sirenix.OdinInspector.SdfIconType ArrowDownLeftSquare;
    // 0x0400019A
    Sirenix.OdinInspector.SdfIconType ArrowDownLeft;
    // 0x0400019B
    Sirenix.OdinInspector.SdfIconType ArrowDownRightCircleFill;
    // 0x0400019C
    Sirenix.OdinInspector.SdfIconType ArrowDownRightCircle;
    // 0x0400019D
    Sirenix.OdinInspector.SdfIconType ArrowDownRightSquareFill;
    // 0x0400019E
    Sirenix.OdinInspector.SdfIconType ArrowDownRightSquare;
    // 0x0400019F
    Sirenix.OdinInspector.SdfIconType ArrowDownRight;
    // 0x040001A0
    Sirenix.OdinInspector.SdfIconType ArrowDownShort;
    // 0x040001A1
    Sirenix.OdinInspector.SdfIconType ArrowDownSquareFill;
    // 0x040001A2
    Sirenix.OdinInspector.SdfIconType ArrowDownSquare;
    // 0x040001A3
    Sirenix.OdinInspector.SdfIconType ArrowDownUp;
    // 0x040001A4
    Sirenix.OdinInspector.SdfIconType ArrowDown;
    // 0x040001A5
    Sirenix.OdinInspector.SdfIconType ArrowLeftCircleFill;
    // 0x040001A6
    Sirenix.OdinInspector.SdfIconType ArrowLeftCircle;
    // 0x040001A7
    Sirenix.OdinInspector.SdfIconType ArrowLeftRight;
    // 0x040001A8
    Sirenix.OdinInspector.SdfIconType ArrowLeftShort;
    // 0x040001A9
    Sirenix.OdinInspector.SdfIconType ArrowLeftSquareFill;
    // 0x040001AA
    Sirenix.OdinInspector.SdfIconType ArrowLeftSquare;
    // 0x040001AB
    Sirenix.OdinInspector.SdfIconType ArrowLeft;
    // 0x040001AC
    Sirenix.OdinInspector.SdfIconType ArrowRepeat;
    // 0x040001AD
    Sirenix.OdinInspector.SdfIconType ArrowReturnLeft;
    // 0x040001AE
    Sirenix.OdinInspector.SdfIconType ArrowReturnRight;
    // 0x040001AF
    Sirenix.OdinInspector.SdfIconType ArrowRightCircleFill;
    // 0x040001B0
    Sirenix.OdinInspector.SdfIconType ArrowRightCircle;
    // 0x040001B1
    Sirenix.OdinInspector.SdfIconType ArrowRightShort;
    // 0x040001B2
    Sirenix.OdinInspector.SdfIconType ArrowRightSquareFill;
    // 0x040001B3
    Sirenix.OdinInspector.SdfIconType ArrowRightSquare;
    // 0x040001B4
    Sirenix.OdinInspector.SdfIconType ArrowRight;
    // 0x040001B5
    Sirenix.OdinInspector.SdfIconType ArrowUpCircleFill;
    // 0x040001B6
    Sirenix.OdinInspector.SdfIconType ArrowUpCircle;
    // 0x040001B7
    Sirenix.OdinInspector.SdfIconType ArrowUpLeftCircleFill;
    // 0x040001B8
    Sirenix.OdinInspector.SdfIconType ArrowUpLeftCircle;
    // 0x040001B9
    Sirenix.OdinInspector.SdfIconType ArrowUpLeftSquareFill;
    // 0x040001BA
    Sirenix.OdinInspector.SdfIconType ArrowUpLeftSquare;
    // 0x040001BB
    Sirenix.OdinInspector.SdfIconType ArrowUpLeft;
    // 0x040001BC
    Sirenix.OdinInspector.SdfIconType ArrowUpRightCircleFill;
    // 0x040001BD
    Sirenix.OdinInspector.SdfIconType ArrowUpRightCircle;
    // 0x040001BE
    Sirenix.OdinInspector.SdfIconType ArrowUpRightSquareFill;
    // 0x040001BF
    Sirenix.OdinInspector.SdfIconType ArrowUpRightSquare;
    // 0x040001C0
    Sirenix.OdinInspector.SdfIconType ArrowUpRight;
    // 0x040001C1
    Sirenix.OdinInspector.SdfIconType ArrowUpShort;
    // 0x040001C2
    Sirenix.OdinInspector.SdfIconType ArrowUpSquareFill;
    // 0x040001C3
    Sirenix.OdinInspector.SdfIconType ArrowUpSquare;
    // 0x040001C4
    Sirenix.OdinInspector.SdfIconType ArrowUp;
    // 0x040001C5
    Sirenix.OdinInspector.SdfIconType ArrowsAngleContract;
    // 0x040001C6
    Sirenix.OdinInspector.SdfIconType ArrowsAngleExpand;
    // 0x040001C7
    Sirenix.OdinInspector.SdfIconType ArrowsCollapse;
    // 0x040001C8
    Sirenix.OdinInspector.SdfIconType ArrowsExpand;
    // 0x040001C9
    Sirenix.OdinInspector.SdfIconType ArrowsFullscreen;
    // 0x040001CA
    Sirenix.OdinInspector.SdfIconType ArrowsMove;
    // 0x040001CB
    Sirenix.OdinInspector.SdfIconType AspectRatioFill;
    // 0x040001CC
    Sirenix.OdinInspector.SdfIconType AspectRatio;
    // 0x040001CD
    Sirenix.OdinInspector.SdfIconType Asterisk;
    // 0x040001CE
    Sirenix.OdinInspector.SdfIconType At;
    // 0x040001CF
    Sirenix.OdinInspector.SdfIconType AwardFill;
    // 0x040001D0
    Sirenix.OdinInspector.SdfIconType Award;
    // 0x040001D1
    Sirenix.OdinInspector.SdfIconType Back;
    // 0x040001D2
    Sirenix.OdinInspector.SdfIconType BackspaceFill;
    // 0x040001D3
    Sirenix.OdinInspector.SdfIconType BackspaceReverseFill;
    // 0x040001D4
    Sirenix.OdinInspector.SdfIconType BackspaceReverse;
    // 0x040001D5
    Sirenix.OdinInspector.SdfIconType Backspace;
    // 0x040001D6
    Sirenix.OdinInspector.SdfIconType Badge3dFill;
    // 0x040001D7
    Sirenix.OdinInspector.SdfIconType Badge3d;
    // 0x040001D8
    Sirenix.OdinInspector.SdfIconType Badge4kFill;
    // 0x040001D9
    Sirenix.OdinInspector.SdfIconType Badge4k;
    // 0x040001DA
    Sirenix.OdinInspector.SdfIconType Badge8kFill;
    // 0x040001DB
    Sirenix.OdinInspector.SdfIconType Badge8k;
    // 0x040001DC
    Sirenix.OdinInspector.SdfIconType BadgeAdFill;
    // 0x040001DD
    Sirenix.OdinInspector.SdfIconType BadgeAd;
    // 0x040001DE
    Sirenix.OdinInspector.SdfIconType BadgeArFill;
    // 0x040001DF
    Sirenix.OdinInspector.SdfIconType BadgeAr;
    // 0x040001E0
    Sirenix.OdinInspector.SdfIconType BadgeCcFill;
    // 0x040001E1
    Sirenix.OdinInspector.SdfIconType BadgeCc;
    // 0x040001E2
    Sirenix.OdinInspector.SdfIconType BadgeHdFill;
    // 0x040001E3
    Sirenix.OdinInspector.SdfIconType BadgeHd;
    // 0x040001E4
    Sirenix.OdinInspector.SdfIconType BadgeTmFill;
    // 0x040001E5
    Sirenix.OdinInspector.SdfIconType BadgeTm;
    // 0x040001E6
    Sirenix.OdinInspector.SdfIconType BadgeVoFill;
    // 0x040001E7
    Sirenix.OdinInspector.SdfIconType BadgeVo;
    // 0x040001E8
    Sirenix.OdinInspector.SdfIconType BadgeVrFill;
    // 0x040001E9
    Sirenix.OdinInspector.SdfIconType BadgeVr;
    // 0x040001EA
    Sirenix.OdinInspector.SdfIconType BadgeWcFill;
    // 0x040001EB
    Sirenix.OdinInspector.SdfIconType BadgeWc;
    // 0x040001EC
    Sirenix.OdinInspector.SdfIconType BagCheckFill;
    // 0x040001ED
    Sirenix.OdinInspector.SdfIconType BagCheck;
    // 0x040001EE
    Sirenix.OdinInspector.SdfIconType BagDashFill;
    // 0x040001EF
    Sirenix.OdinInspector.SdfIconType BagDash;
    // 0x040001F0
    Sirenix.OdinInspector.SdfIconType BagFill;
    // 0x040001F1
    Sirenix.OdinInspector.SdfIconType BagPlusFill;
    // 0x040001F2
    Sirenix.OdinInspector.SdfIconType BagPlus;
    // 0x040001F3
    Sirenix.OdinInspector.SdfIconType BagXFill;
    // 0x040001F4
    Sirenix.OdinInspector.SdfIconType BagX;
    // 0x040001F5
    Sirenix.OdinInspector.SdfIconType Bag;
    // 0x040001F6
    Sirenix.OdinInspector.SdfIconType BarChartFill;
    // 0x040001F7
    Sirenix.OdinInspector.SdfIconType BarChartLineFill;
    // 0x040001F8
    Sirenix.OdinInspector.SdfIconType BarChartLine;
    // 0x040001F9
    Sirenix.OdinInspector.SdfIconType BarChartSteps;
    // 0x040001FA
    Sirenix.OdinInspector.SdfIconType BarChart;
    // 0x040001FB
    Sirenix.OdinInspector.SdfIconType BasketFill;
    // 0x040001FC
    Sirenix.OdinInspector.SdfIconType Basket;
    // 0x040001FD
    Sirenix.OdinInspector.SdfIconType Basket2Fill;
    // 0x040001FE
    Sirenix.OdinInspector.SdfIconType Basket2;
    // 0x040001FF
    Sirenix.OdinInspector.SdfIconType Basket3Fill;
    // 0x04000200
    Sirenix.OdinInspector.SdfIconType Basket3;
    // 0x04000201
    Sirenix.OdinInspector.SdfIconType BatteryCharging;
    // 0x04000202
    Sirenix.OdinInspector.SdfIconType BatteryFull;
    // 0x04000203
    Sirenix.OdinInspector.SdfIconType BatteryHalf;
    // 0x04000204
    Sirenix.OdinInspector.SdfIconType Battery;
    // 0x04000205
    Sirenix.OdinInspector.SdfIconType BellFill;
    // 0x04000206
    Sirenix.OdinInspector.SdfIconType Bell;
    // 0x04000207
    Sirenix.OdinInspector.SdfIconType Bezier;
    // 0x04000208
    Sirenix.OdinInspector.SdfIconType Bezier2;
    // 0x04000209
    Sirenix.OdinInspector.SdfIconType Bicycle;
    // 0x0400020A
    Sirenix.OdinInspector.SdfIconType BinocularsFill;
    // 0x0400020B
    Sirenix.OdinInspector.SdfIconType Binoculars;
    // 0x0400020C
    Sirenix.OdinInspector.SdfIconType BlockquoteLeft;
    // 0x0400020D
    Sirenix.OdinInspector.SdfIconType BlockquoteRight;
    // 0x0400020E
    Sirenix.OdinInspector.SdfIconType BookFill;
    // 0x0400020F
    Sirenix.OdinInspector.SdfIconType BookHalf;
    // 0x04000210
    Sirenix.OdinInspector.SdfIconType Book;
    // 0x04000211
    Sirenix.OdinInspector.SdfIconType BookmarkCheckFill;
    // 0x04000212
    Sirenix.OdinInspector.SdfIconType BookmarkCheck;
    // 0x04000213
    Sirenix.OdinInspector.SdfIconType BookmarkDashFill;
    // 0x04000214
    Sirenix.OdinInspector.SdfIconType BookmarkDash;
    // 0x04000215
    Sirenix.OdinInspector.SdfIconType BookmarkFill;
    // 0x04000216
    Sirenix.OdinInspector.SdfIconType BookmarkHeartFill;
    // 0x04000217
    Sirenix.OdinInspector.SdfIconType BookmarkHeart;
    // 0x04000218
    Sirenix.OdinInspector.SdfIconType BookmarkPlusFill;
    // 0x04000219
    Sirenix.OdinInspector.SdfIconType BookmarkPlus;
    // 0x0400021A
    Sirenix.OdinInspector.SdfIconType BookmarkStarFill;
    // 0x0400021B
    Sirenix.OdinInspector.SdfIconType BookmarkStar;
    // 0x0400021C
    Sirenix.OdinInspector.SdfIconType BookmarkXFill;
    // 0x0400021D
    Sirenix.OdinInspector.SdfIconType BookmarkX;
    // 0x0400021E
    Sirenix.OdinInspector.SdfIconType Bookmark;
    // 0x0400021F
    Sirenix.OdinInspector.SdfIconType BookmarksFill;
    // 0x04000220
    Sirenix.OdinInspector.SdfIconType Bookmarks;
    // 0x04000221
    Sirenix.OdinInspector.SdfIconType Bookshelf;
    // 0x04000222
    Sirenix.OdinInspector.SdfIconType BootstrapFill;
    // 0x04000223
    Sirenix.OdinInspector.SdfIconType BootstrapReboot;
    // 0x04000224
    Sirenix.OdinInspector.SdfIconType Bootstrap;
    // 0x04000225
    Sirenix.OdinInspector.SdfIconType BorderAll;
    // 0x04000226
    Sirenix.OdinInspector.SdfIconType BorderBottom;
    // 0x04000227
    Sirenix.OdinInspector.SdfIconType BorderCenter;
    // 0x04000228
    Sirenix.OdinInspector.SdfIconType BorderInner;
    // 0x04000229
    Sirenix.OdinInspector.SdfIconType BorderLeft;
    // 0x0400022A
    Sirenix.OdinInspector.SdfIconType BorderMiddle;
    // 0x0400022B
    Sirenix.OdinInspector.SdfIconType BorderOuter;
    // 0x0400022C
    Sirenix.OdinInspector.SdfIconType BorderRight;
    // 0x0400022D
    Sirenix.OdinInspector.SdfIconType BorderStyle;
    // 0x0400022E
    Sirenix.OdinInspector.SdfIconType BorderTop;
    // 0x0400022F
    Sirenix.OdinInspector.SdfIconType BorderWidth;
    // 0x04000230
    Sirenix.OdinInspector.SdfIconType Border;
    // 0x04000231
    Sirenix.OdinInspector.SdfIconType BoundingBoxCircles;
    // 0x04000232
    Sirenix.OdinInspector.SdfIconType BoundingBox;
    // 0x04000233
    Sirenix.OdinInspector.SdfIconType BoxArrowDownLeft;
    // 0x04000234
    Sirenix.OdinInspector.SdfIconType BoxArrowDownRight;
    // 0x04000235
    Sirenix.OdinInspector.SdfIconType BoxArrowDown;
    // 0x04000236
    Sirenix.OdinInspector.SdfIconType BoxArrowInDownLeft;
    // 0x04000237
    Sirenix.OdinInspector.SdfIconType BoxArrowInDownRight;
    // 0x04000238
    Sirenix.OdinInspector.SdfIconType BoxArrowInDown;
    // 0x04000239
    Sirenix.OdinInspector.SdfIconType BoxArrowInLeft;
    // 0x0400023A
    Sirenix.OdinInspector.SdfIconType BoxArrowInRight;
    // 0x0400023B
    Sirenix.OdinInspector.SdfIconType BoxArrowInUpLeft;
    // 0x0400023C
    Sirenix.OdinInspector.SdfIconType BoxArrowInUpRight;
    // 0x0400023D
    Sirenix.OdinInspector.SdfIconType BoxArrowInUp;
    // 0x0400023E
    Sirenix.OdinInspector.SdfIconType BoxArrowLeft;
    // 0x0400023F
    Sirenix.OdinInspector.SdfIconType BoxArrowRight;
    // 0x04000240
    Sirenix.OdinInspector.SdfIconType BoxArrowUpLeft;
    // 0x04000241
    Sirenix.OdinInspector.SdfIconType BoxArrowUpRight;
    // 0x04000242
    Sirenix.OdinInspector.SdfIconType BoxArrowUp;
    // 0x04000243
    Sirenix.OdinInspector.SdfIconType BoxSeam;
    // 0x04000244
    Sirenix.OdinInspector.SdfIconType Box;
    // 0x04000245
    Sirenix.OdinInspector.SdfIconType Braces;
    // 0x04000246
    Sirenix.OdinInspector.SdfIconType Bricks;
    // 0x04000247
    Sirenix.OdinInspector.SdfIconType BriefcaseFill;
    // 0x04000248
    Sirenix.OdinInspector.SdfIconType Briefcase;
    // 0x04000249
    Sirenix.OdinInspector.SdfIconType BrightnessAltHighFill;
    // 0x0400024A
    Sirenix.OdinInspector.SdfIconType BrightnessAltHigh;
    // 0x0400024B
    Sirenix.OdinInspector.SdfIconType BrightnessAltLowFill;
    // 0x0400024C
    Sirenix.OdinInspector.SdfIconType BrightnessAltLow;
    // 0x0400024D
    Sirenix.OdinInspector.SdfIconType BrightnessHighFill;
    // 0x0400024E
    Sirenix.OdinInspector.SdfIconType BrightnessHigh;
    // 0x0400024F
    Sirenix.OdinInspector.SdfIconType BrightnessLowFill;
    // 0x04000250
    Sirenix.OdinInspector.SdfIconType BrightnessLow;
    // 0x04000251
    Sirenix.OdinInspector.SdfIconType BroadcastPin;
    // 0x04000252
    Sirenix.OdinInspector.SdfIconType Broadcast;
    // 0x04000253
    Sirenix.OdinInspector.SdfIconType BrushFill;
    // 0x04000254
    Sirenix.OdinInspector.SdfIconType Brush;
    // 0x04000255
    Sirenix.OdinInspector.SdfIconType BucketFill;
    // 0x04000256
    Sirenix.OdinInspector.SdfIconType Bucket;
    // 0x04000257
    Sirenix.OdinInspector.SdfIconType BugFill;
    // 0x04000258
    Sirenix.OdinInspector.SdfIconType Bug;
    // 0x04000259
    Sirenix.OdinInspector.SdfIconType Building;
    // 0x0400025A
    Sirenix.OdinInspector.SdfIconType Bullseye;
    // 0x0400025B
    Sirenix.OdinInspector.SdfIconType CalculatorFill;
    // 0x0400025C
    Sirenix.OdinInspector.SdfIconType Calculator;
    // 0x0400025D
    Sirenix.OdinInspector.SdfIconType CalendarCheckFill;
    // 0x0400025E
    Sirenix.OdinInspector.SdfIconType CalendarCheck;
    // 0x0400025F
    Sirenix.OdinInspector.SdfIconType CalendarDateFill;
    // 0x04000260
    Sirenix.OdinInspector.SdfIconType CalendarDate;
    // 0x04000261
    Sirenix.OdinInspector.SdfIconType CalendarDayFill;
    // 0x04000262
    Sirenix.OdinInspector.SdfIconType CalendarDay;
    // 0x04000263
    Sirenix.OdinInspector.SdfIconType CalendarEventFill;
    // 0x04000264
    Sirenix.OdinInspector.SdfIconType CalendarEvent;
    // 0x04000265
    Sirenix.OdinInspector.SdfIconType CalendarFill;
    // 0x04000266
    Sirenix.OdinInspector.SdfIconType CalendarMinusFill;
    // 0x04000267
    Sirenix.OdinInspector.SdfIconType CalendarMinus;
    // 0x04000268
    Sirenix.OdinInspector.SdfIconType CalendarMonthFill;
    // 0x04000269
    Sirenix.OdinInspector.SdfIconType CalendarMonth;
    // 0x0400026A
    Sirenix.OdinInspector.SdfIconType CalendarPlusFill;
    // 0x0400026B
    Sirenix.OdinInspector.SdfIconType CalendarPlus;
    // 0x0400026C
    Sirenix.OdinInspector.SdfIconType CalendarRangeFill;
    // 0x0400026D
    Sirenix.OdinInspector.SdfIconType CalendarRange;
    // 0x0400026E
    Sirenix.OdinInspector.SdfIconType CalendarWeekFill;
    // 0x0400026F
    Sirenix.OdinInspector.SdfIconType CalendarWeek;
    // 0x04000270
    Sirenix.OdinInspector.SdfIconType CalendarXFill;
    // 0x04000271
    Sirenix.OdinInspector.SdfIconType CalendarX;
    // 0x04000272
    Sirenix.OdinInspector.SdfIconType Calendar;
    // 0x04000273
    Sirenix.OdinInspector.SdfIconType Calendar2CheckFill;
    // 0x04000274
    Sirenix.OdinInspector.SdfIconType Calendar2Check;
    // 0x04000275
    Sirenix.OdinInspector.SdfIconType Calendar2DateFill;
    // 0x04000276
    Sirenix.OdinInspector.SdfIconType Calendar2Date;
    // 0x04000277
    Sirenix.OdinInspector.SdfIconType Calendar2DayFill;
    // 0x04000278
    Sirenix.OdinInspector.SdfIconType Calendar2Day;
    // 0x04000279
    Sirenix.OdinInspector.SdfIconType Calendar2EventFill;
    // 0x0400027A
    Sirenix.OdinInspector.SdfIconType Calendar2Event;
    // 0x0400027B
    Sirenix.OdinInspector.SdfIconType Calendar2Fill;
    // 0x0400027C
    Sirenix.OdinInspector.SdfIconType Calendar2MinusFill;
    // 0x0400027D
    Sirenix.OdinInspector.SdfIconType Calendar2Minus;
    // 0x0400027E
    Sirenix.OdinInspector.SdfIconType Calendar2MonthFill;
    // 0x0400027F
    Sirenix.OdinInspector.SdfIconType Calendar2Month;
    // 0x04000280
    Sirenix.OdinInspector.SdfIconType Calendar2PlusFill;
    // 0x04000281
    Sirenix.OdinInspector.SdfIconType Calendar2Plus;
    // 0x04000282
    Sirenix.OdinInspector.SdfIconType Calendar2RangeFill;
    // 0x04000283
    Sirenix.OdinInspector.SdfIconType Calendar2Range;
    // 0x04000284
    Sirenix.OdinInspector.SdfIconType Calendar2WeekFill;
    // 0x04000285
    Sirenix.OdinInspector.SdfIconType Calendar2Week;
    // 0x04000286
    Sirenix.OdinInspector.SdfIconType Calendar2XFill;
    // 0x04000287
    Sirenix.OdinInspector.SdfIconType Calendar2X;
    // 0x04000288
    Sirenix.OdinInspector.SdfIconType Calendar2;
    // 0x04000289
    Sirenix.OdinInspector.SdfIconType Calendar3EventFill;
    // 0x0400028A
    Sirenix.OdinInspector.SdfIconType Calendar3Event;
    // 0x0400028B
    Sirenix.OdinInspector.SdfIconType Calendar3Fill;
    // 0x0400028C
    Sirenix.OdinInspector.SdfIconType Calendar3RangeFill;
    // 0x0400028D
    Sirenix.OdinInspector.SdfIconType Calendar3Range;
    // 0x0400028E
    Sirenix.OdinInspector.SdfIconType Calendar3WeekFill;
    // 0x0400028F
    Sirenix.OdinInspector.SdfIconType Calendar3Week;
    // 0x04000290
    Sirenix.OdinInspector.SdfIconType Calendar3;
    // 0x04000291
    Sirenix.OdinInspector.SdfIconType Calendar4Event;
    // 0x04000292
    Sirenix.OdinInspector.SdfIconType Calendar4Range;
    // 0x04000293
    Sirenix.OdinInspector.SdfIconType Calendar4Week;
    // 0x04000294
    Sirenix.OdinInspector.SdfIconType Calendar4;
    // 0x04000295
    Sirenix.OdinInspector.SdfIconType CameraFill;
    // 0x04000296
    Sirenix.OdinInspector.SdfIconType CameraReelsFill;
    // 0x04000297
    Sirenix.OdinInspector.SdfIconType CameraReels;
    // 0x04000298
    Sirenix.OdinInspector.SdfIconType CameraVideoFill;
    // 0x04000299
    Sirenix.OdinInspector.SdfIconType CameraVideoOffFill;
    // 0x0400029A
    Sirenix.OdinInspector.SdfIconType CameraVideoOff;
    // 0x0400029B
    Sirenix.OdinInspector.SdfIconType CameraVideo;
    // 0x0400029C
    Sirenix.OdinInspector.SdfIconType Camera;
    // 0x0400029D
    Sirenix.OdinInspector.SdfIconType Camera2;
    // 0x0400029E
    Sirenix.OdinInspector.SdfIconType CapslockFill;
    // 0x0400029F
    Sirenix.OdinInspector.SdfIconType Capslock;
    // 0x040002A0
    Sirenix.OdinInspector.SdfIconType CardChecklist;
    // 0x040002A1
    Sirenix.OdinInspector.SdfIconType CardHeading;
    // 0x040002A2
    Sirenix.OdinInspector.SdfIconType CardImage;
    // 0x040002A3
    Sirenix.OdinInspector.SdfIconType CardList;
    // 0x040002A4
    Sirenix.OdinInspector.SdfIconType CardText;
    // 0x040002A5
    Sirenix.OdinInspector.SdfIconType CaretDownFill;
    // 0x040002A6
    Sirenix.OdinInspector.SdfIconType CaretDownSquareFill;
    // 0x040002A7
    Sirenix.OdinInspector.SdfIconType CaretDownSquare;
    // 0x040002A8
    Sirenix.OdinInspector.SdfIconType CaretDown;
    // 0x040002A9
    Sirenix.OdinInspector.SdfIconType CaretLeftFill;
    // 0x040002AA
    Sirenix.OdinInspector.SdfIconType CaretLeftSquareFill;
    // 0x040002AB
    Sirenix.OdinInspector.SdfIconType CaretLeftSquare;
    // 0x040002AC
    Sirenix.OdinInspector.SdfIconType CaretLeft;
    // 0x040002AD
    Sirenix.OdinInspector.SdfIconType CaretRightFill;
    // 0x040002AE
    Sirenix.OdinInspector.SdfIconType CaretRightSquareFill;
    // 0x040002AF
    Sirenix.OdinInspector.SdfIconType CaretRightSquare;
    // 0x040002B0
    Sirenix.OdinInspector.SdfIconType CaretRight;
    // 0x040002B1
    Sirenix.OdinInspector.SdfIconType CaretUpFill;
    // 0x040002B2
    Sirenix.OdinInspector.SdfIconType CaretUpSquareFill;
    // 0x040002B3
    Sirenix.OdinInspector.SdfIconType CaretUpSquare;
    // 0x040002B4
    Sirenix.OdinInspector.SdfIconType CaretUp;
    // 0x040002B5
    Sirenix.OdinInspector.SdfIconType CartCheckFill;
    // 0x040002B6
    Sirenix.OdinInspector.SdfIconType CartCheck;
    // 0x040002B7
    Sirenix.OdinInspector.SdfIconType CartDashFill;
    // 0x040002B8
    Sirenix.OdinInspector.SdfIconType CartDash;
    // 0x040002B9
    Sirenix.OdinInspector.SdfIconType CartFill;
    // 0x040002BA
    Sirenix.OdinInspector.SdfIconType CartPlusFill;
    // 0x040002BB
    Sirenix.OdinInspector.SdfIconType CartPlus;
    // 0x040002BC
    Sirenix.OdinInspector.SdfIconType CartXFill;
    // 0x040002BD
    Sirenix.OdinInspector.SdfIconType CartX;
    // 0x040002BE
    Sirenix.OdinInspector.SdfIconType Cart;
    // 0x040002BF
    Sirenix.OdinInspector.SdfIconType Cart2;
    // 0x040002C0
    Sirenix.OdinInspector.SdfIconType Cart3;
    // 0x040002C1
    Sirenix.OdinInspector.SdfIconType Cart4;
    // 0x040002C2
    Sirenix.OdinInspector.SdfIconType CashStack;
    // 0x040002C3
    Sirenix.OdinInspector.SdfIconType Cash;
    // 0x040002C4
    Sirenix.OdinInspector.SdfIconType Cast;
    // 0x040002C5
    Sirenix.OdinInspector.SdfIconType ChatDotsFill;
    // 0x040002C6
    Sirenix.OdinInspector.SdfIconType ChatDots;
    // 0x040002C7
    Sirenix.OdinInspector.SdfIconType ChatFill;
    // 0x040002C8
    Sirenix.OdinInspector.SdfIconType ChatLeftDotsFill;
    // 0x040002C9
    Sirenix.OdinInspector.SdfIconType ChatLeftDots;
    // 0x040002CA
    Sirenix.OdinInspector.SdfIconType ChatLeftFill;
    // 0x040002CB
    Sirenix.OdinInspector.SdfIconType ChatLeftQuoteFill;
    // 0x040002CC
    Sirenix.OdinInspector.SdfIconType ChatLeftQuote;
    // 0x040002CD
    Sirenix.OdinInspector.SdfIconType ChatLeftTextFill;
    // 0x040002CE
    Sirenix.OdinInspector.SdfIconType ChatLeftText;
    // 0x040002CF
    Sirenix.OdinInspector.SdfIconType ChatLeft;
    // 0x040002D0
    Sirenix.OdinInspector.SdfIconType ChatQuoteFill;
    // 0x040002D1
    Sirenix.OdinInspector.SdfIconType ChatQuote;
    // 0x040002D2
    Sirenix.OdinInspector.SdfIconType ChatRightDotsFill;
    // 0x040002D3
    Sirenix.OdinInspector.SdfIconType ChatRightDots;
    // 0x040002D4
    Sirenix.OdinInspector.SdfIconType ChatRightFill;
    // 0x040002D5
    Sirenix.OdinInspector.SdfIconType ChatRightQuoteFill;
    // 0x040002D6
    Sirenix.OdinInspector.SdfIconType ChatRightQuote;
    // 0x040002D7
    Sirenix.OdinInspector.SdfIconType ChatRightTextFill;
    // 0x040002D8
    Sirenix.OdinInspector.SdfIconType ChatRightText;
    // 0x040002D9
    Sirenix.OdinInspector.SdfIconType ChatRight;
    // 0x040002DA
    Sirenix.OdinInspector.SdfIconType ChatSquareDotsFill;
    // 0x040002DB
    Sirenix.OdinInspector.SdfIconType ChatSquareDots;
    // 0x040002DC
    Sirenix.OdinInspector.SdfIconType ChatSquareFill;
    // 0x040002DD
    Sirenix.OdinInspector.SdfIconType ChatSquareQuoteFill;
    // 0x040002DE
    Sirenix.OdinInspector.SdfIconType ChatSquareQuote;
    // 0x040002DF
    Sirenix.OdinInspector.SdfIconType ChatSquareTextFill;
    // 0x040002E0
    Sirenix.OdinInspector.SdfIconType ChatSquareText;
    // 0x040002E1
    Sirenix.OdinInspector.SdfIconType ChatSquare;
    // 0x040002E2
    Sirenix.OdinInspector.SdfIconType ChatTextFill;
    // 0x040002E3
    Sirenix.OdinInspector.SdfIconType ChatText;
    // 0x040002E4
    Sirenix.OdinInspector.SdfIconType Chat;
    // 0x040002E5
    Sirenix.OdinInspector.SdfIconType CheckAll;
    // 0x040002E6
    Sirenix.OdinInspector.SdfIconType CheckCircleFill;
    // 0x040002E7
    Sirenix.OdinInspector.SdfIconType CheckCircle;
    // 0x040002E8
    Sirenix.OdinInspector.SdfIconType CheckSquareFill;
    // 0x040002E9
    Sirenix.OdinInspector.SdfIconType CheckSquare;
    // 0x040002EA
    Sirenix.OdinInspector.SdfIconType Check;
    // 0x040002EB
    Sirenix.OdinInspector.SdfIconType Check2All;
    // 0x040002EC
    Sirenix.OdinInspector.SdfIconType Check2Circle;
    // 0x040002ED
    Sirenix.OdinInspector.SdfIconType Check2Square;
    // 0x040002EE
    Sirenix.OdinInspector.SdfIconType Check2;
    // 0x040002EF
    Sirenix.OdinInspector.SdfIconType ChevronBarContract;
    // 0x040002F0
    Sirenix.OdinInspector.SdfIconType ChevronBarDown;
    // 0x040002F1
    Sirenix.OdinInspector.SdfIconType ChevronBarExpand;
    // 0x040002F2
    Sirenix.OdinInspector.SdfIconType ChevronBarLeft;
    // 0x040002F3
    Sirenix.OdinInspector.SdfIconType ChevronBarRight;
    // 0x040002F4
    Sirenix.OdinInspector.SdfIconType ChevronBarUp;
    // 0x040002F5
    Sirenix.OdinInspector.SdfIconType ChevronCompactDown;
    // 0x040002F6
    Sirenix.OdinInspector.SdfIconType ChevronCompactLeft;
    // 0x040002F7
    Sirenix.OdinInspector.SdfIconType ChevronCompactRight;
    // 0x040002F8
    Sirenix.OdinInspector.SdfIconType ChevronCompactUp;
    // 0x040002F9
    Sirenix.OdinInspector.SdfIconType ChevronContract;
    // 0x040002FA
    Sirenix.OdinInspector.SdfIconType ChevronDoubleDown;
    // 0x040002FB
    Sirenix.OdinInspector.SdfIconType ChevronDoubleLeft;
    // 0x040002FC
    Sirenix.OdinInspector.SdfIconType ChevronDoubleRight;
    // 0x040002FD
    Sirenix.OdinInspector.SdfIconType ChevronDoubleUp;
    // 0x040002FE
    Sirenix.OdinInspector.SdfIconType ChevronDown;
    // 0x040002FF
    Sirenix.OdinInspector.SdfIconType ChevronExpand;
    // 0x04000300
    Sirenix.OdinInspector.SdfIconType ChevronLeft;
    // 0x04000301
    Sirenix.OdinInspector.SdfIconType ChevronRight;
    // 0x04000302
    Sirenix.OdinInspector.SdfIconType ChevronUp;
    // 0x04000303
    Sirenix.OdinInspector.SdfIconType CircleFill;
    // 0x04000304
    Sirenix.OdinInspector.SdfIconType CircleHalf;
    // 0x04000305
    Sirenix.OdinInspector.SdfIconType CircleSquare;
    // 0x04000306
    Sirenix.OdinInspector.SdfIconType Circle;
    // 0x04000307
    Sirenix.OdinInspector.SdfIconType ClipboardCheck;
    // 0x04000308
    Sirenix.OdinInspector.SdfIconType ClipboardData;
    // 0x04000309
    Sirenix.OdinInspector.SdfIconType ClipboardMinus;
    // 0x0400030A
    Sirenix.OdinInspector.SdfIconType ClipboardPlus;
    // 0x0400030B
    Sirenix.OdinInspector.SdfIconType ClipboardX;
    // 0x0400030C
    Sirenix.OdinInspector.SdfIconType Clipboard;
    // 0x0400030D
    Sirenix.OdinInspector.SdfIconType ClockFill;
    // 0x0400030E
    Sirenix.OdinInspector.SdfIconType ClockHistory;
    // 0x0400030F
    Sirenix.OdinInspector.SdfIconType Clock;
    // 0x04000310
    Sirenix.OdinInspector.SdfIconType CloudArrowDownFill;
    // 0x04000311
    Sirenix.OdinInspector.SdfIconType CloudArrowDown;
    // 0x04000312
    Sirenix.OdinInspector.SdfIconType CloudArrowUpFill;
    // 0x04000313
    Sirenix.OdinInspector.SdfIconType CloudArrowUp;
    // 0x04000314
    Sirenix.OdinInspector.SdfIconType CloudCheckFill;
    // 0x04000315
    Sirenix.OdinInspector.SdfIconType CloudCheck;
    // 0x04000316
    Sirenix.OdinInspector.SdfIconType CloudDownloadFill;
    // 0x04000317
    Sirenix.OdinInspector.SdfIconType CloudDownload;
    // 0x04000318
    Sirenix.OdinInspector.SdfIconType CloudDrizzleFill;
    // 0x04000319
    Sirenix.OdinInspector.SdfIconType CloudDrizzle;
    // 0x0400031A
    Sirenix.OdinInspector.SdfIconType CloudFill;
    // 0x0400031B
    Sirenix.OdinInspector.SdfIconType CloudFogFill;
    // 0x0400031C
    Sirenix.OdinInspector.SdfIconType CloudFog;
    // 0x0400031D
    Sirenix.OdinInspector.SdfIconType CloudFog2Fill;
    // 0x0400031E
    Sirenix.OdinInspector.SdfIconType CloudFog2;
    // 0x0400031F
    Sirenix.OdinInspector.SdfIconType CloudHailFill;
    // 0x04000320
    Sirenix.OdinInspector.SdfIconType CloudHail;
    // 0x04000321
    Sirenix.OdinInspector.SdfIconType CloudHaze1;
    // 0x04000322
    Sirenix.OdinInspector.SdfIconType CloudHazeFill;
    // 0x04000323
    Sirenix.OdinInspector.SdfIconType CloudHaze;
    // 0x04000324
    Sirenix.OdinInspector.SdfIconType CloudHaze2Fill;
    // 0x04000325
    Sirenix.OdinInspector.SdfIconType CloudLightningFill;
    // 0x04000326
    Sirenix.OdinInspector.SdfIconType CloudLightningRainFill;
    // 0x04000327
    Sirenix.OdinInspector.SdfIconType CloudLightningRain;
    // 0x04000328
    Sirenix.OdinInspector.SdfIconType CloudLightning;
    // 0x04000329
    Sirenix.OdinInspector.SdfIconType CloudMinusFill;
    // 0x0400032A
    Sirenix.OdinInspector.SdfIconType CloudMinus;
    // 0x0400032B
    Sirenix.OdinInspector.SdfIconType CloudMoonFill;
    // 0x0400032C
    Sirenix.OdinInspector.SdfIconType CloudMoon;
    // 0x0400032D
    Sirenix.OdinInspector.SdfIconType CloudPlusFill;
    // 0x0400032E
    Sirenix.OdinInspector.SdfIconType CloudPlus;
    // 0x0400032F
    Sirenix.OdinInspector.SdfIconType CloudRainFill;
    // 0x04000330
    Sirenix.OdinInspector.SdfIconType CloudRainHeavyFill;
    // 0x04000331
    Sirenix.OdinInspector.SdfIconType CloudRainHeavy;
    // 0x04000332
    Sirenix.OdinInspector.SdfIconType CloudRain;
    // 0x04000333
    Sirenix.OdinInspector.SdfIconType CloudSlashFill;
    // 0x04000334
    Sirenix.OdinInspector.SdfIconType CloudSlash;
    // 0x04000335
    Sirenix.OdinInspector.SdfIconType CloudSleetFill;
    // 0x04000336
    Sirenix.OdinInspector.SdfIconType CloudSleet;
    // 0x04000337
    Sirenix.OdinInspector.SdfIconType CloudSnowFill;
    // 0x04000338
    Sirenix.OdinInspector.SdfIconType CloudSnow;
    // 0x04000339
    Sirenix.OdinInspector.SdfIconType CloudSunFill;
    // 0x0400033A
    Sirenix.OdinInspector.SdfIconType CloudSun;
    // 0x0400033B
    Sirenix.OdinInspector.SdfIconType CloudUploadFill;
    // 0x0400033C
    Sirenix.OdinInspector.SdfIconType CloudUpload;
    // 0x0400033D
    Sirenix.OdinInspector.SdfIconType Cloud;
    // 0x0400033E
    Sirenix.OdinInspector.SdfIconType CloudsFill;
    // 0x0400033F
    Sirenix.OdinInspector.SdfIconType Clouds;
    // 0x04000340
    Sirenix.OdinInspector.SdfIconType CloudyFill;
    // 0x04000341
    Sirenix.OdinInspector.SdfIconType Cloudy;
    // 0x04000342
    Sirenix.OdinInspector.SdfIconType CodeSlash;
    // 0x04000343
    Sirenix.OdinInspector.SdfIconType CodeSquare;
    // 0x04000344
    Sirenix.OdinInspector.SdfIconType Code;
    // 0x04000345
    Sirenix.OdinInspector.SdfIconType CollectionFill;
    // 0x04000346
    Sirenix.OdinInspector.SdfIconType CollectionPlayFill;
    // 0x04000347
    Sirenix.OdinInspector.SdfIconType CollectionPlay;
    // 0x04000348
    Sirenix.OdinInspector.SdfIconType Collection;
    // 0x04000349
    Sirenix.OdinInspector.SdfIconType ColumnsGap;
    // 0x0400034A
    Sirenix.OdinInspector.SdfIconType Columns;
    // 0x0400034B
    Sirenix.OdinInspector.SdfIconType Command;
    // 0x0400034C
    Sirenix.OdinInspector.SdfIconType CompassFill;
    // 0x0400034D
    Sirenix.OdinInspector.SdfIconType Compass;
    // 0x0400034E
    Sirenix.OdinInspector.SdfIconType ConeStriped;
    // 0x0400034F
    Sirenix.OdinInspector.SdfIconType Cone;
    // 0x04000350
    Sirenix.OdinInspector.SdfIconType Controller;
    // 0x04000351
    Sirenix.OdinInspector.SdfIconType CpuFill;
    // 0x04000352
    Sirenix.OdinInspector.SdfIconType Cpu;
    // 0x04000353
    Sirenix.OdinInspector.SdfIconType CreditCard2BackFill;
    // 0x04000354
    Sirenix.OdinInspector.SdfIconType CreditCard2Back;
    // 0x04000355
    Sirenix.OdinInspector.SdfIconType CreditCard2FrontFill;
    // 0x04000356
    Sirenix.OdinInspector.SdfIconType CreditCard2Front;
    // 0x04000357
    Sirenix.OdinInspector.SdfIconType CreditCardFill;
    // 0x04000358
    Sirenix.OdinInspector.SdfIconType CreditCard;
    // 0x04000359
    Sirenix.OdinInspector.SdfIconType Crop;
    // 0x0400035A
    Sirenix.OdinInspector.SdfIconType CupFill;
    // 0x0400035B
    Sirenix.OdinInspector.SdfIconType CupStraw;
    // 0x0400035C
    Sirenix.OdinInspector.SdfIconType Cup;
    // 0x0400035D
    Sirenix.OdinInspector.SdfIconType CursorFill;
    // 0x0400035E
    Sirenix.OdinInspector.SdfIconType CursorText;
    // 0x0400035F
    Sirenix.OdinInspector.SdfIconType Cursor;
    // 0x04000360
    Sirenix.OdinInspector.SdfIconType DashCircleDotted;
    // 0x04000361
    Sirenix.OdinInspector.SdfIconType DashCircleFill;
    // 0x04000362
    Sirenix.OdinInspector.SdfIconType DashCircle;
    // 0x04000363
    Sirenix.OdinInspector.SdfIconType DashSquareDotted;
    // 0x04000364
    Sirenix.OdinInspector.SdfIconType DashSquareFill;
    // 0x04000365
    Sirenix.OdinInspector.SdfIconType DashSquare;
    // 0x04000366
    Sirenix.OdinInspector.SdfIconType Dash;
    // 0x04000367
    Sirenix.OdinInspector.SdfIconType Diagram2Fill;
    // 0x04000368
    Sirenix.OdinInspector.SdfIconType Diagram2;
    // 0x04000369
    Sirenix.OdinInspector.SdfIconType Diagram3Fill;
    // 0x0400036A
    Sirenix.OdinInspector.SdfIconType Diagram3;
    // 0x0400036B
    Sirenix.OdinInspector.SdfIconType DiamondFill;
    // 0x0400036C
    Sirenix.OdinInspector.SdfIconType DiamondHalf;
    // 0x0400036D
    Sirenix.OdinInspector.SdfIconType Diamond;
    // 0x0400036E
    Sirenix.OdinInspector.SdfIconType Dice1Fill;
    // 0x0400036F
    Sirenix.OdinInspector.SdfIconType Dice1;
    // 0x04000370
    Sirenix.OdinInspector.SdfIconType Dice2Fill;
    // 0x04000371
    Sirenix.OdinInspector.SdfIconType Dice2;
    // 0x04000372
    Sirenix.OdinInspector.SdfIconType Dice3Fill;
    // 0x04000373
    Sirenix.OdinInspector.SdfIconType Dice3;
    // 0x04000374
    Sirenix.OdinInspector.SdfIconType Dice4Fill;
    // 0x04000375
    Sirenix.OdinInspector.SdfIconType Dice4;
    // 0x04000376
    Sirenix.OdinInspector.SdfIconType Dice5Fill;
    // 0x04000377
    Sirenix.OdinInspector.SdfIconType Dice5;
    // 0x04000378
    Sirenix.OdinInspector.SdfIconType Dice6Fill;
    // 0x04000379
    Sirenix.OdinInspector.SdfIconType Dice6;
    // 0x0400037A
    Sirenix.OdinInspector.SdfIconType DiscFill;
    // 0x0400037B
    Sirenix.OdinInspector.SdfIconType Disc;
    // 0x0400037C
    Sirenix.OdinInspector.SdfIconType Discord;
    // 0x0400037D
    Sirenix.OdinInspector.SdfIconType DisplayFill;
    // 0x0400037E
    Sirenix.OdinInspector.SdfIconType Display;
    // 0x0400037F
    Sirenix.OdinInspector.SdfIconType DistributeHorizontal;
    // 0x04000380
    Sirenix.OdinInspector.SdfIconType DistributeVertical;
    // 0x04000381
    Sirenix.OdinInspector.SdfIconType DoorClosedFill;
    // 0x04000382
    Sirenix.OdinInspector.SdfIconType DoorClosed;
    // 0x04000383
    Sirenix.OdinInspector.SdfIconType DoorOpenFill;
    // 0x04000384
    Sirenix.OdinInspector.SdfIconType DoorOpen;
    // 0x04000385
    Sirenix.OdinInspector.SdfIconType Dot;
    // 0x04000386
    Sirenix.OdinInspector.SdfIconType Download;
    // 0x04000387
    Sirenix.OdinInspector.SdfIconType DropletFill;
    // 0x04000388
    Sirenix.OdinInspector.SdfIconType DropletHalf;
    // 0x04000389
    Sirenix.OdinInspector.SdfIconType Droplet;
    // 0x0400038A
    Sirenix.OdinInspector.SdfIconType Earbuds;
    // 0x0400038B
    Sirenix.OdinInspector.SdfIconType EaselFill;
    // 0x0400038C
    Sirenix.OdinInspector.SdfIconType Easel;
    // 0x0400038D
    Sirenix.OdinInspector.SdfIconType EggFill;
    // 0x0400038E
    Sirenix.OdinInspector.SdfIconType EggFried;
    // 0x0400038F
    Sirenix.OdinInspector.SdfIconType Egg;
    // 0x04000390
    Sirenix.OdinInspector.SdfIconType EjectFill;
    // 0x04000391
    Sirenix.OdinInspector.SdfIconType Eject;
    // 0x04000392
    Sirenix.OdinInspector.SdfIconType EmojiAngryFill;
    // 0x04000393
    Sirenix.OdinInspector.SdfIconType EmojiAngry;
    // 0x04000394
    Sirenix.OdinInspector.SdfIconType EmojiDizzyFill;
    // 0x04000395
    Sirenix.OdinInspector.SdfIconType EmojiDizzy;
    // 0x04000396
    Sirenix.OdinInspector.SdfIconType EmojiExpressionlessFill;
    // 0x04000397
    Sirenix.OdinInspector.SdfIconType EmojiExpressionless;
    // 0x04000398
    Sirenix.OdinInspector.SdfIconType EmojiFrownFill;
    // 0x04000399
    Sirenix.OdinInspector.SdfIconType EmojiFrown;
    // 0x0400039A
    Sirenix.OdinInspector.SdfIconType EmojiHeartEyesFill;
    // 0x0400039B
    Sirenix.OdinInspector.SdfIconType EmojiHeartEyes;
    // 0x0400039C
    Sirenix.OdinInspector.SdfIconType EmojiLaughingFill;
    // 0x0400039D
    Sirenix.OdinInspector.SdfIconType EmojiLaughing;
    // 0x0400039E
    Sirenix.OdinInspector.SdfIconType EmojiNeutralFill;
    // 0x0400039F
    Sirenix.OdinInspector.SdfIconType EmojiNeutral;
    // 0x040003A0
    Sirenix.OdinInspector.SdfIconType EmojiSmileFill;
    // 0x040003A1
    Sirenix.OdinInspector.SdfIconType EmojiSmileUpsideDownFill;
    // 0x040003A2
    Sirenix.OdinInspector.SdfIconType EmojiSmileUpsideDown;
    // 0x040003A3
    Sirenix.OdinInspector.SdfIconType EmojiSmile;
    // 0x040003A4
    Sirenix.OdinInspector.SdfIconType EmojiSunglassesFill;
    // 0x040003A5
    Sirenix.OdinInspector.SdfIconType EmojiSunglasses;
    // 0x040003A6
    Sirenix.OdinInspector.SdfIconType EmojiWinkFill;
    // 0x040003A7
    Sirenix.OdinInspector.SdfIconType EmojiWink;
    // 0x040003A8
    Sirenix.OdinInspector.SdfIconType EnvelopeFill;
    // 0x040003A9
    Sirenix.OdinInspector.SdfIconType EnvelopeOpenFill;
    // 0x040003AA
    Sirenix.OdinInspector.SdfIconType EnvelopeOpen;
    // 0x040003AB
    Sirenix.OdinInspector.SdfIconType Envelope;
    // 0x040003AC
    Sirenix.OdinInspector.SdfIconType EraserFill;
    // 0x040003AD
    Sirenix.OdinInspector.SdfIconType Eraser;
    // 0x040003AE
    Sirenix.OdinInspector.SdfIconType ExclamationCircleFill;
    // 0x040003AF
    Sirenix.OdinInspector.SdfIconType ExclamationCircle;
    // 0x040003B0
    Sirenix.OdinInspector.SdfIconType ExclamationDiamondFill;
    // 0x040003B1
    Sirenix.OdinInspector.SdfIconType ExclamationDiamond;
    // 0x040003B2
    Sirenix.OdinInspector.SdfIconType ExclamationOctagonFill;
    // 0x040003B3
    Sirenix.OdinInspector.SdfIconType ExclamationOctagon;
    // 0x040003B4
    Sirenix.OdinInspector.SdfIconType ExclamationSquareFill;
    // 0x040003B5
    Sirenix.OdinInspector.SdfIconType ExclamationSquare;
    // 0x040003B6
    Sirenix.OdinInspector.SdfIconType ExclamationTriangleFill;
    // 0x040003B7
    Sirenix.OdinInspector.SdfIconType ExclamationTriangle;
    // 0x040003B8
    Sirenix.OdinInspector.SdfIconType Exclamation;
    // 0x040003B9
    Sirenix.OdinInspector.SdfIconType Exclude;
    // 0x040003BA
    Sirenix.OdinInspector.SdfIconType EyeFill;
    // 0x040003BB
    Sirenix.OdinInspector.SdfIconType EyeSlashFill;
    // 0x040003BC
    Sirenix.OdinInspector.SdfIconType EyeSlash;
    // 0x040003BD
    Sirenix.OdinInspector.SdfIconType Eye;
    // 0x040003BE
    Sirenix.OdinInspector.SdfIconType Eyedropper;
    // 0x040003BF
    Sirenix.OdinInspector.SdfIconType Eyeglasses;
    // 0x040003C0
    Sirenix.OdinInspector.SdfIconType Facebook;
    // 0x040003C1
    Sirenix.OdinInspector.SdfIconType FileArrowDownFill;
    // 0x040003C2
    Sirenix.OdinInspector.SdfIconType FileArrowDown;
    // 0x040003C3
    Sirenix.OdinInspector.SdfIconType FileArrowUpFill;
    // 0x040003C4
    Sirenix.OdinInspector.SdfIconType FileArrowUp;
    // 0x040003C5
    Sirenix.OdinInspector.SdfIconType FileBarGraphFill;
    // 0x040003C6
    Sirenix.OdinInspector.SdfIconType FileBarGraph;
    // 0x040003C7
    Sirenix.OdinInspector.SdfIconType FileBinaryFill;
    // 0x040003C8
    Sirenix.OdinInspector.SdfIconType FileBinary;
    // 0x040003C9
    Sirenix.OdinInspector.SdfIconType FileBreakFill;
    // 0x040003CA
    Sirenix.OdinInspector.SdfIconType FileBreak;
    // 0x040003CB
    Sirenix.OdinInspector.SdfIconType FileCheckFill;
    // 0x040003CC
    Sirenix.OdinInspector.SdfIconType FileCheck;
    // 0x040003CD
    Sirenix.OdinInspector.SdfIconType FileCodeFill;
    // 0x040003CE
    Sirenix.OdinInspector.SdfIconType FileCode;
    // 0x040003CF
    Sirenix.OdinInspector.SdfIconType FileDiffFill;
    // 0x040003D0
    Sirenix.OdinInspector.SdfIconType FileDiff;
    // 0x040003D1
    Sirenix.OdinInspector.SdfIconType FileEarmarkArrowDownFill;
    // 0x040003D2
    Sirenix.OdinInspector.SdfIconType FileEarmarkArrowDown;
    // 0x040003D3
    Sirenix.OdinInspector.SdfIconType FileEarmarkArrowUpFill;
    // 0x040003D4
    Sirenix.OdinInspector.SdfIconType FileEarmarkArrowUp;
    // 0x040003D5
    Sirenix.OdinInspector.SdfIconType FileEarmarkBarGraphFill;
    // 0x040003D6
    Sirenix.OdinInspector.SdfIconType FileEarmarkBarGraph;
    // 0x040003D7
    Sirenix.OdinInspector.SdfIconType FileEarmarkBinaryFill;
    // 0x040003D8
    Sirenix.OdinInspector.SdfIconType FileEarmarkBinary;
    // 0x040003D9
    Sirenix.OdinInspector.SdfIconType FileEarmarkBreakFill;
    // 0x040003DA
    Sirenix.OdinInspector.SdfIconType FileEarmarkBreak;
    // 0x040003DB
    Sirenix.OdinInspector.SdfIconType FileEarmarkCheckFill;
    // 0x040003DC
    Sirenix.OdinInspector.SdfIconType FileEarmarkCheck;
    // 0x040003DD
    Sirenix.OdinInspector.SdfIconType FileEarmarkCodeFill;
    // 0x040003DE
    Sirenix.OdinInspector.SdfIconType FileEarmarkCode;
    // 0x040003DF
    Sirenix.OdinInspector.SdfIconType FileEarmarkDiffFill;
    // 0x040003E0
    Sirenix.OdinInspector.SdfIconType FileEarmarkDiff;
    // 0x040003E1
    Sirenix.OdinInspector.SdfIconType FileEarmarkEaselFill;
    // 0x040003E2
    Sirenix.OdinInspector.SdfIconType FileEarmarkEasel;
    // 0x040003E3
    Sirenix.OdinInspector.SdfIconType FileEarmarkExcelFill;
    // 0x040003E4
    Sirenix.OdinInspector.SdfIconType FileEarmarkExcel;
    // 0x040003E5
    Sirenix.OdinInspector.SdfIconType FileEarmarkFill;
    // 0x040003E6
    Sirenix.OdinInspector.SdfIconType FileEarmarkFontFill;
    // 0x040003E7
    Sirenix.OdinInspector.SdfIconType FileEarmarkFont;
    // 0x040003E8
    Sirenix.OdinInspector.SdfIconType FileEarmarkImageFill;
    // 0x040003E9
    Sirenix.OdinInspector.SdfIconType FileEarmarkImage;
    // 0x040003EA
    Sirenix.OdinInspector.SdfIconType FileEarmarkLockFill;
    // 0x040003EB
    Sirenix.OdinInspector.SdfIconType FileEarmarkLock;
    // 0x040003EC
    Sirenix.OdinInspector.SdfIconType FileEarmarkLock2Fill;
    // 0x040003ED
    Sirenix.OdinInspector.SdfIconType FileEarmarkLock2;
    // 0x040003EE
    Sirenix.OdinInspector.SdfIconType FileEarmarkMedicalFill;
    // 0x040003EF
    Sirenix.OdinInspector.SdfIconType FileEarmarkMedical;
    // 0x040003F0
    Sirenix.OdinInspector.SdfIconType FileEarmarkMinusFill;
    // 0x040003F1
    Sirenix.OdinInspector.SdfIconType FileEarmarkMinus;
    // 0x040003F2
    Sirenix.OdinInspector.SdfIconType FileEarmarkMusicFill;
    // 0x040003F3
    Sirenix.OdinInspector.SdfIconType FileEarmarkMusic;
    // 0x040003F4
    Sirenix.OdinInspector.SdfIconType FileEarmarkPersonFill;
    // 0x040003F5
    Sirenix.OdinInspector.SdfIconType FileEarmarkPerson;
    // 0x040003F6
    Sirenix.OdinInspector.SdfIconType FileEarmarkPlayFill;
    // 0x040003F7
    Sirenix.OdinInspector.SdfIconType FileEarmarkPlay;
    // 0x040003F8
    Sirenix.OdinInspector.SdfIconType FileEarmarkPlusFill;
    // 0x040003F9
    Sirenix.OdinInspector.SdfIconType FileEarmarkPlus;
    // 0x040003FA
    Sirenix.OdinInspector.SdfIconType FileEarmarkPostFill;
    // 0x040003FB
    Sirenix.OdinInspector.SdfIconType FileEarmarkPost;
    // 0x040003FC
    Sirenix.OdinInspector.SdfIconType FileEarmarkPptFill;
    // 0x040003FD
    Sirenix.OdinInspector.SdfIconType FileEarmarkPpt;
    // 0x040003FE
    Sirenix.OdinInspector.SdfIconType FileEarmarkRichtextFill;
    // 0x040003FF
    Sirenix.OdinInspector.SdfIconType FileEarmarkRichtext;
    // 0x04000400
    Sirenix.OdinInspector.SdfIconType FileEarmarkRuledFill;
    // 0x04000401
    Sirenix.OdinInspector.SdfIconType FileEarmarkRuled;
    // 0x04000402
    Sirenix.OdinInspector.SdfIconType FileEarmarkSlidesFill;
    // 0x04000403
    Sirenix.OdinInspector.SdfIconType FileEarmarkSlides;
    // 0x04000404
    Sirenix.OdinInspector.SdfIconType FileEarmarkSpreadsheetFill;
    // 0x04000405
    Sirenix.OdinInspector.SdfIconType FileEarmarkSpreadsheet;
    // 0x04000406
    Sirenix.OdinInspector.SdfIconType FileEarmarkTextFill;
    // 0x04000407
    Sirenix.OdinInspector.SdfIconType FileEarmarkText;
    // 0x04000408
    Sirenix.OdinInspector.SdfIconType FileEarmarkWordFill;
    // 0x04000409
    Sirenix.OdinInspector.SdfIconType FileEarmarkWord;
    // 0x0400040A
    Sirenix.OdinInspector.SdfIconType FileEarmarkXFill;
    // 0x0400040B
    Sirenix.OdinInspector.SdfIconType FileEarmarkX;
    // 0x0400040C
    Sirenix.OdinInspector.SdfIconType FileEarmarkZipFill;
    // 0x0400040D
    Sirenix.OdinInspector.SdfIconType FileEarmarkZip;
    // 0x0400040E
    Sirenix.OdinInspector.SdfIconType FileEarmark;
    // 0x0400040F
    Sirenix.OdinInspector.SdfIconType FileEaselFill;
    // 0x04000410
    Sirenix.OdinInspector.SdfIconType FileEasel;
    // 0x04000411
    Sirenix.OdinInspector.SdfIconType FileExcelFill;
    // 0x04000412
    Sirenix.OdinInspector.SdfIconType FileExcel;
    // 0x04000413
    Sirenix.OdinInspector.SdfIconType FileFill;
    // 0x04000414
    Sirenix.OdinInspector.SdfIconType FileFontFill;
    // 0x04000415
    Sirenix.OdinInspector.SdfIconType FileFont;
    // 0x04000416
    Sirenix.OdinInspector.SdfIconType FileImageFill;
    // 0x04000417
    Sirenix.OdinInspector.SdfIconType FileImage;
    // 0x04000418
    Sirenix.OdinInspector.SdfIconType FileLockFill;
    // 0x04000419
    Sirenix.OdinInspector.SdfIconType FileLock;
    // 0x0400041A
    Sirenix.OdinInspector.SdfIconType FileLock2Fill;
    // 0x0400041B
    Sirenix.OdinInspector.SdfIconType FileLock2;
    // 0x0400041C
    Sirenix.OdinInspector.SdfIconType FileMedicalFill;
    // 0x0400041D
    Sirenix.OdinInspector.SdfIconType FileMedical;
    // 0x0400041E
    Sirenix.OdinInspector.SdfIconType FileMinusFill;
    // 0x0400041F
    Sirenix.OdinInspector.SdfIconType FileMinus;
    // 0x04000420
    Sirenix.OdinInspector.SdfIconType FileMusicFill;
    // 0x04000421
    Sirenix.OdinInspector.SdfIconType FileMusic;
    // 0x04000422
    Sirenix.OdinInspector.SdfIconType FilePersonFill;
    // 0x04000423
    Sirenix.OdinInspector.SdfIconType FilePerson;
    // 0x04000424
    Sirenix.OdinInspector.SdfIconType FilePlayFill;
    // 0x04000425
    Sirenix.OdinInspector.SdfIconType FilePlay;
    // 0x04000426
    Sirenix.OdinInspector.SdfIconType FilePlusFill;
    // 0x04000427
    Sirenix.OdinInspector.SdfIconType FilePlus;
    // 0x04000428
    Sirenix.OdinInspector.SdfIconType FilePostFill;
    // 0x04000429
    Sirenix.OdinInspector.SdfIconType FilePost;
    // 0x0400042A
    Sirenix.OdinInspector.SdfIconType FilePptFill;
    // 0x0400042B
    Sirenix.OdinInspector.SdfIconType FilePpt;
    // 0x0400042C
    Sirenix.OdinInspector.SdfIconType FileRichtextFill;
    // 0x0400042D
    Sirenix.OdinInspector.SdfIconType FileRichtext;
    // 0x0400042E
    Sirenix.OdinInspector.SdfIconType FileRuledFill;
    // 0x0400042F
    Sirenix.OdinInspector.SdfIconType FileRuled;
    // 0x04000430
    Sirenix.OdinInspector.SdfIconType FileSlidesFill;
    // 0x04000431
    Sirenix.OdinInspector.SdfIconType FileSlides;
    // 0x04000432
    Sirenix.OdinInspector.SdfIconType FileSpreadsheetFill;
    // 0x04000433
    Sirenix.OdinInspector.SdfIconType FileSpreadsheet;
    // 0x04000434
    Sirenix.OdinInspector.SdfIconType FileTextFill;
    // 0x04000435
    Sirenix.OdinInspector.SdfIconType FileText;
    // 0x04000436
    Sirenix.OdinInspector.SdfIconType FileWordFill;
    // 0x04000437
    Sirenix.OdinInspector.SdfIconType FileWord;
    // 0x04000438
    Sirenix.OdinInspector.SdfIconType FileXFill;
    // 0x04000439
    Sirenix.OdinInspector.SdfIconType FileX;
    // 0x0400043A
    Sirenix.OdinInspector.SdfIconType FileZipFill;
    // 0x0400043B
    Sirenix.OdinInspector.SdfIconType FileZip;
    // 0x0400043C
    Sirenix.OdinInspector.SdfIconType File;
    // 0x0400043D
    Sirenix.OdinInspector.SdfIconType FilesAlt;
    // 0x0400043E
    Sirenix.OdinInspector.SdfIconType Files;
    // 0x0400043F
    Sirenix.OdinInspector.SdfIconType Film;
    // 0x04000440
    Sirenix.OdinInspector.SdfIconType FilterCircleFill;
    // 0x04000441
    Sirenix.OdinInspector.SdfIconType FilterCircle;
    // 0x04000442
    Sirenix.OdinInspector.SdfIconType FilterLeft;
    // 0x04000443
    Sirenix.OdinInspector.SdfIconType FilterRight;
    // 0x04000444
    Sirenix.OdinInspector.SdfIconType FilterSquareFill;
    // 0x04000445
    Sirenix.OdinInspector.SdfIconType FilterSquare;
    // 0x04000446
    Sirenix.OdinInspector.SdfIconType Filter;
    // 0x04000447
    Sirenix.OdinInspector.SdfIconType FlagFill;
    // 0x04000448
    Sirenix.OdinInspector.SdfIconType Flag;
    // 0x04000449
    Sirenix.OdinInspector.SdfIconType Flower1;
    // 0x0400044A
    Sirenix.OdinInspector.SdfIconType Flower2;
    // 0x0400044B
    Sirenix.OdinInspector.SdfIconType Flower3;
    // 0x0400044C
    Sirenix.OdinInspector.SdfIconType FolderCheck;
    // 0x0400044D
    Sirenix.OdinInspector.SdfIconType FolderFill;
    // 0x0400044E
    Sirenix.OdinInspector.SdfIconType FolderMinus;
    // 0x0400044F
    Sirenix.OdinInspector.SdfIconType FolderPlus;
    // 0x04000450
    Sirenix.OdinInspector.SdfIconType FolderSymlinkFill;
    // 0x04000451
    Sirenix.OdinInspector.SdfIconType FolderSymlink;
    // 0x04000452
    Sirenix.OdinInspector.SdfIconType FolderX;
    // 0x04000453
    Sirenix.OdinInspector.SdfIconType Folder;
    // 0x04000454
    Sirenix.OdinInspector.SdfIconType Folder2Open;
    // 0x04000455
    Sirenix.OdinInspector.SdfIconType Folder2;
    // 0x04000456
    Sirenix.OdinInspector.SdfIconType Fonts;
    // 0x04000457
    Sirenix.OdinInspector.SdfIconType ForwardFill;
    // 0x04000458
    Sirenix.OdinInspector.SdfIconType Forward;
    // 0x04000459
    Sirenix.OdinInspector.SdfIconType Front;
    // 0x0400045A
    Sirenix.OdinInspector.SdfIconType FullscreenExit;
    // 0x0400045B
    Sirenix.OdinInspector.SdfIconType Fullscreen;
    // 0x0400045C
    Sirenix.OdinInspector.SdfIconType FunnelFill;
    // 0x0400045D
    Sirenix.OdinInspector.SdfIconType Funnel;
    // 0x0400045E
    Sirenix.OdinInspector.SdfIconType GearFill;
    // 0x0400045F
    Sirenix.OdinInspector.SdfIconType GearWideConnected;
    // 0x04000460
    Sirenix.OdinInspector.SdfIconType GearWide;
    // 0x04000461
    Sirenix.OdinInspector.SdfIconType Gear;
    // 0x04000462
    Sirenix.OdinInspector.SdfIconType Gem;
    // 0x04000463
    Sirenix.OdinInspector.SdfIconType GeoAltFill;
    // 0x04000464
    Sirenix.OdinInspector.SdfIconType GeoAlt;
    // 0x04000465
    Sirenix.OdinInspector.SdfIconType GeoFill;
    // 0x04000466
    Sirenix.OdinInspector.SdfIconType Geo;
    // 0x04000467
    Sirenix.OdinInspector.SdfIconType GiftFill;
    // 0x04000468
    Sirenix.OdinInspector.SdfIconType Gift;
    // 0x04000469
    Sirenix.OdinInspector.SdfIconType Github;
    // 0x0400046A
    Sirenix.OdinInspector.SdfIconType Globe;
    // 0x0400046B
    Sirenix.OdinInspector.SdfIconType Globe2;
    // 0x0400046C
    Sirenix.OdinInspector.SdfIconType Google;
    // 0x0400046D
    Sirenix.OdinInspector.SdfIconType GraphDown;
    // 0x0400046E
    Sirenix.OdinInspector.SdfIconType GraphUp;
    // 0x0400046F
    Sirenix.OdinInspector.SdfIconType Grid1x2Fill;
    // 0x04000470
    Sirenix.OdinInspector.SdfIconType Grid1x2;
    // 0x04000471
    Sirenix.OdinInspector.SdfIconType Grid3x2GapFill;
    // 0x04000472
    Sirenix.OdinInspector.SdfIconType Grid3x2Gap;
    // 0x04000473
    Sirenix.OdinInspector.SdfIconType Grid3x2;
    // 0x04000474
    Sirenix.OdinInspector.SdfIconType Grid3x3GapFill;
    // 0x04000475
    Sirenix.OdinInspector.SdfIconType Grid3x3Gap;
    // 0x04000476
    Sirenix.OdinInspector.SdfIconType Grid3x3;
    // 0x04000477
    Sirenix.OdinInspector.SdfIconType GridFill;
    // 0x04000478
    Sirenix.OdinInspector.SdfIconType Grid;
    // 0x04000479
    Sirenix.OdinInspector.SdfIconType GripHorizontal;
    // 0x0400047A
    Sirenix.OdinInspector.SdfIconType GripVertical;
    // 0x0400047B
    Sirenix.OdinInspector.SdfIconType Hammer;
    // 0x0400047C
    Sirenix.OdinInspector.SdfIconType HandIndexFill;
    // 0x0400047D
    Sirenix.OdinInspector.SdfIconType HandIndexThumbFill;
    // 0x0400047E
    Sirenix.OdinInspector.SdfIconType HandIndexThumb;
    // 0x0400047F
    Sirenix.OdinInspector.SdfIconType HandIndex;
    // 0x04000480
    Sirenix.OdinInspector.SdfIconType HandThumbsDownFill;
    // 0x04000481
    Sirenix.OdinInspector.SdfIconType HandThumbsDown;
    // 0x04000482
    Sirenix.OdinInspector.SdfIconType HandThumbsUpFill;
    // 0x04000483
    Sirenix.OdinInspector.SdfIconType HandThumbsUp;
    // 0x04000484
    Sirenix.OdinInspector.SdfIconType HandbagFill;
    // 0x04000485
    Sirenix.OdinInspector.SdfIconType Handbag;
    // 0x04000486
    Sirenix.OdinInspector.SdfIconType Hash;
    // 0x04000487
    Sirenix.OdinInspector.SdfIconType HddFill;
    // 0x04000488
    Sirenix.OdinInspector.SdfIconType HddNetworkFill;
    // 0x04000489
    Sirenix.OdinInspector.SdfIconType HddNetwork;
    // 0x0400048A
    Sirenix.OdinInspector.SdfIconType HddRackFill;
    // 0x0400048B
    Sirenix.OdinInspector.SdfIconType HddRack;
    // 0x0400048C
    Sirenix.OdinInspector.SdfIconType HddStackFill;
    // 0x0400048D
    Sirenix.OdinInspector.SdfIconType HddStack;
    // 0x0400048E
    Sirenix.OdinInspector.SdfIconType Hdd;
    // 0x0400048F
    Sirenix.OdinInspector.SdfIconType Headphones;
    // 0x04000490
    Sirenix.OdinInspector.SdfIconType Headset;
    // 0x04000491
    Sirenix.OdinInspector.SdfIconType HeartFill;
    // 0x04000492
    Sirenix.OdinInspector.SdfIconType HeartHalf;
    // 0x04000493
    Sirenix.OdinInspector.SdfIconType Heart;
    // 0x04000494
    Sirenix.OdinInspector.SdfIconType HeptagonFill;
    // 0x04000495
    Sirenix.OdinInspector.SdfIconType HeptagonHalf;
    // 0x04000496
    Sirenix.OdinInspector.SdfIconType Heptagon;
    // 0x04000497
    Sirenix.OdinInspector.SdfIconType HexagonFill;
    // 0x04000498
    Sirenix.OdinInspector.SdfIconType HexagonHalf;
    // 0x04000499
    Sirenix.OdinInspector.SdfIconType Hexagon;
    // 0x0400049A
    Sirenix.OdinInspector.SdfIconType HourglassBottom;
    // 0x0400049B
    Sirenix.OdinInspector.SdfIconType HourglassSplit;
    // 0x0400049C
    Sirenix.OdinInspector.SdfIconType HourglassTop;
    // 0x0400049D
    Sirenix.OdinInspector.SdfIconType Hourglass;
    // 0x0400049E
    Sirenix.OdinInspector.SdfIconType HouseDoorFill;
    // 0x0400049F
    Sirenix.OdinInspector.SdfIconType HouseDoor;
    // 0x040004A0
    Sirenix.OdinInspector.SdfIconType HouseFill;
    // 0x040004A1
    Sirenix.OdinInspector.SdfIconType House;
    // 0x040004A2
    Sirenix.OdinInspector.SdfIconType Hr;
    // 0x040004A3
    Sirenix.OdinInspector.SdfIconType Hurricane;
    // 0x040004A4
    Sirenix.OdinInspector.SdfIconType ImageAlt;
    // 0x040004A5
    Sirenix.OdinInspector.SdfIconType ImageFill;
    // 0x040004A6
    Sirenix.OdinInspector.SdfIconType Image;
    // 0x040004A7
    Sirenix.OdinInspector.SdfIconType Images;
    // 0x040004A8
    Sirenix.OdinInspector.SdfIconType InboxFill;
    // 0x040004A9
    Sirenix.OdinInspector.SdfIconType Inbox;
    // 0x040004AA
    Sirenix.OdinInspector.SdfIconType InboxesFill;
    // 0x040004AB
    Sirenix.OdinInspector.SdfIconType Inboxes;
    // 0x040004AC
    Sirenix.OdinInspector.SdfIconType InfoCircleFill;
    // 0x040004AD
    Sirenix.OdinInspector.SdfIconType InfoCircle;
    // 0x040004AE
    Sirenix.OdinInspector.SdfIconType InfoSquareFill;
    // 0x040004AF
    Sirenix.OdinInspector.SdfIconType InfoSquare;
    // 0x040004B0
    Sirenix.OdinInspector.SdfIconType Info;
    // 0x040004B1
    Sirenix.OdinInspector.SdfIconType InputCursorText;
    // 0x040004B2
    Sirenix.OdinInspector.SdfIconType InputCursor;
    // 0x040004B3
    Sirenix.OdinInspector.SdfIconType Instagram;
    // 0x040004B4
    Sirenix.OdinInspector.SdfIconType Intersect;
    // 0x040004B5
    Sirenix.OdinInspector.SdfIconType JournalAlbum;
    // 0x040004B6
    Sirenix.OdinInspector.SdfIconType JournalArrowDown;
    // 0x040004B7
    Sirenix.OdinInspector.SdfIconType JournalArrowUp;
    // 0x040004B8
    Sirenix.OdinInspector.SdfIconType JournalBookmarkFill;
    // 0x040004B9
    Sirenix.OdinInspector.SdfIconType JournalBookmark;
    // 0x040004BA
    Sirenix.OdinInspector.SdfIconType JournalCheck;
    // 0x040004BB
    Sirenix.OdinInspector.SdfIconType JournalCode;
    // 0x040004BC
    Sirenix.OdinInspector.SdfIconType JournalMedical;
    // 0x040004BD
    Sirenix.OdinInspector.SdfIconType JournalMinus;
    // 0x040004BE
    Sirenix.OdinInspector.SdfIconType JournalPlus;
    // 0x040004BF
    Sirenix.OdinInspector.SdfIconType JournalRichtext;
    // 0x040004C0
    Sirenix.OdinInspector.SdfIconType JournalText;
    // 0x040004C1
    Sirenix.OdinInspector.SdfIconType JournalX;
    // 0x040004C2
    Sirenix.OdinInspector.SdfIconType Journal;
    // 0x040004C3
    Sirenix.OdinInspector.SdfIconType Journals;
    // 0x040004C4
    Sirenix.OdinInspector.SdfIconType Joystick;
    // 0x040004C5
    Sirenix.OdinInspector.SdfIconType JustifyLeft;
    // 0x040004C6
    Sirenix.OdinInspector.SdfIconType JustifyRight;
    // 0x040004C7
    Sirenix.OdinInspector.SdfIconType Justify;
    // 0x040004C8
    Sirenix.OdinInspector.SdfIconType KanbanFill;
    // 0x040004C9
    Sirenix.OdinInspector.SdfIconType Kanban;
    // 0x040004CA
    Sirenix.OdinInspector.SdfIconType KeyFill;
    // 0x040004CB
    Sirenix.OdinInspector.SdfIconType Key;
    // 0x040004CC
    Sirenix.OdinInspector.SdfIconType KeyboardFill;
    // 0x040004CD
    Sirenix.OdinInspector.SdfIconType Keyboard;
    // 0x040004CE
    Sirenix.OdinInspector.SdfIconType Ladder;
    // 0x040004CF
    Sirenix.OdinInspector.SdfIconType LampFill;
    // 0x040004D0
    Sirenix.OdinInspector.SdfIconType Lamp;
    // 0x040004D1
    Sirenix.OdinInspector.SdfIconType LaptopFill;
    // 0x040004D2
    Sirenix.OdinInspector.SdfIconType Laptop;
    // 0x040004D3
    Sirenix.OdinInspector.SdfIconType LayerBackward;
    // 0x040004D4
    Sirenix.OdinInspector.SdfIconType LayerForward;
    // 0x040004D5
    Sirenix.OdinInspector.SdfIconType LayersFill;
    // 0x040004D6
    Sirenix.OdinInspector.SdfIconType LayersHalf;
    // 0x040004D7
    Sirenix.OdinInspector.SdfIconType Layers;
    // 0x040004D8
    Sirenix.OdinInspector.SdfIconType LayoutSidebarInsetReverse;
    // 0x040004D9
    Sirenix.OdinInspector.SdfIconType LayoutSidebarInset;
    // 0x040004DA
    Sirenix.OdinInspector.SdfIconType LayoutSidebarReverse;
    // 0x040004DB
    Sirenix.OdinInspector.SdfIconType LayoutSidebar;
    // 0x040004DC
    Sirenix.OdinInspector.SdfIconType LayoutSplit;
    // 0x040004DD
    Sirenix.OdinInspector.SdfIconType LayoutTextSidebarReverse;
    // 0x040004DE
    Sirenix.OdinInspector.SdfIconType LayoutTextSidebar;
    // 0x040004DF
    Sirenix.OdinInspector.SdfIconType LayoutTextWindowReverse;
    // 0x040004E0
    Sirenix.OdinInspector.SdfIconType LayoutTextWindow;
    // 0x040004E1
    Sirenix.OdinInspector.SdfIconType LayoutThreeColumns;
    // 0x040004E2
    Sirenix.OdinInspector.SdfIconType LayoutWtf;
    // 0x040004E3
    Sirenix.OdinInspector.SdfIconType LifePreserver;
    // 0x040004E4
    Sirenix.OdinInspector.SdfIconType LightbulbFill;
    // 0x040004E5
    Sirenix.OdinInspector.SdfIconType LightbulbOffFill;
    // 0x040004E6
    Sirenix.OdinInspector.SdfIconType LightbulbOff;
    // 0x040004E7
    Sirenix.OdinInspector.SdfIconType Lightbulb;
    // 0x040004E8
    Sirenix.OdinInspector.SdfIconType LightningChargeFill;
    // 0x040004E9
    Sirenix.OdinInspector.SdfIconType LightningCharge;
    // 0x040004EA
    Sirenix.OdinInspector.SdfIconType LightningFill;
    // 0x040004EB
    Sirenix.OdinInspector.SdfIconType Lightning;
    // 0x040004EC
    Sirenix.OdinInspector.SdfIconType Link45deg;
    // 0x040004ED
    Sirenix.OdinInspector.SdfIconType Link;
    // 0x040004EE
    Sirenix.OdinInspector.SdfIconType Linkedin;
    // 0x040004EF
    Sirenix.OdinInspector.SdfIconType ListCheck;
    // 0x040004F0
    Sirenix.OdinInspector.SdfIconType ListNested;
    // 0x040004F1
    Sirenix.OdinInspector.SdfIconType ListOl;
    // 0x040004F2
    Sirenix.OdinInspector.SdfIconType ListStars;
    // 0x040004F3
    Sirenix.OdinInspector.SdfIconType ListTask;
    // 0x040004F4
    Sirenix.OdinInspector.SdfIconType ListUl;
    // 0x040004F5
    Sirenix.OdinInspector.SdfIconType List;
    // 0x040004F6
    Sirenix.OdinInspector.SdfIconType LockFill;
    // 0x040004F7
    Sirenix.OdinInspector.SdfIconType Lock;
    // 0x040004F8
    Sirenix.OdinInspector.SdfIconType Mailbox;
    // 0x040004F9
    Sirenix.OdinInspector.SdfIconType Mailbox2;
    // 0x040004FA
    Sirenix.OdinInspector.SdfIconType MapFill;
    // 0x040004FB
    Sirenix.OdinInspector.SdfIconType Map;
    // 0x040004FC
    Sirenix.OdinInspector.SdfIconType MarkdownFill;
    // 0x040004FD
    Sirenix.OdinInspector.SdfIconType Markdown;
    // 0x040004FE
    Sirenix.OdinInspector.SdfIconType Mask;
    // 0x040004FF
    Sirenix.OdinInspector.SdfIconType MegaphoneFill;
    // 0x04000500
    Sirenix.OdinInspector.SdfIconType Megaphone;
    // 0x04000501
    Sirenix.OdinInspector.SdfIconType MenuAppFill;
    // 0x04000502
    Sirenix.OdinInspector.SdfIconType MenuApp;
    // 0x04000503
    Sirenix.OdinInspector.SdfIconType MenuButtonFill;
    // 0x04000504
    Sirenix.OdinInspector.SdfIconType MenuButtonWideFill;
    // 0x04000505
    Sirenix.OdinInspector.SdfIconType MenuButtonWide;
    // 0x04000506
    Sirenix.OdinInspector.SdfIconType MenuButton;
    // 0x04000507
    Sirenix.OdinInspector.SdfIconType MenuDown;
    // 0x04000508
    Sirenix.OdinInspector.SdfIconType MenuUp;
    // 0x04000509
    Sirenix.OdinInspector.SdfIconType MicFill;
    // 0x0400050A
    Sirenix.OdinInspector.SdfIconType MicMuteFill;
    // 0x0400050B
    Sirenix.OdinInspector.SdfIconType MicMute;
    // 0x0400050C
    Sirenix.OdinInspector.SdfIconType Mic;
    // 0x0400050D
    Sirenix.OdinInspector.SdfIconType MinecartLoaded;
    // 0x0400050E
    Sirenix.OdinInspector.SdfIconType Minecart;
    // 0x0400050F
    Sirenix.OdinInspector.SdfIconType Moisture;
    // 0x04000510
    Sirenix.OdinInspector.SdfIconType MoonFill;
    // 0x04000511
    Sirenix.OdinInspector.SdfIconType MoonStarsFill;
    // 0x04000512
    Sirenix.OdinInspector.SdfIconType MoonStars;
    // 0x04000513
    Sirenix.OdinInspector.SdfIconType Moon;
    // 0x04000514
    Sirenix.OdinInspector.SdfIconType MouseFill;
    // 0x04000515
    Sirenix.OdinInspector.SdfIconType Mouse;
    // 0x04000516
    Sirenix.OdinInspector.SdfIconType Mouse2Fill;
    // 0x04000517
    Sirenix.OdinInspector.SdfIconType Mouse2;
    // 0x04000518
    Sirenix.OdinInspector.SdfIconType Mouse3Fill;
    // 0x04000519
    Sirenix.OdinInspector.SdfIconType Mouse3;
    // 0x0400051A
    Sirenix.OdinInspector.SdfIconType MusicNoteBeamed;
    // 0x0400051B
    Sirenix.OdinInspector.SdfIconType MusicNoteList;
    // 0x0400051C
    Sirenix.OdinInspector.SdfIconType MusicNote;
    // 0x0400051D
    Sirenix.OdinInspector.SdfIconType MusicPlayerFill;
    // 0x0400051E
    Sirenix.OdinInspector.SdfIconType MusicPlayer;
    // 0x0400051F
    Sirenix.OdinInspector.SdfIconType Newspaper;
    // 0x04000520
    Sirenix.OdinInspector.SdfIconType NodeMinusFill;
    // 0x04000521
    Sirenix.OdinInspector.SdfIconType NodeMinus;
    // 0x04000522
    Sirenix.OdinInspector.SdfIconType NodePlusFill;
    // 0x04000523
    Sirenix.OdinInspector.SdfIconType NodePlus;
    // 0x04000524
    Sirenix.OdinInspector.SdfIconType NutFill;
    // 0x04000525
    Sirenix.OdinInspector.SdfIconType Nut;
    // 0x04000526
    Sirenix.OdinInspector.SdfIconType OctagonFill;
    // 0x04000527
    Sirenix.OdinInspector.SdfIconType OctagonHalf;
    // 0x04000528
    Sirenix.OdinInspector.SdfIconType Octagon;
    // 0x04000529
    Sirenix.OdinInspector.SdfIconType Option;
    // 0x0400052A
    Sirenix.OdinInspector.SdfIconType Outlet;
    // 0x0400052B
    Sirenix.OdinInspector.SdfIconType PaintBucket;
    // 0x0400052C
    Sirenix.OdinInspector.SdfIconType PaletteFill;
    // 0x0400052D
    Sirenix.OdinInspector.SdfIconType Palette;
    // 0x0400052E
    Sirenix.OdinInspector.SdfIconType Palette2;
    // 0x0400052F
    Sirenix.OdinInspector.SdfIconType Paperclip;
    // 0x04000530
    Sirenix.OdinInspector.SdfIconType Paragraph;
    // 0x04000531
    Sirenix.OdinInspector.SdfIconType PatchCheckFill;
    // 0x04000532
    Sirenix.OdinInspector.SdfIconType PatchCheck;
    // 0x04000533
    Sirenix.OdinInspector.SdfIconType PatchExclamationFill;
    // 0x04000534
    Sirenix.OdinInspector.SdfIconType PatchExclamation;
    // 0x04000535
    Sirenix.OdinInspector.SdfIconType PatchMinusFill;
    // 0x04000536
    Sirenix.OdinInspector.SdfIconType PatchMinus;
    // 0x04000537
    Sirenix.OdinInspector.SdfIconType PatchPlusFill;
    // 0x04000538
    Sirenix.OdinInspector.SdfIconType PatchPlus;
    // 0x04000539
    Sirenix.OdinInspector.SdfIconType PatchQuestionFill;
    // 0x0400053A
    Sirenix.OdinInspector.SdfIconType PatchQuestion;
    // 0x0400053B
    Sirenix.OdinInspector.SdfIconType PauseBtnFill;
    // 0x0400053C
    Sirenix.OdinInspector.SdfIconType PauseBtn;
    // 0x0400053D
    Sirenix.OdinInspector.SdfIconType PauseCircleFill;
    // 0x0400053E
    Sirenix.OdinInspector.SdfIconType PauseCircle;
    // 0x0400053F
    Sirenix.OdinInspector.SdfIconType PauseFill;
    // 0x04000540
    Sirenix.OdinInspector.SdfIconType Pause;
    // 0x04000541
    Sirenix.OdinInspector.SdfIconType PeaceFill;
    // 0x04000542
    Sirenix.OdinInspector.SdfIconType Peace;
    // 0x04000543
    Sirenix.OdinInspector.SdfIconType PenFill;
    // 0x04000544
    Sirenix.OdinInspector.SdfIconType Pen;
    // 0x04000545
    Sirenix.OdinInspector.SdfIconType PencilFill;
    // 0x04000546
    Sirenix.OdinInspector.SdfIconType PencilSquare;
    // 0x04000547
    Sirenix.OdinInspector.SdfIconType Pencil;
    // 0x04000548
    Sirenix.OdinInspector.SdfIconType PentagonFill;
    // 0x04000549
    Sirenix.OdinInspector.SdfIconType PentagonHalf;
    // 0x0400054A
    Sirenix.OdinInspector.SdfIconType Pentagon;
    // 0x0400054B
    Sirenix.OdinInspector.SdfIconType PeopleFill;
    // 0x0400054C
    Sirenix.OdinInspector.SdfIconType People;
    // 0x0400054D
    Sirenix.OdinInspector.SdfIconType Percent;
    // 0x0400054E
    Sirenix.OdinInspector.SdfIconType PersonBadgeFill;
    // 0x0400054F
    Sirenix.OdinInspector.SdfIconType PersonBadge;
    // 0x04000550
    Sirenix.OdinInspector.SdfIconType PersonBoundingBox;
    // 0x04000551
    Sirenix.OdinInspector.SdfIconType PersonCheckFill;
    // 0x04000552
    Sirenix.OdinInspector.SdfIconType PersonCheck;
    // 0x04000553
    Sirenix.OdinInspector.SdfIconType PersonCircle;
    // 0x04000554
    Sirenix.OdinInspector.SdfIconType PersonDashFill;
    // 0x04000555
    Sirenix.OdinInspector.SdfIconType PersonDash;
    // 0x04000556
    Sirenix.OdinInspector.SdfIconType PersonFill;
    // 0x04000557
    Sirenix.OdinInspector.SdfIconType PersonLinesFill;
    // 0x04000558
    Sirenix.OdinInspector.SdfIconType PersonPlusFill;
    // 0x04000559
    Sirenix.OdinInspector.SdfIconType PersonPlus;
    // 0x0400055A
    Sirenix.OdinInspector.SdfIconType PersonSquare;
    // 0x0400055B
    Sirenix.OdinInspector.SdfIconType PersonXFill;
    // 0x0400055C
    Sirenix.OdinInspector.SdfIconType PersonX;
    // 0x0400055D
    Sirenix.OdinInspector.SdfIconType Person;
    // 0x0400055E
    Sirenix.OdinInspector.SdfIconType PhoneFill;
    // 0x0400055F
    Sirenix.OdinInspector.SdfIconType PhoneLandscapeFill;
    // 0x04000560
    Sirenix.OdinInspector.SdfIconType PhoneLandscape;
    // 0x04000561
    Sirenix.OdinInspector.SdfIconType PhoneVibrateFill;
    // 0x04000562
    Sirenix.OdinInspector.SdfIconType PhoneVibrate;
    // 0x04000563
    Sirenix.OdinInspector.SdfIconType Phone;
    // 0x04000564
    Sirenix.OdinInspector.SdfIconType PieChartFill;
    // 0x04000565
    Sirenix.OdinInspector.SdfIconType PieChart;
    // 0x04000566
    Sirenix.OdinInspector.SdfIconType PinAngleFill;
    // 0x04000567
    Sirenix.OdinInspector.SdfIconType PinAngle;
    // 0x04000568
    Sirenix.OdinInspector.SdfIconType PinFill;
    // 0x04000569
    Sirenix.OdinInspector.SdfIconType Pin;
    // 0x0400056A
    Sirenix.OdinInspector.SdfIconType PipFill;
    // 0x0400056B
    Sirenix.OdinInspector.SdfIconType Pip;
    // 0x0400056C
    Sirenix.OdinInspector.SdfIconType PlayBtnFill;
    // 0x0400056D
    Sirenix.OdinInspector.SdfIconType PlayBtn;
    // 0x0400056E
    Sirenix.OdinInspector.SdfIconType PlayCircleFill;
    // 0x0400056F
    Sirenix.OdinInspector.SdfIconType PlayCircle;
    // 0x04000570
    Sirenix.OdinInspector.SdfIconType PlayFill;
    // 0x04000571
    Sirenix.OdinInspector.SdfIconType Play;
    // 0x04000572
    Sirenix.OdinInspector.SdfIconType PlugFill;
    // 0x04000573
    Sirenix.OdinInspector.SdfIconType Plug;
    // 0x04000574
    Sirenix.OdinInspector.SdfIconType PlusCircleDotted;
    // 0x04000575
    Sirenix.OdinInspector.SdfIconType PlusCircleFill;
    // 0x04000576
    Sirenix.OdinInspector.SdfIconType PlusCircle;
    // 0x04000577
    Sirenix.OdinInspector.SdfIconType PlusSquareDotted;
    // 0x04000578
    Sirenix.OdinInspector.SdfIconType PlusSquareFill;
    // 0x04000579
    Sirenix.OdinInspector.SdfIconType PlusSquare;
    // 0x0400057A
    Sirenix.OdinInspector.SdfIconType Plus;
    // 0x0400057B
    Sirenix.OdinInspector.SdfIconType Power;
    // 0x0400057C
    Sirenix.OdinInspector.SdfIconType PrinterFill;
    // 0x0400057D
    Sirenix.OdinInspector.SdfIconType Printer;
    // 0x0400057E
    Sirenix.OdinInspector.SdfIconType PuzzleFill;
    // 0x0400057F
    Sirenix.OdinInspector.SdfIconType Puzzle;
    // 0x04000580
    Sirenix.OdinInspector.SdfIconType QuestionCircleFill;
    // 0x04000581
    Sirenix.OdinInspector.SdfIconType QuestionCircle;
    // 0x04000582
    Sirenix.OdinInspector.SdfIconType QuestionDiamondFill;
    // 0x04000583
    Sirenix.OdinInspector.SdfIconType QuestionDiamond;
    // 0x04000584
    Sirenix.OdinInspector.SdfIconType QuestionOctagonFill;
    // 0x04000585
    Sirenix.OdinInspector.SdfIconType QuestionOctagon;
    // 0x04000586
    Sirenix.OdinInspector.SdfIconType QuestionSquareFill;
    // 0x04000587
    Sirenix.OdinInspector.SdfIconType QuestionSquare;
    // 0x04000588
    Sirenix.OdinInspector.SdfIconType Question;
    // 0x04000589
    Sirenix.OdinInspector.SdfIconType Rainbow;
    // 0x0400058A
    Sirenix.OdinInspector.SdfIconType ReceiptCutoff;
    // 0x0400058B
    Sirenix.OdinInspector.SdfIconType Receipt;
    // 0x0400058C
    Sirenix.OdinInspector.SdfIconType Reception0;
    // 0x0400058D
    Sirenix.OdinInspector.SdfIconType Reception1;
    // 0x0400058E
    Sirenix.OdinInspector.SdfIconType Reception2;
    // 0x0400058F
    Sirenix.OdinInspector.SdfIconType Reception3;
    // 0x04000590
    Sirenix.OdinInspector.SdfIconType Reception4;
    // 0x04000591
    Sirenix.OdinInspector.SdfIconType RecordBtnFill;
    // 0x04000592
    Sirenix.OdinInspector.SdfIconType RecordBtn;
    // 0x04000593
    Sirenix.OdinInspector.SdfIconType RecordCircleFill;
    // 0x04000594
    Sirenix.OdinInspector.SdfIconType RecordCircle;
    // 0x04000595
    Sirenix.OdinInspector.SdfIconType RecordFill;
    // 0x04000596
    Sirenix.OdinInspector.SdfIconType Record;
    // 0x04000597
    Sirenix.OdinInspector.SdfIconType Record2Fill;
    // 0x04000598
    Sirenix.OdinInspector.SdfIconType Record2;
    // 0x04000599
    Sirenix.OdinInspector.SdfIconType ReplyAllFill;
    // 0x0400059A
    Sirenix.OdinInspector.SdfIconType ReplyAll;
    // 0x0400059B
    Sirenix.OdinInspector.SdfIconType ReplyFill;
    // 0x0400059C
    Sirenix.OdinInspector.SdfIconType Reply;
    // 0x0400059D
    Sirenix.OdinInspector.SdfIconType RssFill;
    // 0x0400059E
    Sirenix.OdinInspector.SdfIconType Rss;
    // 0x0400059F
    Sirenix.OdinInspector.SdfIconType Rulers;
    // 0x040005A0
    Sirenix.OdinInspector.SdfIconType SaveFill;
    // 0x040005A1
    Sirenix.OdinInspector.SdfIconType Save;
    // 0x040005A2
    Sirenix.OdinInspector.SdfIconType Save2Fill;
    // 0x040005A3
    Sirenix.OdinInspector.SdfIconType Save2;
    // 0x040005A4
    Sirenix.OdinInspector.SdfIconType Scissors;
    // 0x040005A5
    Sirenix.OdinInspector.SdfIconType Screwdriver;
    // 0x040005A6
    Sirenix.OdinInspector.SdfIconType Search;
    // 0x040005A7
    Sirenix.OdinInspector.SdfIconType SegmentedNav;
    // 0x040005A8
    Sirenix.OdinInspector.SdfIconType Server;
    // 0x040005A9
    Sirenix.OdinInspector.SdfIconType ShareFill;
    // 0x040005AA
    Sirenix.OdinInspector.SdfIconType Share;
    // 0x040005AB
    Sirenix.OdinInspector.SdfIconType ShieldCheck;
    // 0x040005AC
    Sirenix.OdinInspector.SdfIconType ShieldExclamation;
    // 0x040005AD
    Sirenix.OdinInspector.SdfIconType ShieldFillCheck;
    // 0x040005AE
    Sirenix.OdinInspector.SdfIconType ShieldFillExclamation;
    // 0x040005AF
    Sirenix.OdinInspector.SdfIconType ShieldFillMinus;
    // 0x040005B0
    Sirenix.OdinInspector.SdfIconType ShieldFillPlus;
    // 0x040005B1
    Sirenix.OdinInspector.SdfIconType ShieldFillX;
    // 0x040005B2
    Sirenix.OdinInspector.SdfIconType ShieldFill;
    // 0x040005B3
    Sirenix.OdinInspector.SdfIconType ShieldLockFill;
    // 0x040005B4
    Sirenix.OdinInspector.SdfIconType ShieldLock;
    // 0x040005B5
    Sirenix.OdinInspector.SdfIconType ShieldMinus;
    // 0x040005B6
    Sirenix.OdinInspector.SdfIconType ShieldPlus;
    // 0x040005B7
    Sirenix.OdinInspector.SdfIconType ShieldShaded;
    // 0x040005B8
    Sirenix.OdinInspector.SdfIconType ShieldSlashFill;
    // 0x040005B9
    Sirenix.OdinInspector.SdfIconType ShieldSlash;
    // 0x040005BA
    Sirenix.OdinInspector.SdfIconType ShieldX;
    // 0x040005BB
    Sirenix.OdinInspector.SdfIconType Shield;
    // 0x040005BC
    Sirenix.OdinInspector.SdfIconType ShiftFill;
    // 0x040005BD
    Sirenix.OdinInspector.SdfIconType Shift;
    // 0x040005BE
    Sirenix.OdinInspector.SdfIconType ShopWindow;
    // 0x040005BF
    Sirenix.OdinInspector.SdfIconType Shop;
    // 0x040005C0
    Sirenix.OdinInspector.SdfIconType Shuffle;
    // 0x040005C1
    Sirenix.OdinInspector.SdfIconType Signpost2Fill;
    // 0x040005C2
    Sirenix.OdinInspector.SdfIconType Signpost2;
    // 0x040005C3
    Sirenix.OdinInspector.SdfIconType SignpostFill;
    // 0x040005C4
    Sirenix.OdinInspector.SdfIconType SignpostSplitFill;
    // 0x040005C5
    Sirenix.OdinInspector.SdfIconType SignpostSplit;
    // 0x040005C6
    Sirenix.OdinInspector.SdfIconType Signpost;
    // 0x040005C7
    Sirenix.OdinInspector.SdfIconType SimFill;
    // 0x040005C8
    Sirenix.OdinInspector.SdfIconType Sim;
    // 0x040005C9
    Sirenix.OdinInspector.SdfIconType SkipBackwardBtnFill;
    // 0x040005CA
    Sirenix.OdinInspector.SdfIconType SkipBackwardBtn;
    // 0x040005CB
    Sirenix.OdinInspector.SdfIconType SkipBackwardCircleFill;
    // 0x040005CC
    Sirenix.OdinInspector.SdfIconType SkipBackwardCircle;
    // 0x040005CD
    Sirenix.OdinInspector.SdfIconType SkipBackwardFill;
    // 0x040005CE
    Sirenix.OdinInspector.SdfIconType SkipBackward;
    // 0x040005CF
    Sirenix.OdinInspector.SdfIconType SkipEndBtnFill;
    // 0x040005D0
    Sirenix.OdinInspector.SdfIconType SkipEndBtn;
    // 0x040005D1
    Sirenix.OdinInspector.SdfIconType SkipEndCircleFill;
    // 0x040005D2
    Sirenix.OdinInspector.SdfIconType SkipEndCircle;
    // 0x040005D3
    Sirenix.OdinInspector.SdfIconType SkipEndFill;
    // 0x040005D4
    Sirenix.OdinInspector.SdfIconType SkipEnd;
    // 0x040005D5
    Sirenix.OdinInspector.SdfIconType SkipForwardBtnFill;
    // 0x040005D6
    Sirenix.OdinInspector.SdfIconType SkipForwardBtn;
    // 0x040005D7
    Sirenix.OdinInspector.SdfIconType SkipForwardCircleFill;
    // 0x040005D8
    Sirenix.OdinInspector.SdfIconType SkipForwardCircle;
    // 0x040005D9
    Sirenix.OdinInspector.SdfIconType SkipForwardFill;
    // 0x040005DA
    Sirenix.OdinInspector.SdfIconType SkipForward;
    // 0x040005DB
    Sirenix.OdinInspector.SdfIconType SkipStartBtnFill;
    // 0x040005DC
    Sirenix.OdinInspector.SdfIconType SkipStartBtn;
    // 0x040005DD
    Sirenix.OdinInspector.SdfIconType SkipStartCircleFill;
    // 0x040005DE
    Sirenix.OdinInspector.SdfIconType SkipStartCircle;
    // 0x040005DF
    Sirenix.OdinInspector.SdfIconType SkipStartFill;
    // 0x040005E0
    Sirenix.OdinInspector.SdfIconType SkipStart;
    // 0x040005E1
    Sirenix.OdinInspector.SdfIconType Slack;
    // 0x040005E2
    Sirenix.OdinInspector.SdfIconType SlashCircleFill;
    // 0x040005E3
    Sirenix.OdinInspector.SdfIconType SlashCircle;
    // 0x040005E4
    Sirenix.OdinInspector.SdfIconType SlashSquareFill;
    // 0x040005E5
    Sirenix.OdinInspector.SdfIconType SlashSquare;
    // 0x040005E6
    Sirenix.OdinInspector.SdfIconType Slash;
    // 0x040005E7
    Sirenix.OdinInspector.SdfIconType Sliders;
    // 0x040005E8
    Sirenix.OdinInspector.SdfIconType Smartwatch;
    // 0x040005E9
    Sirenix.OdinInspector.SdfIconType Snow;
    // 0x040005EA
    Sirenix.OdinInspector.SdfIconType Snow2;
    // 0x040005EB
    Sirenix.OdinInspector.SdfIconType Snow3;
    // 0x040005EC
    Sirenix.OdinInspector.SdfIconType SortAlphaDownAlt;
    // 0x040005ED
    Sirenix.OdinInspector.SdfIconType SortAlphaDown;
    // 0x040005EE
    Sirenix.OdinInspector.SdfIconType SortAlphaUpAlt;
    // 0x040005EF
    Sirenix.OdinInspector.SdfIconType SortAlphaUp;
    // 0x040005F0
    Sirenix.OdinInspector.SdfIconType SortDownAlt;
    // 0x040005F1
    Sirenix.OdinInspector.SdfIconType SortDown;
    // 0x040005F2
    Sirenix.OdinInspector.SdfIconType SortNumericDownAlt;
    // 0x040005F3
    Sirenix.OdinInspector.SdfIconType SortNumericDown;
    // 0x040005F4
    Sirenix.OdinInspector.SdfIconType SortNumericUpAlt;
    // 0x040005F5
    Sirenix.OdinInspector.SdfIconType SortNumericUp;
    // 0x040005F6
    Sirenix.OdinInspector.SdfIconType SortUpAlt;
    // 0x040005F7
    Sirenix.OdinInspector.SdfIconType SortUp;
    // 0x040005F8
    Sirenix.OdinInspector.SdfIconType Soundwave;
    // 0x040005F9
    Sirenix.OdinInspector.SdfIconType SpeakerFill;
    // 0x040005FA
    Sirenix.OdinInspector.SdfIconType Speaker;
    // 0x040005FB
    Sirenix.OdinInspector.SdfIconType Speedometer;
    // 0x040005FC
    Sirenix.OdinInspector.SdfIconType Speedometer2;
    // 0x040005FD
    Sirenix.OdinInspector.SdfIconType Spellcheck;
    // 0x040005FE
    Sirenix.OdinInspector.SdfIconType SquareFill;
    // 0x040005FF
    Sirenix.OdinInspector.SdfIconType SquareHalf;
    // 0x04000600
    Sirenix.OdinInspector.SdfIconType Square;
    // 0x04000601
    Sirenix.OdinInspector.SdfIconType Stack;
    // 0x04000602
    Sirenix.OdinInspector.SdfIconType StarFill;
    // 0x04000603
    Sirenix.OdinInspector.SdfIconType StarHalf;
    // 0x04000604
    Sirenix.OdinInspector.SdfIconType Star;
    // 0x04000605
    Sirenix.OdinInspector.SdfIconType Stars;
    // 0x04000606
    Sirenix.OdinInspector.SdfIconType StickiesFill;
    // 0x04000607
    Sirenix.OdinInspector.SdfIconType Stickies;
    // 0x04000608
    Sirenix.OdinInspector.SdfIconType StickyFill;
    // 0x04000609
    Sirenix.OdinInspector.SdfIconType Sticky;
    // 0x0400060A
    Sirenix.OdinInspector.SdfIconType StopBtnFill;
    // 0x0400060B
    Sirenix.OdinInspector.SdfIconType StopBtn;
    // 0x0400060C
    Sirenix.OdinInspector.SdfIconType StopCircleFill;
    // 0x0400060D
    Sirenix.OdinInspector.SdfIconType StopCircle;
    // 0x0400060E
    Sirenix.OdinInspector.SdfIconType StopFill;
    // 0x0400060F
    Sirenix.OdinInspector.SdfIconType Stop;
    // 0x04000610
    Sirenix.OdinInspector.SdfIconType StoplightsFill;
    // 0x04000611
    Sirenix.OdinInspector.SdfIconType Stoplights;
    // 0x04000612
    Sirenix.OdinInspector.SdfIconType StopwatchFill;
    // 0x04000613
    Sirenix.OdinInspector.SdfIconType Stopwatch;
    // 0x04000614
    Sirenix.OdinInspector.SdfIconType Subtract;
    // 0x04000615
    Sirenix.OdinInspector.SdfIconType SuitClubFill;
    // 0x04000616
    Sirenix.OdinInspector.SdfIconType SuitClub;
    // 0x04000617
    Sirenix.OdinInspector.SdfIconType SuitDiamondFill;
    // 0x04000618
    Sirenix.OdinInspector.SdfIconType SuitDiamond;
    // 0x04000619
    Sirenix.OdinInspector.SdfIconType SuitHeartFill;
    // 0x0400061A
    Sirenix.OdinInspector.SdfIconType SuitHeart;
    // 0x0400061B
    Sirenix.OdinInspector.SdfIconType SuitSpadeFill;
    // 0x0400061C
    Sirenix.OdinInspector.SdfIconType SuitSpade;
    // 0x0400061D
    Sirenix.OdinInspector.SdfIconType SunFill;
    // 0x0400061E
    Sirenix.OdinInspector.SdfIconType Sun;
    // 0x0400061F
    Sirenix.OdinInspector.SdfIconType Sunglasses;
    // 0x04000620
    Sirenix.OdinInspector.SdfIconType SunriseFill;
    // 0x04000621
    Sirenix.OdinInspector.SdfIconType Sunrise;
    // 0x04000622
    Sirenix.OdinInspector.SdfIconType SunsetFill;
    // 0x04000623
    Sirenix.OdinInspector.SdfIconType Sunset;
    // 0x04000624
    Sirenix.OdinInspector.SdfIconType SymmetryHorizontal;
    // 0x04000625
    Sirenix.OdinInspector.SdfIconType SymmetryVertical;
    // 0x04000626
    Sirenix.OdinInspector.SdfIconType Table;
    // 0x04000627
    Sirenix.OdinInspector.SdfIconType TabletFill;
    // 0x04000628
    Sirenix.OdinInspector.SdfIconType TabletLandscapeFill;
    // 0x04000629
    Sirenix.OdinInspector.SdfIconType TabletLandscape;
    // 0x0400062A
    Sirenix.OdinInspector.SdfIconType Tablet;
    // 0x0400062B
    Sirenix.OdinInspector.SdfIconType TagFill;
    // 0x0400062C
    Sirenix.OdinInspector.SdfIconType Tag;
    // 0x0400062D
    Sirenix.OdinInspector.SdfIconType TagsFill;
    // 0x0400062E
    Sirenix.OdinInspector.SdfIconType Tags;
    // 0x0400062F
    Sirenix.OdinInspector.SdfIconType Telegram;
    // 0x04000630
    Sirenix.OdinInspector.SdfIconType TelephoneFill;
    // 0x04000631
    Sirenix.OdinInspector.SdfIconType TelephoneForwardFill;
    // 0x04000632
    Sirenix.OdinInspector.SdfIconType TelephoneForward;
    // 0x04000633
    Sirenix.OdinInspector.SdfIconType TelephoneInboundFill;
    // 0x04000634
    Sirenix.OdinInspector.SdfIconType TelephoneInbound;
    // 0x04000635
    Sirenix.OdinInspector.SdfIconType TelephoneMinusFill;
    // 0x04000636
    Sirenix.OdinInspector.SdfIconType TelephoneMinus;
    // 0x04000637
    Sirenix.OdinInspector.SdfIconType TelephoneOutboundFill;
    // 0x04000638
    Sirenix.OdinInspector.SdfIconType TelephoneOutbound;
    // 0x04000639
    Sirenix.OdinInspector.SdfIconType TelephonePlusFill;
    // 0x0400063A
    Sirenix.OdinInspector.SdfIconType TelephonePlus;
    // 0x0400063B
    Sirenix.OdinInspector.SdfIconType TelephoneXFill;
    // 0x0400063C
    Sirenix.OdinInspector.SdfIconType TelephoneX;
    // 0x0400063D
    Sirenix.OdinInspector.SdfIconType Telephone;
    // 0x0400063E
    Sirenix.OdinInspector.SdfIconType TerminalFill;
    // 0x0400063F
    Sirenix.OdinInspector.SdfIconType Terminal;
    // 0x04000640
    Sirenix.OdinInspector.SdfIconType TextCenter;
    // 0x04000641
    Sirenix.OdinInspector.SdfIconType TextIndentLeft;
    // 0x04000642
    Sirenix.OdinInspector.SdfIconType TextIndentRight;
    // 0x04000643
    Sirenix.OdinInspector.SdfIconType TextLeft;
    // 0x04000644
    Sirenix.OdinInspector.SdfIconType TextParagraph;
    // 0x04000645
    Sirenix.OdinInspector.SdfIconType TextRight;
    // 0x04000646
    Sirenix.OdinInspector.SdfIconType TextareaResize;
    // 0x04000647
    Sirenix.OdinInspector.SdfIconType TextareaT;
    // 0x04000648
    Sirenix.OdinInspector.SdfIconType Textarea;
    // 0x04000649
    Sirenix.OdinInspector.SdfIconType ThermometerHalf;
    // 0x0400064A
    Sirenix.OdinInspector.SdfIconType ThermometerHigh;
    // 0x0400064B
    Sirenix.OdinInspector.SdfIconType ThermometerLow;
    // 0x0400064C
    Sirenix.OdinInspector.SdfIconType ThermometerSnow;
    // 0x0400064D
    Sirenix.OdinInspector.SdfIconType ThermometerSun;
    // 0x0400064E
    Sirenix.OdinInspector.SdfIconType Thermometer;
    // 0x0400064F
    Sirenix.OdinInspector.SdfIconType ThreeDotsVertical;
    // 0x04000650
    Sirenix.OdinInspector.SdfIconType ThreeDots;
    // 0x04000651
    Sirenix.OdinInspector.SdfIconType ToggleOff;
    // 0x04000652
    Sirenix.OdinInspector.SdfIconType ToggleOn;
    // 0x04000653
    Sirenix.OdinInspector.SdfIconType Toggle2Off;
    // 0x04000654
    Sirenix.OdinInspector.SdfIconType Toggle2On;
    // 0x04000655
    Sirenix.OdinInspector.SdfIconType Toggles;
    // 0x04000656
    Sirenix.OdinInspector.SdfIconType Toggles2;
    // 0x04000657
    Sirenix.OdinInspector.SdfIconType Tools;
    // 0x04000658
    Sirenix.OdinInspector.SdfIconType Tornado;
    // 0x04000659
    Sirenix.OdinInspector.SdfIconType TrashFill;
    // 0x0400065A
    Sirenix.OdinInspector.SdfIconType Trash;
    // 0x0400065B
    Sirenix.OdinInspector.SdfIconType Trash2Fill;
    // 0x0400065C
    Sirenix.OdinInspector.SdfIconType Trash2;
    // 0x0400065D
    Sirenix.OdinInspector.SdfIconType TreeFill;
    // 0x0400065E
    Sirenix.OdinInspector.SdfIconType Tree;
    // 0x0400065F
    Sirenix.OdinInspector.SdfIconType TriangleFill;
    // 0x04000660
    Sirenix.OdinInspector.SdfIconType TriangleHalf;
    // 0x04000661
    Sirenix.OdinInspector.SdfIconType Triangle;
    // 0x04000662
    Sirenix.OdinInspector.SdfIconType TrophyFill;
    // 0x04000663
    Sirenix.OdinInspector.SdfIconType Trophy;
    // 0x04000664
    Sirenix.OdinInspector.SdfIconType TropicalStorm;
    // 0x04000665
    Sirenix.OdinInspector.SdfIconType TruckFlatbed;
    // 0x04000666
    Sirenix.OdinInspector.SdfIconType Truck;
    // 0x04000667
    Sirenix.OdinInspector.SdfIconType Tsunami;
    // 0x04000668
    Sirenix.OdinInspector.SdfIconType TvFill;
    // 0x04000669
    Sirenix.OdinInspector.SdfIconType Tv;
    // 0x0400066A
    Sirenix.OdinInspector.SdfIconType Twitch;
    // 0x0400066B
    Sirenix.OdinInspector.SdfIconType Twitter;
    // 0x0400066C
    Sirenix.OdinInspector.SdfIconType TypeBold;
    // 0x0400066D
    Sirenix.OdinInspector.SdfIconType TypeH1;
    // 0x0400066E
    Sirenix.OdinInspector.SdfIconType TypeH2;
    // 0x0400066F
    Sirenix.OdinInspector.SdfIconType TypeH3;
    // 0x04000670
    Sirenix.OdinInspector.SdfIconType TypeItalic;
    // 0x04000671
    Sirenix.OdinInspector.SdfIconType TypeStrikethrough;
    // 0x04000672
    Sirenix.OdinInspector.SdfIconType TypeUnderline;
    // 0x04000673
    Sirenix.OdinInspector.SdfIconType Type;
    // 0x04000674
    Sirenix.OdinInspector.SdfIconType UiChecksGrid;
    // 0x04000675
    Sirenix.OdinInspector.SdfIconType UiChecks;
    // 0x04000676
    Sirenix.OdinInspector.SdfIconType UiRadiosGrid;
    // 0x04000677
    Sirenix.OdinInspector.SdfIconType UiRadios;
    // 0x04000678
    Sirenix.OdinInspector.SdfIconType UmbrellaFill;
    // 0x04000679
    Sirenix.OdinInspector.SdfIconType Umbrella;
    // 0x0400067A
    Sirenix.OdinInspector.SdfIconType Union;
    // 0x0400067B
    Sirenix.OdinInspector.SdfIconType UnlockFill;
    // 0x0400067C
    Sirenix.OdinInspector.SdfIconType Unlock;
    // 0x0400067D
    Sirenix.OdinInspector.SdfIconType UpcScan;
    // 0x0400067E
    Sirenix.OdinInspector.SdfIconType Upc;
    // 0x0400067F
    Sirenix.OdinInspector.SdfIconType Upload;
    // 0x04000680
    Sirenix.OdinInspector.SdfIconType VectorPen;
    // 0x04000681
    Sirenix.OdinInspector.SdfIconType ViewList;
    // 0x04000682
    Sirenix.OdinInspector.SdfIconType ViewStacked;
    // 0x04000683
    Sirenix.OdinInspector.SdfIconType VinylFill;
    // 0x04000684
    Sirenix.OdinInspector.SdfIconType Vinyl;
    // 0x04000685
    Sirenix.OdinInspector.SdfIconType Voicemail;
    // 0x04000686
    Sirenix.OdinInspector.SdfIconType VolumeDownFill;
    // 0x04000687
    Sirenix.OdinInspector.SdfIconType VolumeDown;
    // 0x04000688
    Sirenix.OdinInspector.SdfIconType VolumeMuteFill;
    // 0x04000689
    Sirenix.OdinInspector.SdfIconType VolumeMute;
    // 0x0400068A
    Sirenix.OdinInspector.SdfIconType VolumeOffFill;
    // 0x0400068B
    Sirenix.OdinInspector.SdfIconType VolumeOff;
    // 0x0400068C
    Sirenix.OdinInspector.SdfIconType VolumeUpFill;
    // 0x0400068D
    Sirenix.OdinInspector.SdfIconType VolumeUp;
    // 0x0400068E
    Sirenix.OdinInspector.SdfIconType Vr;
    // 0x0400068F
    Sirenix.OdinInspector.SdfIconType WalletFill;
    // 0x04000690
    Sirenix.OdinInspector.SdfIconType Wallet;
    // 0x04000691
    Sirenix.OdinInspector.SdfIconType Wallet2;
    // 0x04000692
    Sirenix.OdinInspector.SdfIconType Watch;
    // 0x04000693
    Sirenix.OdinInspector.SdfIconType Water;
    // 0x04000694
    Sirenix.OdinInspector.SdfIconType Whatsapp;
    // 0x04000695
    Sirenix.OdinInspector.SdfIconType Wifi1;
    // 0x04000696
    Sirenix.OdinInspector.SdfIconType Wifi2;
    // 0x04000697
    Sirenix.OdinInspector.SdfIconType WifiOff;
    // 0x04000698
    Sirenix.OdinInspector.SdfIconType Wifi;
    // 0x04000699
    Sirenix.OdinInspector.SdfIconType Wind;
    // 0x0400069A
    Sirenix.OdinInspector.SdfIconType WindowDock;
    // 0x0400069B
    Sirenix.OdinInspector.SdfIconType WindowSidebar;
    // 0x0400069C
    Sirenix.OdinInspector.SdfIconType Window;
    // 0x0400069D
    Sirenix.OdinInspector.SdfIconType Wrench;
    // 0x0400069E
    Sirenix.OdinInspector.SdfIconType XCircleFill;
    // 0x0400069F
    Sirenix.OdinInspector.SdfIconType XCircle;
    // 0x040006A0
    Sirenix.OdinInspector.SdfIconType XDiamondFill;
    // 0x040006A1
    Sirenix.OdinInspector.SdfIconType XDiamond;
    // 0x040006A2
    Sirenix.OdinInspector.SdfIconType XOctagonFill;
    // 0x040006A3
    Sirenix.OdinInspector.SdfIconType XOctagon;
    // 0x040006A4
    Sirenix.OdinInspector.SdfIconType XSquareFill;
    // 0x040006A5
    Sirenix.OdinInspector.SdfIconType XSquare;
    // 0x040006A6
    Sirenix.OdinInspector.SdfIconType X;
    // 0x040006A7
    Sirenix.OdinInspector.SdfIconType Youtube;
    // 0x040006A8
    Sirenix.OdinInspector.SdfIconType ZoomIn;
    // 0x040006A9
    Sirenix.OdinInspector.SdfIconType ZoomOut;
    // 0x040006AA
    Sirenix.OdinInspector.SdfIconType Bank;
    // 0x040006AB
    Sirenix.OdinInspector.SdfIconType Bank2;
    // 0x040006AC
    Sirenix.OdinInspector.SdfIconType BellSlashFill;
    // 0x040006AD
    Sirenix.OdinInspector.SdfIconType BellSlash;
    // 0x040006AE
    Sirenix.OdinInspector.SdfIconType CashCoin;
    // 0x040006AF
    Sirenix.OdinInspector.SdfIconType CheckLg;
    // 0x040006B0
    Sirenix.OdinInspector.SdfIconType Coin;
    // 0x040006B1
    Sirenix.OdinInspector.SdfIconType CurrencyBitcoin;
    // 0x040006B2
    Sirenix.OdinInspector.SdfIconType CurrencyDollar;
    // 0x040006B3
    Sirenix.OdinInspector.SdfIconType CurrencyEuro;
    // 0x040006B4
    Sirenix.OdinInspector.SdfIconType CurrencyExchange;
    // 0x040006B5
    Sirenix.OdinInspector.SdfIconType CurrencyPound;
    // 0x040006B6
    Sirenix.OdinInspector.SdfIconType CurrencyYen;
    // 0x040006B7
    Sirenix.OdinInspector.SdfIconType DashLg;
    // 0x040006B8
    Sirenix.OdinInspector.SdfIconType ExclamationLg;
    // 0x040006B9
    Sirenix.OdinInspector.SdfIconType FileEarmarkPdfFill;
    // 0x040006BA
    Sirenix.OdinInspector.SdfIconType FileEarmarkPdf;
    // 0x040006BB
    Sirenix.OdinInspector.SdfIconType FilePdfFill;
    // 0x040006BC
    Sirenix.OdinInspector.SdfIconType FilePdf;
    // 0x040006BD
    Sirenix.OdinInspector.SdfIconType GenderAmbiguous;
    // 0x040006BE
    Sirenix.OdinInspector.SdfIconType GenderFemale;
    // 0x040006BF
    Sirenix.OdinInspector.SdfIconType GenderMale;
    // 0x040006C0
    Sirenix.OdinInspector.SdfIconType GenderTrans;
    // 0x040006C1
    Sirenix.OdinInspector.SdfIconType HeadsetVr;
    // 0x040006C2
    Sirenix.OdinInspector.SdfIconType InfoLg;
    // 0x040006C3
    Sirenix.OdinInspector.SdfIconType Mastodon;
    // 0x040006C4
    Sirenix.OdinInspector.SdfIconType Messenger;
    // 0x040006C5
    Sirenix.OdinInspector.SdfIconType PiggyBankFill;
    // 0x040006C6
    Sirenix.OdinInspector.SdfIconType PiggyBank;
    // 0x040006C7
    Sirenix.OdinInspector.SdfIconType PinMapFill;
    // 0x040006C8
    Sirenix.OdinInspector.SdfIconType PinMap;
    // 0x040006C9
    Sirenix.OdinInspector.SdfIconType PlusLg;
    // 0x040006CA
    Sirenix.OdinInspector.SdfIconType QuestionLg;
    // 0x040006CB
    Sirenix.OdinInspector.SdfIconType Recycle;
    // 0x040006CC
    Sirenix.OdinInspector.SdfIconType Reddit;
    // 0x040006CD
    Sirenix.OdinInspector.SdfIconType SafeFill;
    // 0x040006CE
    Sirenix.OdinInspector.SdfIconType Safe2Fill;
    // 0x040006CF
    Sirenix.OdinInspector.SdfIconType Safe2;
    // 0x040006D0
    Sirenix.OdinInspector.SdfIconType SdCardFill;
    // 0x040006D1
    Sirenix.OdinInspector.SdfIconType SdCard;
    // 0x040006D2
    Sirenix.OdinInspector.SdfIconType Skype;
    // 0x040006D3
    Sirenix.OdinInspector.SdfIconType SlashLg;
    // 0x040006D4
    Sirenix.OdinInspector.SdfIconType Translate;
    // 0x040006D5
    Sirenix.OdinInspector.SdfIconType XLg;
    // 0x040006D6
    Sirenix.OdinInspector.SdfIconType Safe;
    // 0x040006D7
    Sirenix.OdinInspector.SdfIconType Apple;
    // 0x040006D8
    Sirenix.OdinInspector.SdfIconType Microsoft;
    // 0x040006D9
    Sirenix.OdinInspector.SdfIconType Windows;
    // 0x040006DA
    Sirenix.OdinInspector.SdfIconType Behance;
    // 0x040006DB
    Sirenix.OdinInspector.SdfIconType Dribbble;
    // 0x040006DC
    Sirenix.OdinInspector.SdfIconType Line;
    // 0x040006DD
    Sirenix.OdinInspector.SdfIconType Medium;
    // 0x040006DE
    Sirenix.OdinInspector.SdfIconType Paypal;
    // 0x040006DF
    Sirenix.OdinInspector.SdfIconType Pinterest;
    // 0x040006E0
    Sirenix.OdinInspector.SdfIconType Signal;
    // 0x040006E1
    Sirenix.OdinInspector.SdfIconType Snapchat;
    // 0x040006E2
    Sirenix.OdinInspector.SdfIconType Spotify;
    // 0x040006E3
    Sirenix.OdinInspector.SdfIconType StackOverflow;
    // 0x040006E4
    Sirenix.OdinInspector.SdfIconType Strava;
    // 0x040006E5
    Sirenix.OdinInspector.SdfIconType Wordpress;
    // 0x040006E6
    Sirenix.OdinInspector.SdfIconType Vimeo;
    // 0x040006E7
    Sirenix.OdinInspector.SdfIconType Activity;
    // 0x040006E8
    Sirenix.OdinInspector.SdfIconType Easel2Fill;
    // 0x040006E9
    Sirenix.OdinInspector.SdfIconType Easel2;
    // 0x040006EA
    Sirenix.OdinInspector.SdfIconType Easel3Fill;
    // 0x040006EB
    Sirenix.OdinInspector.SdfIconType Easel3;
    // 0x040006EC
    Sirenix.OdinInspector.SdfIconType Fan;
    // 0x040006ED
    Sirenix.OdinInspector.SdfIconType Fingerprint;
    // 0x040006EE
    Sirenix.OdinInspector.SdfIconType GraphDownArrow;
    // 0x040006EF
    Sirenix.OdinInspector.SdfIconType GraphUpArrow;
    // 0x040006F0
    Sirenix.OdinInspector.SdfIconType Hypnotize;
    // 0x040006F1
    Sirenix.OdinInspector.SdfIconType Magic;
    // 0x040006F2
    Sirenix.OdinInspector.SdfIconType PersonRolodex;
    // 0x040006F3
    Sirenix.OdinInspector.SdfIconType PersonVideo;
    // 0x040006F4
    Sirenix.OdinInspector.SdfIconType PersonVideo2;
    // 0x040006F5
    Sirenix.OdinInspector.SdfIconType PersonVideo3;
    // 0x040006F6
    Sirenix.OdinInspector.SdfIconType PersonWorkspace;
    // 0x040006F7
    Sirenix.OdinInspector.SdfIconType Radioactive;
    // 0x040006F8
    Sirenix.OdinInspector.SdfIconType WebcamFill;
    // 0x040006F9
    Sirenix.OdinInspector.SdfIconType Webcam;
    // 0x040006FA
    Sirenix.OdinInspector.SdfIconType YinYang;
    // 0x040006FB
    Sirenix.OdinInspector.SdfIconType BandaidFill;
    // 0x040006FC
    Sirenix.OdinInspector.SdfIconType Bandaid;
    // 0x040006FD
    Sirenix.OdinInspector.SdfIconType Bluetooth;
    // 0x040006FE
    Sirenix.OdinInspector.SdfIconType BodyText;
    // 0x040006FF
    Sirenix.OdinInspector.SdfIconType Boombox;
    // 0x04000700
    Sirenix.OdinInspector.SdfIconType Boxes;
    // 0x04000701
    Sirenix.OdinInspector.SdfIconType DpadFill;
    // 0x04000702
    Sirenix.OdinInspector.SdfIconType Dpad;
    // 0x04000703
    Sirenix.OdinInspector.SdfIconType EarFill;
    // 0x04000704
    Sirenix.OdinInspector.SdfIconType Ear;
    // 0x04000705
    Sirenix.OdinInspector.SdfIconType EnvelopeCheck1;
    // 0x04000706
    Sirenix.OdinInspector.SdfIconType EnvelopeCheckFill;
    // 0x04000707
    Sirenix.OdinInspector.SdfIconType EnvelopeCheck;
    // 0x04000708
    Sirenix.OdinInspector.SdfIconType EnvelopeDash1;
    // 0x04000709
    Sirenix.OdinInspector.SdfIconType EnvelopeDashFill;
    // 0x0400070A
    Sirenix.OdinInspector.SdfIconType EnvelopeDash;
    // 0x0400070B
    Sirenix.OdinInspector.SdfIconType EnvelopeExclamation1;
    // 0x0400070C
    Sirenix.OdinInspector.SdfIconType EnvelopeExclamationFill;
    // 0x0400070D
    Sirenix.OdinInspector.SdfIconType EnvelopeExclamation;
    // 0x0400070E
    Sirenix.OdinInspector.SdfIconType EnvelopePlusFill;
    // 0x0400070F
    Sirenix.OdinInspector.SdfIconType EnvelopePlus;
    // 0x04000710
    Sirenix.OdinInspector.SdfIconType EnvelopeSlash1;
    // 0x04000711
    Sirenix.OdinInspector.SdfIconType EnvelopeSlashFill;
    // 0x04000712
    Sirenix.OdinInspector.SdfIconType EnvelopeSlash;
    // 0x04000713
    Sirenix.OdinInspector.SdfIconType EnvelopeX1;
    // 0x04000714
    Sirenix.OdinInspector.SdfIconType EnvelopeXFill;
    // 0x04000715
    Sirenix.OdinInspector.SdfIconType EnvelopeX;
    // 0x04000716
    Sirenix.OdinInspector.SdfIconType ExplicitFill;
    // 0x04000717
    Sirenix.OdinInspector.SdfIconType Explicit;
    // 0x04000718
    Sirenix.OdinInspector.SdfIconType Git;
    // 0x04000719
    Sirenix.OdinInspector.SdfIconType Infinity;
    // 0x0400071A
    Sirenix.OdinInspector.SdfIconType ListColumnsReverse;
    // 0x0400071B
    Sirenix.OdinInspector.SdfIconType ListColumns;
    // 0x0400071C
    Sirenix.OdinInspector.SdfIconType Meta;
    // 0x0400071D
    Sirenix.OdinInspector.SdfIconType MortorboardFill;
    // 0x0400071E
    Sirenix.OdinInspector.SdfIconType Mortorboard;
    // 0x0400071F
    Sirenix.OdinInspector.SdfIconType NintendoSwitch;
    // 0x04000720
    Sirenix.OdinInspector.SdfIconType PcDisplayHorizontal;
    // 0x04000721
    Sirenix.OdinInspector.SdfIconType PcDisplay;
    // 0x04000722
    Sirenix.OdinInspector.SdfIconType PcHorizontal;
    // 0x04000723
    Sirenix.OdinInspector.SdfIconType Pc;
    // 0x04000724
    Sirenix.OdinInspector.SdfIconType Playstation;
    // 0x04000725
    Sirenix.OdinInspector.SdfIconType PlusSlashMinus;
    // 0x04000726
    Sirenix.OdinInspector.SdfIconType ProjectorFill;
    // 0x04000727
    Sirenix.OdinInspector.SdfIconType Projector;
    // 0x04000728
    Sirenix.OdinInspector.SdfIconType QrCodeScan;
    // 0x04000729
    Sirenix.OdinInspector.SdfIconType QrCode;
    // 0x0400072A
    Sirenix.OdinInspector.SdfIconType Quora;
    // 0x0400072B
    Sirenix.OdinInspector.SdfIconType Quote;
    // 0x0400072C
    Sirenix.OdinInspector.SdfIconType Robot;
    // 0x0400072D
    Sirenix.OdinInspector.SdfIconType SendCheckFill;
    // 0x0400072E
    Sirenix.OdinInspector.SdfIconType SendCheck;
    // 0x0400072F
    Sirenix.OdinInspector.SdfIconType SendDashFill;
    // 0x04000730
    Sirenix.OdinInspector.SdfIconType SendDash;
    // 0x04000731
    Sirenix.OdinInspector.SdfIconType SendExclamation1;
    // 0x04000732
    Sirenix.OdinInspector.SdfIconType SendExclamationFill;
    // 0x04000733
    Sirenix.OdinInspector.SdfIconType SendExclamation;
    // 0x04000734
    Sirenix.OdinInspector.SdfIconType SendFill;
    // 0x04000735
    Sirenix.OdinInspector.SdfIconType SendPlusFill;
    // 0x04000736
    Sirenix.OdinInspector.SdfIconType SendPlus;
    // 0x04000737
    Sirenix.OdinInspector.SdfIconType SendSlashFill;
    // 0x04000738
    Sirenix.OdinInspector.SdfIconType SendSlash;
    // 0x04000739
    Sirenix.OdinInspector.SdfIconType SendXFill;
    // 0x0400073A
    Sirenix.OdinInspector.SdfIconType SendX;
    // 0x0400073B
    Sirenix.OdinInspector.SdfIconType Send;
    // 0x0400073C
    Sirenix.OdinInspector.SdfIconType Steam;
    // 0x0400073D
    Sirenix.OdinInspector.SdfIconType TerminalDash1;
    // 0x0400073E
    Sirenix.OdinInspector.SdfIconType TerminalDash;
    // 0x0400073F
    Sirenix.OdinInspector.SdfIconType TerminalPlus;
    // 0x04000740
    Sirenix.OdinInspector.SdfIconType TerminalSplit;
    // 0x04000741
    Sirenix.OdinInspector.SdfIconType TicketDetailedFill;
    // 0x04000742
    Sirenix.OdinInspector.SdfIconType TicketDetailed;
    // 0x04000743
    Sirenix.OdinInspector.SdfIconType TicketFill;
    // 0x04000744
    Sirenix.OdinInspector.SdfIconType TicketPerforatedFill;
    // 0x04000745
    Sirenix.OdinInspector.SdfIconType TicketPerforated;
    // 0x04000746
    Sirenix.OdinInspector.SdfIconType Ticket;
    // 0x04000747
    Sirenix.OdinInspector.SdfIconType Tiktok;
    // 0x04000748
    Sirenix.OdinInspector.SdfIconType WindowDash;
    // 0x04000749
    Sirenix.OdinInspector.SdfIconType WindowDesktop;
    // 0x0400074A
    Sirenix.OdinInspector.SdfIconType WindowFullscreen;
    // 0x0400074B
    Sirenix.OdinInspector.SdfIconType WindowPlus;
    // 0x0400074C
    Sirenix.OdinInspector.SdfIconType WindowSplit;
    // 0x0400074D
    Sirenix.OdinInspector.SdfIconType WindowStack;
    // 0x0400074E
    Sirenix.OdinInspector.SdfIconType WindowX;
    // 0x0400074F
    Sirenix.OdinInspector.SdfIconType Xbox;
    // 0x04000750
    Sirenix.OdinInspector.SdfIconType Ethernet;
    // 0x04000751
    Sirenix.OdinInspector.SdfIconType HdmiFill;
    // 0x04000752
    Sirenix.OdinInspector.SdfIconType Hdmi;
    // 0x04000753
    Sirenix.OdinInspector.SdfIconType UsbCFill;
    // 0x04000754
    Sirenix.OdinInspector.SdfIconType UsbC;
    // 0x04000755
    Sirenix.OdinInspector.SdfIconType UsbFill;
    // 0x04000756
    Sirenix.OdinInspector.SdfIconType UsbPlugFill;
    // 0x04000757
    Sirenix.OdinInspector.SdfIconType UsbPlug;
    // 0x04000758
    Sirenix.OdinInspector.SdfIconType UsbSymbol;
    // 0x04000759
    Sirenix.OdinInspector.SdfIconType Usb;
    // 0x0400075A
    Sirenix.OdinInspector.SdfIconType BoomboxFill;
    // 0x0400075B
    Sirenix.OdinInspector.SdfIconType Displayport1;
    // 0x0400075C
    Sirenix.OdinInspector.SdfIconType Displayport;
    // 0x0400075D
    Sirenix.OdinInspector.SdfIconType GpuCard;
    // 0x0400075E
    Sirenix.OdinInspector.SdfIconType Memory;
    // 0x0400075F
    Sirenix.OdinInspector.SdfIconType ModemFill;
    // 0x04000760
    Sirenix.OdinInspector.SdfIconType Modem;
    // 0x04000761
    Sirenix.OdinInspector.SdfIconType MotherboardFill;
    // 0x04000762
    Sirenix.OdinInspector.SdfIconType Motherboard;
    // 0x04000763
    Sirenix.OdinInspector.SdfIconType OpticalAudioFill;
    // 0x04000764
    Sirenix.OdinInspector.SdfIconType OpticalAudio;
    // 0x04000765
    Sirenix.OdinInspector.SdfIconType PciCard;
    // 0x04000766
    Sirenix.OdinInspector.SdfIconType RouterFill;
    // 0x04000767
    Sirenix.OdinInspector.SdfIconType Router;
    // 0x04000768
    Sirenix.OdinInspector.SdfIconType SsdFill;
    // 0x04000769
    Sirenix.OdinInspector.SdfIconType Ssd;
    // 0x0400076A
    Sirenix.OdinInspector.SdfIconType ThunderboltFill;
    // 0x0400076B
    Sirenix.OdinInspector.SdfIconType Thunderbolt;
    // 0x0400076C
    Sirenix.OdinInspector.SdfIconType UsbDriveFill;
    // 0x0400076D
    Sirenix.OdinInspector.SdfIconType UsbDrive;
    // 0x0400076E
    Sirenix.OdinInspector.SdfIconType UsbMicroFill;
    // 0x0400076F
    Sirenix.OdinInspector.SdfIconType UsbMicro;
    // 0x04000770
    Sirenix.OdinInspector.SdfIconType UsbMiniFill;
    // 0x04000771
    Sirenix.OdinInspector.SdfIconType UsbMini;
    // 0x04000772
    Sirenix.OdinInspector.SdfIconType CloudHaze2;
    // 0x04000773
    Sirenix.OdinInspector.SdfIconType DeviceHddFill;
    // 0x04000774
    Sirenix.OdinInspector.SdfIconType DeviceHdd;
    // 0x04000775
    Sirenix.OdinInspector.SdfIconType DeviceSsdFill;
    // 0x04000776
    Sirenix.OdinInspector.SdfIconType DeviceSsd;
    // 0x04000777
    Sirenix.OdinInspector.SdfIconType DisplayportFill;
    // 0x04000778
    Sirenix.OdinInspector.SdfIconType MortarboardFill;
    // 0x04000779
    Sirenix.OdinInspector.SdfIconType Mortarboard;
    // 0x0400077A
    Sirenix.OdinInspector.SdfIconType TerminalX;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000094
  public sealed enum SearchFilterOptions
  {
    // 0x0400077B
    int value__;
    // 0x0400077C
    Sirenix.OdinInspector.SearchFilterOptions PropertyName;
    // 0x0400077D
    Sirenix.OdinInspector.SearchFilterOptions PropertyNiceName;
    // 0x0400077E
    Sirenix.OdinInspector.SearchFilterOptions TypeOfValue;
    // 0x0400077F
    Sirenix.OdinInspector.SearchFilterOptions ValueToString;
    // 0x04000780
    Sirenix.OdinInspector.SearchFilterOptions ISearchFilterableInterface;
    // 0x04000781
    Sirenix.OdinInspector.SearchFilterOptions All;
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000095
  public sealed enum TitleAlignments
  {
    // 0x04000782
    int value__;
    // 0x04000783
    Sirenix.OdinInspector.TitleAlignments Left;
    // 0x04000784
    Sirenix.OdinInspector.TitleAlignments Centered;
    // 0x04000785
    Sirenix.OdinInspector.TitleAlignments Right;
    // 0x04000786
    Sirenix.OdinInspector.TitleAlignments Split;
  }
}

namespace Sirenix.OdinInspector.Internal
{
  // token 0x02000096
  public interface ISubGroupProviderAttribute
  {
    // 0x0600016F  slot 0  no body
    public virtual System.Collections.Generic.IList<Sirenix.OdinInspector.PropertyGroupAttribute> GetSubGroupAttributes();
    // 0x06000170  slot 1  no body
    public virtual string RepathMemberAttribute(Sirenix.OdinInspector.PropertyGroupAttribute attr);
  }
}