// AK.Wwise.Unity.MonoBehaviour.dll (63 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public sealed enum MultiPositionTypeLabel
  {
    // 0x04000001
    int value__;
    // 0x04000002
    MultiPositionTypeLabel Simple_Mode;
    // 0x04000003
    MultiPositionTypeLabel Large_Mode;
    // 0x04000004
    MultiPositionTypeLabel MultiPosition_Mode;
  }

  // token 0x02000003
  public class AkMultiPosEvent
  {
    // 0x04000005
    bool eventIsPlaying;
    // 0x04000006
    System.Collections.Generic.List<AkAmbient> list;
    // 0x06000001  slot 65535  RVA 0x0485A04C
    public void FinishedPlaying(object in_cookie, AkCallbackType in_type, object in_info);
    // 0x06000002  slot 65535  RVA 0x04853464
    public void .ctor();
  }

  // token 0x02000004
  public class AkAmbient : AkEvent
  {
    // 0x04000007
    System.Collections.Generic.Dictionary<uint, AkMultiPosEvent> multiPosEventTree;
    // 0x04000008
    AkMultiPositionType MultiPositionType;
    // 0x04000009
    MultiPositionTypeLabel multiPositionTypeLabel;
    // 0x0400000A
    UnityEngine.Color SPHERE_DEFAULT_COLOR;
    // 0x0400000B
    UnityEngine.Color attenuationSphereColor;
    // 0x0400000C
    AkAmbientLargeModePositioner[] LargeModePositions;
    // 0x0400000D
    System.Collections.Generic.List<UnityEngine.Vector3> multiPositionArray;
    // 0x06000003  slot 8  RVA 0x04853158
    public virtual void OnEnable();
    // 0x06000004  slot 6  RVA 0x04853730
    protected virtual void Start();
    // 0x06000005  slot 65535  RVA 0x04853C30
    private void OnDisable();
    // 0x06000006  slot 4  RVA 0x04853E44
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x06000007  slot 65535  RVA 0x048542E8
    public void OnDrawGizmosSelected();
    // 0x06000008  slot 65535  RVA 0x048534DC
    public AkPositionArray BuildMultiDirectionArray(AkMultiPosEvent eventPosList);
    // 0x06000009  slot 65535  RVA 0x04853964
    private AkPositionArray BuildAkPositionArray();
    // 0x0600000A  slot 65535  RVA 0x048543DC
    public void .ctor();
    // 0x0600000B  slot 65535  RVA 0x048544FC
    private static void .cctor();
  }

  // token 0x02000005
  public class AkAmbientLargeModePositioner : UnityEngine.MonoBehaviour
  {
    // 0x0600000C  slot 65535  RVA 0x04854370
    public UnityEngine.Vector3 get_Position();
    // 0x0600000D  slot 65535  RVA 0x04854394
    public UnityEngine.Vector3 get_Forward();
    // 0x0600000E  slot 65535  RVA 0x048543B8
    public UnityEngine.Vector3 get_Up();
    // 0x0600000F  slot 65535  RVA 0x048545C0
    public void .ctor();
    // 0x17000001
    public T Position { get; set; }
    // 0x17000002
    public T Forward { get; set; }
    // 0x17000003
    public T Up { get; set; }
  }

  // token 0x02000007
  public class BaseListenerList
  {
    // 0x04000014
    System.Collections.Generic.List<ulong> listenerIdList;
    // 0x04000015
    System.Collections.Generic.List<AkAudioListener> listenerList;
    // 0x0600001C  slot 65535  RVA 0x04862FDC
    public System.Collections.Generic.List<AkAudioListener> get_ListenerList();
    // 0x0600001D  slot 4  RVA 0x04858DE4
    public virtual bool Add(AkAudioListener listener);
    // 0x0600001E  slot 5  RVA 0x04858FDC
    public virtual bool Remove(AkAudioListener listener);
    // 0x0600001F  slot 65535  RVA 0x04858CA8
    public ulong[] GetListenerIds();
    // 0x06000020  slot 65535  RVA 0x048590C0
    public void .ctor();
    // 0x17000005
    public T ListenerList { get; set; }
  }

  // token 0x02000008
  public class DefaultListenerList : BaseListenerList
  {
    // 0x06000021  slot 4  RVA 0x04862FE4
    public virtual bool Add(AkAudioListener listener);
    // 0x06000022  slot 5  RVA 0x048630B4
    public virtual bool Remove(AkAudioListener listener);
    // 0x06000023  slot 65535  RVA 0x04854F54
    public void .ctor();
  }

  // token 0x02000006
  public class AkAudioListener : UnityEngine.MonoBehaviour
  {
    // 0x0400000E
    DefaultListenerList defaultListeners;
    // 0x0400000F
    ulong akGameObjectID;
    // 0x04000010
    System.Collections.Generic.List<AkGameObj> EmittersToStartListeningTo;
    // 0x04000011
    System.Collections.Generic.List<AkGameObj> EmittersToStopListeningTo;
    // 0x04000012
    bool isDefaultListener;
    // 0x04000013
    int listenerId;
    // 0x06000010  slot 65535  RVA 0x048545C8
    public static DefaultListenerList get_DefaultListeners();
    // 0x06000011  slot 65535  RVA 0x0485462C
    public void StartListeningToEmitter(AkGameObj emitter);
    // 0x06000012  slot 65535  RVA 0x048546B8
    public void StopListeningToEmitter(AkGameObj emitter);
    // 0x06000013  slot 65535  RVA 0x04854744
    public void SetIsDefaultListener(bool isDefault);
    // 0x06000014  slot 65535  RVA 0x04854898
    private void Awake();
    // 0x06000015  slot 65535  RVA 0x04854A48
    public void OnEnable();
    // 0x06000016  slot 65535  RVA 0x04854B1C
    public void OnDisable();
    // 0x06000017  slot 65535  RVA 0x04854BF0
    private void Update();
    // 0x06000018  slot 65535  RVA 0x04854D68
    public ulong GetAkGameObjectID();
    // 0x06000019  slot 65535  RVA 0x04854D70
    public void Migrate14();
    // 0x0600001A  slot 65535  RVA 0x04854E3C
    public void .ctor();
    // 0x0600001B  slot 65535  RVA 0x04854EE4
    private static void .cctor();
    // 0x17000004
    public T DefaultListeners { get; set; }
  }

  // token 0x02000009
  public class AkBank : AkTriggerHandler
  {
    // 0x04000016
    AK.Wwise.Bank data;
    // 0x04000017
    bool decodeBank;
    // 0x04000018
    bool loadAsynchronous;
    // 0x04000019
    bool saveDecodedBank;
    // 0x0400001A
    System.Collections.Generic.List<int> unloadTriggerList;
    // 0x0400001B
    string bankNameInternal;
    // 0x0400001C
    byte[] valueGuidInternal;
    // 0x06000024  slot 5  RVA 0x04854F58
    protected virtual void Awake();
    // 0x06000025  slot 6  RVA 0x04855574
    protected virtual void Start();
    // 0x06000026  slot 4  RVA 0x04855694
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x06000027  slot 65535  RVA 0x04855678
    public void UnloadBank(UnityEngine.GameObject in_gameObject);
    // 0x06000028  slot 7  RVA 0x048556D8
    protected virtual void OnDestroy();
    // 0x06000029  slot 65535  RVA 0x04855B8C
    public string get_bankName();
    // 0x0600002A  slot 65535  RVA 0x04855BF8
    public byte[] get_valueGuid();
    // 0x0600002B  slot 65535  RVA 0x04855CB8
    public void .ctor();
    // 0x17000006
    public T bankName { get; set; }
    // 0x17000007
    public T valueGuid { get; set; }
  }

  // token 0x0200000A
  public class AkEarlyReflections : UnityEngine.MonoBehaviour
  {
    // 0x0400001D
    AK.Wwise.AuxBus reflectionsAuxBus;
    // 0x0400001E
    float reflectionsVolume;
    // 0x0600002C  slot 65535  RVA 0x04855ED4
    private void OnEnable();
    // 0x0600002D  slot 65535  RVA 0x04855FCC
    public void SetEarlyReflectionsVolume(float volume);
    // 0x0600002E  slot 65535  RVA 0x04856068
    public void .ctor();
  }

  // token 0x0200000B
  public class AkEmitterObstructionOcclusion : AkObstructionOcclusion
  {
    // 0x0400001F
    AkGameObj m_gameObj;
    // 0x0600002F  slot 65535  RVA 0x048560D4
    private void Awake();
    // 0x06000030  slot 4  RVA 0x0485618C
    protected virtual void UpdateCurrentListenerList();
    // 0x06000031  slot 5  RVA 0x04856508
    protected virtual void SetObstructionOcclusion(System.Collections.Generic.KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair);
    // 0x06000032  slot 65535  RVA 0x04856730
    public void .ctor();
  }

  // token 0x0200000D
  public class AkEnvironment_CompareByPriority
  {
    // 0x0600003C  slot 5  RVA 0x04863184
    public virtual int Compare(AkEnvironment a, AkEnvironment b);
    // 0x0600003D  slot 65535  RVA 0x04856A98
    public void .ctor();
  }

  // token 0x0200000E
  public class AkEnvironment_CompareBySelectionAlgorithm : AkEnvironment_CompareByPriority
  {
    // 0x0600003E  slot 5  RVA 0x04863220
    public virtual int Compare(AkEnvironment a, AkEnvironment b);
    // 0x0600003F  slot 65535  RVA 0x04856AA0
    public void .ctor();
  }

  // token 0x0200000C
  public class AkEnvironment : UnityEngine.MonoBehaviour
  {
    // 0x04000020
    int MAX_NB_ENVIRONMENTS;
    // 0x04000021
    AkEnvironment_CompareByPriority s_compareByPriority;
    // 0x04000022
    AkEnvironment_CompareBySelectionAlgorithm s_compareBySelectionAlgorithm;
    // 0x04000023
    bool excludeOthers;
    // 0x04000024
    bool isDefault;
    // 0x04000025
    AK.Wwise.AuxBus data;
    // 0x04000026
    UnityEngine.Collider <Collider>k__BackingField;
    // 0x04000027
    int priority;
    // 0x04000028
    int auxBusIdInternal;
    // 0x04000029
    byte[] valueGuidInternal;
    // 0x06000033  slot 65535  RVA 0x04856830
    public UnityEngine.Collider get_Collider();
    // 0x06000034  slot 65535  RVA 0x04856838
    private void set_Collider(UnityEngine.Collider value);
    // 0x06000035  slot 65535  RVA 0x04856840
    public void Awake();
    // 0x06000036  slot 65535  RVA 0x04856894
    public int get_m_auxBusID();
    // 0x06000037  slot 65535  RVA 0x048568A8
    public byte[] get_valueGuid();
    // 0x06000038  slot 65535  RVA 0x04856968
    public uint GetAuxBusID();
    // 0x06000039  slot 65535  RVA 0x04856984
    public UnityEngine.Collider GetCollider();
    // 0x0600003A  slot 65535  RVA 0x0485698C
    public void .ctor();
    // 0x0600003B  slot 65535  RVA 0x048569F0
    private static void .cctor();
    // 0x17000008
    public T Collider { get; set; }
    // 0x17000009
    public T m_auxBusID { get; set; }
    // 0x1700000A
    public T valueGuid { get; set; }
  }

  // token 0x0200000F
  public class AkEnvironmentPortal : UnityEngine.MonoBehaviour
  {
    // 0x0400002A
    int MAX_ENVIRONMENTS_PER_PORTAL;
    // 0x0400002B
    UnityEngine.Vector3 axis;
    // 0x0400002C
    AkEnvironment[] environments;
    // 0x0400002D
    UnityEngine.BoxCollider m_BoxCollider;
    // 0x06000040  slot 65535  RVA 0x04856AA8
    private UnityEngine.BoxCollider get_BoxCollider();
    // 0x06000041  slot 65535  RVA 0x04856B44
    public bool get_EnvironmentsShareAuxBus();
    // 0x06000042  slot 65535  RVA 0x04856CE4
    public float GetAuxSendValueForPosition(UnityEngine.Vector3 in_position, int index);
    // 0x06000043  slot 65535  RVA 0x04856E84
    public void .ctor();
    // 0x1700000B
    public T BoxCollider { get; set; }
    // 0x1700000C
    public T EnvironmentsShareAuxBus { get; set; }
  }

  // token 0x02000010
  public class AkEventCallbackMsg
  {
    // 0x0400002E
    AkCallbackInfo info;
    // 0x0400002F
    UnityEngine.GameObject sender;
    // 0x04000030
    AkCallbackType type;
    // 0x06000044  slot 65535  RVA 0x04856EF8
    public void .ctor();
  }

  // token 0x02000012
  public class CallbackData
  {
    // 0x0400003E
    AK.Wwise.CallbackFlags Flags;
    // 0x0400003F
    string FunctionName;
    // 0x04000040
    UnityEngine.GameObject GameObject;
    // 0x0600004F  slot 65535  RVA 0x04856FC0
    public void CallFunction(AkEventCallbackMsg eventCallbackMsg);
    // 0x06000050  slot 65535  RVA 0x0486327C
    public void .ctor();
  }

  // token 0x02000011
  public class AkEvent : AkDragDropTriggerHandler
  {
    // 0x04000031
    AkActionOnEventType actionOnEventType;
    // 0x04000032
    AkCurveInterpolation curveInterpolation;
    // 0x04000033
    bool enableActionOnEvent;
    // 0x04000034
    AK.Wwise.Event data;
    // 0x04000035
    bool useCallbacks;
    // 0x04000036
    System.Collections.Generic.List<CallbackData> Callbacks;
    // 0x04000037
    uint playingId;
    // 0x04000038
    UnityEngine.GameObject soundEmitterObject;
    // 0x04000039
    float transitionDuration;
    // 0x0400003A
    AkEventCallbackMsg EventCallbackMsg;
    // 0x0400003B
    int eventIdInternal;
    // 0x0400003C
    byte[] valueGuidInternal;
    // 0x0400003D
    AkEventCallbackData m_callbackDataInternal;
    // 0x06000045  slot 9  RVA 0x04856EF0
    protected virtual AK.Wwise.BaseType get_WwiseType();
    // 0x06000046  slot 6  RVA 0x048538E4
    protected virtual void Start();
    // 0x06000047  slot 65535  RVA 0x04856F00
    private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info);
    // 0x06000048  slot 4  RVA 0x04854048
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x06000049  slot 65535  RVA 0x04857080
    public void Stop(int _transitionDuration);
    // 0x0600004A  slot 65535  RVA 0x04857088
    public void Stop(int _transitionDuration, AkCurveInterpolation _curveInterpolation);
    // 0x0600004B  slot 65535  RVA 0x048570B4
    public int get_eventID();
    // 0x0600004C  slot 65535  RVA 0x048570C8
    public byte[] get_valueGuid();
    // 0x0600004D  slot 65535  RVA 0x04857188
    public AkEventCallbackData get_m_callbackData();
    // 0x0600004E  slot 65535  RVA 0x04854454
    public void .ctor();
    // 0x1700000D
    public T WwiseType { get; set; }
    // 0x1700000E
    public T eventID { get; set; }
    // 0x1700000F
    public T valueGuid { get; set; }
    // 0x17000010
    public T m_callbackData { get; set; }
  }

  // token 0x02000013
  public class AkEventCallbackData : UnityEngine.ScriptableObject
  {
    // 0x04000041
    System.Collections.Generic.List<int> callbackFlags;
    // 0x04000042
    System.Collections.Generic.List<string> callbackFunc;
    // 0x04000043
    System.Collections.Generic.List<UnityEngine.GameObject> callbackGameObj;
    // 0x04000044
    int uFlags;
    // 0x06000051  slot 65535  RVA 0x04857190
    public void .ctor();
  }

  // token 0x02000014
  public class AkGameObj : UnityEngine.MonoBehaviour
  {
    // 0x04000045
    AkGameObjListenerList m_listeners;
    // 0x04000046
    bool isEnvironmentAware;
    // 0x04000047
    bool isStaticObject;
    // 0x04000048
    UnityEngine.Collider m_Collider;
    // 0x04000049
    AkGameObjEnvironmentData m_envData;
    // 0x0400004A
    AkGameObjPositionData m_posData;
    // 0x0400004B
    AkGameObjPositionOffsetData m_positionOffsetData;
    // 0x0400004C
    bool alreadySet;
    // 0x0400004D
    UnityEngine.Vector3 oldPos;
    // 0x0400004E
    UnityEngine.Quaternion oldRot;
    // 0x0400004F
    float positionLimit;
    // 0x04000050
    float rotationLimit;
    // 0x04000051
    bool isRegistered;
    // 0x04000052
    AkGameObjPosOffsetData m_posOffsetData;
    // 0x04000053
    int AK_NUM_LISTENERS;
    // 0x04000054
    int listenerMask;
    // 0x06000052  slot 65535  RVA 0x048564D0
    public bool get_IsUsingDefaultListeners();
    // 0x06000053  slot 65535  RVA 0x048564EC
    public System.Collections.Generic.List<AkAudioListener> get_ListenerList();
    // 0x06000054  slot 65535  RVA 0x04854D28
    internal void AddListener(AkAudioListener listener);
    // 0x06000055  slot 65535  RVA 0x04854D48
    internal void RemoveListener(AkAudioListener listener);
    // 0x06000056  slot 65535  RVA 0x0485498C
    public AKRESULT Register();
    // 0x06000057  slot 65535  RVA 0x04857288
    private void SetPosition();
    // 0x06000058  slot 65535  RVA 0x04857450
    public AKRESULT RegisterInEditor();
    // 0x06000059  slot 65535  RVA 0x048574F4
    public void Awake();
    // 0x0600005A  slot 65535  RVA 0x04857ADC
    private void CheckStaticStatus();
    // 0x0600005B  slot 65535  RVA 0x04857AE0
    public void OnEnable();
    // 0x0600005C  slot 65535  RVA 0x04857AF4
    private void OnDestroy();
    // 0x0600005D  slot 65535  RVA 0x04857D04
    private void Update();
    // 0x0600005E  slot 4  RVA 0x04857EA0
    public virtual UnityEngine.Vector3 GetPosition();
    // 0x0600005F  slot 5  RVA 0x04857F3C
    public virtual UnityEngine.Vector3 GetForward();
    // 0x06000060  slot 6  RVA 0x04857F60
    public virtual UnityEngine.Vector3 GetUpward();
    // 0x06000061  slot 65535  RVA 0x04857F84
    public void OnTriggerEnter(UnityEngine.Collider other);
    // 0x06000062  slot 65535  RVA 0x04857F9C
    public void OnTriggerExit(UnityEngine.Collider other);
    // 0x06000063  slot 65535  RVA 0x048581FC
    public void .ctor();
    // 0x17000011
    public T IsUsingDefaultListeners { get; set; }
    // 0x17000012
    public T ListenerList { get; set; }
  }

  // token 0x02000015
  public class AkGameObjEnvironmentData
  {
    // 0x04000055
    System.Collections.Generic.List<AkEnvironment> activeEnvironments;
    // 0x04000056
    System.Collections.Generic.List<AkEnvironment> activeEnvironmentsFromPortals;
    // 0x04000057
    System.Collections.Generic.List<AkEnvironmentPortal> activePortals;
    // 0x04000058
    AkAuxSendArray auxSendValues;
    // 0x04000059
    UnityEngine.Vector3 lastPosition;
    // 0x0400005A
    bool hasEnvironmentListChanged;
    // 0x0400005B
    bool hasActivePortalListChanged;
    // 0x0400005C
    bool hasSentZero;
    // 0x06000064  slot 65535  RVA 0x04858310
    private void AddHighestPriorityEnvironmentsFromPortals(UnityEngine.Vector3 position);
    // 0x06000065  slot 65535  RVA 0x04858630
    private void AddHighestPriorityEnvironments(UnityEngine.Vector3 position);
    // 0x06000066  slot 65535  RVA 0x048578F4
    public void UpdateAuxSend(UnityEngine.GameObject gameObject, UnityEngine.Vector3 position);
    // 0x06000067  slot 65535  RVA 0x04858774
    private void TryAddEnvironment(AkEnvironment env);
    // 0x06000068  slot 65535  RVA 0x048588F8
    private void RemoveEnvironment(AkEnvironment env);
    // 0x06000069  slot 65535  RVA 0x0485779C
    public void AddAkEnvironment(UnityEngine.Collider environmentCollider, UnityEngine.Collider gameObjectCollider);
    // 0x0600006A  slot 65535  RVA 0x0485897C
    private bool AkEnvironmentBelongsToActivePortals(AkEnvironment env);
    // 0x0600006B  slot 65535  RVA 0x04857FBC
    public void RemoveAkEnvironment(UnityEngine.Collider environmentCollider, UnityEngine.Collider gameObjectCollider);
    // 0x0600006C  slot 65535  RVA 0x04857680
    public void .ctor();
  }

  // token 0x02000016
  public class AkGameObjListenerList : BaseListenerList
  {
    // 0x0400005D
    AkGameObj akGameObj;
    // 0x0400005E
    System.Collections.Generic.List<AkAudioListener> initialListenerList;
    // 0x0400005F
    bool useDefaultListeners;
    // 0x0600006D  slot 65535  RVA 0x04858AC0
    public void SetUseDefaultListeners(bool useDefault);
    // 0x0600006E  slot 65535  RVA 0x048579D4
    public void Init(AkGameObj akGameObj);
    // 0x0600006F  slot 4  RVA 0x04858CFC
    public virtual bool Add(AkAudioListener listener);
    // 0x06000070  slot 5  RVA 0x04858EF4
    public virtual bool Remove(AkAudioListener listener);
    // 0x06000071  slot 65535  RVA 0x04858294
    public void .ctor();
  }

  // token 0x02000017
  public class AkGameObjPosOffsetData : UnityEngine.ScriptableObject
  {
    // 0x04000060
    UnityEngine.Vector3 positionOffset;
    // 0x06000072  slot 65535  RVA 0x04859178
    public void .ctor();
  }

  // token 0x02000018
  public class AkGameObjPositionData
  {
    // 0x04000061
    UnityEngine.Vector3 forward;
    // 0x04000062
    UnityEngine.Vector3 position;
    // 0x04000063
    UnityEngine.Vector3 up;
    // 0x06000073  slot 65535  RVA 0x04857678
    public void .ctor();
  }

  // token 0x02000019
  public class AkGameObjPositionOffsetData
  {
    // 0x04000064
    bool KeepMe;
    // 0x04000065
    UnityEngine.Vector3 positionOffset;
    // 0x06000074  slot 65535  RVA 0x04859180
    public void .ctor(bool IReallyWantToBeConstructed);
  }

  // token 0x0200001A
  public class AkInitializer : UnityEngine.MonoBehaviour
  {
    // 0x04000066
    AkInitializer ms_Instance;
    // 0x04000067
    AkWwiseInitializationSettings InitializationSettings;
    // 0x06000075  slot 65535  RVA 0x048591B0
    public void Awake();
    // 0x06000076  slot 65535  RVA 0x048592A0
    public void OnEnable();
    // 0x06000077  slot 65535  RVA 0x048595D8
    public void OnDisable();
    // 0x06000078  slot 65535  RVA 0x04859678
    public void OnDestroy();
    // 0x06000079  slot 65535  RVA 0x0485971C
    private void OnApplicationPause(bool pauseStatus);
    // 0x0600007A  slot 65535  RVA 0x04859720
    private void OnApplicationFocus(bool focus);
    // 0x0600007B  slot 65535  RVA 0x04859724
    private void OnApplicationQuit();
    // 0x0600007C  slot 65535  RVA 0x04859834
    private void LateUpdate();
    // 0x0600007D  slot 65535  RVA 0x048599D4
    public void .ctor();
  }

  // token 0x0200001C
  private sealed class <LoadFile>d__14
  {
    // 0x04000072
    int <>1__state;
    // 0x04000073
    object <>2__current;
    // 0x04000074
    AkMemBankLoader <>4__this;
    // 0x06000086  slot 65535  RVA 0x04859F00
    public void .ctor(int <>1__state);
    // 0x06000087  slot 5  RVA 0x04863284
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000088  slot 6  RVA 0x04863288
    private virtual sealed bool MoveNext();
    // 0x06000089  slot 4  RVA 0x04863454
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600008A  slot 8  RVA 0x0486345C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600008B  slot 7  RVA 0x0486349C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000013
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000014
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001B
  public class AkMemBankLoader : UnityEngine.MonoBehaviour
  {
    // 0x04000068
    int WaitMs;
    // 0x04000069
    long AK_BANK_PLATFORM_DATA_ALIGNMENT;
    // 0x0400006A
    long AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK;
    // 0x0400006B
    string bankName;
    // 0x0400006C
    bool isLocalizedBank;
    // 0x0400006D
    string m_bankPath;
    // 0x0400006E
    uint ms_bankID;
    // 0x0400006F
    System.IntPtr ms_pInMemoryBankPtr;
    // 0x04000070
    System.Runtime.InteropServices.GCHandle ms_pinnedArray;
    // 0x04000071
    UnityEngine.Networking.UnityWebRequest ms_www;
    // 0x0600007E  slot 65535  RVA 0x048599DC
    private void Start();
    // 0x0600007F  slot 65535  RVA 0x04859B34
    public void LoadNonLocalizedBank(string in_bankFilename);
    // 0x06000080  slot 65535  RVA 0x048599F0
    public void LoadLocalizedBank(string in_bankFilename);
    // 0x06000081  slot 65535  RVA 0x04859C60
    private uint AllocateAlignedBuffer(byte[] data);
    // 0x06000082  slot 65535  RVA 0x04859E94
    private System.Collections.IEnumerator LoadFile();
    // 0x06000083  slot 65535  RVA 0x04859C30
    private void DoLoadBank(string in_bankPath);
    // 0x06000084  slot 65535  RVA 0x04859F2C
    private void OnDestroy();
    // 0x06000085  slot 65535  RVA 0x04859FE8
    public void .ctor();
  }

  // token 0x0200001E
  protected class ObstructionOcclusionValue
  {
    // 0x0400007E
    float currentValue;
    // 0x0400007F
    float targetValue;
    // 0x06000093  slot 65535  RVA 0x0485A85C
    public bool Update(float fadeRate);
    // 0x06000094  slot 65535  RVA 0x0485A390
    public void .ctor();
  }

  // token 0x0200001D
  public interface AkObstructionOcclusion : UnityEngine.MonoBehaviour
  {
    // 0x04000075
    System.Collections.Generic.List<AkAudioListener> listenersToRemove;
    // 0x04000076
    System.Collections.Generic.List<AkAudioListener> currentListenerList;
    // 0x04000077
    System.Collections.Generic.Dictionary<AkAudioListener, ObstructionOcclusionValue> ObstructionOcclusionValues;
    // 0x04000078
    float fadeRate;
    // 0x04000079
    float fadeTime;
    // 0x0400007A
    UnityEngine.LayerMask LayerMask;
    // 0x0400007B
    float maxDistance;
    // 0x0400007C
    float refreshInterval;
    // 0x0400007D
    float refreshTime;
    // 0x0600008C  slot 65535  RVA 0x0485614C
    protected void InitIntervalsAndFadeRates();
    // 0x0600008D  slot 4  no body
    protected virtual void UpdateCurrentListenerList();
    // 0x0600008E  slot 65535  RVA 0x0485A054
    private void UpdateObstructionOcclusionValues();
    // 0x0600008F  slot 65535  RVA 0x0485A398
    private void CastRays();
    // 0x06000090  slot 5  no body
    protected virtual void SetObstructionOcclusion(System.Collections.Generic.KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair);
    // 0x06000091  slot 65535  RVA 0x0485A674
    private void Update();
    // 0x06000092  slot 65535  RVA 0x04856734
    protected void .ctor();
  }

  // token 0x0200001F
  public class AkRadialEmitter : UnityEngine.MonoBehaviour
  {
    // 0x04000080
    float outerRadius;
    // 0x04000081
    float innerRadius;
    // 0x04000082
    float previousOuterRadius;
    // 0x04000083
    float previousInnerRadius;
    // 0x06000095  slot 65535  RVA 0x0485A8EC
    public void SetGameObjectOuterRadius(float in_outerRadius);
    // 0x06000096  slot 65535  RVA 0x0485A994
    public void SetGameObjectInnerRadius(float in_innerRadius);
    // 0x06000097  slot 65535  RVA 0x0485AA3C
    public void SetGameObjectRadius(float in_outerRadius, float in_innerRadius);
    // 0x06000098  slot 65535  RVA 0x0485AAE0
    public void SetGameObjectRadius();
    // 0x06000099  slot 65535  RVA 0x0485AB70
    public void SetGameObjectRadius(UnityEngine.GameObject in_gameObject);
    // 0x0600009A  slot 65535  RVA 0x0485ABEC
    private void OnEnable();
    // 0x0600009B  slot 65535  RVA 0x0485ABF0
    public void .ctor();
  }

  // token 0x02000022
  private class CompareByPriority
  {
    // 0x060000BA  slot 5  RVA 0x048639E0
    public virtual int Compare(AkRoom a, AkRoom b);
    // 0x060000BB  slot 65535  RVA 0x048636D8
    public void .ctor();
  }

  // token 0x02000021
  public class PriorityList
  {
    // 0x04000090
    CompareByPriority s_compareByPriority;
    // 0x04000091
    System.Collections.Generic.List<AkRoom> rooms;
    // 0x060000AF  slot 65535  RVA 0x048634A4
    public ulong GetHighestPriorityActiveAndEnabledRoomID();
    // 0x060000B0  slot 65535  RVA 0x0485E9D4
    public AkRoom GetHighestPriorityActiveAndEnabledRoom();
    // 0x060000B1  slot 65535  RVA 0x0485E788
    public int get_Count();
    // 0x060000B2  slot 65535  RVA 0x04860394
    public void Clear();
    // 0x060000B3  slot 65535  RVA 0x0485EAA8
    public void Add(AkRoom room);
    // 0x060000B4  slot 65535  RVA 0x0485EB34
    public void Remove(AkRoom room);
    // 0x060000B5  slot 65535  RVA 0x0485FE5C
    public bool Contains(AkRoom room);
    // 0x060000B6  slot 65535  RVA 0x04863574
    public int BinarySearch(AkRoom room);
    // 0x060000B7  slot 65535  RVA 0x0485E714
    public AkRoom get_Item(int index);
    // 0x060000B8  slot 65535  RVA 0x0485EBF8
    public void .ctor();
    // 0x060000B9  slot 65535  RVA 0x04863664
    private static void .cctor();
    // 0x17000017
    public T Count { get; set; }
    // 0x17000018
    public T Item { get; set; }
  }

  // token 0x02000020
  public class AkRoom : AkTriggerHandler
  {
    // 0x04000084
    ulong INVALID_ROOM_ID;
    // 0x04000085
    int <RoomCount>k__BackingField;
    // 0x04000086
    int priority;
    // 0x04000087
    AK.Wwise.AuxBus reverbAuxBus;
    // 0x04000088
    float reverbLevel;
    // 0x04000089
    float transmissionLoss;
    // 0x0400008A
    AK.Wwise.Event roomToneEvent;
    // 0x0400008B
    float roomToneAuxSend;
    // 0x0400008C
    System.Collections.Generic.List<AkRoomAwareObject> roomAwareObjectsEntered;
    // 0x0400008D
    System.Collections.Generic.List<AkRoomAwareObject> roomAwareObjectsDetectedWhileDisabled;
    // 0x0400008E
    UnityEngine.Collider roomCollider;
    // 0x0400008F
    System.Type previousColliderType;
    // 0x0600009C  slot 65535  RVA 0x0485ABF8
    public static ulong GetAkRoomID(AkRoom room);
    // 0x0600009D  slot 65535  RVA 0x0485AD30
    public static int get_RoomCount();
    // 0x0600009E  slot 65535  RVA 0x0485AD94
    private static void set_RoomCount(int value);
    // 0x0600009F  slot 65535  RVA 0x0485ADFC
    public bool TryEnter(AkRoomAwareObject roomAwareObject);
    // 0x060000A0  slot 65535  RVA 0x0485AF24
    public void Exit(AkRoomAwareObject roomAwareObject);
    // 0x060000A1  slot 65535  RVA 0x0485ACB8
    public ulong GetID();
    // 0x060000A2  slot 65535  RVA 0x0485AFE8
    public void SetRoom();
    // 0x060000A3  slot 65535  RVA 0x0485C138
    private UnityEngine.Vector3 GetCapsuleScale(UnityEngine.Vector3 localScale, float radius, float height, int direction);
    // 0x060000A4  slot 65535  RVA 0x0485B240
    private ulong GetGeometryID();
    // 0x060000A5  slot 8  RVA 0x0485D3B8
    public virtual void OnEnable();
    // 0x060000A6  slot 65535  RVA 0x0485D5E4
    private void OnDisable();
    // 0x060000A7  slot 65535  RVA 0x0485DAB8
    private void OnTriggerEnter(UnityEngine.Collider in_other);
    // 0x060000A8  slot 65535  RVA 0x0485DC20
    private void OnTriggerExit(UnityEngine.Collider in_other);
    // 0x060000A9  slot 65535  RVA 0x0485DD88
    public void PostRoomTone();
    // 0x060000AA  slot 4  RVA 0x0485DE3C
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x060000AB  slot 65535  RVA 0x0485DE40
    public float get_wallOcclusion();
    // 0x060000AC  slot 65535  RVA 0x0485DE48
    public void set_wallOcclusion(float value);
    // 0x060000AD  slot 65535  RVA 0x0485DE50
    public void .ctor();
    // 0x060000AE  slot 65535  RVA 0x0485DF70
    private static void .cctor();
    // 0x17000015
    public T RoomCount { get; set; }
    // 0x17000016
    public ReturnType wallOcclusion { get; set; }
  }

  // token 0x02000023
  public sealed interface AkRoomAwareManager
  {
    // 0x04000092
    System.Collections.Generic.HashSet<AkRoomAwareObject> m_RoomAwareObjects;
    // 0x04000093
    System.Collections.Generic.HashSet<AkRoomAwareObject> m_RoomAwareObjectToUpdate;
    // 0x060000BC  slot 65535  RVA 0x0485DF74
    public static void RegisterRoomAwareObject(AkRoomAwareObject roomAwareObject);
    // 0x060000BD  slot 65535  RVA 0x0485E008
    public static void UnregisterRoomAwareObject(AkRoomAwareObject roomAwareObject);
    // 0x060000BE  slot 65535  RVA 0x0485DA2C
    public static void RegisterRoomAwareObjectForUpdate(AkRoomAwareObject roomAwareObject);
    // 0x060000BF  slot 65535  RVA 0x0485DB28
    public static void ObjectEnteredRoom(UnityEngine.Collider collider, AkRoom room);
    // 0x060000C0  slot 65535  RVA 0x0485D4D8
    public static void ObjectEnteredRoom(AkRoomAwareObject roomAwareObject, AkRoom room);
    // 0x060000C1  slot 65535  RVA 0x0485DC90
    public static void ObjectExitedRoom(UnityEngine.Collider collider, AkRoom room);
    // 0x060000C2  slot 65535  RVA 0x0485E17C
    public static void ObjectExitedRoom(AkRoomAwareObject roomAwareObject, AkRoom room);
    // 0x060000C3  slot 65535  RVA 0x0485E284
    public static void UpdateRoomAwareObjects();
    // 0x060000C4  slot 65535  RVA 0x0485E4B8
    private static void .cctor();
  }

  // token 0x02000024
  public class AkRoomAwareObject : UnityEngine.MonoBehaviour
  {
    // 0x04000094
    System.Collections.Generic.Dictionary<UnityEngine.Collider, AkRoomAwareObject> ColliderToRoomAwareObjectMap;
    // 0x04000095
    UnityEngine.Collider m_Collider;
    // 0x04000096
    PriorityList roomPriorityList;
    // 0x060000C5  slot 65535  RVA 0x0485E0B8
    public static AkRoomAwareObject GetAkRoomAwareObjectFromCollider(UnityEngine.Collider collider);
    // 0x060000C6  slot 65535  RVA 0x0485E568
    private void Awake();
    // 0x060000C7  slot 65535  RVA 0x0485E66C
    private void OnEnable();
    // 0x060000C8  slot 65535  RVA 0x0485E7D4
    private void OnDisable();
    // 0x060000C9  slot 65535  RVA 0x0485E948
    private void OnDestroy();
    // 0x060000CA  slot 65535  RVA 0x0485E484
    public void SetGameObjectInHighestPriorityActiveAndEnabledRoom();
    // 0x060000CB  slot 65535  RVA 0x0485E884
    private void SetGameObjectInRoom(AkRoom room);
    // 0x060000CC  slot 65535  RVA 0x0485E164
    public void EnteredRoom(AkRoom room);
    // 0x060000CD  slot 65535  RVA 0x0485DA14
    public void ExitedRoom(AkRoom room);
    // 0x060000CE  slot 65535  RVA 0x0485EB98
    public void .ctor();
    // 0x060000CF  slot 65535  RVA 0x0485EC70
    private static void .cctor();
  }

  // token 0x02000025
  public class AkRoomManager
  {
    // 0x04000097
    System.Collections.Generic.List<AkRoomPortal> m_Portals;
    // 0x04000098
    System.Collections.Generic.List<AkRoomPortal> m_PortalsToUpdate;
    // 0x04000099
    System.Collections.Generic.List<AkSurfaceReflector> m_Reflectors;
    // 0x0400009A
    System.Collections.Generic.List<AkSurfaceReflector> m_ReflectorsToUpdate;
    // 0x0400009B
    AkRoomManager m_Instance;
    // 0x060000D0  slot 65535  RVA 0x0485ECF8
    public static void Init();
    // 0x060000D1  slot 65535  RVA 0x0485EE50
    public static void Terminate();
    // 0x060000D2  slot 65535  RVA 0x0485EEA4
    public static void RegisterPortal(AkRoomPortal portal);
    // 0x060000D3  slot 65535  RVA 0x0485EFC8
    public static void UnregisterPortal(AkRoomPortal portal);
    // 0x060000D4  slot 65535  RVA 0x0485F080
    public static void RegisterReflector(AkSurfaceReflector reflector);
    // 0x060000D5  slot 65535  RVA 0x0485F1A4
    public static void UnregisterReflector(AkSurfaceReflector reflector);
    // 0x060000D6  slot 65535  RVA 0x0485F25C
    public static void RegisterPortalUpdate(AkRoomPortal portal);
    // 0x060000D7  slot 65535  RVA 0x0485BE40
    public static void RegisterRoomUpdate(AkRoom room);
    // 0x060000D8  slot 65535  RVA 0x0485F44C
    public static void Update();
    // 0x060000D9  slot 65535  RVA 0x0485ED60
    public void .ctor();
  }

  // token 0x02000027
  public sealed enum State
  {
    // 0x040000A5
    int value__;
    // 0x040000A6
    State Closed;
    // 0x040000A7
    State Open;
  }

  // token 0x02000026
  public class AkRoomPortal : AkTriggerHandler
  {
    // 0x0400009C
    int MAX_ROOMS_PER_PORTAL;
    // 0x0400009D
    State initialState;
    // 0x0400009E
    bool active;
    // 0x0400009F
    System.Collections.Generic.List<int> closePortalTriggerList;
    // 0x040000A0
    AkRoom[] rooms;
    // 0x040000A1
    PriorityList[] roomList;
    // 0x040000A2
    AkTransform portalTransform;
    // 0x040000A3
    UnityEngine.BoxCollider portalCollider;
    // 0x040000A4
    bool portalSet;
    // 0x060000DA  slot 65535  RVA 0x0485F60C
    public bool get_portalActive();
    // 0x060000DB  slot 65535  RVA 0x0485F614
    public void set_portalActive(bool value);
    // 0x060000DC  slot 65535  RVA 0x0485F620
    private ulong get_frontRoomID();
    // 0x060000DD  slot 65535  RVA 0x0485F748
    private ulong get_backRoomID();
    // 0x060000DE  slot 65535  RVA 0x0485F7E0
    public AkRoom GetRoom(int index);
    // 0x060000DF  slot 65535  RVA 0x0485F354
    public AkRoom get_frontRoom();
    // 0x060000E0  slot 65535  RVA 0x0485F38C
    public AkRoom get_backRoom();
    // 0x060000E1  slot 65535  RVA 0x0485F81C
    private void SetRoomPortal();
    // 0x060000E2  slot 65535  RVA 0x0485F5E4
    public void UpdateRoomPortal();
    // 0x060000E3  slot 65535  RVA 0x0485F3C0
    public bool Overlaps(AkRoom room);
    // 0x060000E4  slot 65535  RVA 0x0485FB54
    public bool get_IsValid();
    // 0x060000E5  slot 65535  RVA 0x0485FB88
    public ulong GetID();
    // 0x060000E6  slot 5  RVA 0x0485FF10
    protected virtual void Awake();
    // 0x060000E7  slot 6  RVA 0x0486001C
    protected virtual void Start();
    // 0x060000E8  slot 4  RVA 0x048600A4
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x060000E9  slot 65535  RVA 0x0486009C
    public void ClosePortal(UnityEngine.GameObject in_gameObject);
    // 0x060000EA  slot 7  RVA 0x048600C4
    protected virtual void OnDestroy();
    // 0x060000EB  slot 8  RVA 0x0486015C
    public virtual void OnEnable();
    // 0x060000EC  slot 65535  RVA 0x04860188
    private void OnDisable();
    // 0x060000ED  slot 65535  RVA 0x0485F6B8
    private bool IsRoomActive(AkRoom in_room);
    // 0x060000EE  slot 65535  RVA 0x048600B0
    public void Open();
    // 0x060000EF  slot 65535  RVA 0x048600BC
    public void Close();
    // 0x060000F0  slot 65535  RVA 0x0485FD08
    public void FindOverlappingRooms(PriorityList[] roomList);
    // 0x060000F1  slot 65535  RVA 0x04860218
    private void FillRoomList(UnityEngine.Vector3 position, PriorityList list);
    // 0x060000F2  slot 65535  RVA 0x0485FBA4
    public void UpdateRooms();
    // 0x060000F3  slot 65535  RVA 0x048603E8
    public void SetRoom(int in_roomIndex, AkRoom in_room);
    // 0x060000F4  slot 65535  RVA 0x048604F8
    public void SetFrontRoom(AkRoom room);
    // 0x060000F5  slot 65535  RVA 0x04860608
    public void SetBackRoom(AkRoom room);
    // 0x060000F6  slot 65535  RVA 0x04860718
    public void UpdateSoundEngineRoomIDs();
    // 0x060000F7  slot 65535  RVA 0x0486073C
    public void UpdateOverlappingRooms();
    // 0x060000F8  slot 65535  RVA 0x04860740
    public void .ctor();
    // 0x17000019
    public T portalActive { get; set; }
    // 0x1700001A
    public T frontRoomID { get; set; }
    // 0x1700001B
    public T backRoomID { get; set; }
    // 0x1700001C
    public T frontRoom { get; set; }
    // 0x1700001D
    public T backRoom { get; set; }
    // 0x1700001E
    public T IsValid { get; set; }
  }

  // token 0x02000028
  public class AkRoomPortalObstruction : AkObstructionOcclusion
  {
    // 0x040000A8
    AkRoomPortal m_portal;
    // 0x060000F9  slot 65535  RVA 0x048608E0
    private void Awake();
    // 0x060000FA  slot 4  RVA 0x04860958
    protected virtual void UpdateCurrentListenerList();
    // 0x060000FB  slot 5  RVA 0x048609E4
    protected virtual void SetObstructionOcclusion(System.Collections.Generic.KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair);
    // 0x060000FC  slot 65535  RVA 0x04860ACC
    public void .ctor();
  }

  // token 0x02000029
  public class AkSoundEngineController
  {
    // 0x040000A9
    AkSoundEngineController ms_Instance;
    // 0x060000FD  slot 65535  RVA 0x04859384
    public static AkSoundEngineController get_Instance();
    // 0x060000FE  slot 65535  RVA 0x04860AD0
    private void .ctor();
    // 0x060000FF  slot 1  RVA 0x04860AD8
    protected virtual void Finalize();
    // 0x06000100  slot 65535  RVA 0x048598DC
    public void LateUpdate();
    // 0x06000101  slot 65535  RVA 0x04860B3C
    private AkWwiseInitializationSettings GetInitSettingsInstance();
    // 0x06000102  slot 65535  RVA 0x04859400
    public void Init(AkInitializer akInitializer);
    // 0x06000103  slot 65535  RVA 0x04859674
    public void OnDisable();
    // 0x06000104  slot 65535  RVA 0x048597CC
    public void Terminate();
    // 0x06000105  slot 65535  RVA 0x04860B98
    private void ActivateAudio(bool activate, bool renderAnyway);
    // 0x1700001F
    public T Instance { get; set; }
  }

  // token 0x0200002A
  public class AkSpatialAudioDebugDraw : UnityEngine.MonoBehaviour
  {
    // 0x06000106  slot 65535  RVA 0x04860C7C
    public void .ctor();
  }

  // token 0x0200002B
  public class AkSpatialAudioEmitter : UnityEngine.MonoBehaviour
  {
    // 0x040000AA
    AK.Wwise.AuxBus reflectAuxBus;
    // 0x040000AB
    float reflectionMaxPathLength;
    // 0x040000AC
    float reflectionsAuxBusGain;
    // 0x040000AD
    uint reflectionsOrder;
    // 0x040000AE
    float roomReverbAuxBusGain;
    // 0x040000AF
    uint diffractionMaxEdges;
    // 0x040000B0
    uint diffractionMaxPaths;
    // 0x040000B1
    uint diffractionMaxPathLength;
    // 0x06000107  slot 65535  RVA 0x04860C84
    public void .ctor();
  }

  // token 0x0200002D
  public class SpatialAudioListenerList
  {
    // 0x040000B5
    System.Collections.Generic.List<AkSpatialAudioListener> listenerList;
    // 0x0600010F  slot 65535  RVA 0x048636E0
    public System.Collections.Generic.List<AkSpatialAudioListener> get_ListenerList();
    // 0x06000110  slot 65535  RVA 0x04860E2C
    public bool Add(AkSpatialAudioListener listener);
    // 0x06000111  slot 65535  RVA 0x04860F88
    public bool Remove(AkSpatialAudioListener listener);
    // 0x06000112  slot 65535  RVA 0x048636E8
    private void Refresh();
    // 0x06000113  slot 65535  RVA 0x048610C0
    public void .ctor();
    // 0x17000022
    public T ListenerList { get; set; }
  }

  // token 0x0200002C
  public class AkSpatialAudioListener : UnityEngine.MonoBehaviour
  {
    // 0x040000B2
    AkSpatialAudioListener s_SpatialAudioListener;
    // 0x040000B3
    SpatialAudioListenerList spatialAudioListeners;
    // 0x040000B4
    AkAudioListener AkAudioListener;
    // 0x06000108  slot 65535  RVA 0x048563F0
    public static AkAudioListener get_TheSpatialAudioListener();
    // 0x06000109  slot 65535  RVA 0x04860D00
    public static SpatialAudioListenerList get_SpatialAudioListeners();
    // 0x0600010A  slot 65535  RVA 0x04860D64
    private void Awake();
    // 0x0600010B  slot 65535  RVA 0x04860DB8
    private void OnEnable();
    // 0x0600010C  slot 65535  RVA 0x04860F14
    private void OnDisable();
    // 0x0600010D  slot 65535  RVA 0x04861048
    public void .ctor();
    // 0x0600010E  slot 65535  RVA 0x04861050
    private static void .cctor();
    // 0x17000020
    public T TheSpatialAudioListener { get; set; }
    // 0x17000021
    public T SpatialAudioListeners { get; set; }
  }

  // token 0x0200002E
  public class AkState : AkDragDropTriggerHandler
  {
    // 0x040000B6
    AK.Wwise.State data;
    // 0x040000B7
    int valueIdInternal;
    // 0x040000B8
    int groupIdInternal;
    // 0x040000B9
    byte[] valueGuidInternal;
    // 0x040000BA
    byte[] groupGuidInternal;
    // 0x06000114  slot 9  RVA 0x04861138
    protected virtual AK.Wwise.BaseType get_WwiseType();
    // 0x06000115  slot 4  RVA 0x04861140
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x06000116  slot 65535  RVA 0x0486115C
    public int get_valueID();
    // 0x06000117  slot 65535  RVA 0x04861170
    public int get_groupID();
    // 0x06000118  slot 65535  RVA 0x04861184
    public byte[] get_valueGuid();
    // 0x06000119  slot 65535  RVA 0x04861244
    public byte[] get_groupGuid();
    // 0x0600011A  slot 65535  RVA 0x04861300
    public void .ctor();
    // 0x17000023
    public T WwiseType { get; set; }
    // 0x17000024
    public T valueID { get; set; }
    // 0x17000025
    public T groupID { get; set; }
    // 0x17000026
    public T valueGuid { get; set; }
    // 0x17000027
    public T groupGuid { get; set; }
  }

  // token 0x0200002F
  public class AkSurfaceReflector : UnityEngine.MonoBehaviour
  {
    // 0x040000BB
    ulong INVALID_GEOMETRY_ID;
    // 0x040000BC
    UnityEngine.Mesh Mesh;
    // 0x040000BD
    AK.Wwise.AcousticTexture[] AcousticTextures;
    // 0x040000BE
    float[] TransmissionLossValues;
    // 0x040000BF
    bool EnableDiffraction;
    // 0x040000C0
    bool EnableDiffractionOnBoundaryEdges;
    // 0x040000C1
    AkRoom AssociatedRoom;
    // 0x040000C2
    AK.Wwise.AcousticTexture AcousticTextureInternal;
    // 0x0600011B  slot 65535  RVA 0x0485C220
    public ulong GetID();
    // 0x0600011C  slot 65535  RVA 0x0485C23C
    public static void SetGeometryFromMesh(UnityEngine.Mesh mesh, UnityEngine.Transform transform, ulong geometryID, ulong associatedRoomID, bool enableDiffraction, bool enableDiffractionOnBoundaryEdges, bool enableTriangles, AK.Wwise.AcousticTexture[] acousticTextures, float[] transmissionLossValues, string name);
    // 0x0600011D  slot 65535  RVA 0x04861360
    public void SetAssociatedRoom(AkRoom room);
    // 0x0600011E  slot 65535  RVA 0x04861444
    public void SetGeometry();
    // 0x0600011F  slot 65535  RVA 0x0485F608
    public void UpdateGeometry();
    // 0x06000120  slot 65535  RVA 0x04861734
    public void RemoveGeometry();
    // 0x06000121  slot 65535  RVA 0x048617AC
    public static void RemoveGeometrySet(UnityEngine.MeshFilter meshFilter);
    // 0x06000122  slot 65535  RVA 0x048618C8
    private void Awake();
    // 0x06000123  slot 65535  RVA 0x048619B0
    private void OnEnable();
    // 0x06000124  slot 65535  RVA 0x04861A3C
    private void OnDisable();
    // 0x06000125  slot 65535  RVA 0x048618A4
    public static ulong GetAkGeometrySetID(UnityEngine.MeshFilter meshFilter);
    // 0x06000126  slot 65535  RVA 0x04861A60
    public static void AddGeometrySet(AK.Wwise.AcousticTexture acousticTexture, UnityEngine.MeshFilter meshFilter, ulong roomID, bool enableDiffraction, bool enableDiffractionOnBoundaryEdges, bool enableTriangles);
    // 0x06000127  slot 65535  RVA 0x04861D80
    public AK.Wwise.AcousticTexture get_AcousticTexture();
    // 0x06000128  slot 65535  RVA 0x04861DA4
    public void set_AcousticTexture(AK.Wwise.AcousticTexture value);
    // 0x06000129  slot 65535  RVA 0x04861F3C
    public float[] get_OcclusionValues();
    // 0x0600012A  slot 65535  RVA 0x04861F44
    public void set_OcclusionValues(float[] value);
    // 0x0600012B  slot 65535  RVA 0x04861F4C
    public void .ctor();
    // 0x0600012C  slot 65535  RVA 0x04862024
    private static void .cctor();
    // 0x17000028
    public TProcessor AcousticTexture { get; set; }
    // 0x17000029
    public FieldType OcclusionValues { get; set; }
  }

  // token 0x02000030
  public class AkSwitch : AkDragDropTriggerHandler
  {
    // 0x040000C3
    AK.Wwise.Switch data;
    // 0x040000C4
    int valueIdInternal;
    // 0x040000C5
    int groupIdInternal;
    // 0x040000C6
    byte[] valueGuidInternal;
    // 0x040000C7
    byte[] groupGuidInternal;
    // 0x0600012D  slot 9  RVA 0x04862028
    protected virtual AK.Wwise.BaseType get_WwiseType();
    // 0x0600012E  slot 4  RVA 0x04862030
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x0600012F  slot 65535  RVA 0x048620DC
    public int get_valueID();
    // 0x06000130  slot 65535  RVA 0x048620F0
    public int get_groupID();
    // 0x06000131  slot 65535  RVA 0x04862104
    public byte[] get_valueGuid();
    // 0x06000132  slot 65535  RVA 0x048621C4
    public byte[] get_groupGuid();
    // 0x06000133  slot 65535  RVA 0x04862280
    public void .ctor();
    // 0x1700002A
    public T WwiseType { get; set; }
    // 0x1700002B
    public T valueID { get; set; }
    // 0x1700002C
    public T groupID { get; set; }
    // 0x1700002D
    public T valueGuid { get; set; }
    // 0x1700002E
    public T groupGuid { get; set; }
  }

  // token 0x02000031
  public class AkTerminator : UnityEngine.MonoBehaviour
  {
    // 0x06000134  slot 65535  RVA 0x048622E0
    public void .ctor();
  }

  // token 0x02000033
  public sealed class Trigger : System.MulticastDelegate
  {
    // 0x06000137  slot 65535  RVA 0x04855068
    public void .ctor(object object, System.IntPtr method);
    // 0x06000138  slot 13  RVA 0x04862740
    public virtual void Invoke(UnityEngine.GameObject in_gameObject);
    // 0x06000139  slot 14  RVA 0x048639B0
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.GameObject in_gameObject, System.AsyncCallback callback, object object);
    // 0x0600013A  slot 15  RVA 0x048639D4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000032
  public interface AkTriggerBase : UnityEngine.MonoBehaviour
  {
    // 0x040000C8
    Trigger triggerDelegate;
    // 0x06000135  slot 65535  RVA 0x048622E8
    public static System.Collections.Generic.Dictionary<uint, string> GetAllDerivedTypes();
    // 0x06000136  slot 65535  RVA 0x04862630
    protected void .ctor();
  }

  // token 0x02000034
  public class AkTriggerCollisionEnter : AkTriggerBase
  {
    // 0x040000C9
    UnityEngine.GameObject triggerObject;
    // 0x0600013B  slot 65535  RVA 0x04862638
    private void OnCollisionEnter(UnityEngine.Collision in_other);
    // 0x0600013C  slot 65535  RVA 0x04862AB8
    private void OnTriggerEnter(UnityEngine.Collider in_other);
    // 0x0600013D  slot 65535  RVA 0x04862BC0
    public void .ctor();
  }

  // token 0x02000035
  public class AkTriggerCollisionExit : AkTriggerBase
  {
    // 0x040000CA
    UnityEngine.GameObject triggerObject;
    // 0x0600013E  slot 65535  RVA 0x04862BC8
    private void OnCollisionExit(UnityEngine.Collision in_other);
    // 0x0600013F  slot 65535  RVA 0x04862CD0
    public void .ctor();
  }

  // token 0x02000036
  public class AkTriggerDisable : AkTriggerBase
  {
    // 0x06000140  slot 65535  RVA 0x04862CD8
    private void OnDisable();
    // 0x06000141  slot 65535  RVA 0x04862CEC
    public void .ctor();
  }

  // token 0x02000037
  public class AkTriggerEnable : AkTriggerBase
  {
    // 0x06000142  slot 65535  RVA 0x04862CF4
    public void .ctor();
  }

  // token 0x02000038
  public class AkTriggerEnter : AkTriggerBase
  {
    // 0x040000CB
    UnityEngine.GameObject triggerObject;
    // 0x06000143  slot 65535  RVA 0x04862CFC
    private void OnTriggerEnter(UnityEngine.Collider in_other);
    // 0x06000144  slot 65535  RVA 0x04862E04
    public void .ctor();
  }

  // token 0x02000039
  public class AkTriggerExit : AkTriggerBase
  {
    // 0x040000CC
    UnityEngine.GameObject triggerObject;
    // 0x06000145  slot 65535  RVA 0x04862E0C
    private void OnTriggerExit(UnityEngine.Collider in_other);
    // 0x06000146  slot 65535  RVA 0x04862F14
    public void .ctor();
  }

  // token 0x0200003A
  public interface AkTriggerHandler : UnityEngine.MonoBehaviour
  {
    // 0x040000CD
    int AWAKE_TRIGGER_ID;
    // 0x040000CE
    int START_TRIGGER_ID;
    // 0x040000CF
    int DESTROY_TRIGGER_ID;
    // 0x040000D0
    int ON_ENABLE_TRIGGER_ID;
    // 0x040000D1
    int ON_DISABLE_TRIGGER_ID;
    // 0x040000D2
    int MAX_NB_TRIGGERS;
    // 0x040000D3
    System.Collections.Generic.Dictionary<uint, string> triggerTypes;
    // 0x040000D4
    bool didDestroy;
    // 0x040000D5
    System.Collections.Generic.List<int> triggerList;
    // 0x040000D6
    bool useOtherObject;
    // 0x06000147  slot 4  no body
    public virtual void HandleEvent(UnityEngine.GameObject in_gameObject);
    // 0x06000148  slot 5  RVA 0x04854FE8
    protected virtual void Awake();
    // 0x06000149  slot 6  RVA 0x048555F8
    protected virtual void Start();
    // 0x0600014A  slot 7  RVA 0x04855770
    protected virtual void OnDestroy();
    // 0x0600014B  slot 65535  RVA 0x04857C78
    public void DoDestroy();
    // 0x0600014C  slot 8  RVA 0x048536B0
    public virtual void OnEnable();
    // 0x0600014D  slot 65535  RVA 0x048550C8
    protected void RegisterTriggers(System.Collections.Generic.List<int> in_triggerList, Trigger in_delegate);
    // 0x0600014E  slot 65535  RVA 0x04855780
    protected void UnregisterTriggers(System.Collections.Generic.List<int> in_triggerList, Trigger in_delegate);
    // 0x0600014F  slot 65535  RVA 0x04855DB4
    protected void .ctor();
    // 0x06000150  slot 65535  RVA 0x04862F1C
    private static void .cctor();
  }

  // token 0x0200003B
  public interface AkDragDropTriggerHandler : AkTriggerHandler
  {
    // 0x06000151  slot 9  no body
    protected virtual AK.Wwise.BaseType get_WwiseType();
    // 0x06000152  slot 5  RVA 0x04855E5C
    protected virtual void Awake();
    // 0x06000153  slot 6  RVA 0x04855E60
    protected virtual void Start();
    // 0x06000154  slot 7  RVA 0x04855E64
    protected virtual void OnDestroy();
    // 0x06000155  slot 65535  RVA 0x04855E74
    protected void .ctor();
    // 0x1700002F
    public T WwiseType { get; set; }
  }

  // token 0x0200003C
  public class AkTriggerMouseDown : AkTriggerBase
  {
    // 0x06000156  slot 65535  RVA 0x04862F6C
    private void OnMouseDown();
    // 0x06000157  slot 65535  RVA 0x04862F80
    public void .ctor();
  }

  // token 0x0200003D
  public class AkTriggerMouseEnter : AkTriggerBase
  {
    // 0x06000158  slot 65535  RVA 0x04862F88
    private void OnMouseEnter();
    // 0x06000159  slot 65535  RVA 0x04862F9C
    public void .ctor();
  }

  // token 0x0200003E
  public class AkTriggerMouseExit : AkTriggerBase
  {
    // 0x0600015A  slot 65535  RVA 0x04862FA4
    private void OnMouseExit();
    // 0x0600015B  slot 65535  RVA 0x04862FB8
    public void .ctor();
  }

  // token 0x0200003F
  public class AkTriggerMouseUp : AkTriggerBase
  {
    // 0x0600015C  slot 65535  RVA 0x04862FC0
    private void OnMouseUp();
    // 0x0600015D  slot 65535  RVA 0x04862FD4
    public void .ctor();
  }