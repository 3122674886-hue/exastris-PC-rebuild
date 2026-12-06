// Ak.Wwise.Api.WAAPI.dll (75 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  private sealed struct <Connect>d__4
  {
    // 0x04000003
    int <>1__state;
    // 0x04000004
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000005
    AkWaapiClient <>4__this;
    // 0x04000006
    string uri;
    // 0x04000007
    int timeout;
    // 0x04000008
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x0600000B  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600000C  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000004
  private sealed struct <Close>d__6
  {
    // 0x04000009
    int <>1__state;
    // 0x0400000A
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x0400000B
    AkWaapiClient <>4__this;
    // 0x0400000C
    int timeout;
    // 0x0400000D
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x0600000D  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600000E  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000005
  private sealed struct <Call>d__8
  {
    // 0x0400000E
    int <>1__state;
    // 0x0400000F
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<string> <>t__builder;
    // 0x04000010
    AkWaapiClient <>4__this;
    // 0x04000011
    string args;
    // 0x04000012
    string options;
    // 0x04000013
    string uri;
    // 0x04000014
    int timeout;
    // 0x04000015
    System.Runtime.CompilerServices.TaskAwaiter<string> <>u__1;
    // 0x0600000F  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000010  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000006
  private sealed struct <Subscribe>d__9
  {
    // 0x04000016
    int <>1__state;
    // 0x04000017
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<uint> <>t__builder;
    // 0x04000018
    AkWaapiClient <>4__this;
    // 0x04000019
    string options;
    // 0x0400001A
    string topic;
    // 0x0400001B
    PublishHandler publishHandler;
    // 0x0400001C
    int timeout;
    // 0x0400001D
    System.Runtime.CompilerServices.TaskAwaiter<uint> <>u__1;
    // 0x06000011  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000012  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000007
  private sealed struct <Unsubscribe>d__10
  {
    // 0x0400001E
    int <>1__state;
    // 0x0400001F
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000020
    AkWaapiClient <>4__this;
    // 0x04000021
    uint subscriptionId;
    // 0x04000022
    int timeout;
    // 0x04000023
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x06000013  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000014  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000002
  internal class AkWaapiClient
  {
    // 0x04000001
    Wamp wamp;
    // 0x04000002
    DisconnectedHandler Disconnected;
    // 0x06000001  slot 65535  no body
    public void add_Disconnected(DisconnectedHandler value);
    // 0x06000002  slot 65535  no body
    public void remove_Disconnected(DisconnectedHandler value);
    // 0x06000003  slot 65535  no body
    public System.Threading.Tasks.Task Connect(string uri, int timeout);
    // 0x06000004  slot 65535  no body
    private void Wamp_Disconnected();
    // 0x06000005  slot 65535  no body
    public System.Threading.Tasks.Task Close(int timeout);
    // 0x06000006  slot 65535  no body
    public bool IsConnected();
    // 0x06000007  slot 65535  no body
    public System.Threading.Tasks.Task<string> Call(string uri, string args, string options, int timeout);
    // 0x06000008  slot 65535  no body
    public System.Threading.Tasks.Task<uint> Subscribe(string topic, string options, PublishHandler publishHandler, int timeout);
    // 0x06000009  slot 65535  no body
    public System.Threading.Tasks.Task Unsubscribe(uint subscriptionId, int timeout);
    // 0x0600000A  slot 65535  no body
    public void .ctor();
    // 0x14000001
    public event DisconnectedHandler Disconnected;
  }

  // token 0x02000008
  public class JsonSerializable
  {
    // 0x06000015  slot 65535  no body
    public static string op_Implicit(JsonSerializable o);
    // 0x06000016  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000009
  public interface Args : JsonSerializable
  {
    // 0x06000017  slot 65535  no body
    protected void .ctor();
  }

  // token 0x0200000A
  public class WaqlArgs : Args
  {
    // 0x04000024
    string waql;
    // 0x06000018  slot 65535  no body
    public void .ctor(string query);
  }

  // token 0x0200000B
  public class ArgsObject : Args
  {
    // 0x04000025
    string object;
    // 0x06000019  slot 65535  no body
    public void .ctor(string objectId);
  }

  // token 0x0200000C
  public class ArgsRename : Args
  {
    // 0x04000026
    string object;
    // 0x04000027
    string value;
    // 0x0600001A  slot 65535  no body
    public void .ctor(string objectId, string value);
  }

  // token 0x0200000D
  public class ArgsDisplayName : Args
  {
    // 0x04000028
    string displayName;
    // 0x0600001B  slot 65535  no body
    public void .ctor(string displayName);
  }

  // token 0x0200000E
  public class ArgsCommand : Args
  {
    // 0x04000029
    string[] objects;
    // 0x0400002A
    string command;
    // 0x0600001C  slot 65535  no body
    public void .ctor(string c, string[] objectIds);
  }

  // token 0x0200000F
  public class ArgsPlay : Args
  {
    // 0x0400002B
    string action;
    // 0x0400002C
    int transport;
    // 0x0600001D  slot 65535  no body
    public void .ctor(string a, int t);
  }

  // token 0x02000010
  public class ArgsTransport : Args
  {
    // 0x0400002D
    int transport;
    // 0x0600001E  slot 65535  no body
    public void .ctor(int t);
  }

  // token 0x02000011
  public class Options : JsonSerializable
  {
    // 0x0600001F  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000012
  public class ReturnOptions : Options
  {
    // 0x0400002E
    string[] return;
    // 0x06000020  slot 65535  no body
    public void .ctor(string[] infokeys);
  }

  // token 0x02000013
  public class TransportOptions : Options
  {
    // 0x0400002F
    int transport;
    // 0x06000021  slot 65535  no body
    public void .ctor(int id);
  }

  // token 0x02000014
  public class ReturnTransport : JsonSerializable
  {
    // 0x04000030
    int transport;
    // 0x06000022  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000015
  public class TransportState : JsonSerializable
  {
    // 0x04000031
    string gameObject;
    // 0x04000032
    string state;
    // 0x04000033
    string object;
    // 0x04000034
    int transport;
    // 0x06000023  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000016
  public class ErrorMessage : JsonSerializable
  {
    // 0x04000035
    string message;
    // 0x04000036
    ErrorDetails details;
    // 0x06000024  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000017
  public class ErrorDetails : JsonSerializable
  {
    // 0x04000037
    string[] reasons;
    // 0x04000038
    string procedureUri;
    // 0x06000025  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000018
  public class ReturnWwiseObjects : JsonSerializable
  {
    // 0x04000039
    System.Collections.Generic.List<WwiseObjectInfoJsonObject> return;
    // 0x06000026  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000019
  public class ReturnWwiseObjects`1 : JsonSerializable
  {
    // 0x0400003A
    System.Collections.Generic.List<T> return;
    // 0x06000027  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200001A
  public class SelectedWwiseObjects : JsonSerializable
  {
    // 0x0400003B
    System.Collections.Generic.List<WwiseObjectInfoJsonObject> objects;
    // 0x06000028  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200001B
  public class WwiseRenameInfo : JsonSerializable
  {
    // 0x0400003C
    WwiseObjectInfoJsonObject object;
    // 0x0400003D
    string newName;
    // 0x0400003E
    string oldName;
    // 0x0400003F
    WwiseObjectInfo objectInfo;
    // 0x06000029  slot 65535  no body
    public void ParseInfo();
    // 0x0600002A  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200001C
  public class WwiseChildModifiedInfo : JsonSerializable
  {
    // 0x04000040
    WwiseObjectInfoJsonObject parent;
    // 0x04000041
    WwiseObjectInfoJsonObject child;
    // 0x04000042
    WwiseObjectInfo parentInfo;
    // 0x04000043
    WwiseObjectInfo childInfo;
    // 0x0600002B  slot 65535  no body
    public void ParseInfo();
    // 0x0600002C  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200001D
  public class WwiseObjectInfoJsonObject
  {
    // 0x04000044
    string id;
    // 0x04000045
    WwiseObjectInfoParent parent;
    // 0x04000046
    string name;
    // 0x04000047
    string type;
    // 0x04000048
    int childrenCount;
    // 0x04000049
    string path;
    // 0x0400004A
    string filePath;
    // 0x0400004B
    string workunitType;
    // 0x0400004C
    string soundbankBnkFilePath;
    // 0x0600002D  slot 65535  no body
    public static WwiseObjectInfo op_Implicit(WwiseObjectInfoJsonObject info);
    // 0x0600002E  slot 65535  no body
    public static WwiseObjectInfo ToObjectInfo(WwiseObjectInfoJsonObject info);
    // 0x0600002F  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200001E
  public class WwiseObjectInfoParent
  {
    // 0x0400004D
    string id;
    // 0x06000030  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200001F
  public sealed struct WwiseObjectInfo
  {
    // 0x0400004E
    System.Guid objectGUID;
    // 0x0400004F
    System.Guid parentID;
    // 0x04000050
    string name;
    // 0x04000051
    WwiseObjectType type;
    // 0x04000052
    int childrenCount;
    // 0x04000053
    string path;
    // 0x04000054
    string workUnitType;
    // 0x04000055
    string filePath;
    // 0x04000056
    string soundbankBnkFilePath;
  }

  // token 0x02000020
  public sealed interface WaapiHelper
  {
    // 0x06000031  slot 65535  no body
    public static WwiseObjectType GetWwiseObjectTypeFromString(string typeString, string workUnitType);
  }

  // token 0x02000021
  public class WaapiKeywords
  {
    // 0x04000057
    string ACTION;
    // 0x04000058
    string ANCESTORS;
    // 0x04000059
    string AT;
    // 0x0400005A
    string AUX_BUSSES;
    // 0x0400005B
    string BACK_SLASH;
    // 0x0400005C
    string BANK_DATA;
    // 0x0400005D
    string BANK_INFO;
    // 0x0400005E
    string CHILD;
    // 0x0400005F
    string CHILDREN;
    // 0x04000060
    string CHILDREN_COUNT;
    // 0x04000061
    string CLASSID;
    // 0x04000062
    string COMMAND;
    // 0x04000063
    string DATA;
    // 0x04000064
    string DELETE_ITEMS;
    // 0x04000065
    string DESCENDANTS;
    // 0x04000066
    string DISPLAY_NAME;
    // 0x04000067
    string DRAG_DROP_ITEMS;
    // 0x04000068
    string EVENT;
    // 0x04000069
    string EVENTS;
    // 0x0400006A
    string FILEPATH;
    // 0x0400006B
    string FIND_IN_PROJECT_EXPLORER;
    // 0x0400006C
    string FOLDER;
    // 0x0400006D
    string FROM;
    // 0x0400006E
    string ID;
    // 0x0400006F
    string INCLUSIONS;
    // 0x04000070
    string INFO_FILE;
    // 0x04000071
    string IS_CONNECTED;
    // 0x04000072
    string LANGUAGE;
    // 0x04000073
    string LANGUAGES;
    // 0x04000074
    string MAX;
    // 0x04000075
    string MAX_RADIUS_ATTENUATION;
    // 0x04000076
    string MESSSAGE;
    // 0x04000077
    string MIN;
    // 0x04000078
    string NAME;
    // 0x04000079
    string NAMECONTAINS;
    // 0x0400007A
    string NEW;
    // 0x0400007B
    string NEW_NAME;
    // 0x0400007C
    string NOTES;
    // 0x0400007D
    string OBJECT;
    // 0x0400007E
    string OBJECTS;
    // 0x0400007F
    string OF_TYPE;
    // 0x04000080
    string OLD_NAME;
    // 0x04000081
    string PARENT;
    // 0x04000082
    string PATH;
    // 0x04000083
    string PHYSICAL_FOLDER;
    // 0x04000084
    string PLATFORM;
    // 0x04000085
    string PLATFORMS;
    // 0x04000086
    string PLAY;
    // 0x04000087
    string PLAYING;
    // 0x04000088
    string PLAYSTOP;
    // 0x04000089
    string PLUGININFO_OPTIONS;
    // 0x0400008A
    string PLUGININFO_RESPONSE;
    // 0x0400008B
    string PROJECT;
    // 0x0400008C
    string PROPERTY;
    // 0x0400008D
    string RADIUS;
    // 0x0400008E
    string RANGE;
    // 0x0400008F
    string REBUILD;
    // 0x04000090
    string REDO;
    // 0x04000091
    string RESTRICTION;
    // 0x04000092
    string RETURN;
    // 0x04000093
    string SEARCH;
    // 0x04000094
    string SELECT;
    // 0x04000095
    string SIZE;
    // 0x04000096
    string SKIP_LANGUAGES;
    // 0x04000097
    string SOUNDBANK;
    // 0x04000098
    string SOUNDBANKS;
    // 0x04000099
    string STATE;
    // 0x0400009A
    string STOP;
    // 0x0400009B
    string STOPPED;
    // 0x0400009C
    string STRUCTURE;
    // 0x0400009D
    string TRANSFORM;
    // 0x0400009E
    string TRANSPORT;
    // 0x0400009F
    string TYPE;
    // 0x040000A0
    string UI;
    // 0x040000A1
    string UNDO;
    // 0x040000A2
    string VALUE;
    // 0x040000A3
    string VOLUME;
    // 0x040000A4
    string WHERE;
    // 0x040000A5
    string WORKUNIT_TYPE;
    // 0x040000A6
    string OPEN_SOUNDBANK_FOLDER;
    // 0x040000A7
    string OPEN_WORKUNIT_FOLDER;
    // 0x040000A8
    string OPEN_WAV_FOLDER;
    // 0x040000A9
    System.Collections.ObjectModel.ReadOnlyDictionary<WwiseObjectType, string> WwiseObjectTypeStrings;
    // 0x040000AA
    System.Collections.ObjectModel.ReadOnlyDictionary<string, string> FolderDisplaynames;
    // 0x040000AB
    System.Collections.ObjectModel.ReadOnlyDictionary<string, WwiseObjectType> typeStringDict;
    // 0x06000032  slot 65535  no body
    public void .ctor();
    // 0x06000033  slot 65535  no body
    private static void .cctor();
  }

  // token 0x02000024
  public class error
  {
    // 0x040000C1
    string invalid_playing_id;
    // 0x040000C2
    string wrong_volumeOffsets_length;
    // 0x06000036  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000023
  public class soundengine
  {
    // 0x040000AC
    string setMultiplePositions;
    // 0x040000AD
    string setScalingFactor;
    // 0x040000AE
    string postEvent;
    // 0x040000AF
    string setRTPCValue;
    // 0x040000B0
    string setObjectObstructionAndOcclusion;
    // 0x040000B1
    string setListeners;
    // 0x040000B2
    string executeActionOnEvent;
    // 0x040000B3
    string setListenerSpatialization;
    // 0x040000B4
    string resetRTPCValue;
    // 0x040000B5
    string unregisterGameObj;
    // 0x040000B6
    string stopPlayingID;
    // 0x040000B7
    string setGameObjectAuxSendValues;
    // 0x040000B8
    string seekOnEvent;
    // 0x040000B9
    string registerGameObj;
    // 0x040000BA
    string setDefaultListeners;
    // 0x040000BB
    string setPosition;
    // 0x040000BC
    string postMsgMonitor;
    // 0x040000BD
    string setGameObjectOutputBusVolume;
    // 0x040000BE
    string setSwitch;
    // 0x040000BF
    string stopAll;
    // 0x040000C0
    string postTrigger;
    // 0x06000035  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000026
  public class error
  {
    // 0x040000C3
    string invalid_arguments;
    // 0x040000C4
    string invalid_options;
    // 0x040000C5
    string invalid_json;
    // 0x040000C6
    string invalid_object;
    // 0x040000C7
    string invalid_property;
    // 0x040000C8
    string invalid_reference;
    // 0x040000C9
    string invalid_query;
    // 0x040000CA
    string file_error;
    // 0x040000CB
    string unavailable;
    // 0x040000CC
    string unexpected_error;
    // 0x040000CD
    string locked;
    // 0x040000CE
    string connection_failed;
    // 0x040000CF
    string already_connected;
    // 0x040000D0
    string wwise_console;
    // 0x06000038  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000027
  public class debug
  {
    // 0x040000D1
    string testAssert;
    // 0x040000D2
    string assertFailed;
    // 0x040000D3
    string enableAutomationMode;
    // 0x040000D4
    string enableAsserts;
    // 0x06000039  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000029
  public class audioSourcePeaks
  {
    // 0x040000D6
    string getMinMaxPeaksInRegion;
    // 0x040000D7
    string getMinMaxPeaksInTrimmedRegion;
    // 0x0600003B  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200002A
  public class remote
  {
    // 0x040000D8
    string getConnectionStatus;
    // 0x040000D9
    string getAvailableConsoles;
    // 0x040000DA
    string disconnect;
    // 0x040000DB
    string connect;
    // 0x0600003C  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200002B
  public class log
  {
    // 0x040000DC
    string itemAdded;
    // 0x040000DD
    string get;
    // 0x0600003D  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200002C
  public class object
  {
    // 0x040000DE
    string referenceChanged;
    // 0x040000DF
    string move;
    // 0x040000E0
    string attenuationCurveLinkChanged;
    // 0x040000E1
    string childAdded;
    // 0x040000E2
    string getTypes;
    // 0x040000E3
    string propertyChanged;
    // 0x040000E4
    string create;
    // 0x040000E5
    string get;
    // 0x040000E6
    string preDeleted;
    // 0x040000E7
    string nameChanged;
    // 0x040000E8
    string postDeleted;
    // 0x040000E9
    string notesChanged;
    // 0x040000EA
    string getPropertyInfo;
    // 0x040000EB
    string setName;
    // 0x040000EC
    string setNotes;
    // 0x040000ED
    string setAttenuationCurve;
    // 0x040000EE
    string setProperty;
    // 0x040000EF
    string copy;
    // 0x040000F0
    string isPropertyEnabled;
    // 0x040000F1
    string setRandomizer;
    // 0x040000F2
    string setReference;
    // 0x040000F3
    string attenuationCurveChanged;
    // 0x040000F4
    string created;
    // 0x040000F5
    string childRemoved;
    // 0x040000F6
    string getPropertyNames;
    // 0x040000F7
    string getAttenuationCurve;
    // 0x040000F8
    string curveChanged;
    // 0x040000F9
    string delete;
    // 0x040000FA
    string getPropertyAndReferenceNames;
    // 0x0600003E  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200002D
  public class undo
  {
    // 0x040000FB
    string endGroup;
    // 0x040000FC
    string cancelGroup;
    // 0x040000FD
    string beginGroup;
    // 0x0600003F  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200002E
  public class profiler
  {
    // 0x040000FE
    string getCursorTime;
    // 0x040000FF
    string startCapture;
    // 0x04000100
    string getVoiceContributions;
    // 0x04000101
    string getVoices;
    // 0x04000102
    string getBusses;
    // 0x04000103
    string stopCapture;
    // 0x06000040  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200002F
  public class project
  {
    // 0x04000104
    string postClosed;
    // 0x04000105
    string loaded;
    // 0x04000106
    string preClosed;
    // 0x04000107
    string save;
    // 0x04000108
    string saved;
    // 0x06000041  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000030
  public class transport
  {
    // 0x04000109
    string getState;
    // 0x0400010A
    string stateChanged;
    // 0x0400010B
    string create;
    // 0x0400010C
    string getList;
    // 0x0400010D
    string destroy;
    // 0x0400010E
    string executeAction;
    // 0x06000042  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000031
  public class soundbank
  {
    // 0x0400010F
    string getInclusions;
    // 0x04000110
    string generated;
    // 0x04000111
    string setInclusions;
    // 0x06000043  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000032
  public class audio
  {
    // 0x04000112
    string import;
    // 0x04000113
    string importTabDelimited;
    // 0x04000114
    string imported;
    // 0x06000044  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000033
  public class switchContainer
  {
    // 0x04000115
    string removeAssignment;
    // 0x04000116
    string getAssignments;
    // 0x04000117
    string assignmentRemoved;
    // 0x04000118
    string addAssignment;
    // 0x04000119
    string assignmentAdded;
    // 0x06000045  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000034
  public class plugin
  {
    // 0x0400011A
    string getList;
    // 0x0400011B
    string getProperty;
    // 0x0400011C
    string getProperties;
    // 0x06000046  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000028
  public class core
  {
    // 0x040000D5
    string getInfo;
    // 0x0600003A  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000036
  public class project
  {
    // 0x04000120
    string close;
    // 0x04000121
    string open;
    // 0x06000048  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000037
  public class commands
  {
    // 0x04000122
    string unregister;
    // 0x04000123
    string executed;
    // 0x04000124
    string execute;
    // 0x04000125
    string register;
    // 0x04000126
    string getCommands;
    // 0x06000049  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000035
  public class ui
  {
    // 0x0400011D
    string bringToForeground;
    // 0x0400011E
    string getSelectedObjects;
    // 0x0400011F
    string selectionChanged;
    // 0x06000047  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000038
  public class waapi
  {
    // 0x04000127
    string getTopics;
    // 0x04000128
    string getFunctions;
    // 0x04000129
    string getSchema;
    // 0x0600004A  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000025
  public class wwise
  {
    // 0x06000037  slot 65535  no body
    public void .ctor();
  }

  // token 0x02000022
  public class ak
  {
    // 0x06000034  slot 65535  no body
    public void .ctor();
  }

  // token 0x0200003A
  public class TimeoutException : System.Exception
  {
    // 0x06000063  slot 65535  no body
    public void .ctor(string message);
  }

  // token 0x0200003B
  public class WampNotConnectedException : System.Exception
  {
    // 0x06000064  slot 65535  no body
    public void .ctor(string message);
  }

  // token 0x0200003C
  public class ErrorException : System.Exception
  {
    // 0x04000131
    string <Json>k__BackingField;
    // 0x04000132
    Messages <MessageId>k__BackingField;
    // 0x04000133
    int <RequestId>k__BackingField;
    // 0x04000134
    string <Uri>k__BackingField;
    // 0x06000065  slot 65535  no body
    internal string get_Json();
    // 0x06000066  slot 65535  no body
    internal void set_Json(string value);
    // 0x06000067  slot 65535  no body
    internal Messages get_MessageId();
    // 0x06000068  slot 65535  no body
    internal void set_MessageId(Messages value);
    // 0x06000069  slot 65535  no body
    internal int get_RequestId();
    // 0x0600006A  slot 65535  no body
    internal void set_RequestId(int value);
    // 0x0600006B  slot 65535  no body
    internal string get_Uri();
    // 0x0600006C  slot 65535  no body
    internal void set_Uri(string value);
    // 0x0600006D  slot 65535  no body
    public void .ctor(string message);
    // 0x0600006E  slot 65535  no body
    public static ErrorException FromResponse(string response);
    // 0x17000001
    public T Json { get; set; }
    // 0x17000002
    public T MessageId { get; set; }
    // 0x17000003
    public T RequestId { get; set; }
    // 0x17000004
    public T Uri { get; set; }
  }

  // token 0x0200003D
  internal sealed enum Messages
  {
    // 0x04000135
    int value__;
    // 0x04000136
    Messages HELLO;
    // 0x04000137
    Messages WELCOME;
    // 0x04000138
    Messages GOODBYE;
    // 0x04000139
    Messages ERROR;
    // 0x0400013A
    Messages SUBSCRIBE;
    // 0x0400013B
    Messages SUBSCRIBED;
    // 0x0400013C
    Messages UNSUBSCRIBE;
    // 0x0400013D
    Messages UNSUBSCRIBED;
    // 0x0400013E
    Messages EVENT;
    // 0x0400013F
    Messages CALL;
    // 0x04000140
    Messages RESULT;
  }

  // token 0x0200003E
  private class Response
  {
    // 0x04000141
    Messages <MessageId>k__BackingField;
    // 0x04000142
    int <RequestId>k__BackingField;
    // 0x04000143
    int <ContextSpecificResultId>k__BackingField;
    // 0x04000144
    uint <SubscriptionId>k__BackingField;
    // 0x04000145
    string <Json>k__BackingField;
    // 0x0600006F  slot 65535  no body
    public Messages get_MessageId();
    // 0x06000070  slot 65535  no body
    public void set_MessageId(Messages value);
    // 0x06000071  slot 65535  no body
    public int get_RequestId();
    // 0x06000072  slot 65535  no body
    public void set_RequestId(int value);
    // 0x06000073  slot 65535  no body
    public int get_ContextSpecificResultId();
    // 0x06000074  slot 65535  no body
    public void set_ContextSpecificResultId(int value);
    // 0x06000075  slot 65535  no body
    public uint get_SubscriptionId();
    // 0x06000076  slot 65535  no body
    public void set_SubscriptionId(uint value);
    // 0x06000077  slot 65535  no body
    public string get_Json();
    // 0x06000078  slot 65535  no body
    public void set_Json(string value);
    // 0x06000079  slot 65535  no body
    public void .ctor();
    // 0x17000005
    public T MessageId { get; set; }
    // 0x17000006
    public T RequestId { get; set; }
    // 0x17000007
    public T ContextSpecificResultId { get; set; }
    // 0x17000008
    public T SubscriptionId { get; set; }
    // 0x17000009
    public T Json { get; set; }
  }

  // token 0x0200003F
  public sealed class PublishHandler : System.MulticastDelegate
  {
    // 0x0600007A  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600007B  slot 13  no body
    public virtual void Invoke(string json);
    // 0x0600007C  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(string json, System.AsyncCallback callback, object object);
    // 0x0600007D  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000040
  public sealed class DisconnectedHandler : System.MulticastDelegate
  {
    // 0x0600007E  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600007F  slot 13  no body
    public virtual void Invoke();
    // 0x06000080  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000081  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000041
  private sealed struct <Send>d__16
  {
    // 0x04000146
    int <>1__state;
    // 0x04000147
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000148
    int timeout;
    // 0x04000149
    string msg;
    // 0x0400014A
    Wamp <>4__this;
    // 0x0400014B
    System.Threading.CancellationTokenSource <cts>5__2;
    // 0x0400014C
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x06000082  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000083  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000042
  private sealed class <>c
  {
    // 0x0400014D
    <>c <>9;
    // 0x0400014E
    System.Func<System.Collections.Generic.IEnumerable<byte>, System.Collections.Generic.IEnumerable<byte>> <>9__24_0;
    // 0x06000084  slot 65535  no body
    private static void .cctor();
    // 0x06000085  slot 65535  no body
    public void .ctor();
    // 0x06000086  slot 65535  no body
    internal System.Collections.Generic.IEnumerable<byte> <ReceiveMessage>b__24_0(System.Collections.Generic.IEnumerable<byte> t);
  }

  // token 0x02000043
  private sealed struct <ReceiveMessage>d__24
  {
    // 0x0400014F
    int <>1__state;
    // 0x04000150
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<Response> <>t__builder;
    // 0x04000151
    Wamp <>4__this;
    // 0x04000152
    System.Collections.Generic.List<System.Collections.Generic.IEnumerable<byte>> <segments>5__2;
    // 0x04000153
    System.ArraySegment<byte> <segment>5__3;
    // 0x04000154
    System.Runtime.CompilerServices.TaskAwaiter<System.Net.WebSockets.WebSocketReceiveResult> <>u__1;
    // 0x06000087  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000088  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000044
  private sealed struct <Receive>d__25
  {
    // 0x04000155
    int <>1__state;
    // 0x04000156
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<Response> <>t__builder;
    // 0x04000157
    Wamp <>4__this;
    // 0x04000158
    int timeout;
    // 0x04000159
    System.Runtime.CompilerServices.TaskAwaiter<System.Threading.Tasks.Task> <>u__1;
    // 0x06000089  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600008A  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000045
  private sealed struct <ReceiveExpect>d__26
  {
    // 0x0400015A
    int <>1__state;
    // 0x0400015B
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<Response> <>t__builder;
    // 0x0400015C
    Wamp <>4__this;
    // 0x0400015D
    int timeout;
    // 0x0400015E
    Messages message;
    // 0x0400015F
    int requestId;
    // 0x04000160
    System.Runtime.CompilerServices.TaskAwaiter<Response> <>u__1;
    // 0x0600008B  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600008C  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000046
  private sealed struct <Connect>d__27
  {
    // 0x04000161
    int <>1__state;
    // 0x04000162
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000163
    string host;
    // 0x04000164
    Wamp <>4__this;
    // 0x04000165
    int timeout;
    // 0x04000166
    System.Threading.CancellationTokenSource <cts>5__2;
    // 0x04000167
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x04000168
    System.Runtime.CompilerServices.TaskAwaiter<Response> <>u__2;
    // 0x0600008D  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600008E  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000047
  private sealed struct <Close>d__30
  {
    // 0x04000169
    int <>1__state;
    // 0x0400016A
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x0400016B
    Wamp <>4__this;
    // 0x0400016C
    int timeout;
    // 0x0400016D
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x0400016E
    System.Runtime.CompilerServices.TaskAwaiter<Response> <>u__2;
    // 0x0400016F
    System.Threading.CancellationTokenSource <cts>5__2;
    // 0x0600008F  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000090  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000048
  private sealed class <>c__DisplayClass32_0
  {
    // 0x04000170
    System.Threading.CancellationToken ct;
    // 0x04000171
    Wamp <>4__this;
    // 0x06000091  slot 65535  no body
    public void .ctor();
    // 0x06000092  slot 65535  no body
    internal void <StartListen>b__0();
  }

  // token 0x02000049
  private sealed struct <Call>d__34
  {
    // 0x04000172
    int <>1__state;
    // 0x04000173
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<string> <>t__builder;
    // 0x04000174
    Wamp <>4__this;
    // 0x04000175
    string options;
    // 0x04000176
    string uri;
    // 0x04000177
    string args;
    // 0x04000178
    int timeout;
    // 0x04000179
    int <requestId>5__2;
    // 0x0400017A
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x0400017B
    System.Runtime.CompilerServices.TaskAwaiter<Response> <>u__2;
    // 0x06000093  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000094  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200004A
  private sealed struct <Subscribe>d__35
  {
    // 0x0400017C
    int <>1__state;
    // 0x0400017D
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<uint> <>t__builder;
    // 0x0400017E
    Wamp <>4__this;
    // 0x0400017F
    string options;
    // 0x04000180
    string topic;
    // 0x04000181
    int timeout;
    // 0x04000182
    PublishHandler publishEvent;
    // 0x04000183
    int <requestId>5__2;
    // 0x04000184
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x04000185
    System.Runtime.CompilerServices.TaskAwaiter<Response> <>u__2;
    // 0x06000095  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000096  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200004B
  private sealed struct <Unsubscribe>d__36
  {
    // 0x04000186
    int <>1__state;
    // 0x04000187
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000188
    Wamp <>4__this;
    // 0x04000189
    uint subscriptionId;
    // 0x0400018A
    int timeout;
    // 0x0400018B
    int <requestId>5__2;
    // 0x0400018C
    System.Runtime.CompilerServices.TaskAwaiter <>u__1;
    // 0x0400018D
    System.Runtime.CompilerServices.TaskAwaiter<Response> <>u__2;
    // 0x06000097  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000098  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000039
  public class Wamp
  {
    // 0x0400012A
    DisconnectedHandler Disconnected;
    // 0x0400012B
    System.Net.WebSockets.ClientWebSocket ws;
    // 0x0400012C
    int sessionId;
    // 0x0400012D
    int currentRequestId;
    // 0x0400012E
    System.Threading.CancellationTokenSource stopServerTokenSource;
    // 0x0400012F
    System.Threading.Tasks.TaskCompletionSource<Response> taskCompletion;
    // 0x04000130
    System.Collections.Concurrent.ConcurrentDictionary<uint, PublishHandler> subscriptions;
    // 0x0600004B  slot 65535  no body
    public void add_Disconnected(DisconnectedHandler value);
    // 0x0600004C  slot 65535  no body
    public void remove_Disconnected(DisconnectedHandler value);
    // 0x0600004D  slot 65535  no body
    private System.Threading.Tasks.Task Send(string msg, int timeout);
    // 0x0600004E  slot 65535  no body
    private Response Parse(string msg);
    // 0x0600004F  slot 65535  no body
    private static Response ParseResult(string msg);
    // 0x06000050  slot 65535  no body
    private static Response ParseSubscribed(string msg);
    // 0x06000051  slot 65535  no body
    private static Response ParseUnsubscribed(string msg);
    // 0x06000052  slot 65535  no body
    private static Response ParseGoodbye(string msg);
    // 0x06000053  slot 65535  no body
    private static Response ParseWelcome(string msg);
    // 0x06000054  slot 65535  no body
    private static Response ParseEvent(string msg);
    // 0x06000055  slot 65535  no body
    private System.Threading.Tasks.Task<Response> ReceiveMessage();
    // 0x06000056  slot 65535  no body
    private System.Threading.Tasks.Task<Response> Receive(int timeout);
    // 0x06000057  slot 65535  no body
    private System.Threading.Tasks.Task<Response> ReceiveExpect(Messages message, int requestId, int timeout);
    // 0x06000058  slot 65535  no body
    internal System.Threading.Tasks.Task Connect(string host, int timeout);
    // 0x06000059  slot 65535  no body
    internal bool IsConnected();
    // 0x0600005A  slot 65535  no body
    internal System.Net.WebSockets.WebSocketState SocketState();
    // 0x0600005B  slot 65535  no body
    internal System.Threading.Tasks.Task Close(int timeout);
    // 0x0600005C  slot 65535  no body
    private void ProcessEvent(Response message);
    // 0x0600005D  slot 65535  no body
    private void StartListen();
    // 0x0600005E  slot 65535  no body
    private void OnDisconnect();
    // 0x0600005F  slot 65535  no body
    internal System.Threading.Tasks.Task<string> Call(string uri, string args, string options, int timeout);
    // 0x06000060  slot 65535  no body
    internal System.Threading.Tasks.Task<uint> Subscribe(string topic, string options, PublishHandler publishEvent, int timeout);
    // 0x06000061  slot 65535  no body
    internal System.Threading.Tasks.Task Unsubscribe(uint subscriptionId, int timeout);
    // 0x06000062  slot 65535  no body
    public void .ctor();
    // 0x14000002
    public event DisconnectedHandler Disconnected;
  }