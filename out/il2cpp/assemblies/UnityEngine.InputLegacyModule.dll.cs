// UnityEngine.InputLegacyModule.dll (14 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed enum TouchPhase
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.TouchPhase Began;
    // 0x04000003
    UnityEngine.TouchPhase Moved;
    // 0x04000004
    UnityEngine.TouchPhase Stationary;
    // 0x04000005
    UnityEngine.TouchPhase Ended;
    // 0x04000006
    UnityEngine.TouchPhase Canceled;
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public sealed enum IMECompositionMode
  {
    // 0x04000007
    int value__;
    // 0x04000008
    UnityEngine.IMECompositionMode Auto;
    // 0x04000009
    UnityEngine.IMECompositionMode On;
    // 0x0400000A
    UnityEngine.IMECompositionMode Off;
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed enum TouchType
  {
    // 0x0400000B
    int value__;
    // 0x0400000C
    UnityEngine.TouchType Direct;
    // 0x0400000D
    UnityEngine.TouchType Indirect;
    // 0x0400000E
    UnityEngine.TouchType Stylus;
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed struct Touch
  {
    // 0x0400000F
    int m_FingerId;
    // 0x04000010
    UnityEngine.Vector2 m_Position;
    // 0x04000011
    UnityEngine.Vector2 m_RawPosition;
    // 0x04000012
    UnityEngine.Vector2 m_PositionDelta;
    // 0x04000013
    float m_TimeDelta;
    // 0x04000014
    int m_TapCount;
    // 0x04000015
    UnityEngine.TouchPhase m_Phase;
    // 0x04000016
    UnityEngine.TouchType m_Type;
    // 0x04000017
    float m_Pressure;
    // 0x04000018
    float m_maximumPossiblePressure;
    // 0x04000019
    float m_Radius;
    // 0x0400001A
    float m_RadiusVariance;
    // 0x0400001B
    float m_AltitudeAngle;
    // 0x0400001C
    float m_AzimuthAngle;
    // 0x06000001  slot 65535  RVA 0x04F35F00
    public int get_fingerId();
    // 0x06000002  slot 65535  RVA 0x04F35F08
    public UnityEngine.Vector2 get_position();
    // 0x06000003  slot 65535  RVA 0x04F35F10
    public UnityEngine.Vector2 get_deltaPosition();
    // 0x06000004  slot 65535  RVA 0x04F35F18
    public UnityEngine.TouchPhase get_phase();
    // 0x06000005  slot 65535  RVA 0x04F35F20
    public UnityEngine.TouchType get_type();
    // 0x17000001
    public T fingerId { get; set; }
    // 0x17000002
    public T position { get; set; }
    // 0x17000003
    public T deltaPosition { get; set; }
    // 0x17000004
    public T phase { get; set; }
    // 0x17000005
    public T type { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed enum DeviceOrientation
  {
    // 0x0400001D
    int value__;
    // 0x0400001E
    UnityEngine.DeviceOrientation Unknown;
    // 0x0400001F
    UnityEngine.DeviceOrientation Portrait;
    // 0x04000020
    UnityEngine.DeviceOrientation PortraitUpsideDown;
    // 0x04000021
    UnityEngine.DeviceOrientation LandscapeLeft;
    // 0x04000022
    UnityEngine.DeviceOrientation LandscapeRight;
    // 0x04000023
    UnityEngine.DeviceOrientation FaceUp;
    // 0x04000024
    UnityEngine.DeviceOrientation FaceDown;
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed struct AccelerationEvent
  {
    // 0x04000025
    float x;
    // 0x04000026
    float y;
    // 0x04000027
    float z;
    // 0x04000028
    float m_TimeDelta;
  }
}

namespace UnityEngine
{
  // token 0x02000008
  public class Gyroscope
  {
    // 0x04000029
    int m_GyroIndex;
    // 0x06000006  slot 65535  RVA 0x04F33964
    internal void .ctor(int index);
  }
}

namespace UnityEngine
{
  // token 0x02000009
  public class LocationService
  {
    // 0x06000007  slot 65535  RVA 0x04F349F8
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public class Compass
  {
    // 0x06000008  slot 65535  RVA 0x04F3395C
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  internal class CameraRaycastHelper
  {
    // 0x06000009  slot 65535  RVA 0x04F337BC
    internal static UnityEngine.GameObject RaycastTry(UnityEngine.Camera cam, UnityEngine.Ray ray, float distance, int layerMask);
    // 0x0600000A  slot 65535  RVA 0x04F3388C
    internal static UnityEngine.GameObject RaycastTry2D(UnityEngine.Camera cam, UnityEngine.Ray ray, float distance, int layerMask);
    // 0x0600000B  slot 65535  RVA 0x04F33824
    private static UnityEngine.GameObject RaycastTry_Injected(UnityEngine.Camera cam, UnityEngine.Ray ray, float distance, int layerMask);
    // 0x0600000C  slot 65535  RVA 0x04F338F4
    private static UnityEngine.GameObject RaycastTry2D_Injected(UnityEngine.Camera cam, UnityEngine.Ray ray, float distance, int layerMask);
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  public class Input
  {
    // 0x0400002A
    UnityEngine.LocationService locationServiceInstance;
    // 0x0400002B
    UnityEngine.Compass compassInstance;
    // 0x0400002C
    UnityEngine.Gyroscope s_MainGyro;
    // 0x0600000D  slot 65535  RVA 0x04F33990
    private static bool GetKeyInt(UnityEngine.KeyCode key);
    // 0x0600000E  slot 65535  RVA 0x04F339D0
    private static bool GetKeyString(string name);
    // 0x0600000F  slot 65535  RVA 0x04F33A10
    private static bool GetKeyUpInt(UnityEngine.KeyCode key);
    // 0x06000010  slot 65535  RVA 0x04F33A50
    private static bool GetKeyUpString(string name);
    // 0x06000011  slot 65535  RVA 0x04F33A90
    private static bool GetKeyDownInt(UnityEngine.KeyCode key);
    // 0x06000012  slot 65535  RVA 0x04F33AD0
    private static bool GetKeyDownString(string name);
    // 0x06000013  slot 65535  RVA 0x04F33B10
    public static float GetAxis(string axisName);
    // 0x06000014  slot 65535  RVA 0x04F33B50
    public static float GetAxisRaw(string axisName);
    // 0x06000015  slot 65535  RVA 0x04F33B90
    public static bool GetButton(string buttonName);
    // 0x06000016  slot 65535  RVA 0x04F33BD0
    public static bool GetButtonDown(string buttonName);
    // 0x06000017  slot 65535  RVA 0x04F33C10
    public static bool GetButtonUp(string buttonName);
    // 0x06000018  slot 65535  RVA 0x04F33C50
    public static bool GetMouseButton(int button);
    // 0x06000019  slot 65535  RVA 0x04F33C90
    public static bool GetMouseButtonDown(int button);
    // 0x0600001A  slot 65535  RVA 0x04F33CD0
    public static bool GetMouseButtonUp(int button);
    // 0x0600001B  slot 65535  RVA 0x04F33D10
    public static void ResetInputAxes();
    // 0x0600001C  slot 65535  RVA 0x04F33D44
    public static string[] GetJoystickNames();
    // 0x0600001D  slot 65535  RVA 0x04F33D78
    public static UnityEngine.Touch GetTouch(int index);
    // 0x0600001E  slot 65535  RVA 0x04F33E44
    public static UnityEngine.AccelerationEvent GetAccelerationEvent(int index);
    // 0x0600001F  slot 65535  RVA 0x04F33EF0
    public static bool GetKey(UnityEngine.KeyCode key);
    // 0x06000020  slot 65535  RVA 0x04F33F30
    public static bool GetKey(string name);
    // 0x06000021  slot 65535  RVA 0x04F33F70
    public static bool GetKeyUp(UnityEngine.KeyCode key);
    // 0x06000022  slot 65535  RVA 0x04F33FB0
    public static bool GetKeyUp(string name);
    // 0x06000023  slot 65535  RVA 0x04F33FF0
    public static bool GetKeyDown(UnityEngine.KeyCode key);
    // 0x06000024  slot 65535  RVA 0x04F34030
    public static bool GetKeyDown(string name);
    // 0x06000025  slot 65535  RVA 0x04F34070
    internal static void SimulateTouch(int id, UnityEngine.Vector2 position, UnityEngine.TouchPhase action);
    // 0x06000026  slot 65535  RVA 0x04F34074
    private static void SimulateTouchInternal(int id, UnityEngine.Vector2 position, UnityEngine.TouchPhase action, long timestamp);
    // 0x06000027  slot 65535  RVA 0x04F34148
    public static bool get_simulateMouseWithTouches();
    // 0x06000028  slot 65535  RVA 0x04F3417C
    public static void set_simulateMouseWithTouches(bool value);
    // 0x06000029  slot 65535  RVA 0x04F341BC
    public static bool get_anyKey();
    // 0x0600002A  slot 65535  RVA 0x04F341F0
    public static bool get_anyKeyDown();
    // 0x0600002B  slot 65535  RVA 0x04F34224
    public static string get_inputString();
    // 0x0600002C  slot 65535  RVA 0x04F34258
    public static UnityEngine.Vector3 get_mousePosition();
    // 0x0600002D  slot 65535  RVA 0x04F342F0
    public static UnityEngine.Vector2 get_mouseScrollDelta();
    // 0x0600002E  slot 65535  RVA 0x04F34378
    public static UnityEngine.IMECompositionMode get_imeCompositionMode();
    // 0x0600002F  slot 65535  RVA 0x04F343AC
    public static void set_imeCompositionMode(UnityEngine.IMECompositionMode value);
    // 0x06000030  slot 65535  RVA 0x04F343EC
    public static string get_compositionString();
    // 0x06000031  slot 65535  RVA 0x04F34420
    public static bool get_imeIsSelected();
    // 0x06000032  slot 65535  RVA 0x04F34454
    public static UnityEngine.Vector2 get_compositionCursorPos();
    // 0x06000033  slot 65535  RVA 0x04F344DC
    public static void set_compositionCursorPos(UnityEngine.Vector2 value);
    // 0x06000034  slot 65535  RVA 0x04F34560
    public static bool get_eatKeyPressOnTextFieldFocus();
    // 0x06000035  slot 65535  RVA 0x04F34594
    public static void set_eatKeyPressOnTextFieldFocus(bool value);
    // 0x06000036  slot 65535  RVA 0x04F345D4
    public static bool get_mousePresent();
    // 0x06000037  slot 65535  RVA 0x04F34608
    public static int get_touchCount();
    // 0x06000038  slot 65535  RVA 0x04F3463C
    public static bool get_touchPressureSupported();
    // 0x06000039  slot 65535  RVA 0x04F34670
    public static bool get_stylusTouchSupported();
    // 0x0600003A  slot 65535  RVA 0x04F346A4
    public static bool get_touchSupported();
    // 0x0600003B  slot 65535  RVA 0x04F346D8
    public static bool get_multiTouchEnabled();
    // 0x0600003C  slot 65535  RVA 0x04F3470C
    public static void set_multiTouchEnabled(bool value);
    // 0x0600003D  slot 65535  RVA 0x04F3474C
    public static bool get_isGyroAvailable();
    // 0x0600003E  slot 65535  RVA 0x04F34780
    public static UnityEngine.DeviceOrientation get_deviceOrientation();
    // 0x0600003F  slot 65535  RVA 0x04F347B4
    public static UnityEngine.Vector3 get_acceleration();
    // 0x06000040  slot 65535  RVA 0x04F3484C
    public static bool get_compensateSensors();
    // 0x06000041  slot 65535  RVA 0x04F34880
    public static void set_compensateSensors(bool value);
    // 0x06000042  slot 65535  RVA 0x04F348C0
    public static int get_accelerationEventCount();
    // 0x06000043  slot 65535  RVA 0x04F348F4
    public static bool get_backButtonLeavesApp();
    // 0x06000044  slot 65535  RVA 0x04F34928
    public static void set_backButtonLeavesApp(bool value);
    // 0x06000045  slot 65535  RVA 0x04F34968
    public static UnityEngine.LocationService get_location();
    // 0x06000046  slot 65535  RVA 0x04F34A00
    public static UnityEngine.Compass get_compass();
    // 0x06000047  slot 65535  RVA 0x04F34A8C
    private static int GetGyroInternal();
    // 0x06000048  slot 65535  RVA 0x04F34AC0
    public static UnityEngine.Gyroscope get_gyro();
    // 0x06000049  slot 65535  RVA 0x04F34B84
    public static UnityEngine.Touch[] get_touches();
    // 0x0600004A  slot 65535  RVA 0x04F34CD8
    public static UnityEngine.AccelerationEvent[] get_accelerationEvents();
    // 0x0600004B  slot 65535  RVA 0x04F34DB4
    public void .ctor();
    // 0x0600004C  slot 65535  RVA 0x04F33DF4
    private static void GetTouch_Injected(int index, UnityEngine.Touch ret);
    // 0x0600004D  slot 65535  RVA 0x04F33EA0
    private static void GetAccelerationEvent_Injected(int index, UnityEngine.AccelerationEvent ret);
    // 0x0600004E  slot 65535  RVA 0x04F340E0
    private static void SimulateTouchInternal_Injected(int id, UnityEngine.Vector2 position, UnityEngine.TouchPhase action, long timestamp);
    // 0x0600004F  slot 65535  RVA 0x04F342B0
    private static void get_mousePosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000050  slot 65535  RVA 0x04F34338
    private static void get_mouseScrollDelta_Injected(UnityEngine.Vector2 ret);
    // 0x06000051  slot 65535  RVA 0x04F3449C
    private static void get_compositionCursorPos_Injected(UnityEngine.Vector2 ret);
    // 0x06000052  slot 65535  RVA 0x04F34520
    private static void set_compositionCursorPos_Injected(UnityEngine.Vector2 value);
    // 0x06000053  slot 65535  RVA 0x04F3480C
    private static void get_acceleration_Injected(UnityEngine.Vector3 ret);
    // 0x17000006
    public T simulateMouseWithTouches { get; set; }
    // 0x17000007
    public FieldType anyKey { get; set; }
    // 0x17000008
    public FieldType anyKeyDown { get; set; }
    // 0x17000009
    public FieldType inputString { get; set; }
    // 0x1700000A
    public FieldType mousePosition { get; set; }
    // 0x1700000B
    public T mouseScrollDelta { get; set; }
    // 0x1700000C
    public U imeCompositionMode { get; set; }
    // 0x1700000D
    public T compositionString { get; set; }
    // 0x1700000E
    public T imeIsSelected { get; set; }
    // 0x1700000F
    public T compositionCursorPos { get; set; }
    // 0x17000010
    public T eatKeyPressOnTextFieldFocus { get; set; }
    // 0x17000011
    public T mousePresent { get; set; }
    // 0x17000012
    public T touchCount { get; set; }
    // 0x17000013
    public T touchPressureSupported { get; set; }
    // 0x17000014
    public T stylusTouchSupported { get; set; }
    // 0x17000015
    public T touchSupported { get; set; }
    // 0x17000016
    public T multiTouchEnabled { get; set; }
    // 0x17000017
    public T isGyroAvailable { get; set; }
    // 0x17000018
    public T deviceOrientation { get; set; }
    // 0x17000019
    public T acceleration { get; set; }
    // 0x1700001A
    public T compensateSensors { get; set; }
    // 0x1700001B
    public T accelerationEventCount { get; set; }
    // 0x1700001C
    public T backButtonLeavesApp { get; set; }
    // 0x1700001D
    public T location { get; set; }
    // 0x1700001E
    public T compass { get; set; }
    // 0x1700001F
    public T gyro { get; set; }
    // 0x17000020
    public T touches { get; set; }
    // 0x17000021
    public T accelerationEvents { get; set; }
  }
}

  // token 0x0200000E
  private sealed struct HitInfo
  {
    // 0x04000032
    UnityEngine.GameObject target;
    // 0x04000033
    UnityEngine.Camera camera;
    // 0x06000058  slot 65535  RVA 0x04F35D6C
    public void SendMessage(string name);
    // 0x06000059  slot 65535  RVA 0x04F35CB8
    public static bool op_Implicit(HitInfo exists);
    // 0x0600005A  slot 65535  RVA 0x04F35D90
    public static bool Compare(HitInfo lhs, HitInfo rhs);
  }

namespace UnityEngine
{
  // token 0x0200000D
  internal class SendMouseEvents
  {
    // 0x0400002D
    bool s_MouseUsed;
    // 0x0400002E
    HitInfo[] m_LastHit;
    // 0x0400002F
    HitInfo[] m_MouseDownHit;
    // 0x04000030
    HitInfo[] m_CurrentHit;
    // 0x04000031
    UnityEngine.Camera[] m_Cameras;
    // 0x06000054  slot 65535  RVA 0x04F34DBC
    private static void SetMouseMoved();
    // 0x06000055  slot 65535  RVA 0x04F34E24
    private static void DoSendMouseEvents(int skipRTCameras);
    // 0x06000056  slot 65535  RVA 0x04F357B4
    private static void SendEvents(int i, HitInfo hit);
    // 0x06000057  slot 65535  RVA 0x04F35E58
    private static void .cctor();
  }
}