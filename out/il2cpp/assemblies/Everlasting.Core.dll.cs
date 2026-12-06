// Everlasting.Core.dll (280 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x0289A9CC
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x0289E3D4
    public void .ctor();
  }
}

  // token 0x02000005
  private sealed class <>c__DisplayClass2_0
  {
    // 0x04000001
    UnityEngine.Video.VideoPlayer videoPlayer;
    // 0x06000007  slot 65535  RVA 0x01F875F4
    public void .ctor();
    // 0x06000008  slot 65535  RVA 0x01F9095C
    internal bool <PrepareAsync>b__0();
  }

  // token 0x02000006
  private sealed class <>c__DisplayClass3_0
  {
    // 0x04000002
    UnityEngine.Video.VideoPlayer videoPlayer;
    // 0x06000009  slot 65535  RVA 0x01F87710
    public void .ctor();
    // 0x0600000A  slot 65535  RVA 0x01F90978
    internal bool <PrepareAsync>b__0();
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000004
  public sealed interface UnityAsyncExtensions
  {
    // 0x06000003  slot 65535  RVA 0x01F873F8
    public static Cysharp.Threading.Tasks.AsyncVideoPlayerLoopPointReachedEventHandler GetAsyncLoopPointReachedEventHandler(UnityEngine.Video.VideoPlayer videoPlayer, System.Threading.CancellationToken cancellationToken);
    // 0x06000004  slot 65535  RVA 0x01F8746C
    public static Cysharp.Threading.Tasks.UniTask OnLoopPointReachedAsync(UnityEngine.Video.VideoPlayer videoPlayer, System.Threading.CancellationToken cancellationToken);
    // 0x06000005  slot 65535  RVA 0x01F874EC
    public static Cysharp.Threading.Tasks.UniTask PrepareAsync(UnityEngine.Video.VideoPlayer videoPlayer);
    // 0x06000006  slot 65535  RVA 0x01F875FC
    public static Cysharp.Threading.Tasks.UniTask PrepareAsync(UnityEngine.Video.VideoPlayer videoPlayer, System.Threading.CancellationToken cancellationToken);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000007
  public class AsyncVideoPlayerLoopPointReachedEventHandler
  {
    // 0x04000003
    System.Action<object> cancellationCallback;
    // 0x04000004
    EventHandler action;
    // 0x04000005
    UnityEngine.Video.VideoPlayer videoPlayer;
    // 0x04000006
    System.Threading.CancellationToken cancellationToken;
    // 0x04000007
    System.Threading.CancellationTokenRegistration registration;
    // 0x04000008
    bool isDisposed;
    // 0x04000009
    bool callOnce;
    // 0x0400000A
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x0600000B  slot 65535  RVA 0x028942F8
    public void .ctor(UnityEngine.Video.VideoPlayer videoPlayer, System.Threading.CancellationToken cancellationToken, bool callOnce);
    // 0x0600000C  slot 65535  RVA 0x0289448C
    public Cysharp.Threading.Tasks.UniTask OnLoopPointReachedAsync();
    // 0x0600000D  slot 65535  RVA 0x028944F0
    private void LoopPointReached(UnityEngine.Video.VideoPlayer videoPlayer);
    // 0x0600000E  slot 65535  RVA 0x0289455C
    private static void CancellationCallback(object state);
    // 0x0600000F  slot 8  RVA 0x028945E8
    public virtual sealed void Dispose();
    // 0x06000010  slot 6  RVA 0x028946BC
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x06000011  slot 4  RVA 0x02894790
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token);
    // 0x06000012  slot 7  RVA 0x028947EC
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus();
    // 0x06000013  slot 5  RVA 0x0289488C
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000014  slot 65535  RVA 0x02894900
    private static void .cctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x02000008
  public class UIBindButtonEnable : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.UI.Button>
  {
    // 0x06000015  slot 13  RVA 0x028AB66C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.Button> cell, bool value);
    // 0x06000016  slot 65535  RVA 0x028AB6CC
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x02000009
  public class UIBindGraphicAlpha : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.UI.Graphic>
  {
    // 0x0400000B
    UnityEngine.Color m_tempColor;
    // 0x06000017  slot 13  RVA 0x01F7D220
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.UI.Graphic> cell, float value);
    // 0x06000018  slot 65535  RVA 0x01F7D2B4
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x0200000A
  public class UIBindRawImage : Everlasting.UIBind.BaseUIBindData<UnityEngine.Texture, UnityEngine.UI.RawImage>
  {
    // 0x0400000C
    bool setNativeSize;
    // 0x0400000D
    UnityEngine.Texture m_tex;
    // 0x0400000E
    bool autoDestroy;
    // 0x06000019  slot 13  RVA 0x01F7F52C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Texture, UnityEngine.UI.RawImage> cell, UnityEngine.Texture value);
    // 0x0600001A  slot 7  RVA 0x01F7F640
    public virtual void UnInit();
    // 0x0600001B  slot 65535  RVA 0x01F7F6F8
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x0200000B
  public class UIBindRectTransformAnchoredPositionX : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.RectTransform>
  {
    // 0x0600001C  slot 13  RVA 0x01F7F804
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.RectTransform> cell, float value);
    // 0x0600001D  slot 65535  RVA 0x01F7F874
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x0200000C
  public class UIBindRectTransformAnchoredPositionY : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.RectTransform>
  {
    // 0x0600001E  slot 13  RVA 0x01F7F8C0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.RectTransform> cell, float value);
    // 0x0600001F  slot 65535  RVA 0x01F7F930
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x0200000D
  public class UIBindTransformParent : Everlasting.UIBind.BaseUIBindData<int>
  {
    // 0x0400000F
    System.Collections.Generic.List<UnityEngine.Transform> index2Parents;
    // 0x04000010
    bool keepWorldPosition;
    // 0x06000020  slot 13  RVA 0x01F82044
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x06000021  slot 65535  RVA 0x01F82144
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x0200000E
  public class UIEventSlider : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x04000011
    uint eventId;
    // 0x04000012
    UnityEngine.UI.Slider slider;
    // 0x06000022  slot 9  RVA 0x01F83CF8
    protected virtual void OnRegister();
    // 0x06000023  slot 10  RVA 0x01F83DDC
    protected virtual void OnUnregister();
    // 0x06000024  slot 65535  RVA 0x01F83EA0
    public void OnValueChange(float value);
    // 0x06000025  slot 65535  RVA 0x01F83F00
    public void .ctor();
  }
}

namespace EVCore.UIBind
{
  // token 0x0200000F
  public class UIEventToggleOnWithParam : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x04000013
    uint eventId;
    // 0x04000014
    Everlasting.UIBind.ParamVariant param;
    // 0x04000015
    UnityEngine.UI.Toggle toggle;
    // 0x06000026  slot 9  RVA 0x01F84498
    protected virtual void OnRegister();
    // 0x06000027  slot 65535  RVA 0x01F8457C
    private void OnValueChanged(bool value);
    // 0x06000028  slot 10  RVA 0x01F84608
    protected virtual void OnUnregister();
    // 0x06000029  slot 65535  RVA 0x01F846CC
    public void .ctor();
  }
}

namespace EVCore.Proxy
{
  // token 0x02000010
  public class PlaySoundProxy
  {
    // 0x04000016
    System.Action<string> s_playSound2DAction;
    // 0x04000017
    System.Action<string> s_stopSound2DAction;
    // 0x0600002A  slot 65535  RVA 0x028A44E8
    public static void InitAction(System.Action<string> playSound2DAction, System.Action<string> stopSound2DAction);
    // 0x0600002B  slot 65535  RVA 0x028A4550
    public static void PlaySound2D(string eventName);
    // 0x0600002C  slot 65535  RVA 0x028A45DC
    public static void StopSound2D(string eventName);
    // 0x0600002D  slot 65535  RVA 0x028A4668
    public void .ctor();
  }
}

  // token 0x02000012
  private sealed struct <LoadSpriteForImageComponent>d__8
  {
    // 0x0400001E
    int <>1__state;
    // 0x0400001F
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x04000020
    UnityEngine.UI.Image targetComponent;
    // 0x04000021
    string spriteName;
    // 0x04000022
    string path;
    // 0x04000023
    Awaiter<UnityEngine.Sprite> <>u__1;
    // 0x06000032  slot 4  RVA 0x01F8CC84
    private virtual sealed void MoveNext();
    // 0x06000033  slot 5  RVA 0x01F8D310
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace EVCore.Proxy
{
  // token 0x02000011
  public class ResourceLoadProxy
  {
    // 0x04000018
    System.Func<string, Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject>> s_loadResAction;
    // 0x04000019
    System.Func<string, Cysharp.Threading.Tasks.UniTask<UnityEngine.Object>> LoadUIPicture;
    // 0x0400001A
    System.Func<string, string, Cysharp.Threading.Tasks.UniTask<UnityEngine.Sprite>> LoadUISpriteFromDirectory;
    // 0x0400001B
    System.Func<string, string, UnityEngine.Sprite> LoadUISpriteFromDirectorySync;
    // 0x0400001C
    System.Func<string, Cysharp.Threading.Tasks.UniTask<UnityEngine.Sprite>> LoadUISpriteFromFullPath;
    // 0x0400001D
    System.Action<UnityEngine.Object> Destroy;
    // 0x0600002E  slot 65535  RVA 0x028A5FE8
    public static void InitAction(System.Func<string, Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject>> loadResAction);
    // 0x0600002F  slot 65535  RVA 0x028A6038
    public static Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject> LoadResourceUI(string path);
    // 0x06000030  slot 65535  RVA 0x028A60D4
    public static Cysharp.Threading.Tasks.UniTask LoadSpriteForImageComponent(UnityEngine.UI.Image targetComponent, string path, string spriteName);
    // 0x06000031  slot 65535  RVA 0x028A6250
    public void .ctor();
  }
}

namespace EverlastingEditor.Base
{
  // token 0x02000013
  public sealed enum SerializableTypeCollection
  {
    // 0x04000024
    int value__;
    // 0x04000025
    EverlastingEditor.Base.SerializableTypeCollection All;
    // 0x04000026
    EverlastingEditor.Base.SerializableTypeCollection Primitive;
    // 0x04000027
    EverlastingEditor.Base.SerializableTypeCollection Serializable;
  }
}

namespace EverlastingEditor.Base
{
  // token 0x02000014
  public class SerializableTypeSettingsAttribute : System.Attribute
  {
    // 0x04000028
    EverlastingEditor.Base.SerializableTypeCollection <Collection>k__BackingField;
    // 0x06000034  slot 65535  RVA 0x028A65AC
    public EverlastingEditor.Base.SerializableTypeCollection get_Collection();
    // 0x06000035  slot 65535  RVA 0x028A65B4
    public void .ctor(EverlastingEditor.Base.SerializableTypeCollection collection);
    // 0x17000001
    public T Collection { get; set; }
  }
}

  // token 0x02000016
  private sealed struct <RunMainThread>d__6
  {
    // 0x04000029
    int <>1__state;
    // 0x0400002A
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x0400002B
    System.Action action;
    // 0x0400002C
    Awaiter <>u__1;
    // 0x0600003E  slot 4  RVA 0x01F87718
    private virtual sealed void MoveNext();
    // 0x0600003F  slot 5  RVA 0x01F87A00
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000017
  private sealed struct <RunMainThread>d__7`1
  {
    // 0x0400002D
    int <>1__state;
    // 0x0400002E
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<T> <>t__builder;
    // 0x0400002F
    System.Func<T> action;
    // 0x04000030
    Awaiter <>u__1;
    // 0x06000040  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000041  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.Utils
{
  // token 0x02000015
  public sealed interface AsyncUtils
  {
    // 0x06000036  slot 65535  RVA 0x02893CE4
    public static System.Threading.Tasks.Task Run(System.Action action);
    // 0x06000037  slot 65535  no body
    public static System.Threading.Tasks.Task<T> Run(System.Func<T> action);
    // 0x06000038  slot 65535  RVA 0x02893E60
    public static System.Threading.Tasks.Task RunAsync(System.Func<System.Threading.Tasks.Task> action);
    // 0x06000039  slot 65535  RVA 0x02893FF8
    public static System.Threading.Tasks.Task RunAsync(System.Func<object, System.Threading.Tasks.Task> action, object state);
    // 0x0600003A  slot 65535  no body
    public static System.Threading.Tasks.Task<T> RunAsync(System.Func<System.Threading.Tasks.Task<T>> action);
    // 0x0600003B  slot 65535  no body
    public static System.Threading.Tasks.Task<T> RunAsync(System.Func<object, System.Threading.Tasks.Task<T>> action, object state);
    // 0x0600003C  slot 65535  RVA 0x02894198
    public static Cysharp.Threading.Tasks.UniTask RunMainThread(System.Action action);
    // 0x0600003D  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<T> RunMainThread(System.Func<T> action);
  }
}

namespace Everlasting.Utils
{
  // token 0x02000018
  public class ColorUtils
  {
    // 0x06000042  slot 65535  RVA 0x02898EC4
    public static int ColorToInt(UnityEngine.Color c);
    // 0x06000043  slot 65535  RVA 0x02898F54
    public static UnityEngine.Color IntToColor(uint val);
    // 0x06000044  slot 65535  RVA 0x02898FC0
    public static UnityEngine.Color HexToColor(string val);
    // 0x06000045  slot 65535  RVA 0x0289902C
    public static string ColorToRGBStr(UnityEngine.Color color);
    // 0x06000046  slot 65535  RVA 0x028990CC
    public static string IntToRGBStr(uint val);
    // 0x06000047  slot 65535  RVA 0x02899134
    public static string IntToARGBStr(uint val);
    // 0x06000048  slot 65535  RVA 0x02899188
    public static string GetStringByColorString(string s, string colorStr);
    // 0x06000049  slot 65535  RVA 0x028991E8
    public static string GetStringByColor(string s, int r, int g, int b);
    // 0x0600004A  slot 65535  RVA 0x02899394
    public static string GetStringByColor(string s, UnityEngine.Color color);
    // 0x0600004B  slot 65535  RVA 0x0289921C
    public static string ToHexColor(int r, int g, int b);
    // 0x0600004C  slot 65535  RVA 0x028993D4
    public static UnityEngine.Color GetArrayColor(uint[] color);
    // 0x0600004D  slot 65535  RVA 0x02899480
    public void .ctor();
  }
}

namespace Everlasting.Utils
{
  // token 0x02000019
  public sealed interface PersistentFileUtils
  {
    // 0x04000031
    int BINARY_MAGIC;
    // 0x0600004E  slot 65535  RVA 0x028A1D0C
    private static uint BKDRHash(string str);
    // 0x0600004F  slot 65535  RVA 0x028A1D84
    private static System.Collections.Generic.Dictionary<uint, System.Reflection.FieldInfo> LoadClassFields(object t, bool isPublic);
    // 0x06000050  slot 65535  no body
    public static bool LoadFromBytesBinary(T t, byte[] bytes);
    // 0x06000051  slot 65535  no body
    public static byte[] SaveToBytesBinary(T t);
    // 0x06000052  slot 65535  RVA 0x028A212C
    private static object LoadField(byte[] bytes, int index, System.Type type, object oldObj);
    // 0x06000053  slot 65535  RVA 0x028A3060
    private static void LoadClass(byte[] bytes, int index, object t);
    // 0x06000054  slot 65535  RVA 0x028A322C
    private static void AddField(System.Collections.Generic.List<byte> configList, System.Type type, object obj);
    // 0x06000055  slot 65535  RVA 0x028A429C
    private static void AddClass(System.Collections.Generic.List<byte> configList, object obj);
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200001A
  public interface BaseUIAniPlayer : Everlasting.UIBind.BaseUINode
  {
    // 0x04000032
    string UI_ANIEVENT_KEY;
    // 0x04000033
    Everlasting.UIBind.DataCell<string> cell;
    // 0x06000056  slot 4  RVA 0x02896814
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x06000057  slot 5  RVA 0x02896A0C
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000058  slot 6  RVA 0x02896A44
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000059  slot 65535  RVA 0x028968F4
    private void BindOnDataSet(Everlasting.UIBind.UIDataSet dataSet);
    // 0x0600005A  slot 7  RVA 0x02896BB4
    public virtual void UnInit();
    // 0x0600005B  slot 9  RVA 0x02896D0C
    protected virtual void ReceiveAniEvent(string aniEventName);
    // 0x0600005C  slot 10  RVA 0x02896D10
    protected virtual void OnInit();
    // 0x0600005D  slot 65535  RVA 0x02896D14
    protected void .ctor();
    // 0x0600005E  slot 65535  RVA 0x02896D1C
    private void <BindOnDataSet>b__5_0(Everlasting.UIBind.DataCell<string> dataCell, string s);
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200001B
  public interface BaseUIBindArray : Everlasting.UIBind.BaseUIBindContainer
  {
    // 0x04000034
    Everlasting.UIBind.IUIBindArrayData <Data>k__BackingField;
    // 0x0600005F  slot 65535  RVA 0x02896D30
    public Everlasting.UIBind.IUIBindArrayData get_Data();
    // 0x06000060  slot 65535  RVA 0x02896D38
    private void set_Data(Everlasting.UIBind.IUIBindArrayData value);
    // 0x06000061  slot 4  RVA 0x02896D40
    protected virtual void Init(Everlasting.UIBind.UIDataSet container);
    // 0x06000062  slot 6  no body
    public virtual void AdjustArrayLength(int length);
    // 0x06000063  slot 7  no body
    public virtual void InsertAt(int index);
    // 0x06000064  slot 8  no body
    public virtual void RemoveAt(int index);
    // 0x06000065  slot 9  no body
    public virtual void IndexChange(System.Collections.Generic.Dictionary<int, int> indexChangeNewToOld);
    // 0x06000066  slot 5  RVA 0x02896EAC
    protected virtual Everlasting.UIBind.UIDataSet GetContainer(int arrayIndex);
    // 0x06000067  slot 65535  RVA 0x02896F68
    protected void InitBindData(UnityEngine.Transform transform, int index, UnityEngine.Transform rootTrans);
    // 0x06000068  slot 65535  RVA 0x0289766C
    protected void .ctor();
    // 0x17000002
    public T Data { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200001C
  public interface BaseUIBindContainer : UnityEngine.MonoBehaviour
  {
    // 0x04000035
    string bindDataName;
    // 0x04000036
    Everlasting.UIBind.UIBindRoot root;
    // 0x06000069  slot 65535  RVA 0x028975C0
    public void Init(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindContainer parent, int arrayIndex);
    // 0x0600006A  slot 4  no body
    protected virtual void Init(Everlasting.UIBind.UIDataSet container);
    // 0x0600006B  slot 65535  RVA 0x0289767C
    private Everlasting.UIBind.UIDataSet GetContainer(Everlasting.UIBind.BaseUIBindContainer parent, int arrayIndex);
    // 0x0600006C  slot 5  no body
    protected virtual Everlasting.UIBind.UIDataSet GetContainer(int arrayIndex);
    // 0x0600006D  slot 65535  RVA 0x02897674
    protected void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200001D
  public interface BaseUIBindData : Everlasting.UIBind.BaseUINode
  {
    // 0x04000037
    string bindDataName;
    // 0x04000038
    Everlasting.UIBind.UIBindRoot root;
    // 0x04000039
    Everlasting.UIBind.IUIDataCell cell;
    // 0x0400003A
    bool m_isInit;
    // 0x0600006E  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x0600006F  slot 10  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x06000070  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000071  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000072  slot 4  RVA 0x02897730
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x06000073  slot 8  RVA 0x02897768
    public virtual void OnArrayIndexChange(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int newIndex);
    // 0x06000074  slot 5  RVA 0x028977D0
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000075  slot 6  RVA 0x02897808
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000076  slot 7  RVA 0x02897840
    public virtual void UnInit();
    // 0x06000077  slot 65535  RVA 0x02897888
    private void OnDestroy();
    // 0x06000078  slot 65535  RVA 0x02897894
    protected void .ctor();
    // 0x17000003
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200001E
  public interface BaseUIBindData`1 : Everlasting.UIBind.BaseUIBindData
  {
    // 0x06000079  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x0600007A  slot 13  no body
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<T> cell, T value);
    // 0x0600007B  slot 10  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x0600007C  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x0600007D  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x0600007E  slot 65535  no body
    protected void .ctor();
    // 0x17000004
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200001F
  public interface BaseUIBindData`2 : Everlasting.UIBind.BaseUIBindData
  {
    // 0x0600007F  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x06000080  slot 13  no body
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<T, TComponent> cell, T value);
    // 0x06000081  slot 10  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x06000082  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000083  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000084  slot 65535  no body
    protected void .ctor();
    // 0x17000005
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000020
  public interface BaseUIBindGroup : Everlasting.UIBind.BaseUIBindContainer
  {
    // 0x0400003B
    Everlasting.UIBind.UIDataSet <DataSet>k__BackingField;
    // 0x06000085  slot 65535  RVA 0x0289789C
    public Everlasting.UIBind.UIDataSet get_DataSet();
    // 0x06000086  slot 65535  RVA 0x028978A4
    private void set_DataSet(Everlasting.UIBind.UIDataSet value);
    // 0x06000087  slot 4  RVA 0x028978AC
    protected virtual void Init(Everlasting.UIBind.UIDataSet container);
    // 0x06000088  slot 5  RVA 0x02897F60
    protected virtual Everlasting.UIBind.UIDataSet GetContainer(int arrayIndex);
    // 0x06000089  slot 65535  RVA 0x02897934
    private void InitBindDatas(UnityEngine.Transform transform, Everlasting.UIBind.BaseUIBindContainer parent, int arrayIndex);
    // 0x0600008A  slot 65535  RVA 0x02897F94
    protected void .ctor();
    // 0x17000006
    public T DataSet { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000021
  public interface BaseUIConstant : Everlasting.UIBind.BaseUINode
  {
    // 0x0400003C
    string constName;
    // 0x0600008B  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x0600008C  slot 65535  RVA 0x02897F9C
    protected void .ctor();
    // 0x17000007
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000022
  public interface BaseUIConstant`1 : Everlasting.UIBind.BaseUIConstant
  {
    // 0x0600008D  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x0600008E  slot 4  no body
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x0600008F  slot 5  no body
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000090  slot 6  no body
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000091  slot 10  no body
    protected virtual T GetRefObject();
    // 0x06000092  slot 65535  no body
    protected void .ctor();
    // 0x17000008
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000023
  public interface BaseUIEvent : Everlasting.UIBind.BaseUINode
  {
    // 0x0400003D
    Everlasting.UIBind.UIBindRoot root;
    // 0x0400003E
    Everlasting.UIBind.BaseUIBindArray array;
    // 0x0400003F
    int <arrayIndex>k__BackingField;
    // 0x06000093  slot 65535  RVA 0x02897FF0
    protected int get_arrayIndex();
    // 0x06000094  slot 65535  RVA 0x02897FF8
    private void set_arrayIndex(int value);
    // 0x06000095  slot 4  RVA 0x02898000
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x06000096  slot 6  RVA 0x0289800C
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000097  slot 5  RVA 0x02898018
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000098  slot 7  RVA 0x02898020
    public virtual void UnInit();
    // 0x06000099  slot 8  RVA 0x02898028
    public virtual void OnArrayIndexChange(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int newIndex);
    // 0x0600009A  slot 65535  RVA 0x02898030
    protected void SendMessage(uint eventId);
    // 0x0600009B  slot 65535  no body
    protected void SendMessage(uint eventId, T value);
    // 0x0600009C  slot 65535  RVA 0x02898050
    protected void .ctor();
    // 0x17000009
    public T arrayIndex { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000024
  public interface BaseUIEventWithRegister : Everlasting.UIBind.BaseUIEvent
  {
    // 0x04000040
    bool isInited;
    // 0x0600009D  slot 5  RVA 0x02898058
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x0600009E  slot 4  RVA 0x0289807C
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x0600009F  slot 6  RVA 0x028980A4
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000A0  slot 9  no body
    protected virtual void OnRegister();
    // 0x060000A1  slot 10  no body
    protected virtual void OnUnregister();
    // 0x060000A2  slot 7  RVA 0x028980CC
    public virtual void UnInit();
    // 0x060000A3  slot 65535  RVA 0x028980E8
    protected void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000025
  public interface AbstractUIHandler : Everlasting.UIBind.BaseUINode
  {
    // 0x04000041
    string bindMsgName;
    // 0x04000042
    bool bindOnRoot;
    // 0x04000043
    Everlasting.UIBind.UIBindRoot root;
    // 0x04000044
    Everlasting.UIBind.IUIDataCell cell;
    // 0x04000045
    bool m_isInit;
    // 0x060000A4  slot 9  RVA 0x02893864
    public virtual string get_BindMsgName();
    // 0x060000A5  slot 10  no body
    public virtual System.Type get_BindMsgType();
    // 0x060000A6  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000A7  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000A8  slot 13  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000A9  slot 14  RVA 0x0289386C
    protected virtual void OnInit();
    // 0x060000AA  slot 4  RVA 0x02893870
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000AB  slot 5  RVA 0x028938B8
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000AC  slot 6  RVA 0x02893900
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000AD  slot 7  RVA 0x0289394C
    public virtual void UnInit();
    // 0x060000AE  slot 65535  RVA 0x02893994
    private void OnDestroy();
    // 0x060000AF  slot 65535  RVA 0x028939A0
    protected void .ctor();
    // 0x1700000A
    public T BindMsgName { get; set; }
    // 0x1700000B
    public T BindMsgType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000026
  public interface BaseUIHandler : Everlasting.UIBind.AbstractUIHandler
  {
    // 0x060000B0  slot 15  no body
    protected virtual void ReceiveFunction(Everlasting.UIBind.UIDataCell cell, object noUse);
    // 0x060000B1  slot 10  RVA 0x028980F0
    public virtual System.Type get_BindMsgType();
    // 0x060000B2  slot 11  RVA 0x028980F8
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000B3  slot 12  RVA 0x02898218
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000B4  slot 13  RVA 0x028982E8
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000B5  slot 65535  RVA 0x028983F0
    protected void .ctor();
    // 0x1700000C
    public T BindMsgType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000027
  public interface BaseUIHandler`1 : Everlasting.UIBind.AbstractUIHandler
  {
    // 0x060000B6  slot 15  no body
    protected virtual void ReceiveFunction(Everlasting.UIBind.UIDataCell<TParam> cell, TParam param);
    // 0x060000B7  slot 10  no body
    public virtual System.Type get_BindMsgType();
    // 0x060000B8  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000B9  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000BA  slot 13  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000BB  slot 65535  no body
    protected void .ctor();
    // 0x1700000D
    public T BindMsgType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000028
  public interface BaseUIHandler`2 : Everlasting.UIBind.AbstractUIHandler
  {
    // 0x060000BC  slot 10  no body
    public virtual System.Type get_BindMsgType();
    // 0x060000BD  slot 15  no body
    protected virtual void ReceiveFunction(Everlasting.UIBind.UIDataCell<TParam, TComponent> cell, TParam param);
    // 0x060000BE  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000BF  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000C0  slot 13  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000C1  slot 65535  no body
    protected void .ctor();
    // 0x1700000E
    public T BindMsgType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000029
  public interface BaseUINode : UnityEngine.MonoBehaviour
  {
    // 0x060000C2  slot 4  no body
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000C3  slot 5  no body
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000C4  slot 6  no body
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000C5  slot 7  no body
    public virtual void UnInit();
    // 0x060000C6  slot 8  RVA 0x028983F8
    public virtual void OnArrayIndexChange(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int newIndex);
    // 0x060000C7  slot 65535  RVA 0x028939A8
    protected void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200002A
  public interface BaseUIReference : Everlasting.UIBind.BaseUINode
  {
    // 0x04000046
    string refName;
    // 0x060000C8  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x060000C9  slot 65535  RVA 0x028983FC
    protected void .ctor();
    // 0x1700000F
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200002B
  public interface BaseUIReference`1 : Everlasting.UIBind.BaseUIReference
  {
    // 0x060000CA  slot 9  no body
    public virtual System.Type get_BindDataType();
    // 0x060000CB  slot 4  no body
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000CC  slot 8  no body
    public virtual void OnArrayIndexChange(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int newIndex);
    // 0x060000CD  slot 5  no body
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000CE  slot 6  no body
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000CF  slot 7  no body
    public virtual void UnInit();
    // 0x060000D0  slot 10  no body
    protected virtual T GetRefObject();
    // 0x060000D1  slot 65535  no body
    protected void .ctor();
    // 0x17000010
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200002C
  public interface BaseUITransfer : Everlasting.UIBind.BaseUINode
  {
    // 0x04000047
    string resultBindDataName;
    // 0x04000048
    string bindDataName;
    // 0x04000049
    Everlasting.UIBind.IUIDataCell cell;
    // 0x0400004A
    Everlasting.UIBind.UIBindRoot root;
    // 0x0400004B
    Everlasting.UIBind.IUIDataSet resultDataSet;
    // 0x060000D2  slot 9  no body
    public virtual System.Type get_ResultBindDataType();
    // 0x060000D3  slot 10  no body
    public virtual System.Type get_BindDataType();
    // 0x060000D4  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000D5  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000D6  slot 13  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000D7  slot 4  RVA 0x02898404
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000D8  slot 5  RVA 0x02898500
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000D9  slot 6  RVA 0x02898540
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000DA  slot 7  RVA 0x02898584
    public virtual void UnInit();
    // 0x060000DB  slot 65535  RVA 0x028985A8
    protected void .ctor();
    // 0x17000011
    public T ResultBindDataType { get; set; }
    // 0x17000012
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200002D
  public interface BaseUITransfer`1 : Everlasting.UIBind.BaseUITransfer
  {
    // 0x060000DC  slot 10  no body
    public virtual System.Type get_BindDataType();
    // 0x060000DD  slot 14  no body
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<TBind> cell, TBind value);
    // 0x060000DE  slot 11  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060000DF  slot 12  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060000E0  slot 13  no body
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060000E1  slot 65535  no body
    protected void .ctor();
    // 0x17000013
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200002E
  public interface BaseUITransfer`2 : Everlasting.UIBind.BaseUITransfer<TBind>
  {
    // 0x060000E2  slot 9  no body
    public virtual System.Type get_ResultBindDataType();
    // 0x060000E3  slot 65535  no body
    protected void .ctor();
    // 0x17000014
    public T ResultBindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200002F
  public interface IDataCell
  {
    // 0x060000E4  slot 0  no body
    public virtual Everlasting.UIBind.IDataSet get_DataSet();
    // 0x060000E5  slot 1  no body
    public virtual string get_Key();
    // 0x060000E6  slot 2  no body
    public virtual object get_Param();
    // 0x060000E7  slot 3  no body
    public virtual void Invoke(object value);
    // 0x060000E8  slot 4  no body
    public virtual bool get_IsBinding();
    // 0x060000E9  slot 5  no body
    public virtual void set_IsBinding(bool value);
    // 0x17000015
    public T DataSet { get; set; }
    // 0x17000016
    public T Key { get; set; }
    // 0x17000017
    public T Param { get; set; }
    // 0x17000018
    public T IsBinding { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000030
  public interface IDataCell`1
  {
    // 0x060000EA  slot 0  no body
    public virtual void Invoke(T value);
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000031
  public class DataCell
  {
    // 0x0400004C
    Everlasting.UIBind.IDataSet <DataSet>k__BackingField;
    // 0x0400004D
    string <Key>k__BackingField;
    // 0x0400004E
    System.Action<Everlasting.UIBind.DataCell, object> <Func>k__BackingField;
    // 0x0400004F
    object <Param>k__BackingField;
    // 0x04000050
    bool <IsBinding>k__BackingField;
    // 0x060000EB  slot 4  RVA 0x028995AC
    public virtual sealed Everlasting.UIBind.IDataSet get_DataSet();
    // 0x060000EC  slot 5  RVA 0x028995B4
    public virtual sealed string get_Key();
    // 0x060000ED  slot 65535  RVA 0x028995BC
    public System.Action<Everlasting.UIBind.DataCell, object> get_Func();
    // 0x060000EE  slot 6  RVA 0x028995C4
    public virtual sealed object get_Param();
    // 0x060000EF  slot 8  RVA 0x028995CC
    public virtual sealed bool get_IsBinding();
    // 0x060000F0  slot 9  RVA 0x028995D4
    public virtual sealed void set_IsBinding(bool value);
    // 0x060000F1  slot 65535  RVA 0x028995E0
    public void .ctor(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.DataCell, object> func, object param);
    // 0x060000F2  slot 7  RVA 0x0289962C
    public virtual sealed void Invoke(object value);
    // 0x17000019
    public T DataSet { get; set; }
    // 0x1700001A
    public T Key { get; set; }
    // 0x1700001B
    public T Func { get; set; }
    // 0x1700001C
    public T Param { get; set; }
    // 0x1700001D
    public T IsBinding { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000032
  public class DataCell`1
  {
    // 0x04000051
    Everlasting.UIBind.IDataSet <DataSet>k__BackingField;
    // 0x04000052
    string <Key>k__BackingField;
    // 0x04000053
    System.Action<Everlasting.UIBind.DataCell<V>, V> <Func>k__BackingField;
    // 0x04000054
    object <Param>k__BackingField;
    // 0x04000055
    bool <IsBinding>k__BackingField;
    // 0x060000F3  slot 5  no body
    public virtual sealed Everlasting.UIBind.IDataSet get_DataSet();
    // 0x060000F4  slot 6  no body
    public virtual sealed string get_Key();
    // 0x060000F5  slot 65535  no body
    public System.Action<Everlasting.UIBind.DataCell<V>, V> get_Func();
    // 0x060000F6  slot 7  no body
    public virtual sealed object get_Param();
    // 0x060000F7  slot 9  no body
    public virtual sealed bool get_IsBinding();
    // 0x060000F8  slot 10  no body
    public virtual sealed void set_IsBinding(bool value);
    // 0x060000F9  slot 65535  no body
    public void .ctor(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.DataCell<V>, V> func, object param);
    // 0x060000FA  slot 8  no body
    public virtual sealed void Invoke(object value);
    // 0x060000FB  slot 4  no body
    public virtual sealed void Invoke(V value);
    // 0x1700001E
    public T DataSet { get; set; }
    // 0x1700001F
    public T Key { get; set; }
    // 0x17000020
    public T Func { get; set; }
    // 0x17000021
    public T Param { get; set; }
    // 0x17000022
    public T IsBinding { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000033
  public class BridgeDataCell
  {
    // 0x04000056
    Everlasting.UIBind.IDataSet <DataSet>k__BackingField;
    // 0x04000057
    string <Key>k__BackingField;
    // 0x04000058
    object <Param>k__BackingField;
    // 0x04000059
    Everlasting.UIBind.IDataSet <DataSetDst>k__BackingField;
    // 0x0400005A
    string <KeyDst>k__BackingField;
    // 0x0400005B
    bool <IsBinding>k__BackingField;
    // 0x060000FC  slot 4  RVA 0x028988EC
    public virtual sealed Everlasting.UIBind.IDataSet get_DataSet();
    // 0x060000FD  slot 5  RVA 0x028988F4
    public virtual sealed string get_Key();
    // 0x060000FE  slot 6  RVA 0x028988FC
    public virtual sealed object get_Param();
    // 0x060000FF  slot 65535  RVA 0x02898904
    public Everlasting.UIBind.IDataSet get_DataSetDst();
    // 0x06000100  slot 65535  RVA 0x0289890C
    public string get_KeyDst();
    // 0x06000101  slot 65535  RVA 0x02898914
    public void .ctor(Everlasting.UIBind.IDataSet dataSet, string key, Everlasting.UIBind.IDataSet dataSetDst, string keyDst, object param);
    // 0x06000102  slot 7  RVA 0x02898968
    public virtual sealed void Invoke(object value);
    // 0x06000103  slot 8  RVA 0x02898A30
    public virtual sealed bool get_IsBinding();
    // 0x06000104  slot 9  RVA 0x02898A38
    public virtual sealed void set_IsBinding(bool value);
    // 0x17000023
    public T DataSet { get; set; }
    // 0x17000024
    public T Key { get; set; }
    // 0x17000025
    public T Param { get; set; }
    // 0x17000026
    public T DataSetDst { get; set; }
    // 0x17000027
    public T KeyDst { get; set; }
    // 0x17000028
    public T IsBinding { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000034
  public sealed interface IDataCellExtension
  {
    // 0x06000105  slot 65535  RVA 0x02896A7C
    public static void Bind(Everlasting.UIBind.IDataCell cell, bool invokeCallback);
    // 0x06000106  slot 65535  RVA 0x02896BE0
    public static void Unbind(Everlasting.UIBind.IDataCell cell);
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000035
  public class DataEventSet
  {
    // 0x0400005C
    System.Collections.Generic.List<Everlasting.UIBind.IDataCell> cells;
    // 0x06000107  slot 65535  no body
    public Everlasting.UIBind.IDataCell BindHandler(T dataSet, System.Linq.Expressions.Expression<System.Func<T, object>> property, System.Action<Everlasting.UIBind.DataCell, object> handler, object param, bool invokeCallback);
    // 0x06000108  slot 65535  no body
    public Everlasting.UIBind.IDataCell BindHandler(T dataSet, System.Linq.Expressions.Expression<System.Func<T, object>> property, System.Action<Everlasting.UIBind.DataCell<V>, V> handler, object param, bool invokeCallback);
    // 0x06000109  slot 65535  RVA 0x02899758
    public Everlasting.UIBind.IDataCell BindHandler(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.DataCell, object> handler, object param, bool invokeCallback);
    // 0x0600010A  slot 65535  no body
    public Everlasting.UIBind.IDataCell BindHandler(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.DataCell<V>, V> handler, object param, bool invokeCallback);
    // 0x0600010B  slot 65535  RVA 0x0289986C
    public Everlasting.UIBind.IDataCell BindBridge(Everlasting.UIBind.IDataSet dataSet, string keySrc, Everlasting.UIBind.IDataSet dataSetDst, string keyDst, object param, bool invokeCallback);
    // 0x0600010C  slot 65535  RVA 0x0289990C
    public void UnbindHandler(Everlasting.UIBind.IDataCell cell);
    // 0x0600010D  slot 4  RVA 0x02895364
    public virtual sealed void Dispose();
    // 0x0600010E  slot 65535  RVA 0x028997F0
    private Everlasting.UIBind.IDataCell BindHandler(Everlasting.UIBind.IDataCell cell, bool invokeCallback);
    // 0x0600010F  slot 65535  RVA 0x02894B88
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000036
  public interface IDataSet
  {
    // 0x06000110  slot 0  no body
    public virtual void BindCell(Everlasting.UIBind.IDataCell cell, bool invokeCallback);
    // 0x06000111  slot 1  no body
    public virtual void UnbindCell(Everlasting.UIBind.IDataCell cell);
    // 0x06000112  slot 2  no body
    public virtual void RefreshData(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, object>> data);
    // 0x06000113  slot 3  no body
    public virtual void Set(string key, object value);
    // 0x06000114  slot 4  no body
    public virtual object Get(string key);
    // 0x06000115  slot 5  no body
    public virtual System.Type GetType(string key);
    // 0x06000116  slot 6  no body
    public virtual System.Collections.Generic.IEnumerable<string> get_Keys();
    // 0x06000117  slot 7  no body
    public virtual object get_Item(string key);
    // 0x06000118  slot 8  no body
    public virtual void set_Item(string key, object value);
    // 0x06000119  slot 9  no body
    public virtual void SendBindEvent(string key);
    // 0x0600011A  slot 10  no body
    public virtual void SendBindEvent(string key, object value);
    // 0x17000029
    public T Keys { get; set; }
    // 0x1700002A
    public T Item { get; set; }
  }
}

  // token 0x02000038
  public sealed struct DelaySendBindEventHandle
  {
    // 0x04000060
    Everlasting.UIBind.DataSet dataSet;
    // 0x06000131  slot 65535  RVA 0x01F8A7A4
    public void .ctor(Everlasting.UIBind.DataSet dataSet);
    // 0x06000132  slot 4  RVA 0x01F8A7CC
    public virtual sealed void Dispose();
  }

  // token 0x02000039
  private sealed class <>c__DisplayClass5_0
  {
    // 0x04000061
    Everlasting.UIBind.DataSet <>4__this;
    // 0x04000062
    string key;
    // 0x04000063
    object newValue;
    // 0x06000133  slot 65535  RVA 0x01F8A778
    public void .ctor();
    // 0x06000134  slot 65535  RVA 0x01F8A780
    internal void <InvokePropertyChange>b__0();
  }

  // token 0x0200003A
  private sealed class <>c__DisplayClass7_0`1
  {
    // 0x04000064
    Everlasting.UIBind.DataSet <>4__this;
    // 0x04000065
    string key2;
    // 0x04000066
    T newValue2;
    // 0x06000135  slot 65535  no body
    public void .ctor();
    // 0x06000136  slot 65535  no body
    internal void <InvokePropertyChange>b__0();
  }

namespace Everlasting.UIBind
{
  // token 0x02000037
  public interface DataSet
  {
    // 0x0400005D
    System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Everlasting.UIBind.IDataCell>> bindHandlers;
    // 0x0400005E
    System.Collections.Generic.List<System.Action> delaySendBindEvents;
    // 0x0400005F
    int delaySendBindEventLocker;
    // 0x0600011B  slot 4  RVA 0x028999B8
    public virtual sealed void BindCell(Everlasting.UIBind.IDataCell cell, bool invokeCallback);
    // 0x0600011C  slot 5  RVA 0x02899CB0
    public virtual sealed void UnbindCell(Everlasting.UIBind.IDataCell cell);
    // 0x0600011D  slot 65535  RVA 0x02899DCC
    protected void InvokePropertyChange(string key, object newValue);
    // 0x0600011E  slot 65535  RVA 0x02899ED4
    private void InvokePropertyChangeForce(string key, object newValue);
    // 0x0600011F  slot 65535  no body
    protected void InvokePropertyChange(string key, T newValue);
    // 0x06000120  slot 65535  no body
    private void InvokePropertyChangeForce(string key, T newValue);
    // 0x06000121  slot 65535  RVA 0x0289A0A0
    public DelaySendBindEventHandle DelaySendBindEvent();
    // 0x06000122  slot 65535  RVA 0x0289A0D0
    private void DelaySendBindEvent(bool enable);
    // 0x06000123  slot 6  RVA 0x0289A260
    public virtual sealed void RefreshData(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, object>> data);
    // 0x06000124  slot 13  RVA 0x0289A5AC
    public virtual sealed void SendBindEvent(string key);
    // 0x06000125  slot 14  RVA 0x0289A5E8
    public virtual sealed void SendBindEvent(string key, object value);
    // 0x06000126  slot 65535  no body
    public void SendBindEvent(string key, T value);
    // 0x06000127  slot 17  no body
    public virtual void Set(string key, object value);
    // 0x06000128  slot 18  no body
    public virtual object Get(string key);
    // 0x06000129  slot 19  no body
    public virtual System.Type GetType(string key);
    // 0x0600012A  slot 20  no body
    public virtual System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, object>> GetEnumerator();
    // 0x0600012B  slot 21  no body
    public virtual System.Collections.Generic.IEnumerable<string> get_Keys();
    // 0x0600012C  slot 65535  no body
    public T Get(string key);
    // 0x0600012D  slot 11  RVA 0x0289A5EC
    public virtual sealed object get_Item(string key);
    // 0x0600012E  slot 12  RVA 0x0289A5FC
    public virtual sealed void set_Item(string key, object value);
    // 0x0600012F  slot 16  RVA 0x0289A60C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000130  slot 65535  RVA 0x0289A61C
    protected void .ctor();
    // 0x1700002B
    public ReturnType Keys { get; set; }
    // 0x1700002C
    public FieldType Item { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200003B
  public class DynamicDataSet : Everlasting.UIBind.DataSet
  {
    // 0x04000067
    System.Collections.Generic.Dictionary<string, object> objects;
    // 0x06000137  slot 17  RVA 0x0289A694
    public virtual void Set(string key, object value);
    // 0x06000138  slot 18  RVA 0x0289A710
    public virtual object Get(string key);
    // 0x06000139  slot 19  RVA 0x0289A78C
    public virtual System.Type GetType(string key);
    // 0x0600013A  slot 20  RVA 0x0289A86C
    public virtual System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, object>> GetEnumerator();
    // 0x0600013B  slot 21  RVA 0x0289A904
    public virtual System.Collections.Generic.IEnumerable<string> get_Keys();
    // 0x0600013C  slot 65535  RVA 0x0289A958
    public void .ctor();
    // 0x1700002D
    public T Keys { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200003C
  internal sealed enum ParamType
  {
    // 0x04000068
    int value__;
    // 0x04000069
    Everlasting.UIBind.ParamType None;
    // 0x0400006A
    Everlasting.UIBind.ParamType Integer;
    // 0x0400006B
    Everlasting.UIBind.ParamType Number;
    // 0x0400006C
    Everlasting.UIBind.ParamType String;
    // 0x0400006D
    Everlasting.UIBind.ParamType Vector2;
    // 0x0400006E
    Everlasting.UIBind.ParamType Vector3;
    // 0x0400006F
    Everlasting.UIBind.ParamType Color;
    // 0x04000070
    Everlasting.UIBind.ParamType Object;
    // 0x04000071
    Everlasting.UIBind.ParamType Bool;
    // 0x04000072
    Everlasting.UIBind.ParamType UInteger;
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200003D
  internal class ParamVariant
  {
    // 0x04000073
    Everlasting.UIBind.ParamType Type;
    // 0x04000074
    int IntValue;
    // 0x04000075
    int UIntValue;
    // 0x04000076
    float NumberValue;
    // 0x04000077
    string StringValue;
    // 0x04000078
    UnityEngine.Vector2 Vector2Value;
    // 0x04000079
    UnityEngine.Vector3 Vector3Value;
    // 0x0400007A
    UnityEngine.Color ColorValue;
    // 0x0400007B
    UnityEngine.Object ObjectValue;
    // 0x0400007C
    bool BoolValue;
    // 0x0600013D  slot 65535  RVA 0x028A18DC
    public object ToObject();
    // 0x0600013E  slot 65535  RVA 0x028A1A5C
    public static Everlasting.UIBind.ParamVariant CreateParamEditor(object param);
    // 0x0600013F  slot 65535  RVA 0x028A1D04
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200003E
  public interface IUIBindArrayData
  {
    // 0x06000140  slot 0  no body
    public virtual Everlasting.UIBind.UIDataSet get_Item(int index);
    // 0x06000141  slot 1  no body
    public virtual void RefreshData(System.Collections.Generic.IReadOnlyList<System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, object>>> data);
    // 0x06000142  slot 2  no body
    public virtual void BindUIArray(Everlasting.UIBind.BaseUIBindArray array);
    // 0x06000143  slot 3  no body
    public virtual void UnbindUIArray(Everlasting.UIBind.BaseUIBindArray array);
    // 0x06000144  slot 4  no body
    public virtual void ResizeArray(int size);
    // 0x06000145  slot 5  no body
    public virtual int get_Count();
    // 0x1700002E
    public T Item { get; set; }
    // 0x1700002F
    public T Count { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200003F
  public class UIBindArrayData`1
  {
    // 0x0400007D
    Everlasting.UIBind.BaseUIBindArray bindArray;
    // 0x0400007E
    System.Collections.Generic.List<T> <Data>k__BackingField;
    // 0x06000146  slot 6  no body
    public virtual sealed void BindUIArray(Everlasting.UIBind.BaseUIBindArray array);
    // 0x06000147  slot 7  no body
    public virtual sealed void UnbindUIArray(Everlasting.UIBind.BaseUIBindArray array);
    // 0x06000148  slot 65535  no body
    public System.Collections.Generic.List<T> get_Data();
    // 0x06000149  slot 65535  no body
    private void RefreshData(T[] data);
    // 0x0600014A  slot 65535  no body
    public void RefreshData(System.Collections.Generic.IReadOnlyList<T> data);
    // 0x0600014B  slot 65535  no body
    private void RefreshData(System.Collections.Generic.IReadOnlyList<Everlasting.UIBind.UIDataSet> data);
    // 0x0600014C  slot 5  no body
    private virtual sealed void Everlasting.UIBind.IUIBindArrayData.RefreshData(System.Collections.Generic.IReadOnlyList<System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, object>>> data);
    // 0x0600014D  slot 65535  no body
    internal void InternalRefreshData(System.Collections.Generic.IReadOnlyList<System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, object>>> data);
    // 0x0600014E  slot 8  no body
    public virtual sealed void ResizeArray(int size);
    // 0x0600014F  slot 65535  no body
    private void NotifyUIBindArrayAdjustArrayLength(int newCount);
    // 0x06000150  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x06000151  slot 22  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000152  slot 23  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000153  slot 17  no body
    public virtual sealed void Add(T item);
    // 0x06000154  slot 18  no body
    public virtual sealed void Clear();
    // 0x06000155  slot 19  no body
    public virtual sealed bool Contains(T item);
    // 0x06000156  slot 20  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x06000157  slot 21  no body
    public virtual sealed bool Remove(T item);
    // 0x06000158  slot 15  no body
    private virtual sealed int System.Collections.Generic.ICollection<T>.get_Count();
    // 0x06000159  slot 16  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x0600015A  slot 12  no body
    public virtual sealed int IndexOf(T item);
    // 0x0600015B  slot 13  no body
    public virtual sealed void Insert(int index, T item);
    // 0x0600015C  slot 14  no body
    public virtual sealed void RemoveAt(int index);
    // 0x0600015D  slot 65535  no body
    public void Sort(System.Comparison<T> comparable);
    // 0x0600015E  slot 10  no body
    private virtual sealed T System.Collections.Generic.IList<T>.get_Item(int index);
    // 0x0600015F  slot 11  no body
    private virtual sealed void System.Collections.Generic.IList<T>.set_Item(int index, T value);
    // 0x06000160  slot 4  no body
    private virtual sealed Everlasting.UIBind.UIDataSet Everlasting.UIBind.IUIBindArrayData.get_Item(int index);
    // 0x06000161  slot 25  no body
    public virtual sealed int get_Count();
    // 0x06000162  slot 24  no body
    public virtual sealed T get_Item(int index);
    // 0x06000163  slot 65535  no body
    public void .ctor();
    // 0x17000030
    public T Data { get; set; }
    // 0x17000031
    public FieldType System.Collections.Generic.ICollection<T>.Count { get; set; }
    // 0x17000032
    public FieldType IsReadOnly { get; set; }
    // 0x17000033
    public ReturnType System.Collections.Generic.IList<T>.Item { get; set; }
    // 0x17000034
    public T Everlasting.UIBind.IUIBindArrayData.Item { get; set; }
    // 0x17000035
    public T Count { get; set; }
    // 0x17000036
    public FieldType Item { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000040
  public class UIBindArrayTemplate : UnityEngine.MonoBehaviour
  {
    // 0x06000164  slot 65535  RVA 0x028AB554
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000041
  public interface UIBindEvent : Everlasting.UIBind.BaseUIBindData<object>
  {
    // 0x06000165  slot 65535  RVA 0x01F7BD8C
    protected void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000042
  public sealed interface UIBindFunctionResolver
  {
    // 0x0400007F
    System.Func<string, System.Reflection.MethodInfo> Resolvers;
    // 0x04000080
    System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo> cache;
    // 0x06000166  slot 65535  RVA 0x01F7C97C
    public static void add_Resolvers(System.Func<string, System.Reflection.MethodInfo> value);
    // 0x06000167  slot 65535  RVA 0x01F7CA70
    public static void remove_Resolvers(System.Func<string, System.Reflection.MethodInfo> value);
    // 0x06000168  slot 65535  RVA 0x01F7CB64
    public static System.Reflection.MethodInfo Resolve(string funcName);
    // 0x06000169  slot 65535  RVA 0x01F7CD6C
    public static System.Reflection.MethodInfo Resolve(string funcName, Everlasting.UIBind.UIBindRoot bindRoot);
    // 0x0600016A  slot 65535  RVA 0x01F7CE9C
    private static void .cctor();
    // 0x14000001
    public event System.Func<string, System.Reflection.MethodInfo> Resolvers;
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000043
  public class UIBindGroup : Everlasting.UIBind.BaseUIBindGroup
  {
    // 0x0600016B  slot 65535  RVA 0x01F7DA84
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000044
  public class UIBindRoot
  {
    // 0x04000081
    System.Collections.Generic.List<Everlasting.UIBind.IUIDataCell> cells;
    // 0x04000082
    UnityEngine.GameObject <GameObject>k__BackingField;
    // 0x04000083
    Everlasting.UIBind.UIDataSet <DataSet>k__BackingField;
    // 0x04000084
    Everlasting.UI.Base.IPanelEventInvoker <PanelEventInvoker>k__BackingField;
    // 0x04000085
    System.Type <ViewType>k__BackingField;
    // 0x04000086
    System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo> bindMethodInfos;
    // 0x04000087
    bool <IsDisposed>k__BackingField;
    // 0x0600016C  slot 65535  RVA 0x01F7FC00
    public UnityEngine.GameObject get_GameObject();
    // 0x0600016D  slot 65535  RVA 0x01F7FC08
    private void set_GameObject(UnityEngine.GameObject value);
    // 0x0600016E  slot 65535  RVA 0x01F7FC10
    public Everlasting.UIBind.UIDataSet get_DataSet();
    // 0x0600016F  slot 65535  RVA 0x01F7FC18
    private void set_DataSet(Everlasting.UIBind.UIDataSet value);
    // 0x06000170  slot 65535  RVA 0x01F7FC20
    private Everlasting.UI.Base.IPanelEventInvoker get_PanelEventInvoker();
    // 0x06000171  slot 65535  RVA 0x01F7FC28
    private void set_PanelEventInvoker(Everlasting.UI.Base.IPanelEventInvoker value);
    // 0x06000172  slot 65535  RVA 0x01F7FC30
    public void .ctor(UnityEngine.GameObject gameObject, Everlasting.UIBind.UIDataSet dataSet, Everlasting.UI.Base.IPanelEventInvoker panelEventInvoker, System.Type viewType);
    // 0x06000173  slot 65535  RVA 0x01F802AC
    public System.Type get_ViewType();
    // 0x06000174  slot 65535  RVA 0x01F802B4
    protected void set_ViewType(System.Type value);
    // 0x06000175  slot 65535  RVA 0x01F802BC
    private void InitViewBindMethods();
    // 0x06000176  slot 65535  RVA 0x01F7CE10
    internal System.Reflection.MethodInfo ResolveFunc(string funcName);
    // 0x06000177  slot 65535  RVA 0x01F7FCDC
    public void InitBindDatas(UnityEngine.GameObject gameObject);
    // 0x06000178  slot 65535  RVA 0x01F80430
    public void UnInitUIBindData(UnityEngine.Transform trans);
    // 0x06000179  slot 65535  RVA 0x01F80654
    public void AddRefOnRoot(string refName, object value);
    // 0x0600017A  slot 65535  RVA 0x01F80678
    public void AddRefOnArray(string refName, object value, Everlasting.UIBind.BaseUIBindArray array, int arrayIndex);
    // 0x0600017B  slot 65535  RVA 0x01F80764
    public void AddRefOnGroup(string refName, object value, Everlasting.UIBind.BaseUIBindGroup group);
    // 0x0600017C  slot 65535  RVA 0x01F80790
    public Everlasting.UIBind.IUIDataCell CreateCellOnArray(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell, object> func, string bindDataName, Everlasting.UIBind.BaseUIBindArray array, int index, object param, bool invokeCallback);
    // 0x0600017D  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCellOnArray(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T>, T> func, string bindDataName, Everlasting.UIBind.BaseUIBindArray array, int index, object param, bool invokeCallback);
    // 0x0600017E  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCellOnArray(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T, TComponent>, T> func, string bindDataName, Everlasting.UIBind.BaseUIBindArray array, int index, object param, bool invokeCallback);
    // 0x0600017F  slot 65535  RVA 0x01F808A0
    public Everlasting.UIBind.IUIDataCell CreateCellOnArray(UnityEngine.GameObject gameObject, System.Reflection.MethodInfo func, System.Type valueType, System.Type componentType, string bindDataName, Everlasting.UIBind.BaseUIBindArray array, int index, object param, bool invokeCallback);
    // 0x06000180  slot 65535  RVA 0x01F80E90
    public Everlasting.UIBind.IUIDataCell CreateCellOnRoot(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell, object> func, string bindDataName, object param, bool invokeCallback);
    // 0x06000181  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCellOnRoot(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T>, T> func, string bindDataName, object param, bool invokeCallback);
    // 0x06000182  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCellOnRoot(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T, TComponent>, T> func, string bindDataName, object param, bool invokeCallback);
    // 0x06000183  slot 65535  RVA 0x01F80EA8
    public Everlasting.UIBind.IUIDataCell CreateCellOnRoot(UnityEngine.GameObject gameObject, System.Reflection.MethodInfo func, System.Type valueType, System.Type componentType, string bindDataName, object param, bool invokeCallback);
    // 0x06000184  slot 65535  RVA 0x01F80EDC
    public Everlasting.UIBind.IUIDataCell CreateCellOnGroup(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell, object> func, string bindDataName, Everlasting.UIBind.BaseUIBindGroup group, object param, bool invokeCallback);
    // 0x06000185  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCellOnGroup(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T>, T> func, string bindDataName, Everlasting.UIBind.BaseUIBindGroup group, object param, bool invokeCallback);
    // 0x06000186  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCellOnGroup(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T, TComponent>, T> func, string bindDataName, Everlasting.UIBind.BaseUIBindGroup group, object param, bool invokeCallback);
    // 0x06000187  slot 65535  RVA 0x01F80F00
    public Everlasting.UIBind.IUIDataCell CreateCellOnGroup(UnityEngine.GameObject gameObject, System.Reflection.MethodInfo func, System.Type valueType, System.Type componentType, string bindDataName, Everlasting.UIBind.BaseUIBindGroup group, object param, bool invokeCallback);
    // 0x06000188  slot 65535  RVA 0x01F7C74C
    public Everlasting.UIBind.IUIDataCell CreateCell(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell, object> func, Everlasting.UIBind.IDataSet dataSet, string bindDataName, object param, bool invokeCallback);
    // 0x06000189  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCell(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T>, T> func, Everlasting.UIBind.IDataSet dataSet, string bindDataName, object param, bool invokeCallback);
    // 0x0600018A  slot 65535  no body
    public Everlasting.UIBind.IUIDataCell CreateCell(UnityEngine.GameObject gameObject, System.Action<Everlasting.UIBind.UIDataCell<T, TComponent>, T> func, Everlasting.UIBind.IDataSet dataSet, string bindDataName, object param, bool invokeCallback);
    // 0x0600018B  slot 65535  RVA 0x01F809CC
    public Everlasting.UIBind.IUIDataCell CreateCell(UnityEngine.GameObject gameObject, System.Reflection.MethodInfo func, System.Type valueType, System.Type componentType, Everlasting.UIBind.IDataSet dataSet, string bindDataName, object param, bool invokeCallback);
    // 0x0600018C  slot 65535  RVA 0x01F7C68C
    public void DestroyCell(Everlasting.UIBind.IUIDataCell cell);
    // 0x0600018D  slot 65535  RVA 0x01F80F90
    public void SendPanelEvent(uint eventId, Everlasting.UIBind.BaseUIBindArray array, int arrayIndex);
    // 0x0600018E  slot 65535  no body
    public void SendPanelEvent(uint eventId, Everlasting.UIBind.BaseUIBindArray array, int arrayIndex, T param);
    // 0x0600018F  slot 65535  RVA 0x01F810D0
    public bool get_IsDisposed();
    // 0x06000190  slot 65535  RVA 0x01F810D8
    private void set_IsDisposed(bool value);
    // 0x06000191  slot 4  RVA 0x01F810E4
    public virtual sealed void Dispose();
    // 0x17000037
    public T GameObject { get; set; }
    // 0x17000038
    public T DataSet { get; set; }
    // 0x17000039
    public T PanelEventInvoker { get; set; }
    // 0x1700003A
    public T ViewType { get; set; }
    // 0x1700003B
    public T IsDisposed { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000045
  public class UIBindRoot`2 : Everlasting.UIBind.UIBindRoot
  {
    // 0x04000088
    T <DataSet>k__BackingField;
    // 0x06000192  slot 65535  no body
    public T get_DataSet();
    // 0x06000193  slot 65535  no body
    private void set_DataSet(T value);
    // 0x06000194  slot 65535  no body
    public void .ctor(UnityEngine.GameObject gameObject, T dataSet, Everlasting.UI.Base.IPanelEventInvoker panelEventInvoker);
    // 0x1700003C
    public T DataSet { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000046
  public sealed interface UIBindUtils
  {
    // 0x04000089
    System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo> bindMethodInfos;
    // 0x0400008A
    object[] param;
    // 0x06000195  slot 65535  RVA 0x01F823AC
    private static void .cctor();
    // 0x06000196  slot 65535  RVA 0x01F8256C
    public static bool InvokeBindMethod(string bindFuncName, Everlasting.UIBind.UIDataCell cell);
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000047
  public interface IUIDataCell
  {
    // 0x06000197  slot 0  no body
    public virtual UnityEngine.GameObject get_GameObject();
    // 0x1700003D
    public T GameObject { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000048
  public interface IUIDataCell`1
  {
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000049
  public class UIDataCell
  {
    // 0x0400008B
    Everlasting.UIBind.IDataSet <DataSet>k__BackingField;
    // 0x0400008C
    string <Key>k__BackingField;
    // 0x0400008D
    System.Action<Everlasting.UIBind.UIDataCell, object> <Func>k__BackingField;
    // 0x0400008E
    object <Param>k__BackingField;
    // 0x0400008F
    bool <IsBinding>k__BackingField;
    // 0x04000090
    UnityEngine.GameObject <GameObject>k__BackingField;
    // 0x04000091
    Everlasting.UIBind.UIBindRoot <BindRoot>k__BackingField;
    // 0x06000198  slot 5  RVA 0x01F828C8
    public virtual sealed Everlasting.UIBind.IDataSet get_DataSet();
    // 0x06000199  slot 6  RVA 0x01F828D0
    public virtual sealed string get_Key();
    // 0x0600019A  slot 65535  RVA 0x01F828D8
    public System.Action<Everlasting.UIBind.UIDataCell, object> get_Func();
    // 0x0600019B  slot 7  RVA 0x01F828E0
    public virtual sealed object get_Param();
    // 0x0600019C  slot 9  RVA 0x01F828E8
    public virtual sealed bool get_IsBinding();
    // 0x0600019D  slot 10  RVA 0x01F828F0
    public virtual sealed void set_IsBinding(bool value);
    // 0x0600019E  slot 4  RVA 0x01F828FC
    public virtual sealed UnityEngine.GameObject get_GameObject();
    // 0x0600019F  slot 65535  RVA 0x01F82904
    public Everlasting.UIBind.UIBindRoot get_BindRoot();
    // 0x060001A0  slot 65535  RVA 0x01F80F30
    public void .ctor(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.UIDataCell, object> func, object param, UnityEngine.GameObject gameObject, Everlasting.UIBind.UIBindRoot bindRoot);
    // 0x060001A1  slot 8  RVA 0x01F8290C
    public virtual sealed void Invoke(object value);
    // 0x1700003E
    public T DataSet { get; set; }
    // 0x1700003F
    public T Key { get; set; }
    // 0x17000040
    public T Func { get; set; }
    // 0x17000041
    public T Param { get; set; }
    // 0x17000042
    public T IsBinding { get; set; }
    // 0x17000043
    public T GameObject { get; set; }
    // 0x17000044
    public T BindRoot { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200004A
  public class UIDataCell`1
  {
    // 0x04000092
    Everlasting.UIBind.IDataSet <DataSet>k__BackingField;
    // 0x04000093
    string <Key>k__BackingField;
    // 0x04000094
    System.Action<Everlasting.UIBind.UIDataCell<V>, V> <Func>k__BackingField;
    // 0x04000095
    object <Param>k__BackingField;
    // 0x04000096
    bool <IsBinding>k__BackingField;
    // 0x04000097
    UnityEngine.GameObject <GameObject>k__BackingField;
    // 0x04000098
    Everlasting.UIBind.UIBindRoot <BindRoot>k__BackingField;
    // 0x060001A2  slot 5  no body
    public virtual sealed Everlasting.UIBind.IDataSet get_DataSet();
    // 0x060001A3  slot 6  no body
    public virtual sealed string get_Key();
    // 0x060001A4  slot 65535  no body
    private System.Action<Everlasting.UIBind.UIDataCell<V>, V> get_Func();
    // 0x060001A5  slot 7  no body
    public virtual sealed object get_Param();
    // 0x060001A6  slot 9  no body
    public virtual sealed bool get_IsBinding();
    // 0x060001A7  slot 10  no body
    public virtual sealed void set_IsBinding(bool value);
    // 0x060001A8  slot 4  no body
    public virtual sealed UnityEngine.GameObject get_GameObject();
    // 0x060001A9  slot 65535  no body
    public Everlasting.UIBind.UIBindRoot get_BindRoot();
    // 0x060001AA  slot 65535  no body
    public void .ctor(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.UIDataCell<V>, V> func, object param, UnityEngine.GameObject gameObject, Everlasting.UIBind.UIBindRoot bindRoot);
    // 0x060001AB  slot 11  no body
    public virtual sealed void Invoke(V value);
    // 0x060001AC  slot 8  no body
    public virtual sealed void Invoke(object value);
    // 0x17000045
    public T DataSet { get; set; }
    // 0x17000046
    public T Key { get; set; }
    // 0x17000047
    public T Func { get; set; }
    // 0x17000048
    public T Param { get; set; }
    // 0x17000049
    public T IsBinding { get; set; }
    // 0x1700004A
    public T GameObject { get; set; }
    // 0x1700004B
    public T BindRoot { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200004B
  public class UIDataCell`2
  {
    // 0x04000099
    System.Action<Everlasting.UIBind.UIDataCell<V, TComponent>, V> <Func>k__BackingField;
    // 0x0400009A
    Everlasting.UIBind.IDataSet <DataSet>k__BackingField;
    // 0x0400009B
    string <Key>k__BackingField;
    // 0x0400009C
    object <Param>k__BackingField;
    // 0x0400009D
    bool <IsBinding>k__BackingField;
    // 0x0400009E
    UnityEngine.GameObject <GameObject>k__BackingField;
    // 0x0400009F
    TComponent <Component>k__BackingField;
    // 0x040000A0
    Everlasting.UIBind.UIBindRoot <BindRoot>k__BackingField;
    // 0x060001AD  slot 65535  no body
    private System.Action<Everlasting.UIBind.UIDataCell<V, TComponent>, V> get_Func();
    // 0x060001AE  slot 5  no body
    public virtual sealed Everlasting.UIBind.IDataSet get_DataSet();
    // 0x060001AF  slot 6  no body
    public virtual sealed string get_Key();
    // 0x060001B0  slot 7  no body
    public virtual sealed object get_Param();
    // 0x060001B1  slot 9  no body
    public virtual sealed bool get_IsBinding();
    // 0x060001B2  slot 10  no body
    public virtual sealed void set_IsBinding(bool value);
    // 0x060001B3  slot 4  no body
    public virtual sealed UnityEngine.GameObject get_GameObject();
    // 0x060001B4  slot 65535  no body
    public TComponent get_Component();
    // 0x060001B5  slot 65535  no body
    public Everlasting.UIBind.UIBindRoot get_BindRoot();
    // 0x060001B6  slot 65535  no body
    public void .ctor(Everlasting.UIBind.IDataSet dataSet, string key, System.Action<Everlasting.UIBind.UIDataCell<V, TComponent>, V> func, object param, UnityEngine.GameObject gameObject, Everlasting.UIBind.UIBindRoot bindRoot);
    // 0x060001B7  slot 11  no body
    public virtual sealed void Invoke(V value);
    // 0x060001B8  slot 8  no body
    public virtual sealed void Invoke(object value);
    // 0x1700004C
    public T Func { get; set; }
    // 0x1700004D
    public T DataSet { get; set; }
    // 0x1700004E
    public T Key { get; set; }
    // 0x1700004F
    public T Param { get; set; }
    // 0x17000050
    public T IsBinding { get; set; }
    // 0x17000051
    public T GameObject { get; set; }
    // 0x17000052
    public T Component { get; set; }
    // 0x17000053
    public T BindRoot { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200004C
  public interface IUIDataSet
  {
    // 0x060001B9  slot 0  no body
    public virtual void SetRef(string key, object value);
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200004D
  public interface UIDataSet : Everlasting.UIBind.DataSet
  {
    // 0x060001BA  slot 23  no body
    public virtual void SetRef(string key, object value);
    // 0x060001BB  slot 65535  RVA 0x01F82974
    protected void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200004E
  public class UIBindDoRectTransformMove : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector2, Everlasting.DOTweenEx.DORectTransformMove>
  {
    // 0x040000A1
    UnityEngine.RectTransform target;
    // 0x060001BC  slot 13  RVA 0x028AC224
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector2, Everlasting.DOTweenEx.DORectTransformMove> cell, UnityEngine.Vector2 value);
    // 0x060001BD  slot 65535  RVA 0x028AC410
    public void .ctor();
  }
}

  // token 0x02000050
  private sealed class <>c__DisplayClass2_0
  {
    // 0x040000A4
    Everlasting.UIBind.UIDataCell<float, UnityEngine.CanvasGroup> cell;
    // 0x040000A5
    Everlasting.UIBind.UIBindDoTweenCanvasGroupAlpha <>4__this;
    // 0x060001C0  slot 65535  RVA 0x01F8DFDC
    public void .ctor();
    // 0x060001C1  slot 65535  RVA 0x01F8DFE4
    internal float <BindFunction>b__0();
    // 0x060001C2  slot 65535  RVA 0x01F8E038
    internal void <BindFunction>b__1(float x);
    // 0x060001C3  slot 65535  RVA 0x01F8E09C
    internal void <BindFunction>b__2();
  }

namespace Everlasting.UIBind
{
  // token 0x0200004F
  public class UIBindDoTweenCanvasGroupAlpha : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.CanvasGroup>
  {
    // 0x040000A2
    float tweenTime;
    // 0x040000A3
    DG.Tweening.Tweener m_tweener;
    // 0x060001BE  slot 13  RVA 0x028AC45C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.CanvasGroup> cell, float value);
    // 0x060001BF  slot 65535  RVA 0x028AC6C4
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000051
  public class UIBindDoTweener : Everlasting.UIBind.BaseUIBindData<bool, Everlasting.DOTweenEx.DOTweenBase>
  {
    // 0x040000A6
    bool gotoEndWhenBinding;
    // 0x040000A7
    bool inverse;
    // 0x040000A8
    Everlasting.DOTweenEx.DOTweenBase customTarget;
    // 0x040000A9
    Everlasting.DOTweenEx.DOTweenBase m_target;
    // 0x040000AA
    System.Func<bool> m_activeStateOvertaker;
    // 0x040000AB
    System.Action m_activeStateRestorer;
    // 0x040000AC
    bool m_isForward;
    // 0x060001C4  slot 14  RVA 0x01F7BA08
    public virtual sealed void set_ActiveStateOvertaker(System.Func<bool> value);
    // 0x060001C5  slot 15  RVA 0x01F7BA10
    public virtual sealed System.Action get_ActiveStateRestorer();
    // 0x060001C6  slot 13  RVA 0x01F7BA18
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, Everlasting.DOTweenEx.DOTweenBase> cell, bool value);
    // 0x060001C7  slot 7  RVA 0x01F7BBC0
    public virtual void UnInit();
    // 0x060001C8  slot 65535  RVA 0x01F7BBFC
    public void .ctor();
    // 0x060001C9  slot 65535  RVA 0x01F7BC50
    private void <BindFunction>b__11_0();
    // 0x17000054
    public void ActiveStateOvertaker { get; set; }
    // 0x17000055
    public T ActiveStateRestorer { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000052
  public class UIBindTabDOTween : Everlasting.UIBind.BaseUIBindData<int, Everlasting.DOTweenEx.DOTweenBase>
  {
    // 0x040000AD
    int tabIndex;
    // 0x040000AE
    bool inverse;
    // 0x060001CA  slot 13  RVA 0x01F81858
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int, Everlasting.DOTweenEx.DOTweenBase> cell, int value);
    // 0x060001CB  slot 65535  RVA 0x01F81934
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000053
  public class ExpressionAttribute : System.Attribute
  {
    // 0x060001CC  slot 65535  RVA 0x0289B154
    public void .ctor();
  }
}

  // token 0x02000055
  private sealed class <>c__DisplayClass13_0
  {
    // 0x040000B6
    Everlasting.UIBind.IDataSet dataSet;
    // 0x060001D5  slot 65535  RVA 0x01F7C73C
    public void .ctor();
  }

  // token 0x02000056
  private sealed class <>c__DisplayClass13_1
  {
    // 0x040000B7
    string key;
    // 0x040000B8
    <>c__DisplayClass13_0 CS$<>8__locals1;
    // 0x060001D6  slot 65535  RVA 0x01F7C744
    public void .ctor();
    // 0x060001D7  slot 65535  RVA 0x01F8E0B8
    internal object <InitInterpreter>b__0();
  }

namespace Everlasting.UIBind
{
  // token 0x02000054
  public class UIBindExpression : Everlasting.UIBind.BaseUINode
  {
    // 0x040000AF
    string resultBindDataName;
    // 0x040000B0
    string expression;
    // 0x040000B1
    string[] identifiers;
    // 0x040000B2
    DynamicExpression.Expressions.LiteExpression compiledExpression;
    // 0x040000B3
    Everlasting.UIBind.UIBindRoot root;
    // 0x040000B4
    DynamicExpression.Interpreter interpreter;
    // 0x040000B5
    System.Collections.Generic.List<Everlasting.UIBind.IUIDataCell> dataCells;
    // 0x060001CD  slot 65535  RVA 0x01F7BDD8
    public System.Type get_BindDataType();
    // 0x060001CE  slot 4  RVA 0x01F7BDF4
    public virtual void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x060001CF  slot 5  RVA 0x01F7C508
    public virtual void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x060001D0  slot 6  RVA 0x01F7C524
    public virtual void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x060001D1  slot 7  RVA 0x01F7C540
    public virtual void UnInit();
    // 0x060001D2  slot 65535  RVA 0x01F7BED4
    private void InitInterpreter(Everlasting.UIBind.IDataSet dataSet);
    // 0x060001D3  slot 65535  RVA 0x01F7C820
    private void OnValueChange(Everlasting.UIBind.UIDataCell cell, object arg2);
    // 0x060001D4  slot 65535  RVA 0x01F7C904
    public void .ctor();
    // 0x17000056
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000057
  public class UITransferBoolToColor : Everlasting.UIBind.BaseUITransfer<bool, UnityEngine.Color>
  {
    // 0x040000B9
    UnityEngine.Color colorFalse;
    // 0x040000BA
    UnityEngine.Color colorTrue;
    // 0x060001D8  slot 14  RVA 0x01F85E3C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x060001D9  slot 65535  RVA 0x01F85F74
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000058
  public class UITransferBoolToFloat : Everlasting.UIBind.BaseUITransfer<bool, float>
  {
    // 0x040000BB
    float floatFalse;
    // 0x040000BC
    float floatTrue;
    // 0x060001DA  slot 14  RVA 0x01F85FE0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x060001DB  slot 65535  RVA 0x01F860F0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000059
  public class UITransferBoolToInt : Everlasting.UIBind.BaseUITransfer<bool, int>
  {
    // 0x040000BD
    int intFalse;
    // 0x040000BE
    int intTrue;
    // 0x060001DC  slot 14  RVA 0x01F8613C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x060001DD  slot 65535  RVA 0x01F8624C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200005A
  public class UITransferBoolToString : Everlasting.UIBind.BaseUITransfer<bool, string>
  {
    // 0x040000BF
    string stringFalse;
    // 0x040000C0
    string stringTrue;
    // 0x060001DE  slot 14  RVA 0x01F86298
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x060001DF  slot 65535  RVA 0x01F86374
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200005B
  public class UITransferBoolToVector2 : Everlasting.UIBind.BaseUITransfer<bool, UnityEngine.Vector2>
  {
    // 0x040000C1
    UnityEngine.Vector2 vectorFalse;
    // 0x040000C2
    UnityEngine.Vector2 vectorTrue;
    // 0x060001E0  slot 14  RVA 0x01F863C0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x060001E1  slot 65535  RVA 0x01F864E0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200005C
  public class UITransferBoolToVector3 : Everlasting.UIBind.BaseUITransfer<bool, UnityEngine.Vector3>
  {
    // 0x040000C3
    UnityEngine.Vector3 vectorFalse;
    // 0x040000C4
    UnityEngine.Vector3 vectorTrue;
    // 0x060001E2  slot 14  RVA 0x01F8652C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x060001E3  slot 65535  RVA 0x01F86660
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200005D
  public class UITransferFloatInverseLerp : Everlasting.UIBind.BaseUITransfer<float, float>
  {
    // 0x040000C5
    float lerpMin;
    // 0x040000C6
    float lerpMax;
    // 0x060001E4  slot 14  RVA 0x01F866AC
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float> cell, float value);
    // 0x060001E5  slot 65535  RVA 0x01F867C0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200005E
  public class UITransferFloatLerp : Everlasting.UIBind.BaseUITransfer<float, float>
  {
    // 0x040000C7
    float lerpMin;
    // 0x040000C8
    float lerpMax;
    // 0x060001E6  slot 14  RVA 0x01F8680C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float> cell, float value);
    // 0x060001E7  slot 65535  RVA 0x01F86920
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200005F
  public class UITransferIntToColor : Everlasting.UIBind.BaseUITransfer<int, UnityEngine.Color>
  {
    // 0x040000C9
    UnityEngine.Color[] colors;
    // 0x040000CA
    bool isOutRangeError;
    // 0x060001E8  slot 14  RVA 0x01F8696C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060001E9  slot 65535  RVA 0x01F86A9C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000060
  public class UITransferIntToFloat : Everlasting.UIBind.BaseUITransfer<int, float>
  {
    // 0x040000CB
    float[] floatNums;
    // 0x040000CC
    bool isOutRangeError;
    // 0x060001EA  slot 14  RVA 0x01F86AF0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060001EB  slot 65535  RVA 0x01F86C18
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000061
  public class UITransferIntToInt : Everlasting.UIBind.BaseUITransfer<int, int>
  {
    // 0x040000CD
    int[] intnums;
    // 0x040000CE
    bool isOutRangeError;
    // 0x060001EC  slot 14  RVA 0x01F86C6C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060001ED  slot 65535  RVA 0x01F86D94
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000062
  public class UITransferIntToString : Everlasting.UIBind.BaseUITransfer<int, string>
  {
    // 0x040000CF
    string[] strings;
    // 0x040000D0
    bool isOutRangeError;
    // 0x060001EE  slot 14  RVA 0x01F86DE8
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060001EF  slot 65535  RVA 0x01F86EF4
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000063
  public class UITransferIntToVector2 : Everlasting.UIBind.BaseUITransfer<int, UnityEngine.Vector2>
  {
    // 0x040000D1
    UnityEngine.Vector2[] vectors;
    // 0x040000D2
    bool isOutRangeError;
    // 0x060001F0  slot 14  RVA 0x01F86F48
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060001F1  slot 65535  RVA 0x01F87070
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000064
  public class UITransferIntToVector3 : Everlasting.UIBind.BaseUITransfer<int, UnityEngine.Vector3>
  {
    // 0x040000D3
    UnityEngine.Vector3[] vectors;
    // 0x040000D4
    bool isOutRangeError;
    // 0x060001F2  slot 14  RVA 0x01F870C4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060001F3  slot 65535  RVA 0x01F87204
    public void .ctor();
  }
}

  // token 0x02000066
  public sealed struct RangePack
  {
    // 0x040000D6
    float maxFloat;
    // 0x040000D7
    float minValue;
    // 0x040000D8
    UnityEngine.Color targetColor;
  }

namespace Everlasting.UIBind
{
  // token 0x02000065
  public class UITransferRangeFloatToColor : Everlasting.UIBind.BaseUITransfer<float, UnityEngine.Color>
  {
    // 0x040000D5
    RangePack[] _colors;
    // 0x060001F4  slot 14  RVA 0x01F87258
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float> cell, float value);
    // 0x060001F5  slot 65535  RVA 0x01F873AC
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000067
  public class UIBindArray : Everlasting.UIBind.BaseUIBindArray
  {
    // 0x040000D9
    Everlasting.UIBind.UIBindArrayTemplate template;
    // 0x040000DA
    bool ForceReposition;
    // 0x040000DB
    UnityEngine.RectTransform rectTransform;
    // 0x040000DC
    System.Collections.Generic.List<UnityEngine.GameObject> bindItems;
    // 0x040000DD
    int poolMaximumRetainedCount;
    // 0x040000DE
    int defaultInstantiateCount;
    // 0x040000DF
    GameBase.ObjectPool.GameObjectPool gameObjectPool;
    // 0x060001F6  slot 4  RVA 0x028A99F0
    protected virtual void Init(Everlasting.UIBind.UIDataSet container);
    // 0x060001F7  slot 6  RVA 0x028A9C08
    public virtual void AdjustArrayLength(int length);
    // 0x060001F8  slot 7  RVA 0x028AA088
    public virtual void InsertAt(int index);
    // 0x060001F9  slot 8  RVA 0x028AA6C0
    public virtual void RemoveAt(int index);
    // 0x060001FA  slot 65535  RVA 0x028A9B50
    private UnityEngine.GameObject InstantiateGo();
    // 0x060001FB  slot 65535  RVA 0x028A9E74
    protected UnityEngine.GameObject CreateBindItemGo();
    // 0x060001FC  slot 65535  RVA 0x028A9ED4
    protected void RemoveGo(UnityEngine.GameObject go);
    // 0x060001FD  slot 65535  RVA 0x028AA2A4
    protected void ArrayIndexChange(UnityEngine.Transform trans, int index, UnityEngine.Transform rootTrans);
    // 0x060001FE  slot 65535  RVA 0x028AA900
    protected void UnInitUIBind(UnityEngine.Transform trans, UnityEngine.Transform rootTrans);
    // 0x060001FF  slot 65535  RVA 0x028AACE0
    public int GetIndexByObject(UnityEngine.GameObject obj);
    // 0x06000200  slot 10  RVA 0x028AADCC
    protected virtual void ResortPosition(int changeStart, int changeCount);
    // 0x06000201  slot 65535  RVA 0x028AAED8
    public void Resort();
    // 0x06000202  slot 9  RVA 0x028AAF34
    public virtual void IndexChange(System.Collections.Generic.Dictionary<int, int> indexChangeNewToOld);
    // 0x06000203  slot 65535  RVA 0x028AB1E8
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000068
  public class UIBindArrayConstant : Everlasting.UIBind.BaseUIBindArray
  {
    // 0x040000E0
    Everlasting.UIBind.UIBindArrayTemplate[] items;
    // 0x06000204  slot 4  RVA 0x028AB260
    protected virtual void Init(Everlasting.UIBind.UIDataSet container);
    // 0x06000205  slot 6  RVA 0x028AB354
    public virtual void AdjustArrayLength(int length);
    // 0x06000206  slot 7  RVA 0x028AB48C
    public virtual void InsertAt(int index);
    // 0x06000207  slot 8  RVA 0x028AB4CC
    public virtual void RemoveAt(int index);
    // 0x06000208  slot 9  RVA 0x028AB50C
    public virtual void IndexChange(System.Collections.Generic.Dictionary<int, int> indexChangeNewToOld);
    // 0x06000209  slot 65535  RVA 0x028AB54C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000069
  public class UIBindAudioSourcePlay : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.AudioSource>
  {
    // 0x0600020A  slot 13  RVA 0x028AB55C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.AudioSource> cell, bool value);
    // 0x0600020B  slot 65535  RVA 0x028AB620
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200006A
  public class UIBindCanvasGroupAlpha : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.CanvasGroup>
  {
    // 0x0600020C  slot 13  RVA 0x028AB718
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.CanvasGroup> cell, float value);
    // 0x0600020D  slot 65535  RVA 0x028AB778
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200006B
  public class UIBindCanvasGroupInteractable : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.CanvasGroup>
  {
    // 0x0600020E  slot 13  RVA 0x028AB7C4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.CanvasGroup> cell, bool value);
    // 0x0600020F  slot 65535  RVA 0x028AB824
    public void .ctor();
  }
}

  // token 0x0200006D
  public sealed struct SettingPack
  {
    // 0x040000E7
    bool interactable;
    // 0x040000E8
    bool blockRaycast;
    // 0x040000E9
    bool IgnoreParentGroups;
  }

  // token 0x0200006E
  private sealed struct <DelayApply>d__8
  {
    // 0x040000EA
    int <>1__state;
    // 0x040000EB
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040000EC
    float delay;
    // 0x040000ED
    System.Threading.CancellationToken token;
    // 0x040000EE
    Everlasting.UIBind.UIBindCanvasGroupInteraction <>4__this;
    // 0x040000EF
    UnityEngine.CanvasGroup target;
    // 0x040000F0
    SettingPack pack;
    // 0x040000F1
    Awaiter<bool> <>u__1;
    // 0x06000216  slot 4  RVA 0x01F8DAE4
    private virtual sealed void MoveNext();
    // 0x06000217  slot 5  RVA 0x01F8DFD0
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UIBind
{
  // token 0x0200006C
  public class UIBindCanvasGroupInteraction : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.CanvasGroup>
  {
    // 0x040000E1
    SettingPack _truePack;
    // 0x040000E2
    float _forwardDelay;
    // 0x040000E3
    SettingPack _falsePack;
    // 0x040000E4
    float _backwardDelay;
    // 0x040000E5
    Cysharp.Threading.Tasks.UniTask m_animTask;
    // 0x040000E6
    System.Threading.CancellationTokenSource m_tokenSource;
    // 0x06000210  slot 13  RVA 0x028AB870
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.CanvasGroup> cell, bool value);
    // 0x06000211  slot 65535  RVA 0x028ABAE8
    private Cysharp.Threading.Tasks.UniTask DelayApply(UnityEngine.CanvasGroup target, SettingPack pack, float delay, System.Threading.CancellationToken token);
    // 0x06000212  slot 65535  RVA 0x028AB9A0
    private void ApplyValue(UnityEngine.CanvasGroup target, SettingPack pack);
    // 0x06000213  slot 65535  RVA 0x028ABA04
    private void CancelDelay();
    // 0x06000214  slot 65535  RVA 0x028ABC8C
    private void OnDisable();
    // 0x06000215  slot 65535  RVA 0x028ABC90
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200006F
  public class UIBindComponentEnabled : Everlasting.UIBind.BaseUIBindData<bool>
  {
    // 0x040000F2
    UnityEngine.MonoBehaviour component;
    // 0x040000F3
    bool inverse;
    // 0x06000218  slot 13  RVA 0x028ABD44
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x06000219  slot 65535  RVA 0x028ABD78
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000070
  public class UIBindData : Everlasting.UIBind.BaseUIBindData
  {
    // 0x040000F4
    string BindFuncName;
    // 0x0600021A  slot 9  RVA 0x028ABDC4
    public virtual System.Type get_BindDataType();
    // 0x0600021B  slot 10  RVA 0x028ABDCC
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x0600021C  slot 11  RVA 0x028ABFD0
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x0600021D  slot 12  RVA 0x028AC0E0
    protected virtual Everlasting.UIBind.IUIDataCell CreateCellOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x0600021E  slot 13  RVA 0x028AC1F4
    protected virtual object GetBindParam();
    // 0x0600021F  slot 65535  RVA 0x028ABEF8
    private void GetValueComponentType(System.Reflection.MethodInfo methodInfo, System.Type valueType, System.Type componentType);
    // 0x06000220  slot 65535  RVA 0x028AC1FC
    public void .ctor();
    // 0x17000057
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000071
  public class UIBindDataWithParam : Everlasting.UIBind.UIBindData
  {
    // 0x040000F5
    Everlasting.UIBind.ParamVariant param;
    // 0x06000221  slot 13  RVA 0x028AC204
    protected virtual object GetBindParam();
    // 0x06000222  slot 65535  RVA 0x028AC21C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000072
  public class UIBindDropDownOptions : Everlasting.UIBind.BaseUIBindData<OptionData[], TMPro.TMP_Dropdown>
  {
    // 0x06000223  slot 13  RVA 0x01F7BC74
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<OptionData[], TMPro.TMP_Dropdown> cell, OptionData[] value);
    // 0x06000224  slot 65535  RVA 0x01F7BD40
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000073
  public interface IUIElementActiveStateInterceptor
  {
    // 0x06000225  slot 0  no body
    public virtual void set_ActiveStateOvertaker(System.Func<bool> value);
    // 0x06000226  slot 1  no body
    public virtual System.Action get_ActiveStateRestorer();
    // 0x17000058
    public void ActiveStateOvertaker { get; set; }
    // 0x17000059
    public T ActiveStateRestorer { get; set; }
  }
}

  // token 0x02000075
  private sealed class <>c__DisplayClass8_0
  {
    // 0x040000FA
    Everlasting.UIBind.UIDataCell<bool> cell;
    // 0x040000FB
    Everlasting.UIBind.UIBindGameObjectActive <>4__this;
    // 0x0600022B  slot 65535  RVA 0x01F7D080
    public void .ctor();
    // 0x0600022C  slot 65535  RVA 0x01F8E178
    internal void <BindFunction>b__0();
  }

namespace Everlasting.UIBind
{
  // token 0x02000074
  public class UIBindGameObjectActive : Everlasting.UIBind.BaseUIBindData<bool>
  {
    // 0x040000F6
    bool inverse;
    // 0x040000F7
    System.Func<bool> m_activeStateOvertaker;
    // 0x040000F8
    System.Action m_activeStateRestorer;
    // 0x040000F9
    bool m_activateState;
    // 0x06000227  slot 14  RVA 0x01F7CF24
    public virtual sealed void set_ActiveStateOvertaker(System.Func<bool> value);
    // 0x06000228  slot 15  RVA 0x01F7CF2C
    public virtual sealed System.Action get_ActiveStateRestorer();
    // 0x06000229  slot 13  RVA 0x01F7CF34
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool> cell, bool value);
    // 0x0600022A  slot 65535  RVA 0x01F7D088
    public void .ctor();
    // 0x1700005A
    public void ActiveStateOvertaker { get; set; }
    // 0x1700005B
    public T ActiveStateRestorer { get; set; }
  }
}

  // token 0x02000077
  public interface BooleanAlgebraNode
  {
    // 0x040000FF
    Token <Token>k__BackingField;
    // 0x06000230  slot 65535  RVA 0x01F88B2C
    protected Token get_Token();
    // 0x06000231  slot 65535  RVA 0x01F88AFC
    protected void .ctor(Token token);
    // 0x06000232  slot 4  no body
    public virtual bool Eval();
    // 0x1700005C
    public T Token { get; set; }
  }

  // token 0x02000078
  public interface UnaryNode : BooleanAlgebraNode
  {
    // 0x04000100
    BooleanAlgebraNode <TargetNode>k__BackingField;
    // 0x06000233  slot 65535  RVA 0x01F89870
    protected BooleanAlgebraNode get_TargetNode();
    // 0x06000234  slot 65535  RVA 0x01F891C8
    protected void .ctor(Token token, BooleanAlgebraNode targetNode);
    // 0x1700005D
    public T TargetNode { get; set; }
  }

  // token 0x02000079
  public interface BinaryNode : BooleanAlgebraNode
  {
    // 0x04000101
    BooleanAlgebraNode <LeftNode>k__BackingField;
    // 0x04000102
    BooleanAlgebraNode <RightNode>k__BackingField;
    // 0x06000235  slot 65535  RVA 0x01F88AEC
    protected BooleanAlgebraNode get_LeftNode();
    // 0x06000236  slot 65535  RVA 0x01F88AF4
    protected BooleanAlgebraNode get_RightNode();
    // 0x06000237  slot 65535  RVA 0x01F88A44
    protected void .ctor(Token token, BooleanAlgebraNode leftNode, BooleanAlgebraNode rightNode);
    // 0x1700005E
    public T LeftNode { get; set; }
    // 0x1700005F
    public T RightNode { get; set; }
  }

  // token 0x0200007A
  private class AndNode : BinaryNode
  {
    // 0x06000238  slot 65535  RVA 0x01F889F4
    public void .ctor(Token token, BooleanAlgebraNode leftNode, BooleanAlgebraNode rightNode);
    // 0x06000239  slot 4  RVA 0x01F88A94
    public virtual bool Eval();
  }

  // token 0x0200007B
  private class OrNode : BinaryNode
  {
    // 0x0600023A  slot 65535  RVA 0x01F8935C
    public void .ctor(Token token, BooleanAlgebraNode leftNode, BooleanAlgebraNode rightNode);
    // 0x0600023B  slot 4  RVA 0x01F893AC
    public virtual bool Eval();
  }

  // token 0x0200007C
  private class NotNode : UnaryNode
  {
    // 0x0600023C  slot 65535  RVA 0x01F89184
    public void .ctor(Token token, BooleanAlgebraNode targetNode);
    // 0x0600023D  slot 4  RVA 0x01F8920C
    public virtual bool Eval();
  }

  // token 0x0200007D
  private class NumNode : BooleanAlgebraNode
  {
    // 0x04000103
    System.Func<int> m_testValueGetter;
    // 0x0600023E  slot 65535  RVA 0x01F8923C
    public void .ctor(Token token, System.Func<int> testValueGetter);
    // 0x0600023F  slot 4  RVA 0x01F89280
    public virtual bool Eval();
  }

  // token 0x0200007E
  private class Lexer
  {
    // 0x04000104
    string m_text;
    // 0x04000105
    int m_pos;
    // 0x04000106
    char m_currentChar;
    // 0x06000240  slot 65535  RVA 0x01F88B38
    public void Init(string input);
    // 0x06000241  slot 65535  RVA 0x01F88B78
    private void Advance();
    // 0x06000242  slot 65535  RVA 0x01F88BCC
    private void SkipWhiteSpace();
    // 0x06000243  slot 65535  RVA 0x01F88C58
    private int Integer();
    // 0x06000244  slot 65535  RVA 0x01F88D98
    public Token GetNextToken();
    // 0x06000245  slot 65535  RVA 0x01F8917C
    public void .ctor();
  }

  // token 0x02000080
  public sealed enum TokenType
  {
    // 0x04000109
    int value__;
    // 0x0400010A
    TokenType None;
    // 0x0400010B
    TokenType LeftParenthesis;
    // 0x0400010C
    TokenType RightParenthesis;
    // 0x0400010D
    TokenType Or;
    // 0x0400010E
    TokenType Not;
    // 0x0400010F
    TokenType And;
    // 0x04000110
    TokenType Integer;
  }

  // token 0x0200007F
  public sealed struct Token
  {
    // 0x04000107
    TokenType tokenType;
    // 0x04000108
    DynamicExpression.StackObject value;
    // 0x06000246  slot 65535  RVA 0x01F89154
    public void .ctor(TokenType tt, DynamicExpression.StackObject v);
  }

  // token 0x02000081
  private class Parser
  {
    // 0x04000111
    Lexer m_lexer;
    // 0x04000112
    Token m_currentToken;
    // 0x04000113
    int testValue;
    // 0x06000247  slot 65535  RVA 0x01F89404
    public void .ctor(Lexer lexer);
    // 0x06000248  slot 65535  RVA 0x01F89430
    public void Init();
    // 0x06000249  slot 65535  RVA 0x01F8947C
    public BooleanAlgebraNode Parse();
    // 0x0600024A  slot 65535  RVA 0x01F89554
    private void Eat(TokenType tokenType);
    // 0x0600024B  slot 65535  RVA 0x01F895F0
    private BooleanAlgebraNode Factor();
    // 0x0600024C  slot 65535  RVA 0x01F89794
    private BooleanAlgebraNode Term();
    // 0x0600024D  slot 65535  RVA 0x01F89480
    private BooleanAlgebraNode Expr();
    // 0x0600024E  slot 65535  RVA 0x01F89868
    private int <Factor>b__7_0();
  }

namespace Everlasting.UIBind
{
  // token 0x02000076
  public sealed interface BooleanAlgebraUtil
  {
    // 0x040000FC
    Lexer s_lexer;
    // 0x040000FD
    Parser s_parser;
    // 0x040000FE
    System.Text.StringBuilder StringBuilder;
    // 0x0600022D  slot 65535  RVA 0x028985B0
    public static BooleanAlgebraNode Parse(string input);
    // 0x0600022E  slot 65535  RVA 0x02898750
    public static void UpdateTestValue(int value);
    // 0x0600022F  slot 65535  RVA 0x028987E8
    private static void .cctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000082
  public class UIBindGameObjectActiveBitWise : Everlasting.UIBind.BaseUIBindData<int>
  {
    // 0x04000114
    BooleanAlgebraNode m_booleanAlgebraNode;
    // 0x04000115
    string truthExpression;
    // 0x04000116
    bool inverse;
    // 0x0600024F  slot 13  RVA 0x01F7D0D4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x06000250  slot 65535  RVA 0x01F7D1D4
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000083
  public class UIBindGraphicColor : Everlasting.UIBind.BaseUIBindData<UnityEngine.Color, UnityEngine.UI.Graphic>
  {
    // 0x06000251  slot 13  RVA 0x01F7D300
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Color, UnityEngine.UI.Graphic> cell, UnityEngine.Color value);
    // 0x06000252  slot 65535  RVA 0x01F7D388
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000084
  public class UIBindGraphicColorByBool : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.UI.Graphic>
  {
    // 0x04000117
    UnityEngine.Color trueColor;
    // 0x04000118
    UnityEngine.Color falseColor;
    // 0x06000253  slot 13  RVA 0x01F7D3D4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.Graphic> cell, bool value);
    // 0x06000254  slot 65535  RVA 0x01F7D478
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000085
  public class UIBindGraphicColorByIndex : Everlasting.UIBind.BaseUIBindData<int, UnityEngine.UI.Graphic>
  {
    // 0x04000119
    UnityEngine.Color[] colors;
    // 0x06000255  slot 13  RVA 0x01F7D4C4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int, UnityEngine.UI.Graphic> cell, int index);
    // 0x06000256  slot 65535  RVA 0x01F7D578
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000086
  public class UIBindGraphicMaskable : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.UI.MaskableGraphic>
  {
    // 0x0400011A
    bool inverse;
    // 0x06000257  slot 13  RVA 0x01F7D5C4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.MaskableGraphic> cell, bool value);
    // 0x06000258  slot 65535  RVA 0x01F7D638
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000087
  public class UIBindGraphicRaycastTarget : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.UI.Graphic>
  {
    // 0x0400011B
    bool inverse;
    // 0x06000259  slot 13  RVA 0x01F7D684
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.Graphic> cell, bool value);
    // 0x0600025A  slot 65535  RVA 0x01F7D700
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000088
  public class UIBindGridScrollRectDragClamp : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x0400011C
    uint eventId;
    // 0x0400011D
    int pageConstrainCount;
    // 0x0400011E
    UnityEngine.UI.ScrollRect sr;
    // 0x0400011F
    UnityEngine.RectTransform content;
    // 0x04000120
    UnityEngine.UI.GridLayoutGroup grid;
    // 0x04000121
    int index;
    // 0x04000122
    int clampIndex;
    // 0x04000123
    int count;
    // 0x04000124
    float interX;
    // 0x04000125
    float interY;
    // 0x04000126
    UnityEngine.Vector2 vec;
    // 0x0600025B  slot 9  RVA 0x01F7D74C
    protected virtual void OnRegister();
    // 0x0600025C  slot 10  RVA 0x01F7D89C
    protected virtual void OnUnregister();
    // 0x0600025D  slot 65535  RVA 0x01F7D960
    private void OnScrollValueChange(UnityEngine.Vector2 pos);
    // 0x0600025E  slot 65535  RVA 0x01F7DA70
    private int IndexClamp(float value);
    // 0x0600025F  slot 65535  RVA 0x01F7DA7C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000089
  public class UIBindHorizontalLayoutGroupSpacing : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.UI.HorizontalLayoutGroup>
  {
    // 0x06000260  slot 13  RVA 0x01F7DA8C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.UI.HorizontalLayoutGroup> cell, float value);
    // 0x06000261  slot 65535  RVA 0x01F7DAEC
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200008A
  public class UIBindImageFillAmount : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.UI.Image>
  {
    // 0x06000262  slot 13  RVA 0x01F7DB38
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.UI.Image> cell, float value);
    // 0x06000263  slot 65535  RVA 0x01F7DB98
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200008B
  public class UIBindImageSprite : Everlasting.UIBind.BaseUIBindData<UnityEngine.Sprite, UnityEngine.UI.Image>
  {
    // 0x04000127
    bool setNativeSize;
    // 0x06000264  slot 13  RVA 0x01F7DBE4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Sprite, UnityEngine.UI.Image> cell, UnityEngine.Sprite value);
    // 0x06000265  slot 65535  RVA 0x01F7DC78
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200008C
  public class UIBindImageSpriteByBool : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.UI.Image>
  {
    // 0x04000128
    UnityEngine.Sprite _trueValueSprite;
    // 0x04000129
    UnityEngine.Sprite _falseValueSprite;
    // 0x0400012A
    bool _setNativeSize;
    // 0x06000266  slot 13  RVA 0x01F7DCCC
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.Image> cell, bool value);
    // 0x06000267  slot 65535  RVA 0x01F7DD70
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200008D
  public class UIBindImageSpriteByIndex : Everlasting.UIBind.BaseUIBindData<int, UnityEngine.UI.Image>
  {
    // 0x0400012B
    bool setNativeSize;
    // 0x0400012C
    UnityEngine.Sprite[] Sprites;
    // 0x06000268  slot 13  RVA 0x01F7DDBC
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int, UnityEngine.UI.Image> cell, int value);
    // 0x06000269  slot 65535  RVA 0x01F7DF48
    public void .ctor();
  }
}

  // token 0x02000090
  private sealed struct <<BindFunction>g__LoadSpriteAsync|0>d
  {
    // 0x04000134
    int <>1__state;
    // 0x04000135
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x04000136
    <>c__DisplayClass5_0 <>4__this;
    // 0x04000137
    string spriteName;
    // 0x04000138
    Awaiter<UnityEngine.Sprite> <>u__1;
    // 0x0600026F  slot 4  RVA 0x01F90994
    private virtual sealed void MoveNext();
    // 0x06000270  slot 5  RVA 0x01F910B8
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200008F
  private sealed class <>c__DisplayClass5_0
  {
    // 0x04000132
    Everlasting.UIBind.UIBindImageSpriteByName <>4__this;
    // 0x04000133
    Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell;
    // 0x0600026D  slot 65535  RVA 0x01F7E194
    public void .ctor();
    // 0x0600026E  slot 65535  RVA 0x01F7E19C
    internal Cysharp.Threading.Tasks.UniTaskVoid <BindFunction>g__LoadSpriteAsync|0(string spriteName);
  }

namespace Everlasting.UIBind
{
  // token 0x0200008E
  public class UIBindImageSpriteByName : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.Image>
  {
    // 0x0400012D
    bool isSync;
    // 0x0400012E
    UnityEngine.Sprite m_sprite;
    // 0x0400012F
    string m_spriteName;
    // 0x04000130
    bool setNativeSize;
    // 0x04000131
    string spriteDirectoryPath;
    // 0x0600026A  slot 13  RVA 0x01F7DFC0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell, string value);
    // 0x0600026B  slot 7  RVA 0x01F7E230
    public virtual void UnInit();
    // 0x0600026C  slot 65535  RVA 0x01F7E2B8
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000091
  public class UIBindInputField : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.InputField>
  {
    // 0x04000139
    Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.InputField> cellStore;
    // 0x06000271  slot 13  RVA 0x01F7E310
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.InputField> cell, string value);
    // 0x06000272  slot 65535  RVA 0x01F7E428
    private void OnInputChange(string inputValue);
    // 0x06000273  slot 7  RVA 0x01F7E504
    public virtual void UnInit();
    // 0x06000274  slot 65535  RVA 0x01F7E5F0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x02000092
  public class UIBindInputFieldTMP : Everlasting.UIBind.BaseUIBindData<string, TMPro.TMP_InputField>
  {
    // 0x0400013A
    Everlasting.UIBind.UIDataCell<string, TMPro.TMP_InputField> cellStore;
    // 0x06000275  slot 13  RVA 0x01F7E63C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, TMPro.TMP_InputField> cell, string value);
    // 0x06000276  slot 65535  RVA 0x01F7E754
    private void OnInputChange(string inputValue);
    // 0x06000277  slot 7  RVA 0x01F7E830
    public virtual void UnInit();
    // 0x06000278  slot 65535  RVA 0x01F7E91C
    public void .ctor();
  }
}

  // token 0x02000094
  private sealed struct <LoadPrefabTask>d__6
  {
    // 0x0400013F
    int <>1__state;
    // 0x04000140
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x04000141
    string path;
    // 0x04000142
    System.Threading.CancellationToken token;
    // 0x04000143
    Everlasting.UIBind.UIBindPartPrefab <>4__this;
    // 0x04000144
    Awaiter<UnityEngine.GameObject> <>u__1;
    // 0x0600027E  slot 4  RVA 0x01F8E1D8
    private virtual sealed void MoveNext();
    // 0x0600027F  slot 5  RVA 0x01F8E850
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UIBind
{
  // token 0x02000093
  public class UIBindPartPrefab : Everlasting.UIBind.BaseUIBindData<string>
  {
    // 0x0400013B
    bool _resetLocalPosition;
    // 0x0400013C
    UnityEngine.GameObject m_loadedObject;
    // 0x0400013D
    System.Threading.CancellationTokenSource m_loadTaskCancelSource;
    // 0x0400013E
    Cysharp.Threading.Tasks.UniTask m_loadTask;
    // 0x06000279  slot 7  RVA 0x01F7E968
    public virtual void UnInit();
    // 0x0600027A  slot 13  RVA 0x01F7EB34
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string> cell, string value);
    // 0x0600027B  slot 65535  RVA 0x01F7ED84
    private Cysharp.Threading.Tasks.UniTask LoadPrefabTask(string path, System.Threading.CancellationToken token);
    // 0x0600027C  slot 65535  RVA 0x01F7EAF0
    private void CancelLoading();
    // 0x0600027D  slot 65535  RVA 0x01F7EEFC
    public void .ctor();
  }
}

  // token 0x02000096
  private sealed struct <LoadImage>d__3
  {
    // 0x04000147
    int <>1__state;
    // 0x04000148
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x04000149
    string value;
    // 0x0400014A
    Everlasting.UIBind.UIBindPicture <>4__this;
    // 0x0400014B
    Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell;
    // 0x0400014C
    Awaiter<UnityEngine.Object> <>u__1;
    // 0x06000285  slot 4  RVA 0x01F8E85C
    private virtual sealed void MoveNext();
    // 0x06000286  slot 5  RVA 0x01F8EF24
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000097
  private sealed struct <LoadPicture>d__5
  {
    // 0x0400014D
    int <>1__state;
    // 0x0400014E
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x0400014F
    UnityEngine.UI.Image image;
    // 0x04000150
    string path;
    // 0x04000151
    bool setNativeSize;
    // 0x04000152
    Awaiter<UnityEngine.Object> <>u__1;
    // 0x06000287  slot 4  RVA 0x01F8EF30
    private virtual sealed void MoveNext();
    // 0x06000288  slot 5  RVA 0x01F8F558
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UIBind
{
  // token 0x02000095
  public class UIBindPicture : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.Image>
  {
    // 0x04000145
    bool setNativeSize;
    // 0x04000146
    UnityEngine.Sprite m_sprite;
    // 0x06000280  slot 13  RVA 0x01F7EF48
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell, string value);
    // 0x06000281  slot 65535  RVA 0x01F7F014
    private Cysharp.Threading.Tasks.UniTaskVoid LoadImage(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell, string value);
    // 0x06000282  slot 7  RVA 0x01F7F0A4
    public virtual void UnInit();
    // 0x06000283  slot 65535  RVA 0x01F7F12C
    public static Cysharp.Threading.Tasks.UniTask LoadPicture(UnityEngine.UI.Image image, string path, bool setNativeSize);
    // 0x06000284  slot 65535  RVA 0x01F7F2A8
    public void .ctor();
  }
}

  // token 0x02000099
  private sealed struct <LoadImage>d__4
  {
    // 0x04000156
    int <>1__state;
    // 0x04000157
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x04000158
    Everlasting.UIBind.UIBindPictureByName <>4__this;
    // 0x04000159
    string value;
    // 0x0400015A
    Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell;
    // 0x0400015B
    Awaiter<UnityEngine.Object> <>u__1;
    // 0x0600028E  slot 4  RVA 0x01F8F564
    private virtual sealed void MoveNext();
    // 0x0600028F  slot 5  RVA 0x01F8FC60
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UIBind
{
  // token 0x02000098
  public class UIBindPictureByName : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.Image>
  {
    // 0x04000153
    string folderPath;
    // 0x04000154
    bool setNativeSize;
    // 0x04000155
    UnityEngine.Sprite m_sprite;
    // 0x06000289  slot 13  RVA 0x01F7F2F4
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell, string value);
    // 0x0600028A  slot 65535  RVA 0x01F7F3C0
    private Cysharp.Threading.Tasks.UniTaskVoid LoadImage(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Image> cell, string value);
    // 0x0600028B  slot 7  RVA 0x01F7F454
    public virtual void UnInit();
    // 0x0600028C  slot 65535  RVA 0x01F7F4DC
    private void OnFolderPathChange();
    // 0x0600028D  slot 65535  RVA 0x01F7F4E0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200009A
  public class UIBindRectTransformAnchoredPosition : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector2, UnityEngine.RectTransform>
  {
    // 0x06000290  slot 13  RVA 0x01F7F750
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector2, UnityEngine.RectTransform> cell, UnityEngine.Vector2 value);
    // 0x06000291  slot 65535  RVA 0x01F7F7B8
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200009B
  public class UIBindRectTransformAnchoredType : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector2, UnityEngine.RectTransform>
  {
    // 0x06000292  slot 13  RVA 0x01F7F97C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector2, UnityEngine.RectTransform> cell, UnityEngine.Vector2 value);
    // 0x06000293  slot 65535  RVA 0x01F7F9FC
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200009C
  public class UIBindRectTransformWidth : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.RectTransform>
  {
    // 0x06000294  slot 13  RVA 0x01F7FA48
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.RectTransform> cell, float value);
    // 0x06000295  slot 65535  RVA 0x01F7FAB8
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200009D
  public class UIBindRectTransfromRotation : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector3, UnityEngine.RectTransform>
  {
    // 0x0400015C
    bool isLocal;
    // 0x06000296  slot 13  RVA 0x01F7FB04
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector3, UnityEngine.RectTransform> cell, UnityEngine.Vector3 value);
    // 0x06000297  slot 65535  RVA 0x01F7FBB4
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200009E
  public class UIBindScrollRectAnchoredPosition : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector2, UnityEngine.UI.ScrollRect>
  {
    // 0x06000298  slot 13  RVA 0x01F81228
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector2, UnityEngine.UI.ScrollRect> cell, UnityEngine.Vector2 value);
    // 0x06000299  slot 65535  RVA 0x01F812B0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x0200009F
  public class UIBindScrollRectVerticalPercent : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.UI.ScrollRect>
  {
    // 0x0600029A  slot 13  RVA 0x01F812FC
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.UI.ScrollRect> cell, float value);
    // 0x0600029B  slot 65535  RVA 0x01F8135C
    public void .ctor();
  }
}

  // token 0x020000A1
  public sealed enum SelectionState
  {
    // 0x04000160
    int value__;
    // 0x04000161
    SelectionState Highlighted;
    // 0x04000162
    SelectionState Pressed;
    // 0x04000163
    SelectionState Selected;
    // 0x04000164
    SelectionState Disabled;
  }

  // token 0x020000A3
  private sealed struct <<BindFunction>g__SwitchSprite|0>d
  {
    // 0x04000168
    int <>1__state;
    // 0x04000169
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x0400016A
    <>c__DisplayClass4_0 <>4__this;
    // 0x0400016B
    Awaiter<UnityEngine.Sprite> <>u__1;
    // 0x060002A1  slot 4  RVA 0x01F910C4
    private virtual sealed void MoveNext();
    // 0x060002A2  slot 5  RVA 0x01F917CC
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x020000A2
  private sealed class <>c__DisplayClass4_0
  {
    // 0x04000165
    Everlasting.UIBind.UIBindSelectableSpriteByName <>4__this;
    // 0x04000166
    string value;
    // 0x04000167
    Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Button> cell;
    // 0x0600029F  slot 65535  RVA 0x01F8148C
    public void .ctor();
    // 0x060002A0  slot 65535  RVA 0x01F81494
    internal Cysharp.Threading.Tasks.UniTaskVoid <BindFunction>g__SwitchSprite|0();
  }

namespace Everlasting.UIBind
{
  // token 0x020000A0
  public class UIBindSelectableSpriteByName : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.Button>
  {
    // 0x0400015D
    UnityEngine.Sprite m_sprite;
    // 0x0400015E
    SelectionState State;
    // 0x0400015F
    string spriteDirectoryPath;
    // 0x0600029C  slot 13  RVA 0x01F813A8
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Button> cell, string value);
    // 0x0600029D  slot 65535  RVA 0x01F81510
    private void OnDestroy();
    // 0x0600029E  slot 65535  RVA 0x01F81584
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000A4
  public class UIBindSliderValue : Everlasting.UIBind.BaseUIBindData<float, UnityEngine.UI.Slider>
  {
    // 0x060002A3  slot 13  RVA 0x01F815D0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<float, UnityEngine.UI.Slider> cell, float value);
    // 0x060002A4  slot 65535  RVA 0x01F81638
    public void .ctor();
  }
}

  // token 0x020000A6
  private sealed class <>c__DisplayClass9_0
  {
    // 0x04000171
    Everlasting.UIBind.UIDataCell<int> cell;
    // 0x04000172
    Everlasting.UIBind.UIBindTabActive <>4__this;
    // 0x060002A9  slot 65535  RVA 0x01F81804
    public void .ctor();
    // 0x060002AA  slot 65535  RVA 0x01F8FC6C
    internal void <BindFunction>b__0();
  }

namespace Everlasting.UIBind
{
  // token 0x020000A5
  public class UIBindTabActive : Everlasting.UIBind.BaseUIBindData<int>
  {
    // 0x0400016C
    System.Func<bool> m_activeStateOvertaker;
    // 0x0400016D
    System.Action m_activeStateRestorer;
    // 0x0400016E
    bool m_cachedState;
    // 0x0400016F
    int tabIndex;
    // 0x04000170
    bool inverse;
    // 0x060002A5  slot 14  RVA 0x01F81684
    public virtual sealed void set_ActiveStateOvertaker(System.Func<bool> value);
    // 0x060002A6  slot 15  RVA 0x01F8168C
    public virtual sealed System.Action get_ActiveStateRestorer();
    // 0x060002A7  slot 13  RVA 0x01F81694
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060002A8  slot 65535  RVA 0x01F8180C
    public void .ctor();
    // 0x17000060
    public void ActiveStateOvertaker { get; set; }
    // 0x17000061
    public T ActiveStateRestorer { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000A7
  public class UIBindTabEnable : Everlasting.UIBind.BaseUIBindData<int>
  {
    // 0x04000173
    UnityEngine.MonoBehaviour _target;
    // 0x04000174
    int tabIndex;
    // 0x04000175
    bool inverse;
    // 0x060002AB  slot 13  RVA 0x01F81980
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int> cell, int value);
    // 0x060002AC  slot 65535  RVA 0x01F819BC
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000A8
  public interface IUIBindText
  {
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000A9
  public class UIBindText : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.Text>
  {
    // 0x060002AD  slot 13  RVA 0x01F81A08
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Text> cell, string value);
    // 0x060002AE  slot 65535  RVA 0x01F81A70
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000AA
  public class UIBindTextFontSize : Everlasting.UIBind.BaseUIBindData<int, UnityEngine.UI.Text>
  {
    // 0x060002AF  slot 13  RVA 0x01F81ABC
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int, UnityEngine.UI.Text> cell, int value);
    // 0x060002B0  slot 65535  RVA 0x01F81B1C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000AB
  public class UIBindTextForTMP : Everlasting.UIBind.BaseUIBindData<string, TMPro.TMP_Text>
  {
    // 0x060002B1  slot 13  RVA 0x01F81B68
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, TMPro.TMP_Text> cell, string value);
    // 0x060002B2  slot 65535  RVA 0x01F81BD0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000AC
  public class UIBindTextFormatted : Everlasting.UIBind.BaseUIBindData<string, UnityEngine.UI.Text>
  {
    // 0x04000176
    string format;
    // 0x060002B3  slot 13  RVA 0x01F81C1C
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<string, UnityEngine.UI.Text> cell, string value);
    // 0x060002B4  slot 65535  RVA 0x01F81C9C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000AD
  public class UIBindToggleValue : Everlasting.UIBind.BaseUIBindData<bool, UnityEngine.UI.Toggle>
  {
    // 0x04000177
    Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.Toggle> cellStore;
    // 0x060002B5  slot 13  RVA 0x01F81CE8
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<bool, UnityEngine.UI.Toggle> cell, bool value);
    // 0x060002B6  slot 65535  RVA 0x01F81E00
    private void OnValueChange(bool value);
    // 0x060002B7  slot 7  RVA 0x01F81F0C
    public virtual void UnInit();
    // 0x060002B8  slot 65535  RVA 0x01F81FF8
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000AE
  public class UIBindTransformPosition : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector3, UnityEngine.Transform>
  {
    // 0x060002B9  slot 13  RVA 0x01F821D0
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector3, UnityEngine.Transform> cell, UnityEngine.Vector3 value);
    // 0x060002BA  slot 65535  RVA 0x01F8221C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000AF
  public class UIBindTransformScale : Everlasting.UIBind.BaseUIBindData<UnityEngine.Vector3, UnityEngine.Transform>
  {
    // 0x060002BB  slot 13  RVA 0x01F82268
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<UnityEngine.Vector3, UnityEngine.Transform> cell, UnityEngine.Vector3 value);
    // 0x060002BC  slot 65535  RVA 0x01F822B4
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B0
  public class UIBindTransformSetSibling : Everlasting.UIBind.BaseUIBindData<int, UnityEngine.Transform>
  {
    // 0x060002BD  slot 13  RVA 0x01F82300
    protected virtual void BindFunction(Everlasting.UIBind.UIDataCell<int, UnityEngine.Transform> cell, int value);
    // 0x060002BE  slot 65535  RVA 0x01F82360
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B1
  public class UIBindVariable : UnityEngine.MonoBehaviour
  {
    // 0x04000178
    string BindDataName;
    // 0x04000179
    Everlasting.UIBind.ParamType Type;
    // 0x060002BF  slot 65535  RVA 0x01F826C0
    public System.Type GetBindType();
    // 0x060002C0  slot 65535  RVA 0x01F828C0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B2
  public class UIEventButtonClick : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x0400017A
    uint eventId;
    // 0x0400017B
    string soundEvent;
    // 0x0400017C
    UnityEngine.UI.Button button;
    // 0x060002C1  slot 9  RVA 0x01F8297C
    protected virtual void OnRegister();
    // 0x060002C2  slot 10  RVA 0x01F82A38
    protected virtual void OnUnregister();
    // 0x060002C3  slot 65535  RVA 0x01F82AD4
    private void OnButtonClick();
    // 0x060002C4  slot 65535  RVA 0x01F82B08
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B3
  public class UIEventButtonClickWithParam : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x0400017D
    uint eventId;
    // 0x0400017E
    string soundEvent;
    // 0x0400017F
    Everlasting.UIBind.ParamVariant param;
    // 0x04000180
    UnityEngine.UI.Button button;
    // 0x060002C5  slot 9  RVA 0x01F82B5C
    protected virtual void OnRegister();
    // 0x060002C6  slot 10  RVA 0x01F82C18
    protected virtual void OnUnregister();
    // 0x060002C7  slot 65535  RVA 0x01F82CB4
    private void OnButtonClick();
    // 0x060002C8  slot 65535  RVA 0x01F82D2C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B4
  public class UIEventDrag : Everlasting.UIBind.BaseUIEvent
  {
    // 0x04000181
    uint initializeEventId;
    // 0x04000182
    uint beginDragEventId;
    // 0x04000183
    uint dragEventId;
    // 0x04000184
    uint endDragEventId;
    // 0x04000185
    string beginDragSoundEvent;
    // 0x04000186
    string dragLoopSoundEvent;
    // 0x04000187
    string endDragSoundEvent;
    // 0x060002C9  slot 13  RVA 0x01F82D80
    public virtual void OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002CA  slot 14  RVA 0x01F82DE0
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002CB  slot 15  RVA 0x01F82E58
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002CC  slot 16  RVA 0x01F82EB8
    public virtual void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002CD  slot 65535  RVA 0x01F82F30
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B5
  public class UIEventDrop : Everlasting.UIBind.BaseUIEvent
  {
    // 0x04000188
    uint pointerEnterId;
    // 0x04000189
    uint pointerExitId;
    // 0x0400018A
    uint dropId;
    // 0x0400018B
    string pointerEnterSoundEvent;
    // 0x0400018C
    string pointerExitSoundEvent;
    // 0x0400018D
    string dropSoundEvent;
    // 0x060002CE  slot 9  RVA 0x01F82F38
    public virtual sealed void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002CF  slot 10  RVA 0x01F82FA4
    public virtual sealed void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002D0  slot 11  RVA 0x01F83010
    public virtual sealed void OnDrop(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002D1  slot 65535  RVA 0x01F8307C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B6
  public class UIEventDropDownChange : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x0400018E
    uint eventId;
    // 0x0400018F
    TMPro.TMP_Dropdown dropdown;
    // 0x060002D2  slot 9  RVA 0x01F83084
    protected virtual void OnRegister();
    // 0x060002D3  slot 65535  RVA 0x01F83168
    private void OnValueChange(int value);
    // 0x060002D4  slot 10  RVA 0x01F831C8
    protected virtual void OnUnregister();
    // 0x060002D5  slot 65535  RVA 0x01F8328C
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B7
  public class UIEventPointerClick : Everlasting.UIBind.BaseUIEvent
  {
    // 0x04000190
    uint eventId;
    // 0x04000191
    string soundEvent;
    // 0x060002D6  slot 9  RVA 0x01F83294
    public virtual sealed void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002D7  slot 65535  RVA 0x01F83320
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B8
  public sealed struct UIEventDataWithParams
  {
    // 0x04000192
    UnityEngine.EventSystems.PointerEventData pointEventData;
    // 0x04000193
    System.Collections.Generic.IReadOnlyList<object> paramList;
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000B9
  public class UIEventPointerClickWithParams : Everlasting.UIBind.BaseUIEvent
  {
    // 0x04000194
    uint _eventId;
    // 0x04000195
    string _soundEvent;
    // 0x04000196
    bool _useParamList;
    // 0x04000197
    Everlasting.UIBind.ParamVariant _param;
    // 0x04000198
    System.Collections.Generic.List<Everlasting.UIBind.ParamVariant> _paramVariantList;
    // 0x04000199
    System.Collections.Generic.List<object> m_paramList;
    // 0x060002D8  slot 9  RVA 0x01F83374
    public virtual sealed void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002D9  slot 65535  RVA 0x01F835B4
    public void .ctor();
  }
}

  // token 0x020000BB
  private sealed struct <LongPressTimer>d__14
  {
    // 0x040001A8
    int <>1__state;
    // 0x040001A9
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x040001AA
    Everlasting.UIBind.UIEventPointerEndingGamePress <>4__this;
    // 0x040001AB
    System.Threading.CancellationTokenSource <source>5__2;
    // 0x040001AC
    Awaiter <>u__1;
    // 0x060002DF  slot 4  RVA 0x01F8FCCC
    private virtual sealed void MoveNext();
    // 0x060002E0  slot 5  RVA 0x01F90278
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UIBind
{
  // token 0x020000BA
  public class UIEventPointerEndingGamePress : Everlasting.UIBind.BaseUIEvent
  {
    // 0x0400019A
    float longPressDelayTime;
    // 0x0400019B
    float extendDeltaY;
    // 0x0400019C
    float retractDeltaY;
    // 0x0400019D
    float _firstYPosition;
    // 0x0400019E
    bool _firstExtendTrigger;
    // 0x0400019F
    bool _firstRetractTrigger;
    // 0x040001A0
    uint longPressExtendEventId;
    // 0x040001A1
    uint longPressRetractEventId;
    // 0x040001A2
    string pointerDownSoundEvent;
    // 0x040001A3
    string pointerUpSoundEvent;
    // 0x040001A4
    string pointerLongPressSoundEvent;
    // 0x040001A5
    System.Threading.CancellationTokenSource _cancellationTokenSource;
    // 0x040001A6
    bool _longPressed;
    // 0x040001A7
    float _lastClickTime;
    // 0x060002DA  slot 65535  RVA 0x01F8368C
    private Cysharp.Threading.Tasks.UniTaskVoid LongPressTimer();
    // 0x060002DB  slot 11  RVA 0x01F83708
    public virtual sealed void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002DC  slot 9  RVA 0x01F837CC
    public virtual sealed void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002DD  slot 10  RVA 0x01F8382C
    public virtual sealed void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002DE  slot 65535  RVA 0x01F838CC
    public void .ctor();
  }
}

  // token 0x020000BD
  private sealed struct <LongPressTimer>d__17
  {
    // 0x040001BE
    int <>1__state;
    // 0x040001BF
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x040001C0
    Everlasting.UIBind.UIEventPointerFlexiblePress <>4__this;
    // 0x040001C1
    System.Threading.CancellationTokenSource <source>5__2;
    // 0x040001C2
    Awaiter <>u__1;
    // 0x060002E7  slot 4  RVA 0x01F90284
    private virtual sealed void MoveNext();
    // 0x060002E8  slot 5  RVA 0x01F90848
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UIBind
{
  // token 0x020000BC
  public class UIEventPointerFlexiblePress : Everlasting.UIBind.BaseUIEvent
  {
    // 0x040001AD
    bool enableLongPress;
    // 0x040001AE
    float longPressDelayTime;
    // 0x040001AF
    bool enableDoubleClick;
    // 0x040001B0
    float doubleClickLimitTime;
    // 0x040001B1
    uint pointerDownEventId;
    // 0x040001B2
    uint pointerUpEventId;
    // 0x040001B3
    uint pointerClickEventId;
    // 0x040001B4
    uint longPressEventId;
    // 0x040001B5
    uint doubleClickEventId;
    // 0x040001B6
    string pointerDownSoundEvent;
    // 0x040001B7
    string pointerUpSoundEvent;
    // 0x040001B8
    string pointerClickSoundEvent;
    // 0x040001B9
    string pointerLongPressSoundEvent;
    // 0x040001BA
    string pointerDoubleClickSoundEvent;
    // 0x040001BB
    System.Threading.CancellationTokenSource _cancellationTokenSource;
    // 0x040001BC
    bool _longPressed;
    // 0x040001BD
    float _lastClickTime;
    // 0x060002E1  slot 65535  RVA 0x01F838E8
    private Cysharp.Threading.Tasks.UniTaskVoid LongPressTimer();
    // 0x060002E2  slot 9  RVA 0x01F83964
    public virtual sealed void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002E3  slot 10  RVA 0x01F839F8
    public virtual sealed void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002E4  slot 11  RVA 0x01F83A94
    public virtual sealed void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002E5  slot 12  RVA 0x01F83B64
    public virtual sealed void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002E6  slot 65535  RVA 0x01F83B94
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000BE
  public class UIEventPointerPress : Everlasting.UIBind.BaseUIEvent
  {
    // 0x040001C3
    uint pointerDownEventId;
    // 0x040001C4
    uint pointerUpEventId;
    // 0x040001C5
    string pointerDownSoundEvent;
    // 0x040001C6
    string pointerUpSoundEvent;
    // 0x040001C7
    bool m_isDown;
    // 0x060002E9  slot 9  RVA 0x01F83BF8
    public virtual sealed void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002EA  slot 10  RVA 0x01F83C6C
    public virtual sealed void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002EB  slot 65535  RVA 0x01F83CDC
    private void OnDisable();
    // 0x060002EC  slot 65535  RVA 0x01F83CF0
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000BF
  public class UIEventTextInputChange : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x040001C8
    uint onValueChangeEventId;
    // 0x040001C9
    uint onEndEditEventId;
    // 0x040001CA
    UnityEngine.UI.InputField inputField;
    // 0x060002ED  slot 9  RVA 0x01F83F08
    protected virtual void OnRegister();
    // 0x060002EE  slot 10  RVA 0x01F84074
    protected virtual void OnUnregister();
    // 0x060002EF  slot 65535  RVA 0x01F841C0
    private void OnValueChanged(string text);
    // 0x060002F0  slot 65535  RVA 0x01F84220
    private void OnEndEdit(string text);
    // 0x060002F1  slot 65535  RVA 0x01F84280
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000C0
  public class UIEventToggleChange : Everlasting.UIBind.BaseUIEventWithRegister
  {
    // 0x040001CB
    uint eventId;
    // 0x040001CC
    UnityEngine.UI.Toggle toggle;
    // 0x060002F2  slot 9  RVA 0x01F84288
    protected virtual void OnRegister();
    // 0x060002F3  slot 65535  RVA 0x01F8436C
    private void OnValueChanged(bool value);
    // 0x060002F4  slot 10  RVA 0x01F843CC
    protected virtual void OnUnregister();
    // 0x060002F5  slot 65535  RVA 0x01F84490
    public void .ctor();
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000C1
  public class UIReferenceAssets : Everlasting.UIBind.BaseUIReference<UnityEngine.Object[]>
  {
    // 0x040001CD
    UnityEngine.Object[] assets;
    // 0x060002F6  slot 9  RVA 0x01F8595C
    public virtual System.Type get_BindDataType();
    // 0x060002F7  slot 10  RVA 0x01F85B3C
    protected virtual UnityEngine.Object[] GetRefObject();
    // 0x060002F8  slot 65535  RVA 0x01F85B44
    public void .ctor();
    // 0x17000062
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000C2
  public class UIReferenceComponent : Everlasting.UIBind.BaseUIReference<UnityEngine.Component>
  {
    // 0x040001CE
    UnityEngine.Component component;
    // 0x060002F9  slot 9  RVA 0x01F85B90
    public virtual System.Type get_BindDataType();
    // 0x060002FA  slot 10  RVA 0x01F85BAC
    protected virtual UnityEngine.Component GetRefObject();
    // 0x060002FB  slot 65535  RVA 0x01F85BB4
    public void .ctor();
    // 0x17000063
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UIBind
{
  // token 0x020000C3
  public class UIReferenceComponents : Everlasting.UIBind.BaseUIReference<UnityEngine.Component[]>
  {
    // 0x040001CF
    UnityEngine.Component[] components;
    // 0x060002FC  slot 9  RVA 0x01F85C00
    public virtual System.Type get_BindDataType();
    // 0x060002FD  slot 10  RVA 0x01F85DE0
    protected virtual UnityEngine.Component[] GetRefObject();
    // 0x060002FE  slot 65535  RVA 0x01F85DE8
    public void .ctor();
    // 0x17000064
    public T BindDataType { get; set; }
  }
}

  // token 0x020000C5
  public class Param
  {
    // 0x040001D2
    string animClipName;
    // 0x040001D3
    bool playBackward;
    // 0x040001D4
    bool fastForward;
    // 0x040001D5
    Param Normal;
    // 0x040001D6
    Param GoToStart;
    // 0x040001D7
    Param GoToEnd;
    // 0x06000301  slot 65535  RVA 0x01F90854
    public void .ctor(string animClipName, bool playBackward, bool fastForward);
    // 0x06000302  slot 65535  RVA 0x01F908A0
    private static void .cctor();
  }

namespace Everlasting.UIBind.Handler
{
  // token 0x020000C4
  public class UIHandlerPlayAnimation : Everlasting.UIBind.BaseUIHandler<Param>
  {
    // 0x040001D0
    bool _timeScaleIndependent;
    // 0x040001D1
    UnityEngine.Animation animationComponent;
    // 0x060002FF  slot 15  RVA 0x01F84B44
    protected virtual void ReceiveFunction(Everlasting.UIBind.UIDataCell<Param> cell, Param param);
    // 0x06000300  slot 65535  RVA 0x01F84DA0
    public void .ctor();
  }
}

namespace Everlasting.UIBind.Handler
{
  // token 0x020000C6
  public class UIHandlerPlayExistParticle : Everlasting.UIBind.BaseUIHandler
  {
    // 0x040001D8
    UnityEngine.ParticleSystem _particle;
    // 0x040001D9
    int _poolCapacity;
    // 0x040001DA
    System.Collections.Generic.Queue<UnityEngine.ParticleSystem> m_currentUsingObject;
    // 0x040001DB
    System.Collections.Generic.Queue<UnityEngine.ParticleSystem> m_availableUsedObject;
    // 0x06000303  slot 65535  RVA 0x01F84DEC
    private bool get_UsePool();
    // 0x06000304  slot 15  RVA 0x01F84DFC
    protected virtual void ReceiveFunction(Everlasting.UIBind.UIDataCell cell, object noUse);
    // 0x06000305  slot 65535  RVA 0x01F84EA0
    private bool TryGetAvailable(UnityEngine.ParticleSystem particle);
    // 0x06000306  slot 65535  RVA 0x01F85000
    private void Awake();
    // 0x06000307  slot 65535  RVA 0x01F85004
    private void RefreshPool();
    // 0x06000308  slot 65535  RVA 0x01F85428
    public void .ctor();
    // 0x17000065
    public T UsePool { get; set; }
  }
}

namespace Everlasting.UIBind.Handler
{
  // token 0x020000C7
  public class UIHandlerPlayTweener : Everlasting.UIBind.BaseUIHandler
  {
    // 0x040001DC
    Everlasting.DOTweenEx.DOTweener tweener;
    // 0x06000309  slot 15  RVA 0x01F854C0
    protected virtual void ReceiveFunction(Everlasting.UIBind.UIDataCell cell, object noUse);
    // 0x0600030A  slot 65535  RVA 0x01F854DC
    public void .ctor();
  }
}

  // token 0x020000C9
  protected sealed struct BlockInputScope
  {
    // 0x040001E7
    UnityEngine.GameObject blockInput;
    // 0x0600033B  slot 65535  RVA 0x01F88958
    public void .ctor(Everlasting.UI.Base.BasePanel panel);
    // 0x0600033C  slot 4  RVA 0x01F8898C
    public virtual sealed void Dispose();
  }

  // token 0x020000CA
  private class AsyncPanelEventHandler
  {
    // 0x040001E8
    System.Action<object> cancellationCallback;
    // 0x040001E9
    Everlasting.UI.Base.PanelEventFilterFunc action;
    // 0x040001EA
    Everlasting.UI.Base.BasePanel panel;
    // 0x040001EB
    uint id;
    // 0x040001EC
    System.Threading.CancellationToken cancellationToken;
    // 0x040001ED
    System.Threading.CancellationTokenRegistration registration;
    // 0x040001EE
    bool isDisposed;
    // 0x040001EF
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Everlasting.UI.Base.PanelEvent> core;
    // 0x0600033D  slot 65535  RVA 0x01F8813C
    public void .ctor(Everlasting.UI.Base.BasePanel panel, uint id, System.Threading.CancellationToken cancellationToken);
    // 0x0600033E  slot 65535  RVA 0x01F882D8
    public Cysharp.Threading.Tasks.UniTask<Everlasting.UI.Base.PanelEvent> OnPanelEventAsync();
    // 0x0600033F  slot 65535  RVA 0x01F883F4
    private bool OnPanelEvent(Everlasting.UI.Base.PanelEvent panelEvent);
    // 0x06000340  slot 65535  RVA 0x01F88488
    private static void CancellationCallback(object state);
    // 0x06000341  slot 9  RVA 0x01F8850C
    public virtual sealed void Dispose();
    // 0x06000342  slot 7  RVA 0x01F885E0
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x06000343  slot 4  RVA 0x01F88684
    private virtual sealed Everlasting.UI.Base.PanelEvent Cysharp.Threading.Tasks.IUniTaskSource<Everlasting.UI.Base.PanelEvent>.GetResult(short token);
    // 0x06000344  slot 5  RVA 0x01F88744
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token);
    // 0x06000345  slot 8  RVA 0x01F887A0
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus();
    // 0x06000346  slot 6  RVA 0x01F88840
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000347  slot 65535  RVA 0x01F888B4
    private static void .cctor();
  }

  // token 0x020000CB
  private sealed struct <OnPanelEvent>d__64
  {
    // 0x040001F0
    int <>1__state;
    // 0x040001F1
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<Everlasting.UI.Base.PanelEvent> <>t__builder;
    // 0x040001F2
    Everlasting.UI.Base.BasePanel <>4__this;
    // 0x040001F3
    System.Threading.CancellationToken token;
    // 0x040001F4
    uint id;
    // 0x040001F5
    System.Threading.CancellationTokenSource <linkedCts>5__2;
    // 0x040001F6
    Awaiter<Everlasting.UI.Base.PanelEvent> <>u__1;
    // 0x06000348  slot 4  RVA 0x01F87A0C
    private virtual sealed void MoveNext();
    // 0x06000349  slot 5  RVA 0x01F88398
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UI.Base
{
  // token 0x020000C8
  public interface BasePanel : UnityEngine.MonoBehaviour
  {
    // 0x040001DD
    Everlasting.UI.Base.PanelEventCollection panelEventListener;
    // 0x040001DE
    System.Collections.Generic.Dictionary<int, Everlasting.Events.IEventListenerHandle> eventsListener;
    // 0x040001DF
    IMessageCollection m_messageCollection;
    // 0x040001E0
    Everlasting.UIBind.UIBindRoot <BindRoot>k__BackingField;
    // 0x040001E1
    System.Action<Everlasting.UI.Base.PanelEvent> PanelEventListener;
    // 0x040001E2
    Everlasting.UIBind.DataEventSet dataEventSet;
    // 0x040001E3
    System.Action OnUnloadEvent;
    // 0x040001E4
    Everlasting.UI.Base.PanelEventFilterFunc[] panelEventFilters;
    // 0x040001E5
    System.Collections.Generic.HashSet<System.WeakReference<Everlasting.Base.ICancelableTask>> panelTasks;
    // 0x040001E6
    System.Threading.CancellationTokenSource onDestroyCancellationTokenSource;
    // 0x0600030B  slot 65535  RVA 0x028949A4
    public Everlasting.UIBind.UIBindRoot get_BindRoot();
    // 0x0600030C  slot 65535  RVA 0x028949AC
    private void set_BindRoot(Everlasting.UIBind.UIBindRoot value);
    // 0x0600030D  slot 65535  RVA 0x028949B4
    public Everlasting.UIBind.UIDataSet get_DataSet();
    // 0x0600030E  slot 65535  RVA 0x028949D0
    public void add_PanelEventListener(System.Action<Everlasting.UI.Base.PanelEvent> value);
    // 0x0600030F  slot 65535  RVA 0x02894A70
    public void remove_PanelEventListener(System.Action<Everlasting.UI.Base.PanelEvent> value);
    // 0x06000310  slot 9  no body
    public virtual System.Type get_ViewType();
    // 0x06000311  slot 10  no body
    protected virtual Everlasting.UIBind.UIBindRoot InitBindRoot();
    // 0x06000312  slot 11  RVA 0x02894B10
    protected virtual void RegisterEvents();
    // 0x06000313  slot 12  RVA 0x02894B14
    protected virtual Everlasting.UI.Base.PanelEventCollection get_PanelEvents();
    // 0x06000314  slot 13  RVA 0x02894B1C
    protected virtual IMessageCollection get_MessageCollection();
    // 0x06000315  slot 65535  RVA 0x02894B24
    protected Everlasting.UIBind.DataEventSet get_DataEventSet();
    // 0x06000316  slot 14  RVA 0x02894C00
    protected virtual void OnLoad();
    // 0x06000317  slot 65535  RVA 0x02894D8C
    private void add_OnUnloadEvent(System.Action value);
    // 0x06000318  slot 65535  RVA 0x02894E2C
    private void remove_OnUnloadEvent(System.Action value);
    // 0x06000319  slot 15  RVA 0x02894ECC
    protected virtual void OnUnload();
    // 0x0600031A  slot 4  RVA 0x02895490
    private virtual sealed void Everlasting.UI.Base.IFragment.Load();
    // 0x0600031B  slot 5  RVA 0x028954A0
    private virtual sealed void Everlasting.UI.Base.IFragment.Unload();
    // 0x0600031C  slot 6  RVA 0x028954B0
    private virtual sealed Everlasting.UIBind.UIDataSet Everlasting.UI.Base.IFragment.get_DataSet();
    // 0x0600031D  slot 7  RVA 0x028954CC
    private virtual sealed UnityEngine.GameObject Everlasting.UI.Base.IFragment.get_GameObject();
    // 0x0600031E  slot 65535  RVA 0x02894C54
    internal void RegisterPanelEvents();
    // 0x0600031F  slot 65535  RVA 0x028950E4
    internal void UnRegisterPanelEvents();
    // 0x06000320  slot 65535  RVA 0x028954D4
    protected void AddPanelEventListener(uint id, Everlasting.UI.Base.PanelEventFunc action);
    // 0x06000321  slot 65535  no body
    protected void AddPanelEventListener(TEnum eid, Everlasting.UI.Base.PanelEventFunc action);
    // 0x06000322  slot 65535  RVA 0x0289557C
    protected void RemovePanelEventListener(uint id);
    // 0x06000323  slot 65535  no body
    protected void RemovePanelEventListener(TEnum eid);
    // 0x06000324  slot 65535  RVA 0x028955E0
    protected void AddPanelEventFilter(Everlasting.UI.Base.PanelEventFilterFunc func);
    // 0x06000325  slot 65535  RVA 0x02895644
    protected void RemovePanelEventFilter(Everlasting.UI.Base.PanelEventFilterFunc func);
    // 0x06000326  slot 8  RVA 0x028956AC
    private virtual sealed void Everlasting.UI.Base.IPanelEventInvoker.InvokePanelEvent(Everlasting.UI.Base.PanelEvent panelEvent);
    // 0x06000327  slot 65535  RVA 0x02895C50
    protected void AddEventListener(int id, System.Action<object> action);
    // 0x06000328  slot 65535  no body
    protected void AddEventListener(TId eid, System.Action<object> action);
    // 0x06000329  slot 65535  no body
    protected void AddEventListener(int id, System.Action<TParam> action);
    // 0x0600032A  slot 65535  no body
    protected void AddEventListener(TId eid, System.Action<TParam> action);
    // 0x0600032B  slot 65535  RVA 0x02895ECC
    protected void RemoveEventListener(int id);
    // 0x0600032C  slot 65535  RVA 0x02895FA0
    protected BlockInputScope BlockInput();
    // 0x0600032D  slot 65535  RVA 0x02895FD0
    private UnityEngine.GameObject AddBlockInput();
    // 0x0600032E  slot 65535  RVA 0x028960C0
    private void InitPanelTasks();
    // 0x0600032F  slot 65535  RVA 0x02896190
    private void InitOnDestroyCancellationTokenSource();
    // 0x06000330  slot 65535  RVA 0x0289624C
    private void OnPanelDestroy_Task();
    // 0x06000331  slot 65535  RVA 0x02896424
    private void OnPanelDestroy_Cancel();
    // 0x06000332  slot 65535  RVA 0x02896468
    protected Everlasting.Base.CancelableTask NewTask(System.Func<System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000333  slot 65535  no body
    protected Everlasting.Base.CancelableTask<T1> NewTask(System.Func<System.Threading.CancellationToken, T1, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000334  slot 65535  no body
    protected Everlasting.Base.CancelableTask<T1, T2> NewTask(System.Func<System.Threading.CancellationToken, T1, T2, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000335  slot 65535  no body
    protected Everlasting.Base.CancelableTask<T1, T2, T3> NewTask(System.Func<System.Threading.CancellationToken, T1, T2, T3, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000336  slot 65535  RVA 0x02896578
    protected Cysharp.Threading.Tasks.UniTask<Everlasting.UI.Base.PanelEvent> OnPanelEvent(uint id);
    // 0x06000337  slot 65535  no body
    protected Cysharp.Threading.Tasks.UniTask<Everlasting.UI.Base.PanelEvent> OnPanelEvent(TEnum eid);
    // 0x06000338  slot 65535  RVA 0x02896644
    protected Cysharp.Threading.Tasks.UniTask<Everlasting.UI.Base.PanelEvent> OnPanelEvent(uint id, System.Threading.CancellationToken token);
    // 0x06000339  slot 65535  no body
    protected Cysharp.Threading.Tasks.UniTask<Everlasting.UI.Base.PanelEvent> OnPanelEvent(TEnum eid, System.Threading.CancellationToken token);
    // 0x0600033A  slot 65535  RVA 0x02896728
    protected void .ctor();
    // 0x17000066
    public T BindRoot { get; set; }
    // 0x17000067
    public T DataSet { get; set; }
    // 0x17000068
    public T ViewType { get; set; }
    // 0x17000069
    public T PanelEvents { get; set; }
    // 0x1700006A
    public T MessageCollection { get; set; }
    // 0x1700006B
    public T DataEventSet { get; set; }
    // 0x1700006C
    public FieldType Everlasting.UI.Base.IFragment.DataSet { get; set; }
    // 0x1700006D
    public FieldType Everlasting.UI.Base.IFragment.GameObject { get; set; }
    // 0x14000002
    public event System.Action<Everlasting.UI.Base.PanelEvent> PanelEventListener;
    // 0x14000003
    public event System.Action OnUnloadEvent;
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000CC
  public interface IFragment
  {
    // 0x0600034A  slot 0  no body
    public virtual void Load();
    // 0x0600034B  slot 1  no body
    public virtual void Unload();
    // 0x0600034C  slot 2  no body
    public virtual Everlasting.UIBind.UIDataSet get_DataSet();
    // 0x0600034D  slot 3  no body
    public virtual UnityEngine.GameObject get_GameObject();
    // 0x1700006E
    public T DataSet { get; set; }
    // 0x1700006F
    public T GameObject { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000CD
  public interface Fragment : Everlasting.UI.Base.BasePanel
  {
    // 0x040001F7
    string refName;
    // 0x0600034E  slot 16  no body
    public virtual System.Type get_BindDataType();
    // 0x0600034F  slot 65535  RVA 0x02897590
    public void InitOnArray(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindArray array, int index);
    // 0x06000350  slot 65535  RVA 0x0289B15C
    public void InitOnRoot(Everlasting.UIBind.UIBindRoot root);
    // 0x06000351  slot 65535  RVA 0x02897F68
    public void InitOnGroup(Everlasting.UIBind.UIBindRoot root, Everlasting.UIBind.BaseUIBindGroup group, int arrayIndex);
    // 0x06000352  slot 65535  RVA 0x0289B184
    protected void .ctor();
    // 0x17000070
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000CE
  public interface Fragment`2 : Everlasting.UI.Base.Fragment
  {
    // 0x040001F8
    Everlasting.UIBind.UIBindRoot<TDataSet, TView> <BindRoot>k__BackingField;
    // 0x06000353  slot 65535  no body
    public Everlasting.UIBind.UIBindRoot<TDataSet, TView> get_BindRoot();
    // 0x06000354  slot 65535  no body
    private void set_BindRoot(Everlasting.UIBind.UIBindRoot<TDataSet, TView> value);
    // 0x06000355  slot 65535  no body
    public TDataSet get_DataSet();
    // 0x06000356  slot 9  no body
    public virtual System.Type get_ViewType();
    // 0x06000357  slot 16  no body
    public virtual System.Type get_BindDataType();
    // 0x06000358  slot 10  no body
    protected virtual sealed Everlasting.UIBind.UIBindRoot InitBindRoot();
    // 0x06000359  slot 65535  no body
    protected void .ctor();
    // 0x17000071
    public T BindRoot { get; set; }
    // 0x17000072
    public T DataSet { get; set; }
    // 0x17000073
    public T ViewType { get; set; }
    // 0x17000074
    public T BindDataType { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000CF
  public interface IPanel
  {
    // 0x0600035A  slot 0  no body
    public virtual void Show(object param);
    // 0x0600035B  slot 1  no body
    public virtual void Close();
    // 0x0600035C  slot 2  no body
    public virtual bool get_IsShow();
    // 0x0600035D  slot 3  no body
    public virtual void set_IsShow(bool value);
    // 0x0600035E  slot 4  no body
    public virtual int get_PanelId();
    // 0x0600035F  slot 5  no body
    public virtual Everlasting.UI.Base.PanelType get_PanelType();
    // 0x06000360  slot 6  no body
    public virtual Everlasting.UI.Base.PanelLifespan get_PanelLifespan();
    // 0x06000361  slot 7  no body
    public virtual Everlasting.UI.Base.PanelConfig get_PanelConfig();
    // 0x06000362  slot 8  no body
    public virtual void set_PanelConfig(Everlasting.UI.Base.PanelConfig value);
    // 0x17000075
    public T IsShow { get; set; }
    // 0x17000076
    public T PanelId { get; set; }
    // 0x17000077
    public T PanelType { get; set; }
    // 0x17000078
    public T PanelLifespan { get; set; }
    // 0x17000079
    public T PanelConfig { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D0
  public interface Panel : Everlasting.UI.Base.BasePanel
  {
    // 0x040001F9
    Everlasting.UI.Base.PanelConfig <PanelConfig>k__BackingField;
    // 0x040001FA
    bool <IsShow>k__BackingField;
    // 0x06000363  slot 65535  RVA 0x0289EA14
    public string get_Name();
    // 0x06000364  slot 23  RVA 0x0289EA38
    public virtual sealed Everlasting.UI.Base.PanelConfig get_PanelConfig();
    // 0x06000365  slot 24  RVA 0x0289EA40
    public virtual sealed void set_PanelConfig(Everlasting.UI.Base.PanelConfig value);
    // 0x06000366  slot 18  RVA 0x0289EA48
    public virtual sealed bool get_IsShow();
    // 0x06000367  slot 19  RVA 0x0289EA50
    public virtual sealed void set_IsShow(bool value);
    // 0x06000368  slot 16  RVA 0x0289EA5C
    private virtual sealed void Everlasting.UI.Base.IPanel.Show(object param);
    // 0x06000369  slot 17  RVA 0x0289EAD8
    private virtual sealed void Everlasting.UI.Base.IPanel.Close();
    // 0x0600036A  slot 20  RVA 0x0289EB38
    private virtual sealed int Everlasting.UI.Base.IPanel.get_PanelId();
    // 0x0600036B  slot 21  RVA 0x0289EB54
    private virtual sealed Everlasting.UI.Base.PanelType Everlasting.UI.Base.IPanel.get_PanelType();
    // 0x0600036C  slot 22  RVA 0x0289EB70
    private virtual sealed Everlasting.UI.Base.PanelLifespan Everlasting.UI.Base.IPanel.get_PanelLifespan();
    // 0x0600036D  slot 65535  RVA 0x0289EB8C
    private void Awake();
    // 0x0600036E  slot 25  RVA 0x0289EB9C
    protected virtual void OnAwake();
    // 0x0600036F  slot 26  RVA 0x0289EBA0
    protected virtual void OnShow(object param);
    // 0x06000370  slot 27  RVA 0x0289EBA4
    protected virtual void OnClose();
    // 0x06000371  slot 28  RVA 0x0289EBA8
    protected virtual void OnDestroy();
    // 0x06000372  slot 65535  RVA 0x0289EBAC
    protected void Close();
    // 0x06000373  slot 65535  RVA 0x0289F01C
    protected void .ctor();
    // 0x1700007A
    public T Name { get; set; }
    // 0x1700007B
    public T PanelConfig { get; set; }
    // 0x1700007C
    public T IsShow { get; set; }
    // 0x1700007D
    public T Everlasting.UI.Base.IPanel.PanelId { get; set; }
    // 0x1700007E
    public T Everlasting.UI.Base.IPanel.PanelType { get; set; }
    // 0x1700007F
    public T Everlasting.UI.Base.IPanel.PanelLifespan { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D1
  public interface Panel`2 : Everlasting.UI.Base.Panel
  {
    // 0x040001FB
    Everlasting.UIBind.UIBindRoot<TDataSet, TView> <BindRoot>k__BackingField;
    // 0x06000374  slot 9  no body
    public virtual System.Type get_ViewType();
    // 0x06000375  slot 65535  no body
    public Everlasting.UIBind.UIBindRoot<TDataSet, TView> get_BindRoot();
    // 0x06000376  slot 65535  no body
    private void set_BindRoot(Everlasting.UIBind.UIBindRoot<TDataSet, TView> value);
    // 0x06000377  slot 65535  no body
    public TDataSet get_DataSet();
    // 0x06000378  slot 10  no body
    protected virtual sealed Everlasting.UIBind.UIBindRoot InitBindRoot();
    // 0x06000379  slot 15  no body
    protected virtual void OnUnload();
    // 0x0600037A  slot 65535  no body
    protected void .ctor();
    // 0x17000080
    public T ViewType { get; set; }
    // 0x17000081
    public T BindRoot { get; set; }
    // 0x17000082
    public T DataSet { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D2
  public interface Panel`3 : Everlasting.UI.Base.Panel<TDataSet, TView>
  {
    // 0x0600037B  slot 26  no body
    protected virtual sealed void OnShow(object param);
    // 0x0600037C  slot 29  no body
    protected virtual void OnShow(TShowParam param);
    // 0x0600037D  slot 65535  no body
    protected void .ctor();
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D3
  public class PanelConfig
  {
    // 0x040001FC
    int <PanelId>k__BackingField;
    // 0x040001FD
    Everlasting.UI.Base.PanelType <PanelType>k__BackingField;
    // 0x040001FE
    Everlasting.UI.Base.PanelLifespan <PanelLifespan>k__BackingField;
    // 0x040001FF
    int <PanelParams>k__BackingField;
    // 0x0600037E  slot 65535  RVA 0x0289F020
    public int get_PanelId();
    // 0x0600037F  slot 65535  RVA 0x0289F028
    public Everlasting.UI.Base.PanelType get_PanelType();
    // 0x06000380  slot 65535  RVA 0x0289F030
    public Everlasting.UI.Base.PanelLifespan get_PanelLifespan();
    // 0x06000381  slot 65535  RVA 0x0289F038
    public int get_PanelParams();
    // 0x06000382  slot 65535  RVA 0x0289F040
    public void .ctor(int panelId, Everlasting.UI.Base.PanelType panelType, Everlasting.UI.Base.PanelLifespan panelLifespan, int panelParams);
    // 0x17000083
    public T PanelId { get; set; }
    // 0x17000084
    public T PanelType { get; set; }
    // 0x17000085
    public T PanelLifespan { get; set; }
    // 0x17000086
    public T PanelParams { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D4
  public class PanelConfigAttribute : GameBase.Reflection.BaseAttribute
  {
    // 0x04000200
    Everlasting.UI.Base.PanelConfig <PanelConfig>k__BackingField;
    // 0x06000383  slot 65535  RVA 0x0289F08C
    public Everlasting.UI.Base.PanelConfig get_PanelConfig();
    // 0x06000384  slot 65535  RVA 0x0289F094
    public void .ctor(int panelId, Everlasting.UI.Base.PanelType panelType, Everlasting.UI.Base.PanelLifespan panelLifespan, int panelParams);
    // 0x17000087
    public T PanelConfig { get; set; }
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D5
  public interface IPanelEventInvoker
  {
    // 0x06000385  slot 0  no body
    public virtual void InvokePanelEvent(Everlasting.UI.Base.PanelEvent panelEvent);
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D6
  public sealed struct PanelEvent
  {
    // 0x04000201
    uint EventId;
    // 0x04000202
    Everlasting.UIBind.IUIBindArrayData Array;
    // 0x04000203
    int ArrayIndex;
    // 0x04000204
    object Param;
    // 0x06000386  slot 65535  RVA 0x0289F124
    public void .ctor(uint eventId, Everlasting.UIBind.IUIBindArrayData array, int arrayIndex, object param);
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D7
  public sealed class PanelEventFunc : System.MulticastDelegate
  {
    // 0x06000387  slot 65535  RVA 0x0289F254
    public void .ctor(object object, System.IntPtr method);
    // 0x06000388  slot 13  RVA 0x02895A14
    public virtual void Invoke(Everlasting.UI.Base.PanelEvent panelEvent);
    // 0x06000389  slot 14  RVA 0x0289F2B4
    public virtual System.IAsyncResult BeginInvoke(Everlasting.UI.Base.PanelEvent panelEvent, System.AsyncCallback callback, object object);
    // 0x0600038A  slot 15  RVA 0x0289F344
    public virtual void EndInvoke(Everlasting.UI.Base.PanelEvent panelEvent, System.IAsyncResult result);
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D8
  public sealed class PanelEventFilterFunc : System.MulticastDelegate
  {
    // 0x0600038B  slot 65535  RVA 0x0289F138
    public void .ctor(object object, System.IntPtr method);
    // 0x0600038C  slot 13  RVA 0x028957CC
    public virtual bool Invoke(Everlasting.UI.Base.PanelEvent panelEvent);
    // 0x0600038D  slot 14  RVA 0x0289F198
    public virtual System.IAsyncResult BeginInvoke(Everlasting.UI.Base.PanelEvent panelEvent, System.AsyncCallback callback, object object);
    // 0x0600038E  slot 15  RVA 0x0289F228
    public virtual bool EndInvoke(Everlasting.UI.Base.PanelEvent panelEvent, System.IAsyncResult result);
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000D9
  public class PanelEventCollection : System.Collections.Generic.Dictionary<uint, Everlasting.UI.Base.PanelEventFunc>
  {
    // 0x0600038F  slot 65535  RVA 0x028967C8
    public void .ctor();
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000DA
  public sealed enum PanelLifespan
  {
    // 0x04000205
    int value__;
    // 0x04000206
    Everlasting.UI.Base.PanelLifespan Default;
    // 0x04000207
    Everlasting.UI.Base.PanelLifespan Dynamic;
    // 0x04000208
    Everlasting.UI.Base.PanelLifespan Scene;
    // 0x04000209
    Everlasting.UI.Base.PanelLifespan Static;
    // 0x0400020A
    Everlasting.UI.Base.PanelLifespan Destroy;
  }
}

  // token 0x020000DC
  private sealed struct <Load>d__12
  {
    // 0x04000215
    int <>1__state;
    // 0x04000216
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x04000217
    int panelId;
    // 0x04000218
    bool showWhenDone;
    // 0x04000219
    object param;
    // 0x0400021A
    Everlasting.UI.Base.IPanel <panel>5__2;
    // 0x0400021B
    string <name>5__3;
    // 0x0400021C
    Everlasting.UI.Base.PanelConfig <config>5__4;
    // 0x0400021D
    System.ValueTuple<int, GameBase.UniTaskAsyncLocker> <loadingLockerTuple>5__5;
    // 0x0400021E
    Enumerator<System.ValueTuple<int, GameBase.UniTaskAsyncLocker>> <>7__wrap5;
    // 0x0400021F
    Awaiter<Releaser> <>u__1;
    // 0x04000220
    Releaser <>7__wrap6;
    // 0x04000221
    Awaiter<UnityEngine.GameObject> <>u__2;
    // 0x060003A9  slot 4  RVA 0x01F8A8B8
    private virtual sealed void MoveNext();
    // 0x060003AA  slot 5  RVA 0x01F8C084
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x020000DD
  private sealed struct <ShowAsync>d__17
  {
    // 0x04000222
    int <>1__state;
    // 0x04000223
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x04000224
    int panelId;
    // 0x04000225
    System.Threading.CancellationToken token;
    // 0x04000226
    object param;
    // 0x04000227
    Awaiter<bool> <>u__1;
    // 0x060003AB  slot 4  RVA 0x01F8C688
    private virtual sealed void MoveNext();
    // 0x060003AC  slot 5  RVA 0x01F8CB50
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x020000DE
  private sealed struct <LoadFragment>d__25
  {
    // 0x04000228
    int <>1__state;
    // 0x04000229
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<Everlasting.UI.Base.IFragment> <>t__builder;
    // 0x0400022A
    string name;
    // 0x0400022B
    Awaiter<UnityEngine.GameObject> <>u__1;
    // 0x060003AD  slot 4  RVA 0x01F8C090
    private virtual sealed void MoveNext();
    // 0x060003AE  slot 5  RVA 0x01F8C62C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.UI.Base
{
  // token 0x020000DB
  public sealed interface PanelManager
  {
    // 0x0400020B
    int DYNAMIC_LIMIT;
    // 0x0400020C
    string PATH;
    // 0x0400020D
    string FRAGMENT_PATH;
    // 0x0400020E
    System.Collections.Generic.Dictionary<int, Everlasting.UI.Base.IPanel> panelCache;
    // 0x0400020F
    System.Collections.Generic.Dictionary<int, System.ValueTuple<string, Everlasting.UI.Base.PanelConfig>> panelConfigs;
    // 0x04000210
    System.Collections.Generic.List<System.ValueTuple<int, GameBase.UniTaskAsyncLocker>> panelLoadingLocker;
    // 0x04000211
    System.Collections.Generic.List<int> dynamicPanelIds;
    // 0x04000212
    System.Action<int> OnBeforeClosePanel;
    // 0x04000213
    System.Action<int, Everlasting.UI.Base.IPanel, Everlasting.UI.Base.PanelConfig, object> OnShowPanel;
    // 0x04000214
    System.Action<int, UnityEngine.GameObject> OnLoadedPanel;
    // 0x06000390  slot 65535  RVA 0x0289F350
    private static void .cctor();
    // 0x06000391  slot 65535  RVA 0x0289F4B0
    private static void Init();
    // 0x06000392  slot 65535  RVA 0x0289F804
    private static Cysharp.Threading.Tasks.UniTask Load(int panelId, bool showWhenDone, object param);
    // 0x06000393  slot 65535  RVA 0x0289F988
    private static void Destroy(int panelId);
    // 0x06000394  slot 65535  RVA 0x0289FCC0
    public static void Show(int panelId, object param);
    // 0x06000395  slot 65535  RVA 0x0289FD3C
    public static void ShowFragment(string name);
    // 0x06000396  slot 65535  RVA 0x0289FE9C
    public static Cysharp.Threading.Tasks.UniTask ShowAsync(int panelId, object param);
    // 0x06000397  slot 65535  RVA 0x0289FF10
    public static Cysharp.Threading.Tasks.UniTask ShowAsync(int panelId, System.Threading.CancellationToken token, object param);
    // 0x06000398  slot 65535  RVA 0x028A0084
    public static Cysharp.Threading.Tasks.UniTask PreLoad(int panelId);
    // 0x06000399  slot 65535  RVA 0x0289EC1C
    public static void Close(int panelId);
    // 0x0600039A  slot 65535  RVA 0x028A0274
    public static void CloseAll(int[] whiteList, bool destroyAll);
    // 0x0600039B  slot 65535  RVA 0x028A0894
    public static void DestroyAllHideUI();
    // 0x0600039C  slot 65535  RVA 0x028A0CC0
    public static bool IsPanelLoadingOrShowing(int panelId);
    // 0x0600039D  slot 65535  RVA 0x028A0E84
    public static bool IsPanelLoading(int panelId);
    // 0x0600039E  slot 65535  RVA 0x028A0F9C
    public static void ForceDestroy(int panelId);
    // 0x0600039F  slot 65535  RVA 0x0289FDDC
    public static Cysharp.Threading.Tasks.UniTask<Everlasting.UI.Base.IFragment> LoadFragment(string name);
    // 0x060003A0  slot 65535  RVA 0x028A1104
    public static void UnloadFragment(Everlasting.UI.Base.IFragment fragment);
    // 0x060003A1  slot 65535  RVA 0x028A1274
    public static void SetActive(int panelId, bool isActive);
    // 0x060003A2  slot 65535  RVA 0x028A0D54
    public static bool IsPanelShow(int panelId);
    // 0x060003A3  slot 65535  RVA 0x028A14E0
    public static void Top(int panelId);
    // 0x060003A4  slot 65535  RVA 0x028A15E4
    public static void Bottom(int panelId);
    // 0x060003A5  slot 65535  RVA 0x028A16E8
    public static Everlasting.UI.Base.PanelConfig GetPanelConfig(int panelId);
    // 0x060003A6  slot 65535  RVA 0x028A177C
    public static bool HasLoadingFullWindow();
    // 0x060003A7  slot 65535  RVA 0x028A00EC
    private static bool RemoveFromPanelLoadingLocker(int panelId);
    // 0x060003A8  slot 65535  RVA 0x028A18C0
    private static bool IsFullWindow(Everlasting.UI.Base.PanelConfig config);
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000DF
  public sealed enum PanelType
  {
    // 0x0400022C
    int value__;
    // 0x0400022D
    Everlasting.UI.Base.PanelType Hud;
    // 0x0400022E
    Everlasting.UI.Base.PanelType Main;
    // 0x0400022F
    Everlasting.UI.Base.PanelType Window;
    // 0x04000230
    Everlasting.UI.Base.PanelType Popup;
    // 0x04000231
    Everlasting.UI.Base.PanelType Message;
    // 0x04000232
    Everlasting.UI.Base.PanelType System;
    // 0x04000233
    Everlasting.UI.Base.PanelType Scene3D;
    // 0x04000234
    Everlasting.UI.Base.PanelType PauseRelatedExclusive;
    // 0x04000235
    Everlasting.UI.Base.PanelType SDKNotification;
    // 0x04000236
    Everlasting.UI.Base.PanelType Debug;
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000E0
  public sealed interface UIManager
  {
    // 0x04000237
    string CANVAS_PREFAB_PATH;
    // 0x04000238
    Everlasting.UI.Base.UIRoot UIRoot;
    // 0x060003AF  slot 65535  RVA 0x01F854E4
    private static void .cctor();
    // 0x060003B0  slot 65535  RVA 0x01F855BC
    public static UnityEngine.GameObject GetPanelRoot(Everlasting.UI.Base.PanelType type);
    // 0x060003B1  slot 65535  RVA 0x01F858C0
    public static void RemovePanel(UnityEngine.GameObject panel);
  }
}

namespace Everlasting.UI.Base
{
  // token 0x020000E1
  public class UIRoot : UnityEngine.MonoBehaviour
  {
    // 0x04000239
    UnityEngine.GameObject Hud;
    // 0x0400023A
    UnityEngine.GameObject Main;
    // 0x0400023B
    UnityEngine.GameObject Windows;
    // 0x0400023C
    UnityEngine.GameObject Popups;
    // 0x0400023D
    UnityEngine.GameObject Messages;
    // 0x0400023E
    UnityEngine.GameObject Systems;
    // 0x0400023F
    UnityEngine.GameObject Scene3D;
    // 0x04000240
    UnityEngine.GameObject PauseRelatedExclusive;
    // 0x04000241
    UnityEngine.GameObject SDKNotificationRoot;
    // 0x04000242
    UnityEngine.GameObject DebugStuffUI;
    // 0x04000243
    UnityEngine.Canvas CanvasUIOnMainCamera;
    // 0x04000244
    UnityEngine.Camera CanvasUICamera;
    // 0x04000245
    UnityEngine.Canvas CanvasUIRoot;
    // 0x04000246
    UnityEngine.GameObject softLinkUILineEffect;
    // 0x060003B2  slot 65535  RVA 0x01F85E34
    public void .ctor();
  }
}

namespace Everlasting.Reflection
{
  // token 0x020000E2
  public sealed interface PropertyUtils
  {
    // 0x060003B3  slot 65535  no body
    public static string GetPropertyName(TObject type, System.Linq.Expressions.Expression<System.Func<TObject, object>> propertyRefExpr);
    // 0x060003B4  slot 65535  no body
    public static string GetName(System.Linq.Expressions.Expression<System.Func<TObject, object>> propertyRefExpr);
    // 0x060003B5  slot 65535  RVA 0x028A4670
    private static string GetPropertyNameCore(System.Linq.Expressions.Expression propertyRefExpr);
  }
}

  // token 0x020000E4
  private sealed class <>c
  {
    // 0x0400024D
    <>c <>9;
    // 0x0400024E
    System.Func<System.Reflection.PropertyInfo, string> <>9__6_0;
    // 0x0400024F
    System.Func<System.Reflection.PropertyInfo, string> <>9__7_0;
    // 0x04000250
    System.Func<System.Reflection.FieldInfo, string> <>9__8_0;
    // 0x04000251
    System.Func<System.Reflection.FieldInfo, string> <>9__9_0;
    // 0x04000252
    System.Func<System.Reflection.MethodInfo, string> <>9__10_0;
    // 0x04000253
    System.Func<System.Reflection.MethodInfo, string> <>9__11_0;
    // 0x060003BD  slot 65535  RVA 0x01F8CB5C
    private static void .cctor();
    // 0x060003BE  slot 65535  RVA 0x01F8CBBC
    public void .ctor();
    // 0x060003BF  slot 65535  RVA 0x01F8CBC4
    internal string <GetPublicPropertyInfos>b__6_0(System.Reflection.PropertyInfo p);
    // 0x060003C0  slot 65535  RVA 0x01F8CBE4
    internal string <GetPrivatePropertyInfos>b__7_0(System.Reflection.PropertyInfo p);
    // 0x060003C1  slot 65535  RVA 0x01F8CC04
    internal string <GetPublicFieldInfos>b__8_0(System.Reflection.FieldInfo f);
    // 0x060003C2  slot 65535  RVA 0x01F8CC24
    internal string <GetPrivateFieldInfos>b__9_0(System.Reflection.FieldInfo f);
    // 0x060003C3  slot 65535  RVA 0x01F8CC44
    internal string <GetPublicMethodInfos>b__10_0(System.Reflection.MethodInfo f);
    // 0x060003C4  slot 65535  RVA 0x01F8CC64
    internal string <GetPrivateMethodInfos>b__11_0(System.Reflection.MethodInfo f);
  }

namespace Everlasting.Reflection
{
  // token 0x020000E3
  public class ReflectionCache
  {
    // 0x04000247
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.PropertyInfo>> propertyPublicCache;
    // 0x04000248
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.PropertyInfo>> propertyPrivateCache;
    // 0x04000249
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.FieldInfo>> fieldPublicCache;
    // 0x0400024A
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.FieldInfo>> fieldPrivateCache;
    // 0x0400024B
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo>> methodPublicCache;
    // 0x0400024C
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo>> methodPrivateCache;
    // 0x060003B6  slot 65535  RVA 0x028A528C
    public static System.Collections.Generic.Dictionary<string, System.Reflection.PropertyInfo> GetPublicPropertyInfos(System.Type type);
    // 0x060003B7  slot 65535  RVA 0x028A54C8
    public static System.Collections.Generic.Dictionary<string, System.Reflection.PropertyInfo> GetPrivatePropertyInfos(System.Type type);
    // 0x060003B8  slot 65535  RVA 0x028A5700
    public static System.Collections.Generic.Dictionary<string, System.Reflection.FieldInfo> GetPublicFieldInfos(System.Type type);
    // 0x060003B9  slot 65535  RVA 0x028A5938
    public static System.Collections.Generic.Dictionary<string, System.Reflection.FieldInfo> GetPrivateFieldInfos(System.Type type);
    // 0x060003BA  slot 65535  RVA 0x028A5B70
    public static System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo> GetPublicMethodInfos(System.Type type);
    // 0x060003BB  slot 65535  RVA 0x028A5DA8
    public static System.Collections.Generic.Dictionary<string, System.Reflection.MethodInfo> GetPrivateMethodInfos(System.Type type);
    // 0x060003BC  slot 65535  RVA 0x028A5FE0
    public void .ctor();
  }
}

namespace Everlasting.Extend
{
  // token 0x020000E5
  public sealed interface ArrayEx
  {
    // 0x060003C5  slot 65535  no body
    public static bool Contains(T[] array, T value);
    // 0x060003C6  slot 65535  no body
    public static T[] Add(T[] array, T value);
    // 0x060003C7  slot 65535  no body
    public static T[] Remove(T[] array, T value);
    // 0x060003C8  slot 65535  no body
    public static int IndexOf(T[] arr, T value);
    // 0x060003C9  slot 65535  no body
    public static int IndexOf(T[] arr, T value, int startIndex);
    // 0x060003CA  slot 65535  no body
    public static int IndexOf(T[] arr, T value, int startIndex, int count);
    // 0x060003CB  slot 65535  no body
    public static bool IsElementsSame(T[] arr, T[] arr2);
  }
}

  // token 0x020000E7
  private sealed class <GetCorners>d__0
  {
    // 0x04000254
    int <>1__state;
    // 0x04000255
    UnityEngine.Vector3 <>2__current;
    // 0x04000256
    int <>l__initialThreadId;
    // 0x04000257
    UnityEngine.Bounds bounds;
    // 0x04000258
    UnityEngine.Bounds <>3__bounds;
    // 0x04000259
    UnityEngine.Vector3 <max>5__2;
    // 0x0400025A
    UnityEngine.Vector3 <min>5__3;
    // 0x060003CD  slot 65535  RVA 0x01F89878
    public void .ctor(int <>1__state);
    // 0x060003CE  slot 7  RVA 0x01F898B0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003CF  slot 8  RVA 0x01F898B4
    private virtual sealed bool MoveNext();
    // 0x060003D0  slot 6  RVA 0x01F89A0C
    private virtual sealed UnityEngine.Vector3 System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.get_Current();
    // 0x060003D1  slot 10  RVA 0x01F89A18
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003D2  slot 9  RVA 0x01F89A58
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060003D3  slot 4  RVA 0x01F89AC0
    private virtual sealed System.Collections.Generic.IEnumerator<UnityEngine.Vector3> System.Collections.Generic.IEnumerable<UnityEngine.Vector3>.GetEnumerator();
    // 0x060003D4  slot 5  RVA 0x01F89BA0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000088
    public T System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.Current { get; set; }
    // 0x17000089
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Everlasting.Extend
{
  // token 0x020000E6
  public sealed interface BoundsEx
  {
    // 0x060003CC  slot 65535  RVA 0x0289885C
    public static System.Collections.Generic.IEnumerable<UnityEngine.Vector3> GetCorners(UnityEngine.Bounds bounds);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000E8
  public sealed interface ComponentEx
  {
    // 0x060003D5  slot 65535  no body
    public static T GetComponentInParent(UnityEngine.Component self, bool includeInactive);
    // 0x060003D6  slot 65535  RVA 0x02899488
    public static UnityEngine.Component GetComponentInParent(UnityEngine.Component self, System.Type type, bool includeInactive);
    // 0x060003D7  slot 65535  no body
    public static Everlasting.Base.TempList<T> GetComponentsInChildrenNonAlloc(UnityEngine.Component self, bool includeInactive);
    // 0x060003D8  slot 65535  no body
    public static Everlasting.Base.TempList<T> GetComponentsNonAlloc(UnityEngine.Component self);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000E9
  public sealed interface CustomAttributeExtensions
  {
    // 0x060003D9  slot 65535  no body
    public static bool TryGetCustomAttribute(System.Reflection.MemberInfo element, T attribute);
  }
}

  // token 0x020000EB
  private sealed class <>c__10`2
  {
    // 0x0400025B
    <TKey, TValue> <>9;
    // 0x0400025C
    System.Func<TValue, TValue> <>9__10_0;
    // 0x060003E7  slot 65535  no body
    private static void .cctor();
    // 0x060003E8  slot 65535  no body
    public void .ctor();
    // 0x060003E9  slot 65535  no body
    internal TValue <ToDictionaryIgnoreSameName>b__10_0(TValue element);
  }

namespace Everlasting.Extend
{
  // token 0x020000EA
  public sealed interface DictionaryEx
  {
    // 0x060003DA  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<TKey, TValue> dict, TKey key);
    // 0x060003DB  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue);
    // 0x060003DC  slot 65535  no body
    public static void AddKeyListValue(System.Collections.Generic.IDictionary<TKey, System.Collections.Generic.List<TValue>> dictionary, TKey key, TValue value);
    // 0x060003DD  slot 65535  no body
    public static void RemoveKeyListValue(System.Collections.Generic.IDictionary<TKey, System.Collections.Generic.List<TValue>> dictionary, TKey key, TValue value);
    // 0x060003DE  slot 65535  no body
    public static void AddKeyHashSetValue(System.Collections.Generic.IDictionary<TKey, System.Collections.Generic.HashSet<TValue>> dic, TKey tKey, TValue tValue);
    // 0x060003DF  slot 65535  no body
    public static void AddKeyDictSetValue(System.Collections.Generic.IDictionary<TKey, System.Collections.Generic.Dictionary<TValue, T3>> dic, TKey tKey1, TValue tKey2, T3 tValue);
    // 0x060003E0  slot 65535  no body
    public static bool SetDefaultIfNotExists(System.Collections.Generic.IDictionary<TKey, TValue> dic, TKey tKey, TValue defaultValue);
    // 0x060003E1  slot 65535  no body
    public static TValue GetExistValueOrCreate(System.Collections.Generic.IDictionary<TKey, TValue> dic, TKey tKey);
    // 0x060003E2  slot 65535  no body
    public static int RemoveIf(System.Collections.Generic.IDictionary<TKey, TValue> dic, System.Predicate<System.Collections.Generic.KeyValuePair<TKey, TValue>> predicate);
    // 0x060003E3  slot 65535  no body
    public static int RemoveIf(System.Collections.Generic.IDictionary<TKey, TValue> dic, System.Predicate<TKey> predicate);
    // 0x060003E4  slot 65535  no body
    public static System.Collections.Generic.Dictionary<TKey, TValue> ToDictionaryIgnoreSameName(System.Collections.Generic.IEnumerable<TValue> source, System.Func<TValue, TKey> keyGetter);
    // 0x060003E5  slot 65535  no body
    public static System.Collections.Generic.Dictionary<TKey, TValue> ToDictionaryIgnoreSameName(System.Collections.Generic.IEnumerable<TElement> source, System.Func<TElement, TKey> keyGetter, System.Func<TElement, TValue> valueGetter);
    // 0x060003E6  slot 65535  no body
    public static bool IsNullOrEmpty(System.Collections.Generic.IDictionary<TKey, TValue> source);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000EC
  public sealed interface EnumEx
  {
    // 0x060003EA  slot 65535  no body
    public static uint ToUInt32(TEnum enum);
    // 0x060003EB  slot 65535  no body
    public static int ToInt32(TEnum enum);
    // 0x060003EC  slot 65535  RVA 0x0289A9D4
    public static uint ToUInt32(System.Enum enum);
    // 0x060003ED  slot 65535  RVA 0x0289AA78
    public static int ToInt32(System.Enum enum);
    // 0x060003EE  slot 65535  no body
    public static bool HasFlag(TEnum enum, TEnum flag);
    // 0x060003EF  slot 65535  no body
    public static bool HasFlag(TEnum enum, int flag);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000ED
  public sealed interface GameObjectEx
  {
    // 0x060003F0  slot 65535  RVA 0x0289B188
    public static bool IsDestroyed(UnityEngine.GameObject gameObject);
    // 0x060003F1  slot 65535  RVA 0x0289605C
    public static void AddChild(UnityEngine.GameObject parent, UnityEngine.GameObject child, bool worldPositionStays);
    // 0x060003F2  slot 65535  RVA 0x0289B200
    public static void AddChild(UnityEngine.GameObject parent, UnityEngine.Transform child, bool worldPositionStays);
    // 0x060003F3  slot 65535  RVA 0x0289B244
    public static UnityEngine.GameObject AddNewChild(UnityEngine.GameObject parent, string name);
    // 0x060003F4  slot 65535  RVA 0x0289B41C
    public static void AddTo(UnityEngine.GameObject child, UnityEngine.GameObject parent);
    // 0x060003F5  slot 65535  RVA 0x0289B46C
    public static void AddTo(UnityEngine.GameObject child, UnityEngine.Transform parent);
    // 0x060003F6  slot 65535  RVA 0x0289B4A4
    public static UnityEngine.GameObject GetParent(UnityEngine.GameObject child);
    // 0x060003F7  slot 65535  RVA 0x0289B558
    public static System.Collections.Generic.List<UnityEngine.GameObject> GetParents(UnityEngine.GameObject child, bool includeSelf);
    // 0x060003F8  slot 65535  RVA 0x0289B34C
    public static void SetParent(UnityEngine.GameObject child, UnityEngine.GameObject parent);
    // 0x060003F9  slot 65535  RVA 0x0289B6A4
    public static void SetParent(UnityEngine.GameObject child, UnityEngine.Transform parent);
    // 0x060003FA  slot 65535  RVA 0x0289B6DC
    public static void SetParent(UnityEngine.GameObject child, UnityEngine.GameObject parent, bool worldPositionStays);
    // 0x060003FB  slot 65535  RVA 0x0289B73C
    public static void SetParent(UnityEngine.GameObject child, UnityEngine.Transform parent, bool worldPositionStays);
    // 0x060003FC  slot 65535  RVA 0x0289B77C
    public static void SetParentAndReset(UnityEngine.GameObject child, UnityEngine.GameObject parent);
    // 0x060003FD  slot 65535  RVA 0x0289B800
    public static void SetParentAndReset(UnityEngine.GameObject child, UnityEngine.Transform parent);
    // 0x060003FE  slot 65535  RVA 0x0289B844
    public static System.Collections.Generic.List<UnityEngine.GameObject> GetChildren(UnityEngine.GameObject obj);
    // 0x060003FF  slot 65535  RVA 0x0289B8C0
    public static void GetChildren(UnityEngine.GameObject obj, System.Collections.Generic.List<UnityEngine.GameObject> list);
    // 0x06000400  slot 65535  RVA 0x0289B98C
    public static Everlasting.Base.TempList<UnityEngine.GameObject> GetChildrenNonAlloc(UnityEngine.GameObject obj);
    // 0x06000401  slot 65535  RVA 0x0289B9FC
    public static System.Collections.Generic.List<UnityEngine.GameObject> GetAllChildren(UnityEngine.GameObject obj);
    // 0x06000402  slot 65535  RVA 0x0289BA78
    public static void GetAllChildren(UnityEngine.GameObject obj, System.Collections.Generic.List<UnityEngine.GameObject> list);
    // 0x06000403  slot 65535  RVA 0x0289BB5C
    public static void DestroyChildren(UnityEngine.GameObject go);
    // 0x06000404  slot 65535  RVA 0x0289BCA4
    public static void DestroyChildrenImmediate(UnityEngine.GameObject go);
    // 0x06000405  slot 65535  RVA 0x0289BDEC
    public static UnityEngine.GameObject GetOrCreateChild(UnityEngine.GameObject go, string name);
    // 0x06000406  slot 65535  RVA 0x0289BEB4
    public static UnityEngine.GameObject CreateChild(UnityEngine.GameObject go, string name);
    // 0x06000407  slot 65535  no body
    public static T AddComponentUndo(UnityEngine.GameObject go);
    // 0x06000408  slot 65535  no body
    public static T GetOrAddComponent(UnityEngine.GameObject go);
    // 0x06000409  slot 65535  RVA 0x0289BF30
    public static UnityEngine.Component GetOrAddComponent(UnityEngine.GameObject go, System.Type type);
    // 0x0600040A  slot 65535  RVA 0x0289BFEC
    public static UnityEngine.GameObject FindChild(UnityEngine.GameObject go, string name);
    // 0x0600040B  slot 65535  RVA 0x0289C0B4
    public static UnityEngine.GameObject FindChildRecursion(UnityEngine.GameObject gameObject, string goName);
    // 0x0600040C  slot 65535  RVA 0x0289C27C
    public static void RemoveSelf(UnityEngine.GameObject go);
    // 0x0600040D  slot 65535  RVA 0x0289C2E0
    public static void RemoveSelfNextFrame(UnityEngine.GameObject go);
    // 0x0600040E  slot 65535  RVA 0x0289C34C
    public static void SetPosition(UnityEngine.GameObject go, float x, float y, float z);
    // 0x0600040F  slot 65535  RVA 0x0289C39C
    public static void SetPosition(UnityEngine.GameObject go, UnityEngine.Vector3 pos);
    // 0x06000410  slot 65535  RVA 0x0289C3EC
    public static UnityEngine.Vector3 GetPosition(UnityEngine.GameObject go);
    // 0x06000411  slot 65535  RVA 0x0289C414
    public static void SetPositionX(UnityEngine.GameObject go, float x);
    // 0x06000412  slot 65535  RVA 0x0289C488
    public static float GetPositionX(UnityEngine.GameObject go);
    // 0x06000413  slot 65535  RVA 0x0289C4B0
    public static void SetPositionY(UnityEngine.GameObject go, float y);
    // 0x06000414  slot 65535  RVA 0x0289C524
    public static float GetPositionY(UnityEngine.GameObject go);
    // 0x06000415  slot 65535  RVA 0x0289C554
    public static void SetPositionZ(UnityEngine.GameObject go, float z);
    // 0x06000416  slot 65535  RVA 0x0289C5C8
    public static float GetPositionZ(UnityEngine.GameObject go);
    // 0x06000417  slot 65535  RVA 0x0289C5F8
    public static void SetPositionXY(UnityEngine.GameObject go, float x, float y);
    // 0x06000418  slot 65535  RVA 0x0289C66C
    public static void SetPositionXY(UnityEngine.GameObject go, UnityEngine.Vector2 xy);
    // 0x06000419  slot 65535  RVA 0x0289C6E0
    public static UnityEngine.Vector2 GetPositionXY(UnityEngine.GameObject go);
    // 0x0600041A  slot 65535  RVA 0x0289C708
    public static void SetPositionXZ(UnityEngine.GameObject go, float x, float z);
    // 0x0600041B  slot 65535  RVA 0x0289C77C
    public static void SetPositionXZ(UnityEngine.GameObject go, UnityEngine.Vector2 xz);
    // 0x0600041C  slot 65535  RVA 0x0289C7F0
    public static UnityEngine.Vector2 GetPositionXZ(UnityEngine.GameObject go);
    // 0x0600041D  slot 65535  RVA 0x0289C820
    public static void SetLocalPosition(UnityEngine.GameObject go, float x, float y, float z);
    // 0x0600041E  slot 65535  RVA 0x0289C870
    public static void SetLocalPosition(UnityEngine.GameObject go, UnityEngine.Vector3 pos);
    // 0x0600041F  slot 65535  RVA 0x0289C8C0
    public static UnityEngine.Vector3 GetLocalPosition(UnityEngine.GameObject go);
    // 0x06000420  slot 65535  RVA 0x0289C8E8
    public static void SetLocalPositionX(UnityEngine.GameObject go, float x);
    // 0x06000421  slot 65535  RVA 0x0289C95C
    public static float GetLocalPositionX(UnityEngine.GameObject go);
    // 0x06000422  slot 65535  RVA 0x0289C984
    public static void SetLocalPositionY(UnityEngine.GameObject go, float y);
    // 0x06000423  slot 65535  RVA 0x0289C9F8
    public static float GetLocalPositionY(UnityEngine.GameObject go);
    // 0x06000424  slot 65535  RVA 0x0289CA28
    public static void SetLocalPositionZ(UnityEngine.GameObject go, float z);
    // 0x06000425  slot 65535  RVA 0x0289CA9C
    public static float GetLocalPositionZ(UnityEngine.GameObject go);
    // 0x06000426  slot 65535  RVA 0x0289CACC
    public static void SetLocalPositionXY(UnityEngine.GameObject go, float x, float y);
    // 0x06000427  slot 65535  RVA 0x0289CB40
    public static void SetLocalPositionXY(UnityEngine.GameObject go, UnityEngine.Vector2 xy);
    // 0x06000428  slot 65535  RVA 0x0289CBB4
    public static UnityEngine.Vector2 GetLocalPositionXY(UnityEngine.GameObject go);
    // 0x06000429  slot 65535  RVA 0x0289CBDC
    public static void SetLocalPositionXZ(UnityEngine.GameObject go, float x, float z);
    // 0x0600042A  slot 65535  RVA 0x0289CC50
    public static void SetLocalPositionXZ(UnityEngine.GameObject go, UnityEngine.Vector2 xz);
    // 0x0600042B  slot 65535  RVA 0x0289CCC4
    public static UnityEngine.Vector2 GetLocalPositionXZ(UnityEngine.GameObject go);
    // 0x0600042C  slot 65535  RVA 0x0289CCF4
    public static void SetLocalScale(UnityEngine.GameObject go, float scale);
    // 0x0600042D  slot 65535  RVA 0x0289CD34
    public static void SetLocalScale(UnityEngine.GameObject go, UnityEngine.Vector3 scale);
    // 0x0600042E  slot 65535  RVA 0x0289CD84
    public static void SetLocalScale(UnityEngine.GameObject go, float x, float y, float z);
    // 0x0600042F  slot 65535  RVA 0x0289CDD4
    public static UnityEngine.Vector3 GetLocalScale(UnityEngine.GameObject go);
    // 0x06000430  slot 65535  RVA 0x0289CDFC
    public static void SetLocalScaleX(UnityEngine.GameObject go, float x);
    // 0x06000431  slot 65535  RVA 0x0289CE70
    public static float GetLocalScaleX(UnityEngine.GameObject go);
    // 0x06000432  slot 65535  RVA 0x0289CE98
    public static void SetLocalScaleY(UnityEngine.GameObject go, float y);
    // 0x06000433  slot 65535  RVA 0x0289CF0C
    public static float GetLocalScaleY(UnityEngine.GameObject go);
    // 0x06000434  slot 65535  RVA 0x0289CF3C
    public static void SetLocalScaleZ(UnityEngine.GameObject go, float z);
    // 0x06000435  slot 65535  RVA 0x0289CFB0
    public static float GetLocalScaleZ(UnityEngine.GameObject go);
    // 0x06000436  slot 65535  RVA 0x0289CFE0
    public static void SetLocalScaleXY(UnityEngine.GameObject go, float x, float y);
    // 0x06000437  slot 65535  RVA 0x0289D054
    public static void SetLocalScaleXY(UnityEngine.GameObject go, UnityEngine.Vector2 xy);
    // 0x06000438  slot 65535  RVA 0x0289D0C8
    public static UnityEngine.Vector2 GetLocalScaleXY(UnityEngine.GameObject go);
    // 0x06000439  slot 65535  RVA 0x0289D0F0
    public static void SetLocalScaleXZ(UnityEngine.GameObject go, float x, float z);
    // 0x0600043A  slot 65535  RVA 0x0289D164
    public static void SetLocalScaleXZ(UnityEngine.GameObject go, UnityEngine.Vector2 xz);
    // 0x0600043B  slot 65535  RVA 0x0289D1D8
    public static UnityEngine.Vector2 GetLocalScaleXZ(UnityEngine.GameObject go);
    // 0x0600043C  slot 65535  RVA 0x0289D208
    public static void SetLocalRotation(UnityEngine.GameObject go, UnityEngine.Quaternion rotation);
    // 0x0600043D  slot 65535  RVA 0x0289D260
    public static UnityEngine.Quaternion GetLocalRotation(UnityEngine.GameObject go);
    // 0x0600043E  slot 65535  RVA 0x0289D288
    public static void SetRotation(UnityEngine.GameObject go, UnityEngine.Quaternion rotation);
    // 0x0600043F  slot 65535  RVA 0x0289D2E0
    public static UnityEngine.Quaternion GetRotation(UnityEngine.GameObject go);
    // 0x06000440  slot 65535  RVA 0x0289D308
    public static UnityEngine.Vector3 GetEulerAngles(UnityEngine.GameObject go);
    // 0x06000441  slot 65535  RVA 0x0289D330
    public static void SetEulerAngles(UnityEngine.GameObject go, UnityEngine.Vector3 eulerAngle);
    // 0x06000442  slot 65535  RVA 0x0289D380
    public static void SetEulerAngles(UnityEngine.GameObject go, float x, float y, float z);
    // 0x06000443  slot 65535  RVA 0x0289D3D0
    public static float GetEulerAnglesX(UnityEngine.GameObject go);
    // 0x06000444  slot 65535  RVA 0x0289D3F8
    public static void SetEulerAnglesX(UnityEngine.GameObject go, float x);
    // 0x06000445  slot 65535  RVA 0x0289D46C
    public static float GetEulerAnglesY(UnityEngine.GameObject go);
    // 0x06000446  slot 65535  RVA 0x0289D49C
    public static void SetEulerAnglesY(UnityEngine.GameObject go, float y);
    // 0x06000447  slot 65535  RVA 0x0289D510
    public static float GetEulerAnglesZ(UnityEngine.GameObject go);
    // 0x06000448  slot 65535  RVA 0x0289D540
    public static void SetEulerAnglesZ(UnityEngine.GameObject go, float z);
    // 0x06000449  slot 65535  RVA 0x0289D5B4
    public static void SetLocalEulerAngles(UnityEngine.GameObject go, float x, float y, float z);
    // 0x0600044A  slot 65535  RVA 0x0289D604
    public static void SetLocalEulerAngles(UnityEngine.GameObject go, UnityEngine.Vector3 eulerAngle);
    // 0x0600044B  slot 65535  RVA 0x0289D654
    public static UnityEngine.Vector3 GetLocalEulerAngles(UnityEngine.GameObject go);
    // 0x0600044C  slot 65535  RVA 0x0289D67C
    public static void SetLocalEulerAnglesX(UnityEngine.GameObject go, float x);
    // 0x0600044D  slot 65535  RVA 0x0289D6F0
    public static float GetLocalEulerAnglesX(UnityEngine.GameObject go);
    // 0x0600044E  slot 65535  RVA 0x0289D718
    public static void SetLocalEulerAnglesY(UnityEngine.GameObject go, float y);
    // 0x0600044F  slot 65535  RVA 0x0289D78C
    public static float GetLocalEulerAnglesY(UnityEngine.GameObject go);
    // 0x06000450  slot 65535  RVA 0x0289D7BC
    public static void SetLocalEulerAnglesZ(UnityEngine.GameObject go, float z);
    // 0x06000451  slot 65535  RVA 0x0289D830
    public static float GetLocalEulerAnglesZ(UnityEngine.GameObject go);
    // 0x06000452  slot 65535  RVA 0x0289D860
    public static UnityEngine.Vector3 InverseTransformDirection(UnityEngine.GameObject go, UnityEngine.Vector3 direction);
    // 0x06000453  slot 65535  RVA 0x0289D8B0
    public static UnityEngine.Vector3 InverseTransformDirection(UnityEngine.GameObject go, float x, float y, float z);
    // 0x06000454  slot 65535  RVA 0x0289D900
    public static UnityEngine.Vector3 InverseTransformPoint(UnityEngine.GameObject go, UnityEngine.Vector3 position);
    // 0x06000455  slot 65535  RVA 0x0289D950
    public static UnityEngine.Vector3 InverseTransformPoint(UnityEngine.GameObject go, float x, float y, float z);
    // 0x06000456  slot 65535  RVA 0x0289D9A0
    public static UnityEngine.Vector3 InverseTransformVector(UnityEngine.GameObject go, UnityEngine.Vector3 vector);
    // 0x06000457  slot 65535  RVA 0x0289D9F0
    public static UnityEngine.Vector3 InverseTransformVector(UnityEngine.GameObject go, float x, float y, float z);
    // 0x06000458  slot 65535  RVA 0x0289B39C
    public static void SetPositionAndRotation(UnityEngine.GameObject go, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000459  slot 65535  RVA 0x0289B7E0
    public static void ResetPosRotAndScale(UnityEngine.GameObject go);
    // 0x0600045A  slot 65535  RVA 0x0289DA9C
    public static UnityEngine.Vector3 TransformDirection(UnityEngine.GameObject go, UnityEngine.Vector3 direction);
    // 0x0600045B  slot 65535  RVA 0x0289DAEC
    public static UnityEngine.Vector3 TransformDirection(UnityEngine.GameObject go, float x, float y, float z);
    // 0x0600045C  slot 65535  RVA 0x0289DB3C
    public static UnityEngine.Vector3 TransformPoint(UnityEngine.GameObject go, UnityEngine.Vector3 position);
    // 0x0600045D  slot 65535  RVA 0x0289DB8C
    public static UnityEngine.Vector3 TransformPoint(UnityEngine.GameObject go, float x, float y, float z);
    // 0x0600045E  slot 65535  RVA 0x0289DBDC
    public static UnityEngine.Vector3 TransformVector(UnityEngine.GameObject go, UnityEngine.Vector3 vector);
    // 0x0600045F  slot 65535  RVA 0x0289DC2C
    public static UnityEngine.Vector3 TransformVector(UnityEngine.GameObject go, float x, float y, float z);
    // 0x06000460  slot 65535  RVA 0x0289DC7C
    public static UnityEngine.Vector3 GetForward(UnityEngine.GameObject go);
    // 0x06000461  slot 65535  RVA 0x0289DCA4
    public static void Rotate(UnityEngine.GameObject go, UnityEngine.Vector3 axis, float angle);
    // 0x06000462  slot 65535  RVA 0x0289DCFC
    public static void RotateAround(UnityEngine.GameObject go, UnityEngine.Vector3 point, UnityEngine.Vector3 axis, float angle);
    // 0x06000463  slot 65535  no body
    public static Everlasting.Base.TempList<T> GetComponentsInChildrenNonAlloc(UnityEngine.GameObject go, bool includeInactive);
    // 0x06000464  slot 65535  no body
    public static Everlasting.Base.TempList<T> GetComponentsNonAlloc(UnityEngine.GameObject go);
    // 0x06000465  slot 65535  RVA 0x0289DD7C
    public static UnityEngine.Transform GetChild(UnityEngine.GameObject go, int index);
    // 0x06000466  slot 65535  RVA 0x0289DDB4
    public static bool IsChildOf(UnityEngine.GameObject go, UnityEngine.GameObject target);
    // 0x06000467  slot 65535  RVA 0x0289DE04
    public static string GetPath(UnityEngine.GameObject go);
    // 0x06000468  slot 65535  no body
    public static T GetComponentInParent(UnityEngine.GameObject self, bool includeInactive);
    // 0x06000469  slot 65535  RVA 0x0289E000
    public static UnityEngine.Component GetComponentInParent(UnityEngine.GameObject self, System.Type type, bool includeInactive);
    // 0x0600046A  slot 65535  RVA 0x0289E118
    public static UnityEngine.Component GetComponentInParent(UnityEngine.GameObject self, System.Type[] ts);
    // 0x0600046B  slot 65535  no body
    public static System.Tuple<T1, T2> GetComponentInParent(UnityEngine.GameObject self);
    // 0x0600046C  slot 65535  no body
    public static System.Tuple<T1, T2, T3> GetComponentInParent(UnityEngine.GameObject self);
    // 0x0600046D  slot 65535  RVA 0x0289E278
    public static bool IsPartOfCurrentPrefabStage(UnityEngine.GameObject self);
    // 0x0600046E  slot 65535  RVA 0x0289E280
    public static UnityEngine.GameObject GetNearestPrefabRoot(UnityEngine.GameObject self);
    // 0x0600046F  slot 65535  RVA 0x0289E288
    public static UnityEngine.GameObject GetOutermostPrefabRoot(UnityEngine.GameObject self);
    // 0x06000470  slot 65535  RVA 0x0289E290
    public static UnityEngine.GameObject FindParent(UnityEngine.GameObject self, System.Func<UnityEngine.GameObject, bool> check);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000EE
  public sealed interface GraphicEx
  {
    // 0x06000471  slot 65535  RVA 0x0289E354
    public static void SetOpacity(UnityEngine.UI.Graphic graphic, float opacity);
    // 0x06000472  slot 65535  RVA 0x0289E3A8
    public static float GetOpacity(UnityEngine.UI.Graphic graphic);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000EF
  public sealed interface HashSetEx
  {
    // 0x06000473  slot 65535  no body
    public static void AddRange(System.Collections.Generic.ICollection<T> self, System.Collections.Generic.IEnumerable<T> elements);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F0
  public sealed interface ListEx
  {
    // 0x0400025D
    System.Random m_rnd;
    // 0x06000474  slot 65535  no body
    public static void Resize(System.Collections.Generic.List<T> list, int size, T element);
    // 0x06000475  slot 65535  no body
    public static int IndexOf(System.Collections.Generic.IList<T> list, System.Predicate<T> predicate);
    // 0x06000476  slot 65535  no body
    public static T FindFirst(System.Collections.Generic.IList<T> list, System.Predicate<T> predicate);
    // 0x06000477  slot 65535  no body
    public static void AddIfNotContains(System.Collections.Generic.IList<T> list, T item);
    // 0x06000478  slot 65535  no body
    public static T RandomGet(System.Collections.Generic.IList<T> list);
    // 0x06000479  slot 65535  no body
    public static void RemoveLast(System.Collections.Generic.IList<T> list);
    // 0x0600047A  slot 65535  no body
    public static bool IsNullOrEmpty(System.Collections.Generic.IList<T> list);
    // 0x0600047B  slot 65535  RVA 0x0289E3DC
    private static void .cctor();
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F1
  public sealed interface ObjectEx
  {
    // 0x0600047C  slot 65535  RVA 0x0289E450
    public static UnityEngine.Object Instantiate(UnityEngine.Object self);
    // 0x0600047D  slot 65535  RVA 0x0289E4B4
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.Transform parent);
    // 0x0600047E  slot 65535  RVA 0x0289E528
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.GameObject parent);
    // 0x0600047F  slot 65535  RVA 0x0289E5B8
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.Transform parent, bool instantiateInWorldSpace);
    // 0x06000480  slot 65535  RVA 0x0289E634
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.GameObject parent, bool instantiateInWorldSpace);
    // 0x06000481  slot 65535  RVA 0x0289E6CC
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000482  slot 65535  RVA 0x0289E788
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Transform parent);
    // 0x06000483  slot 65535  RVA 0x0289E854
    public static UnityEngine.Object Instantiate(UnityEngine.Object self, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.GameObject parent);
    // 0x06000484  slot 65535  no body
    public static T Instantiate(T self);
    // 0x06000485  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000486  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Transform parent);
    // 0x06000487  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.GameObject parent);
    // 0x06000488  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.Transform parent);
    // 0x06000489  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.GameObject parent);
    // 0x0600048A  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.Transform parent, bool worldPositionStays);
    // 0x0600048B  slot 65535  no body
    public static T Instantiate(T self, UnityEngine.GameObject parent, bool worldPositionStays);
    // 0x0600048C  slot 65535  RVA 0x0289E93C
    public static void Destroy(UnityEngine.Object self);
    // 0x0600048D  slot 65535  RVA 0x0289E9A0
    public static void Destroy(UnityEngine.Object self, float delay);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F2
  public sealed enum RectPositionType
  {
    // 0x0400025E
    int value__;
    // 0x0400025F
    Everlasting.Extend.RectPositionType Center;
    // 0x04000260
    Everlasting.Extend.RectPositionType Top;
    // 0x04000261
    Everlasting.Extend.RectPositionType Bottom;
    // 0x04000262
    Everlasting.Extend.RectPositionType Left;
    // 0x04000263
    Everlasting.Extend.RectPositionType Right;
    // 0x04000264
    Everlasting.Extend.RectPositionType TopLeft;
    // 0x04000265
    Everlasting.Extend.RectPositionType TopRight;
    // 0x04000266
    Everlasting.Extend.RectPositionType BottomLeft;
    // 0x04000267
    Everlasting.Extend.RectPositionType BottomRight;
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F3
  public sealed interface RectTransformEx
  {
    // 0x0600048E  slot 65535  RVA 0x028A47EC
    public static void SetSizeAsParent(UnityEngine.RectTransform rect);
    // 0x0600048F  slot 65535  RVA 0x028A4884
    public static UnityEngine.Vector2 GetRelativeLocalPosSelf(UnityEngine.Transform rect, UnityEngine.RectTransform targetRect);
    // 0x06000490  slot 65535  RVA 0x028A4958
    public static UnityEngine.Vector2 GetLocalRectPosition(UnityEngine.RectTransform target, Everlasting.Extend.RectPositionType offsetType);
    // 0x06000491  slot 65535  RVA 0x028A4AB4
    public static UnityEngine.Vector3 ScreenPointToUIWorldPosition(UnityEngine.Vector2 screenPoint, UnityEngine.Canvas rootCanvas, UnityEngine.Camera uiCamera);
    // 0x06000492  slot 65535  RVA 0x028A4BE4
    public static bool IsOutOfRectBound(UnityEngine.RectTransform boundRect, UnityEngine.RectTransform targetRect, Everlasting.Extend.RectPositionType prevRectPosition, UnityEngine.Vector2 extraOffset);
    // 0x06000493  slot 65535  RVA 0x028A4E4C
    public static UnityEngine.Vector3 RectPositionToWorld(UnityEngine.RectTransform rect, Everlasting.Extend.RectPositionType offsetType);
    // 0x06000494  slot 65535  RVA 0x028A4DF0
    public static UnityEngine.Vector3 RectPositionToWorld(UnityEngine.RectTransform rect, Everlasting.Extend.RectPositionType offsetType, UnityEngine.Vector2 extraOffset);
    // 0x06000495  slot 65535  RVA 0x028A4E7C
    public static UnityEngine.Vector2 GetPointInRect(UnityEngine.Rect rect, Everlasting.Extend.RectPositionType offsetType);
    // 0x06000496  slot 65535  RVA 0x028A4F8C
    public static void ConvertToAnchorMode(UnityEngine.RectTransform self);
    // 0x06000497  slot 65535  RVA 0x028A51F0
    public static bool IsPointInRectTransform(UnityEngine.RectTransform rectTransform, UnityEngine.Vector2 uiPos);
  }
}

  // token 0x020000F5
  private sealed struct <ReadToEndAsync>d__5
  {
    // 0x04000268
    int <>1__state;
    // 0x04000269
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<byte[]> <>t__builder;
    // 0x0400026A
    System.IO.Stream stream;
    // 0x0400026B
    byte[] <bytes>5__2;
    // 0x0400026C
    System.Runtime.CompilerServices.TaskAwaiter<int> <>u__1;
    // 0x0400026D
    System.IO.MemoryStream <ms>5__3;
    // 0x0400026E
    System.Runtime.CompilerServices.TaskAwaiter <>u__2;
    // 0x060004A3  slot 4  RVA 0x01F8D570
    private virtual sealed void MoveNext();
    // 0x060004A4  slot 5  RVA 0x01F8DA88
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x020000F6
  private sealed struct <CopyToByLengthAsync>d__10
  {
    // 0x0400026F
    int <>1__state;
    // 0x04000270
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000271
    byte[] buffer;
    // 0x04000272
    System.IO.Stream stream;
    // 0x04000273
    long length;
    // 0x04000274
    System.IO.Stream targetStream;
    // 0x04000275
    int <bufferSize>5__2;
    // 0x04000276
    System.Runtime.CompilerServices.TaskAwaiter<int> <>u__1;
    // 0x060004A5  slot 4  RVA 0x01F8D31C
    private virtual sealed void MoveNext();
    // 0x060004A6  slot 5  RVA 0x01F8D564
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.Extend
{
  // token 0x020000F4
  public sealed interface StreamEx
  {
    // 0x06000498  slot 65535  RVA 0x028A65E0
    public static void Write(System.IO.Stream stream, byte[] bytes);
    // 0x06000499  slot 65535  RVA 0x028A6610
    public static void Write(System.IO.Stream stream, int i);
    // 0x0600049A  slot 65535  RVA 0x028A66AC
    public static int Read(System.IO.Stream stream, byte[] bytes);
    // 0x0600049B  slot 65535  RVA 0x028A66DC
    public static System.Threading.Tasks.Task<int> ReadAsync(System.IO.Stream stream, byte[] bytes);
    // 0x0600049C  slot 65535  RVA 0x028A6704
    public static byte[] ReadToEnd(System.IO.Stream stream);
    // 0x0600049D  slot 65535  RVA 0x028A6928
    public static System.Threading.Tasks.Task<byte[]> ReadToEndAsync(System.IO.Stream stream);
    // 0x0600049E  slot 65535  RVA 0x028A6A4C
    public static void CopyToWithBuffer(System.IO.Stream stream, System.IO.Stream targetStream, byte[] buffer);
    // 0x0600049F  slot 65535  RVA 0x028A6AF4
    public static void CopyToByLength(System.IO.Stream stream, System.IO.Stream targetStream, long length, int bufferSize);
    // 0x060004A0  slot 65535  RVA 0x028A6B70
    public static void CopyToByLength(System.IO.Stream stream, System.IO.Stream targetStream, long length, byte[] buffer);
    // 0x060004A1  slot 65535  RVA 0x028A6C28
    public static System.Threading.Tasks.Task CopyToByLengthAsync(System.IO.Stream stream, System.IO.Stream targetStream, long length, int bufferSize);
    // 0x060004A2  slot 65535  RVA 0x028A6CA4
    public static System.Threading.Tasks.Task CopyToByLengthAsync(System.IO.Stream stream, System.IO.Stream targetStream, long length, byte[] buffer);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F7
  public sealed interface TransformEx
  {
    // 0x060004A7  slot 65535  RVA 0x028A7868
    public static bool IsDestroyed(UnityEngine.Transform transform);
    // 0x060004A8  slot 65535  RVA 0x028A78E0
    public static void AddChild(UnityEngine.Transform parent, UnityEngine.GameObject child);
    // 0x060004A9  slot 65535  RVA 0x028A791C
    public static void AddChild(UnityEngine.Transform parent, UnityEngine.Transform child);
    // 0x060004AA  slot 65535  RVA 0x028A7940
    public static void AddTo(UnityEngine.Transform child, UnityEngine.GameObject parent);
    // 0x060004AB  slot 65535  RVA 0x028A7980
    public static void AddTo(UnityEngine.Transform child, UnityEngine.Transform parent);
    // 0x060004AC  slot 65535  RVA 0x028A7998
    public static UnityEngine.Transform GetParent(UnityEngine.Transform child);
    // 0x060004AD  slot 65535  RVA 0x028A7A3C
    public static void SetParent(UnityEngine.Transform child, UnityEngine.GameObject parent);
    // 0x060004AE  slot 65535  RVA 0x028A7A7C
    public static void SetParentAndReset(UnityEngine.Transform child, UnityEngine.Transform parent);
    // 0x060004AF  slot 65535  RVA 0x028A7AAC
    public static void SetParentAndReset(UnityEngine.Transform child, UnityEngine.GameObject parent);
    // 0x060004B0  slot 65535  RVA 0x0289DA40
    public static void ResetPosRotAndScale(UnityEngine.Transform trans);
    // 0x060004B1  slot 65535  RVA 0x028A7AF4
    public static System.Collections.Generic.List<UnityEngine.Transform> GetChildren(UnityEngine.Transform transform);
    // 0x060004B2  slot 65535  RVA 0x028975FC
    public static Everlasting.Base.TempList<UnityEngine.Transform> GetChildrenNonAlloc(UnityEngine.Transform transform);
    // 0x060004B3  slot 65535  RVA 0x028A7BDC
    public static void GetChildren(UnityEngine.Transform transform, System.Collections.Generic.List<UnityEngine.Transform> list);
    // 0x060004B4  slot 65535  RVA 0x028A7CA8
    public static void ClearChildren(UnityEngine.Transform transform);
    // 0x060004B5  slot 65535  RVA 0x028A7DF0
    public static UnityEngine.Transform GetOrCreateChild(UnityEngine.Transform transform, string name);
    // 0x060004B6  slot 65535  RVA 0x0289C170
    public static UnityEngine.Transform FindChildRecursion(UnityEngine.Transform transform, string goName);
    // 0x060004B7  slot 65535  no body
    public static T GetOrAddComponent(UnityEngine.Transform transform);
    // 0x060004B8  slot 65535  RVA 0x028A7EE0
    public static UnityEngine.Component GetOrAddComponent(UnityEngine.Transform transform, System.Type type);
    // 0x060004B9  slot 65535  RVA 0x028A7FA8
    public static void RemoveSelf(UnityEngine.Transform transform);
    // 0x060004BA  slot 65535  RVA 0x028A8028
    public static void RemoveSelfNextFrame(UnityEngine.Transform transform);
    // 0x060004BB  slot 65535  RVA 0x028A80B0
    public static void CopyTransform(UnityEngine.Transform transform, UnityEngine.Transform target);
    // 0x060004BC  slot 65535  RVA 0x028A8108
    public static void SetPosition(UnityEngine.Transform transform, float x, float y, float z);
    // 0x060004BD  slot 65535  RVA 0x028A8120
    public static void SetPosition(UnityEngine.Transform transform, UnityEngine.Vector3 pos);
    // 0x060004BE  slot 65535  RVA 0x028A8138
    public static UnityEngine.Vector3 GetPosition(UnityEngine.Transform transform);
    // 0x060004BF  slot 65535  RVA 0x028A8150
    public static void SetPositionX(UnityEngine.Transform transform, float x);
    // 0x060004C0  slot 65535  RVA 0x028A8194
    public static float GetPositionX(UnityEngine.Transform transform);
    // 0x060004C1  slot 65535  RVA 0x028A81AC
    public static void SetPositionY(UnityEngine.Transform transform, float y);
    // 0x060004C2  slot 65535  RVA 0x028A81F0
    public static float GetPositionY(UnityEngine.Transform transform);
    // 0x060004C3  slot 65535  RVA 0x028A8214
    public static void SetPositionZ(UnityEngine.Transform transform, float z);
    // 0x060004C4  slot 65535  RVA 0x028A8258
    public static float GetPositionZ(UnityEngine.Transform transform);
    // 0x060004C5  slot 65535  RVA 0x028A827C
    public static void SetPositionXY(UnityEngine.Transform transform, float x, float y);
    // 0x060004C6  slot 65535  RVA 0x028A82C8
    public static void SetPositionXY(UnityEngine.Transform transform, UnityEngine.Vector2 xy);
    // 0x060004C7  slot 65535  RVA 0x028A8314
    public static UnityEngine.Vector2 GetPositionXY(UnityEngine.Transform transform);
    // 0x060004C8  slot 65535  RVA 0x028A832C
    public static void SetPositionXZ(UnityEngine.Transform transform, float x, float z);
    // 0x060004C9  slot 65535  RVA 0x028A8378
    public static void SetPositionXZ(UnityEngine.Transform transform, UnityEngine.Vector2 xz);
    // 0x060004CA  slot 65535  RVA 0x028A83C4
    public static UnityEngine.Vector2 GetPositionXZ(UnityEngine.Transform transform);
    // 0x060004CB  slot 65535  RVA 0x028A83E8
    public static void SetLocalPosition(UnityEngine.Transform transform, float x, float y, float z);
    // 0x060004CC  slot 65535  RVA 0x028A8400
    public static void SetLocalPosition(UnityEngine.Transform transform, UnityEngine.Vector3 pos);
    // 0x060004CD  slot 65535  RVA 0x028A8418
    public static UnityEngine.Vector3 GetLocalPosition(UnityEngine.Transform transform);
    // 0x060004CE  slot 65535  RVA 0x028A8430
    public static void SetLocalPositionX(UnityEngine.Transform transform, float x);
    // 0x060004CF  slot 65535  RVA 0x028A8474
    public static float GetLocalPositionX(UnityEngine.Transform transform);
    // 0x060004D0  slot 65535  RVA 0x028A848C
    public static void SetLocalPositionY(UnityEngine.Transform transform, float y);
    // 0x060004D1  slot 65535  RVA 0x028A84D0
    public static float GetLocalPositionY(UnityEngine.Transform transform);
    // 0x060004D2  slot 65535  RVA 0x028A84F4
    public static void SetLocalPositionZ(UnityEngine.Transform transform, float z);
    // 0x060004D3  slot 65535  RVA 0x028A8538
    public static float GetLocalPositionZ(UnityEngine.Transform transform);
    // 0x060004D4  slot 65535  RVA 0x028A855C
    public static void SetLocalPositionXY(UnityEngine.Transform transform, float x, float y);
    // 0x060004D5  slot 65535  RVA 0x028A85A8
    public static void SetLocalPositionXY(UnityEngine.Transform transform, UnityEngine.Vector2 xy);
    // 0x060004D6  slot 65535  RVA 0x028A85F4
    public static UnityEngine.Vector2 GetLocalPositionXY(UnityEngine.Transform transform);
    // 0x060004D7  slot 65535  RVA 0x028A860C
    public static void GetLocalPositionXYZ(UnityEngine.Transform transform, float x, float y, float z);
    // 0x060004D8  slot 65535  RVA 0x028A8654
    public static void GetPositionXYZ(UnityEngine.Transform transform, float x, float y, float z);
    // 0x060004D9  slot 65535  RVA 0x028A869C
    public static void SetLocalPositionXZ(UnityEngine.Transform transform, float x, float z);
    // 0x060004DA  slot 65535  RVA 0x028A86E8
    public static void SetLocalPositionXZ(UnityEngine.Transform transform, UnityEngine.Vector2 xz);
    // 0x060004DB  slot 65535  RVA 0x028A8734
    public static void SetOffsetLocalPositionXZ(UnityEngine.Transform transform, float x, float z);
    // 0x060004DC  slot 65535  RVA 0x028A8780
    public static UnityEngine.Vector2 GetLocalPositionXZ(UnityEngine.Transform transform);
    // 0x060004DD  slot 65535  RVA 0x028A87A4
    public static void SetLocalScale(UnityEngine.Transform transform, float scale);
    // 0x060004DE  slot 65535  RVA 0x028A87C4
    public static void SetLocalScale(UnityEngine.Transform transform, UnityEngine.Vector3 scale);
    // 0x060004DF  slot 65535  RVA 0x028A87DC
    public static void SetLocalScale(UnityEngine.Transform transform, float x, float y, float z);
    // 0x060004E0  slot 65535  RVA 0x028A87F4
    public static UnityEngine.Vector3 GetLocalScale(UnityEngine.Transform transform);
    // 0x060004E1  slot 65535  RVA 0x028A880C
    public static void SetLocalScaleX(UnityEngine.Transform transform, float x);
    // 0x060004E2  slot 65535  RVA 0x028A8850
    public static float GetLocalScaleX(UnityEngine.Transform transform);
    // 0x060004E3  slot 65535  RVA 0x028A8868
    public static void SetLocalScaleY(UnityEngine.Transform transform, float y);
    // 0x060004E4  slot 65535  RVA 0x028A88AC
    public static float GetLocalScaleY(UnityEngine.Transform transform);
    // 0x060004E5  slot 65535  RVA 0x028A88D0
    public static void SetLocalScaleZ(UnityEngine.Transform transform, float z);
    // 0x060004E6  slot 65535  RVA 0x028A8914
    public static float GetLocalScaleZ(UnityEngine.Transform transform);
    // 0x060004E7  slot 65535  RVA 0x028A8938
    public static void SetLocalScaleXY(UnityEngine.Transform transform, float x, float y);
    // 0x060004E8  slot 65535  RVA 0x028A8984
    public static void SetLocalScaleXY(UnityEngine.Transform transform, UnityEngine.Vector2 xy);
    // 0x060004E9  slot 65535  RVA 0x028A89D0
    public static UnityEngine.Vector2 GetLocalScaleXY(UnityEngine.Transform transform);
    // 0x060004EA  slot 65535  RVA 0x028A89E8
    public static void SetLocalScaleXZ(UnityEngine.Transform transform, float x, float z);
    // 0x060004EB  slot 65535  RVA 0x028A8A34
    public static void SetLocalScaleXZ(UnityEngine.Transform transform, UnityEngine.Vector2 xz);
    // 0x060004EC  slot 65535  RVA 0x028A8A80
    public static UnityEngine.Vector2 GetLocalScaleXZ(UnityEngine.Transform transform);
    // 0x060004ED  slot 65535  RVA 0x028A8AA4
    public static void SetLocalRotation(UnityEngine.Transform transform, UnityEngine.Quaternion rotation);
    // 0x060004EE  slot 65535  RVA 0x028A8ABC
    public static UnityEngine.Quaternion GetLocalRotation(UnityEngine.Transform transform);
    // 0x060004EF  slot 65535  RVA 0x028A8AD4
    public static void SetLocalEulerAngles(UnityEngine.Transform transform, float x, float y, float z);
    // 0x060004F0  slot 65535  RVA 0x028A8AEC
    public static void SetLocalEulerAngles(UnityEngine.Transform transform, UnityEngine.Vector3 eulerAngle);
    // 0x060004F1  slot 65535  RVA 0x028A8B04
    public static UnityEngine.Vector3 GetLocalEulerAngles(UnityEngine.Transform transform);
    // 0x060004F2  slot 65535  RVA 0x028A8B1C
    public static void SetLocalEulerAnglesX(UnityEngine.Transform transform, float x);
    // 0x060004F3  slot 65535  RVA 0x028A8B60
    public static float GetLocalEulerAnglesX(UnityEngine.Transform transform);
    // 0x060004F4  slot 65535  RVA 0x028A8B78
    public static void SetLocalEulerAnglesY(UnityEngine.Transform transform, float y);
    // 0x060004F5  slot 65535  RVA 0x028A8BBC
    public static float GetLocalEulerAnglesY(UnityEngine.Transform transform);
    // 0x060004F6  slot 65535  RVA 0x028A8BE0
    public static void SetLocalEulerAnglesZ(UnityEngine.Transform transform, float z);
    // 0x060004F7  slot 65535  RVA 0x028A8C24
    public static float GetLocalEulerAnglesZ(UnityEngine.Transform transform);
    // 0x060004F8  slot 65535  RVA 0x028A8C48
    public static UnityEngine.Vector3 GetForward(UnityEngine.Transform transform);
    // 0x060004F9  slot 65535  RVA 0x028A8C60
    public static void RotateY(UnityEngine.Transform transform, float y);
    // 0x060004FA  slot 65535  RVA 0x028A8C84
    public static UnityEngine.Bounds TransformBounds(UnityEngine.Transform self, UnityEngine.Bounds bounds);
    // 0x060004FB  slot 65535  RVA 0x028A8FEC
    public static UnityEngine.Bounds InverseTransformBounds(UnityEngine.Transform self, UnityEngine.Bounds bounds);
    // 0x060004FC  slot 65535  RVA 0x028A9354
    public static void LookAt(UnityEngine.Transform self, float x, float y, float z);
    // 0x060004FD  slot 65535  RVA 0x0289DE24
    public static string GetPath(UnityEngine.Transform self);
    // 0x060004FE  slot 65535  RVA 0x028A936C
    public static string GetPathUntilParent(UnityEngine.Transform self, UnityEngine.Transform parent, bool containParentSelf);
    // 0x060004FF  slot 65535  RVA 0x0289E148
    public static UnityEngine.Component GetComponentInParent(UnityEngine.Transform self, System.Type[] ts);
    // 0x06000500  slot 65535  no body
    public static System.Tuple<T1, T2> GetComponentInParent(UnityEngine.Transform self);
    // 0x06000501  slot 65535  no body
    public static System.Tuple<T1, T2, T3> GetComponentInParent(UnityEngine.Transform self);
    // 0x06000502  slot 65535  RVA 0x028A95E0
    public static void ForEachChild(UnityEngine.Transform self, System.Action<UnityEngine.Transform> callback);
    // 0x06000503  slot 65535  RVA 0x028A968C
    public static void ForEachChildRecursion(UnityEngine.Transform self, System.Action<UnityEngine.Transform> callback);
    // 0x06000504  slot 65535  RVA 0x028A9750
    public static UnityEngine.Transform FindParent(UnityEngine.Transform self, System.Func<UnityEngine.Transform, bool> check);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F8
  public sealed interface TypeEx
  {
    // 0x06000505  slot 65535  RVA 0x028A981C
    public static bool IsAssignableToGenericType(System.Type givenType, System.Type genericType);
  }
}

namespace Everlasting.Extend
{
  // token 0x020000F9
  public sealed interface UniTaskEx
  {
  }
}

namespace Everlasting.Events
{
  // token 0x020000FA
  internal interface IEventListener
  {
    // 0x06000506  slot 0  no body
    public virtual int get_Id();
    // 0x06000507  slot 1  no body
    public virtual System.Delegate get_UnderlyingDelegate();
    // 0x06000508  slot 2  no body
    public virtual void Invoke(object param);
    // 0x1700008A
    public T Id { get; set; }
    // 0x1700008B
    public T UnderlyingDelegate { get; set; }
  }
}

namespace Everlasting.Events
{
  // token 0x020000FB
  internal class EventListener
  {
    // 0x04000277
    System.Action<object> action;
    // 0x04000278
    int <Id>k__BackingField;
    // 0x06000509  slot 65535  RVA 0x0289AB1C
    public void .ctor(int id, System.Action<object> listener);
    // 0x0600050A  slot 4  RVA 0x0289AB58
    public virtual sealed int get_Id();
    // 0x0600050B  slot 5  RVA 0x0289AB60
    public virtual sealed System.Delegate get_UnderlyingDelegate();
    // 0x0600050C  slot 6  RVA 0x0289AB68
    public virtual sealed void Invoke(object param);
    // 0x1700008C
    public T Id { get; set; }
    // 0x1700008D
    public T UnderlyingDelegate { get; set; }
  }
}

namespace Everlasting.Events
{
  // token 0x020000FC
  internal class EventListener`1
  {
    // 0x04000279
    System.Action<TParam> action;
    // 0x0400027A
    int <Id>k__BackingField;
    // 0x0600050D  slot 65535  no body
    public void .ctor(int id, System.Action<TParam> listener);
    // 0x0600050E  slot 4  no body
    public virtual sealed int get_Id();
    // 0x0600050F  slot 5  no body
    public virtual sealed System.Delegate get_UnderlyingDelegate();
    // 0x06000510  slot 6  no body
    public virtual sealed void Invoke(object obj);
    // 0x1700008E
    public T Id { get; set; }
    // 0x1700008F
    public T UnderlyingDelegate { get; set; }
  }
}

  // token 0x020000FE
  private sealed class <>c__DisplayClass5_0
  {
    // 0x0400027C
    System.Action<object> listener;
    // 0x0600051F  slot 65535  RVA 0x01F8A7EC
    public void .ctor();
    // 0x06000520  slot 65535  RVA 0x01F8A7F4
    internal bool <RemoveListener>b__0(Everlasting.Events.IEventListener l);
  }

  // token 0x020000FF
  private sealed class <>c__DisplayClass6_0`1
  {
    // 0x0400027D
    System.Action<TParam> listener;
    // 0x06000521  slot 65535  no body
    public void .ctor();
    // 0x06000522  slot 65535  no body
    internal bool <RemoveListener>b__0(Everlasting.Events.IEventListener l);
  }

namespace Everlasting.Events
{
  // token 0x020000FD
  public sealed interface EventManager
  {
    // 0x0400027B
    System.Collections.Generic.Dictionary<int, Everlasting.Base.ReentrantLinkedList<Everlasting.Events.IEventListener>> listeners;
    // 0x06000511  slot 65535  RVA 0x02895D34
    public static Everlasting.Events.IEventListenerHandle AddListener(int id, System.Action<object> listener);
    // 0x06000512  slot 65535  no body
    public static Everlasting.Events.IEventListenerHandle AddListener(TId eid, System.Action<object> listener);
    // 0x06000513  slot 65535  no body
    public static Everlasting.Events.IEventListenerHandle AddListener(int id, System.Action<TParam> listener);
    // 0x06000514  slot 65535  no body
    public static Everlasting.Events.IEventListenerHandle AddListener(TId eid, System.Action<TParam> listener);
    // 0x06000515  slot 65535  RVA 0x0289ABCC
    public static void RemoveListener(int id, System.Action<object> listener);
    // 0x06000516  slot 65535  no body
    public static void RemoveListener(int id, System.Action<TParam> listener);
    // 0x06000517  slot 65535  no body
    public static void RemoveListener(TId eid, System.Action<object> listener);
    // 0x06000518  slot 65535  no body
    public static void RemoveListener(TId eid, System.Action<TParam> listener);
    // 0x06000519  slot 65535  RVA 0x0289520C
    public static void RemoveListener(Everlasting.Events.IEventListenerHandle handle);
    // 0x0600051A  slot 65535  RVA 0x0289AD54
    public static void Send(int id, object param);
    // 0x0600051B  slot 65535  no body
    public static void Send(TId eid, object param);
    // 0x0600051C  slot 65535  RVA 0x0289B008
    public static int GetListenerCount(int id);
    // 0x0600051D  slot 65535  no body
    public static int GetListenerCount(TId eid);
    // 0x0600051E  slot 65535  RVA 0x0289B0CC
    private static void .cctor();
  }
}

namespace Everlasting.Events
{
  // token 0x02000100
  public interface IEventListenerHandle
  {
  }
}

  // token 0x02000102
  public sealed enum FitMode
  {
    // 0x04000285
    int value__;
    // 0x04000286
    FitMode Unconstrained;
    // 0x04000287
    FitMode MinSize;
    // 0x04000288
    FitMode PreferredSize;
  }

namespace Everlasting.Components
{
  // token 0x02000101
  public class TargetContentSizeFitter : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400027E
    FitMode m_HorizontalFit;
    // 0x0400027F
    FitMode m_VerticalFit;
    // 0x04000280
    int m_HorizontalPadding;
    // 0x04000281
    int m_VerticalPadding;
    // 0x04000282
    UnityEngine.RectTransform m_TargetRect;
    // 0x04000283
    UnityEngine.RectTransform m_SourceRect;
    // 0x04000284
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x06000523  slot 65535  RVA 0x028A7280
    public FitMode get_horizontalFit();
    // 0x06000524  slot 65535  RVA 0x028A7288
    public void set_horizontalFit(FitMode value);
    // 0x06000525  slot 65535  RVA 0x028A7328
    public FitMode get_verticalFit();
    // 0x06000526  slot 65535  RVA 0x028A7330
    public void set_verticalFit(FitMode value);
    // 0x06000527  slot 65535  RVA 0x028A7348
    public int get_horizontalPadding();
    // 0x06000528  slot 65535  RVA 0x028A7350
    public void set_horizontalPadding(int value);
    // 0x06000529  slot 65535  RVA 0x028A7368
    public int get_verticalPadding();
    // 0x0600052A  slot 65535  RVA 0x028A7370
    public void set_verticalPadding(int value);
    // 0x0600052B  slot 65535  RVA 0x028A7388
    protected void .ctor();
    // 0x0600052C  slot 5  RVA 0x028A7390
    protected virtual void OnEnable();
    // 0x0600052D  slot 7  RVA 0x028A73B8
    protected virtual void OnDisable();
    // 0x0600052E  slot 10  RVA 0x028A7438
    protected virtual void OnRectTransformDimensionsChange();
    // 0x0600052F  slot 65535  RVA 0x028A743C
    private void HandleSelfFittingAlongAxis(int axis);
    // 0x06000530  slot 19  RVA 0x028A7518
    public virtual void SetLayoutHorizontal();
    // 0x06000531  slot 20  RVA 0x028A7548
    public virtual void SetLayoutVertical();
    // 0x06000532  slot 65535  RVA 0x028A72A0
    protected void SetDirty();
    // 0x17000090
    public T horizontalFit { get; set; }
    // 0x17000091
    public T verticalFit { get; set; }
    // 0x17000092
    public T horizontalPadding { get; set; }
    // 0x17000093
    public T verticalPadding { get; set; }
  }
}

namespace Everlasting.Components
{
  // token 0x02000103
  public class UIGrayable : UnityEngine.MonoBehaviour
  {
    // 0x04000289
    UnityEngine.UI.Button referenceButton;
    // 0x0400028A
    UnityEngine.UI.Graphic refClickMask;
    // 0x0400028B
    UnityEngine.UI.Graphic[] graphics;
    // 0x0400028C
    Everlasting.DOTweenEx.DOTweener tweener;
    // 0x0400028D
    UnityEngine.Material grayMaterial;
    // 0x0400028E
    bool _isGray;
    // 0x0400028F
    System.Collections.Generic.Dictionary<UnityEngine.UI.Graphic, UnityEngine.Material> _materials;
    // 0x06000533  slot 65535  RVA 0x01F846D4
    private void Awake();
    // 0x06000534  slot 65535  RVA 0x01F847F0
    private void OnEnable();
    // 0x06000535  slot 65535  RVA 0x01F84A9C
    private void OnDisable();
    // 0x06000536  slot 65535  RVA 0x01F84B34
    public bool get_IsGray();
    // 0x06000537  slot 65535  RVA 0x01F84888
    public void set_IsGray(bool value);
    // 0x06000538  slot 65535  RVA 0x01F846D8
    private void RecordMaterials();
    // 0x06000539  slot 65535  RVA 0x01F84B3C
    public void .ctor();
    // 0x17000094
    public T IsGray { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x02000104
  public interface IRecyclePoolNode`1
  {
    // 0x0600053A  slot 0  no body
    public virtual T get_NextNode();
    // 0x17000095
    public T NextNode { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x02000105
  public sealed struct RecyclePool`1
  {
    // 0x04000290
    int size;
    // 0x04000291
    T root;
    // 0x0600053B  slot 65535  no body
    public int get_Size();
    // 0x0600053C  slot 65535  no body
    public bool TryPop(T result);
    // 0x0600053D  slot 65535  no body
    public void Recycle(T item);
    // 0x17000096
    public T Size { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x02000106
  public sealed struct SerializableType
  {
    // 0x04000292
    string m_AssemblyQualifiedName;
    // 0x04000293
    System.Type m_SystemType;
    // 0x0600053E  slot 65535  RVA 0x028A6258
    public System.Type get_SystemType();
    // 0x0600053F  slot 65535  RVA 0x028A6340
    public void set_SystemType(System.Type value);
    // 0x06000540  slot 65535  RVA 0x028A63C4
    public void .ctor(System.Type _SystemType);
    // 0x06000541  slot 0  RVA 0x028A6408
    public virtual bool Equals(object obj);
    // 0x06000542  slot 65535  RVA 0x028A6490
    public bool Equals(Everlasting.Base.SerializableType _Object);
    // 0x06000543  slot 65535  RVA 0x028A6520
    public static bool op_Equality(Everlasting.Base.SerializableType a, Everlasting.Base.SerializableType b);
    // 0x06000544  slot 65535  RVA 0x028A6550
    public static bool op_Inequality(Everlasting.Base.SerializableType a, Everlasting.Base.SerializableType b);
    // 0x06000545  slot 2  RVA 0x028A6584
    public virtual int GetHashCode();
    // 0x17000097
    public T SystemType { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x02000107
  public class Singleton`1
  {
    // 0x04000294
    T instance;
    // 0x06000546  slot 65535  no body
    public static T get_Instance();
    // 0x06000547  slot 65535  no body
    protected void .ctor();
    // 0x06000548  slot 65535  no body
    private static void .cctor();
    // 0x17000098
    public T Instance { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x02000108
  public class SortedMultiDictionary`2
  {
    // 0x04000295
    System.Collections.Generic.SortedDictionary<T, System.Collections.Generic.List<K>> dictionary;
    // 0x04000296
    System.Collections.Generic.Queue<System.Collections.Generic.List<K>> queue;
    // 0x06000549  slot 65535  no body
    public System.Collections.Generic.SortedDictionary<T, System.Collections.Generic.List<K>> GetDictionary();
    // 0x0600054A  slot 65535  no body
    public void Add(T t, K k);
    // 0x0600054B  slot 65535  no body
    public System.Collections.Generic.KeyValuePair<T, System.Collections.Generic.List<K>> First();
    // 0x0600054C  slot 65535  no body
    public T FirstKey();
    // 0x0600054D  slot 65535  no body
    public int get_Count();
    // 0x0600054E  slot 65535  no body
    private System.Collections.Generic.List<K> FetchList();
    // 0x0600054F  slot 65535  no body
    private void RecycleList(System.Collections.Generic.List<K> list);
    // 0x06000550  slot 65535  no body
    public bool Remove(T t, K k);
    // 0x06000551  slot 65535  no body
    public bool Remove(T t);
    // 0x06000552  slot 65535  no body
    public K[] GetAll(T t);
    // 0x06000553  slot 65535  no body
    public System.Collections.Generic.List<K> get_Item(T t);
    // 0x06000554  slot 65535  no body
    public K GetOne(T t);
    // 0x06000555  slot 65535  no body
    public bool Contains(T t, K k);
    // 0x06000556  slot 65535  no body
    public bool ContainsKey(T t);
    // 0x06000557  slot 65535  no body
    public void Clear();
    // 0x06000558  slot 65535  no body
    public KeyCollection<T, System.Collections.Generic.List<K>> get_Keys();
    // 0x06000559  slot 65535  no body
    public void .ctor();
    // 0x17000099
    public T Count { get; set; }
    // 0x1700009A
    public T Item { get; set; }
    // 0x1700009B
    public ReturnType Keys { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x02000109
  public class SubReadOnlyStream : System.IO.Stream
  {
    // 0x04000297
    long m_offset;
    // 0x04000298
    bool m_leaveOpen;
    // 0x04000299
    long m_length;
    // 0x0400029A
    System.IO.Stream m_actualStream;
    // 0x0400029B
    long m_position;
    // 0x0600055A  slot 65535  RVA 0x028A6DD0
    public void .ctor(System.IO.Stream actualStream, long offset, long length, bool leaveOpen);
    // 0x0600055B  slot 10  RVA 0x028A6E8C
    public virtual long get_Length();
    // 0x0600055C  slot 11  RVA 0x028A6F38
    public virtual long get_Position();
    // 0x0600055D  slot 12  RVA 0x028A6F64
    public virtual void set_Position(long value);
    // 0x0600055E  slot 7  RVA 0x028A6FA8
    public virtual bool get_CanRead();
    // 0x0600055F  slot 8  RVA 0x028A6FC8
    public virtual bool get_CanSeek();
    // 0x06000560  slot 9  RVA 0x028A6FE8
    public virtual bool get_CanWrite();
    // 0x06000561  slot 30  RVA 0x028A6FF0
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x06000562  slot 28  RVA 0x028A7084
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000563  slot 29  RVA 0x028A7174
    public virtual void SetLength(long value);
    // 0x06000564  slot 32  RVA 0x028A71B4
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x06000565  slot 20  RVA 0x028A71F4
    public virtual void Flush();
    // 0x06000566  slot 19  RVA 0x028A7234
    protected virtual void Dispose(bool disposing);
    // 0x06000567  slot 65535  RVA 0x028A6EB0
    private void ThrowIfDisposed();
    // 0x1700009C
    public T Length { get; set; }
    // 0x1700009D
    public T Position { get; set; }
    // 0x1700009E
    public T CanRead { get; set; }
    // 0x1700009F
    public T CanSeek { get; set; }
    // 0x170000A0
    public T CanWrite { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x0200010A
  public class AlignedUnsafeMemoryStreamReader
  {
    // 0x0400029C
    byte[] bytes;
    // 0x0400029D
    int offset;
    // 0x06000568  slot 65535  RVA 0x028939B0
    private void CheckSize(int size);
    // 0x06000569  slot 65535  RVA 0x02893A1C
    public void .ctor(byte[] bytes);
    // 0x0600056A  slot 65535  RVA 0x02893A48
    public int ReadInt();
    // 0x0600056B  slot 65535  RVA 0x02893AA4
    public uint ReadUInt();
    // 0x0600056C  slot 65535  RVA 0x02893B00
    public float ReadFloat();
    // 0x0600056D  slot 65535  RVA 0x02893B5C
    public bool ReadBool();
    // 0x0600056E  slot 65535  RVA 0x02893B78
    public long ReadLong();
    // 0x0600056F  slot 65535  RVA 0x02893BD4
    public ulong ReadULong();
    // 0x06000570  slot 65535  RVA 0x02893C30
    public string ReadString();
    // 0x06000571  slot 65535  no body
    public T ReadStruct();
  }
}

namespace Everlasting.Base
{
  // token 0x0200010B
  public interface ICancelableTask
  {
    // 0x06000572  slot 0  no body
    public virtual void Cancel();
    // 0x06000573  slot 1  no body
    public virtual Cysharp.Threading.Tasks.UniTaskStatus GetStatus();
  }
}

  // token 0x0200010D
  private sealed struct <CancelAsync>d__5
  {
    // 0x040002A1
    int <>1__state;
    // 0x040002A2
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002A3
    Everlasting.Base.CancelableTask <>4__this;
    // 0x040002A4
    Awaiter<bool> <>u__1;
    // 0x0600057A  slot 4  RVA 0x01F89BA4
    private virtual sealed void MoveNext();
    // 0x0600057B  slot 5  RVA 0x01F8A088
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200010E
  private sealed struct <RunAsync>d__7
  {
    // 0x040002A5
    int <>1__state;
    // 0x040002A6
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002A7
    Everlasting.Base.CancelableTask <>4__this;
    // 0x040002A8
    Awaiter <>u__1;
    // 0x0600057C  slot 4  RVA 0x01F8A094
    private virtual sealed void MoveNext();
    // 0x0600057D  slot 5  RVA 0x01F8A76C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.Base
{
  // token 0x0200010C
  public class CancelableTask
  {
    // 0x0400029E
    System.Threading.CancellationTokenSource source;
    // 0x0400029F
    Cysharp.Threading.Tasks.UniTask task;
    // 0x040002A0
    System.Func<System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> func;
    // 0x06000574  slot 65535  RVA 0x0289654C
    public void .ctor(System.Func<System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000575  slot 4  RVA 0x02898A44
    public virtual sealed void Cancel();
    // 0x06000576  slot 65535  RVA 0x02898B2C
    public Cysharp.Threading.Tasks.UniTask CancelAsync();
    // 0x06000577  slot 65535  RVA 0x02898C8C
    public void Run();
    // 0x06000578  slot 65535  RVA 0x02898CA4
    public Cysharp.Threading.Tasks.UniTask RunAsync();
    // 0x06000579  slot 5  RVA 0x02898E04
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus();
  }
}

  // token 0x02000110
  private sealed struct <CancelAsync>d__5
  {
    // 0x040002AC
    int <>1__state;
    // 0x040002AD
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002AE
    Everlasting.Base.CancelableTask<T1> <>4__this;
    // 0x040002AF
    Awaiter<bool> <>u__1;
    // 0x06000584  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000585  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000111
  private sealed struct <RunAsync>d__7
  {
    // 0x040002B0
    int <>1__state;
    // 0x040002B1
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002B2
    Everlasting.Base.CancelableTask<T1> <>4__this;
    // 0x040002B3
    T1 t1;
    // 0x040002B4
    Awaiter <>u__1;
    // 0x06000586  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000587  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.Base
{
  // token 0x0200010F
  public class CancelableTask`1
  {
    // 0x040002A9
    System.Threading.CancellationTokenSource source;
    // 0x040002AA
    Cysharp.Threading.Tasks.UniTask task;
    // 0x040002AB
    System.Func<System.Threading.CancellationToken, T1, Cysharp.Threading.Tasks.UniTask> func;
    // 0x0600057E  slot 65535  no body
    public void .ctor(System.Func<System.Threading.CancellationToken, T1, Cysharp.Threading.Tasks.UniTask> func);
    // 0x0600057F  slot 4  no body
    public virtual sealed void Cancel();
    // 0x06000580  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask CancelAsync();
    // 0x06000581  slot 65535  no body
    public void Run(T1 t1);
    // 0x06000582  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask RunAsync(T1 t1);
    // 0x06000583  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus();
  }
}

  // token 0x02000113
  private sealed struct <CancelAsync>d__5
  {
    // 0x040002B8
    int <>1__state;
    // 0x040002B9
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002BA
    Everlasting.Base.CancelableTask<T1, T2> <>4__this;
    // 0x040002BB
    Awaiter<bool> <>u__1;
    // 0x0600058E  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600058F  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000114
  private sealed struct <RunAsync>d__7
  {
    // 0x040002BC
    int <>1__state;
    // 0x040002BD
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002BE
    Everlasting.Base.CancelableTask<T1, T2> <>4__this;
    // 0x040002BF
    T1 t1;
    // 0x040002C0
    T2 t2;
    // 0x040002C1
    Awaiter <>u__1;
    // 0x06000590  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000591  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.Base
{
  // token 0x02000112
  public class CancelableTask`2
  {
    // 0x040002B5
    System.Threading.CancellationTokenSource source;
    // 0x040002B6
    Cysharp.Threading.Tasks.UniTask task;
    // 0x040002B7
    System.Func<System.Threading.CancellationToken, T1, T2, Cysharp.Threading.Tasks.UniTask> func;
    // 0x06000588  slot 65535  no body
    public void .ctor(System.Func<System.Threading.CancellationToken, T1, T2, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000589  slot 4  no body
    public virtual sealed void Cancel();
    // 0x0600058A  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask CancelAsync();
    // 0x0600058B  slot 65535  no body
    public void Run(T1 t1, T2 t2);
    // 0x0600058C  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask RunAsync(T1 t1, T2 t2);
    // 0x0600058D  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus();
  }
}

  // token 0x02000116
  private sealed struct <CancelAsync>d__5
  {
    // 0x040002C5
    int <>1__state;
    // 0x040002C6
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002C7
    Everlasting.Base.CancelableTask<T1, T2, T3> <>4__this;
    // 0x040002C8
    Awaiter<bool> <>u__1;
    // 0x06000598  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000599  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000117
  private sealed struct <RunAsync>d__7
  {
    // 0x040002C9
    int <>1__state;
    // 0x040002CA
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x040002CB
    Everlasting.Base.CancelableTask<T1, T2, T3> <>4__this;
    // 0x040002CC
    T1 t1;
    // 0x040002CD
    T2 t2;
    // 0x040002CE
    T3 t3;
    // 0x040002CF
    Awaiter <>u__1;
    // 0x0600059A  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600059B  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Everlasting.Base
{
  // token 0x02000115
  public class CancelableTask`3
  {
    // 0x040002C2
    System.Threading.CancellationTokenSource source;
    // 0x040002C3
    Cysharp.Threading.Tasks.UniTask task;
    // 0x040002C4
    System.Func<System.Threading.CancellationToken, T1, T2, T3, Cysharp.Threading.Tasks.UniTask> func;
    // 0x06000592  slot 65535  no body
    public void .ctor(System.Func<System.Threading.CancellationToken, T1, T2, T3, Cysharp.Threading.Tasks.UniTask> func);
    // 0x06000593  slot 4  no body
    public virtual sealed void Cancel();
    // 0x06000594  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask CancelAsync();
    // 0x06000595  slot 65535  no body
    public void Run(T1 t1, T2 t2, T3 t3);
    // 0x06000596  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask RunAsync(T1 t1, T2 t2, T3 t3);
    // 0x06000597  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus();
  }
}

namespace Everlasting.Base.Threading
{
  // token 0x02000118
  public class TaskQueue
  {
    // 0x040002D0
    System.Collections.Concurrent.ConcurrentQueue<System.Action> queue;
    // 0x040002D1
    int _delegateQueuedOrRunning;
    // 0x0600059C  slot 65535  RVA 0x028A7550
    public void Enqueue(System.Action job);
    // 0x0600059D  slot 65535  RVA 0x028A7660
    public bool get_IsEmpty();
    // 0x0600059E  slot 65535  RVA 0x028A76B4
    private void ProcessQueuedItems();
    // 0x0600059F  slot 65535  RVA 0x028A77EC
    public void .ctor();
    // 0x060005A0  slot 65535  RVA 0x028A7864
    private void <ProcessQueuedItems>b__5_0(System.Threading.Tasks.Task t);
    // 0x170000A1
    public T IsEmpty { get; set; }
  }
}