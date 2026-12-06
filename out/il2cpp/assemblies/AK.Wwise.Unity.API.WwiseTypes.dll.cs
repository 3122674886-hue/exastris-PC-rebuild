// AK.Wwise.Unity.API.WwiseTypes.dll (25 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class WwiseAcousticTextureReference : WwiseObjectReference
  {
    // 0x06000001  slot 5  RVA 0x04F3B328
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000002  slot 65535  RVA 0x04F3B330
    public void .ctor();
    // 0x17000001
    public T WwiseObjectType { get; set; }
  }

  // token 0x02000003
  public class WwiseAuxBusReference : WwiseObjectReference
  {
    // 0x06000003  slot 5  RVA 0x04F3B39C
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000004  slot 65535  RVA 0x04F3B3A4
    public void .ctor();
    // 0x17000002
    public T WwiseObjectType { get; set; }
  }

  // token 0x02000004
  public class WwiseBankReference : WwiseObjectReference
  {
    // 0x06000005  slot 5  RVA 0x04F3B3A8
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000006  slot 65535  RVA 0x04F3B3B0
    public void .ctor();
    // 0x17000003
    public T WwiseObjectType { get; set; }
  }

  // token 0x02000005
  public class WwiseEventReference : WwiseObjectReference
  {
    // 0x06000007  slot 5  RVA 0x04F3B3B4
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000008  slot 65535  RVA 0x04F3B3BC
    public void .ctor();
    // 0x17000004
    public T WwiseObjectType { get; set; }
  }

  // token 0x02000006
  public interface WwiseObjectReference : UnityEngine.ScriptableObject
  {
    // 0x04000001
    string objectName;
    // 0x04000002
    uint id;
    // 0x04000003
    string guid;
    // 0x06000009  slot 65535  RVA 0x04F3A238
    public System.Guid get_Guid();
    // 0x0600000A  slot 65535  RVA 0x04F3B484
    public string get_ObjectName();
    // 0x0600000B  slot 4  RVA 0x04F3B48C
    public virtual string get_DisplayName();
    // 0x0600000C  slot 65535  RVA 0x04F3B494
    public uint get_Id();
    // 0x0600000D  slot 5  no body
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600000E  slot 65535  RVA 0x04F3B334
    protected void .ctor();
    // 0x17000005
    public T Guid { get; set; }
    // 0x17000006
    public T ObjectName { get; set; }
    // 0x17000007
    public T DisplayName { get; set; }
    // 0x17000008
    public T Id { get; set; }
    // 0x17000009
    public T WwiseObjectType { get; set; }
  }

  // token 0x02000007
  public interface WwiseGroupValueObjectReference : WwiseObjectReference
  {
    // 0x0600000F  slot 6  no body
    public virtual WwiseObjectReference get_GroupObjectReference();
    // 0x06000010  slot 7  no body
    public virtual void set_GroupObjectReference(WwiseObjectReference value);
    // 0x06000011  slot 8  no body
    public virtual WwiseObjectType get_GroupWwiseObjectType();
    // 0x06000012  slot 4  RVA 0x04F3B3C0
    public virtual string get_DisplayName();
    // 0x06000013  slot 65535  RVA 0x04F3B480
    protected void .ctor();
    // 0x1700000A
    public T GroupObjectReference { get; set; }
    // 0x1700000B
    public T GroupWwiseObjectType { get; set; }
    // 0x1700000C
    public T DisplayName { get; set; }
  }

  // token 0x02000008
  public sealed enum WwiseObjectType
  {
    // 0x04000004
    int value__;
    // 0x04000005
    WwiseObjectType None;
    // 0x04000006
    WwiseObjectType AuxBus;
    // 0x04000007
    WwiseObjectType Bus;
    // 0x04000008
    WwiseObjectType Event;
    // 0x04000009
    WwiseObjectType Folder;
    // 0x0400000A
    WwiseObjectType PhysicalFolder;
    // 0x0400000B
    WwiseObjectType Project;
    // 0x0400000C
    WwiseObjectType Soundbank;
    // 0x0400000D
    WwiseObjectType State;
    // 0x0400000E
    WwiseObjectType StateGroup;
    // 0x0400000F
    WwiseObjectType Switch;
    // 0x04000010
    WwiseObjectType SwitchGroup;
    // 0x04000011
    WwiseObjectType WorkUnit;
    // 0x04000012
    WwiseObjectType GameParameter;
    // 0x04000013
    WwiseObjectType Trigger;
    // 0x04000014
    WwiseObjectType AcousticTexture;
  }

  // token 0x02000009
  public class WwiseRtpcReference : WwiseObjectReference
  {
    // 0x06000014  slot 5  RVA 0x04F3B49C
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000015  slot 65535  RVA 0x04F3B4A4
    public void .ctor();
    // 0x1700000D
    public T WwiseObjectType { get; set; }
  }

  // token 0x0200000A
  public class WwiseStateGroupReference : WwiseObjectReference
  {
    // 0x06000016  slot 5  RVA 0x04F3B4A8
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000017  slot 65535  RVA 0x04F3B4B0
    public void .ctor();
    // 0x1700000E
    public T WwiseObjectType { get; set; }
  }

  // token 0x0200000B
  public class WwiseStateReference : WwiseGroupValueObjectReference
  {
    // 0x04000015
    WwiseStateGroupReference WwiseStateGroupReference;
    // 0x06000018  slot 5  RVA 0x04F3B4B4
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000019  slot 6  RVA 0x04F3B4BC
    public virtual WwiseObjectReference get_GroupObjectReference();
    // 0x0600001A  slot 7  RVA 0x04F3B4C4
    public virtual void set_GroupObjectReference(WwiseObjectReference value);
    // 0x0600001B  slot 8  RVA 0x04F3B550
    public virtual WwiseObjectType get_GroupWwiseObjectType();
    // 0x0600001C  slot 65535  RVA 0x04F3B558
    public void .ctor();
    // 0x1700000F
    public T WwiseObjectType { get; set; }
    // 0x17000010
    public T GroupObjectReference { get; set; }
    // 0x17000011
    public T GroupWwiseObjectType { get; set; }
  }

  // token 0x0200000C
  public class WwiseSwitchGroupReference : WwiseObjectReference
  {
    // 0x0600001D  slot 5  RVA 0x04F3B55C
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600001E  slot 65535  RVA 0x04F3B564
    public void .ctor();
    // 0x17000012
    public T WwiseObjectType { get; set; }
  }

  // token 0x0200000D
  public class WwiseSwitchReference : WwiseGroupValueObjectReference
  {
    // 0x04000016
    WwiseSwitchGroupReference WwiseSwitchGroupReference;
    // 0x0600001F  slot 5  RVA 0x04F3B568
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000020  slot 6  RVA 0x04F3B570
    public virtual WwiseObjectReference get_GroupObjectReference();
    // 0x06000021  slot 7  RVA 0x04F3B578
    public virtual void set_GroupObjectReference(WwiseObjectReference value);
    // 0x06000022  slot 8  RVA 0x04F3B604
    public virtual WwiseObjectType get_GroupWwiseObjectType();
    // 0x06000023  slot 65535  RVA 0x04F3B60C
    public void .ctor();
    // 0x17000013
    public T WwiseObjectType { get; set; }
    // 0x17000014
    public T GroupObjectReference { get; set; }
    // 0x17000015
    public T GroupWwiseObjectType { get; set; }
  }

  // token 0x0200000E
  public class WwiseTriggerReference : WwiseObjectReference
  {
    // 0x06000024  slot 5  RVA 0x04F3B610
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000025  slot 65535  RVA 0x04F3B618
    public void .ctor();
    // 0x17000016
    public T WwiseObjectType { get; set; }
  }

namespace AK.Wwise
{
  // token 0x0200000F
  public class AcousticTexture : AK.Wwise.BaseType
  {
    // 0x04000017
    WwiseAcousticTextureReference WwiseObjectReference;
    // 0x06000026  slot 4  RVA 0x04F39B18
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x06000027  slot 5  RVA 0x04F39B20
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x06000028  slot 6  RVA 0x04F39BAC
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000029  slot 65535  RVA 0x04F39BB4
    public void .ctor();
    // 0x17000017
    public T ObjectReference { get; set; }
    // 0x17000018
    public T WwiseObjectType { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000010
  public class AuxBus : AK.Wwise.BaseType
  {
    // 0x04000018
    WwiseAuxBusReference WwiseObjectReference;
    // 0x0600002A  slot 4  RVA 0x04F39BC4
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x0600002B  slot 5  RVA 0x04F39BCC
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x0600002C  slot 6  RVA 0x04F39C58
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600002D  slot 65535  RVA 0x04F39C60
    public void .ctor();
    // 0x17000019
    public T ObjectReference { get; set; }
    // 0x1700001A
    public T WwiseObjectType { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000011
  public class Bank : AK.Wwise.BaseType
  {
    // 0x04000019
    WwiseBankReference WwiseObjectReference;
    // 0x0600002E  slot 6  RVA 0x04F39C68
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600002F  slot 4  RVA 0x04F39C70
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x06000030  slot 5  RVA 0x04F39C78
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x06000031  slot 65535  RVA 0x04F39D04
    public void Load(bool decodeBank, bool saveDecodedBank);
    // 0x06000032  slot 65535  RVA 0x04F39DA0
    public void LoadAsync();
    // 0x06000033  slot 65535  RVA 0x04F39E40
    public void Unload();
    // 0x06000034  slot 65535  RVA 0x04F39EDC
    public void .ctor();
    // 0x1700001B
    public T WwiseObjectType { get; set; }
    // 0x1700001C
    public T ObjectReference { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000012
  public interface BaseGroupType : AK.Wwise.BaseType
  {
    // 0x0400001A
    int groupIdInternal;
    // 0x0400001B
    byte[] groupGuidInternal;
    // 0x06000035  slot 65535  RVA 0x04F39EE4
    public WwiseObjectReference get_GroupWwiseObjectReference();
    // 0x06000036  slot 9  no body
    public virtual WwiseObjectType get_WwiseObjectGroupType();
    // 0x06000037  slot 65535  RVA 0x04F39FD0
    public uint get_GroupId();
    // 0x06000038  slot 8  RVA 0x04F3A068
    public virtual bool IsValid();
    // 0x06000039  slot 65535  RVA 0x04F3A17C
    public int get_groupID();
    // 0x0600003A  slot 65535  RVA 0x04F3A180
    public byte[] get_groupGuid();
    // 0x0600003B  slot 65535  RVA 0x04F3A2D8
    protected void .ctor();
    // 0x1700001D
    public T GroupWwiseObjectReference { get; set; }
    // 0x1700001E
    public T WwiseObjectGroupType { get; set; }
    // 0x1700001F
    public T GroupId { get; set; }
    // 0x17000020
    public T groupID { get; set; }
    // 0x17000021
    public T groupGuid { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000013
  public interface BaseType
  {
    // 0x0400001C
    int idInternal;
    // 0x0400001D
    byte[] valueGuidInternal;
    // 0x0600003C  slot 4  no body
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x0600003D  slot 5  no body
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x0600003E  slot 6  no body
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600003F  slot 7  RVA 0x04F3A2E0
    public virtual string get_Name();
    // 0x06000040  slot 65535  RVA 0x04F3A370
    public uint get_Id();
    // 0x06000041  slot 65535  RVA 0x04F3A3C0
    public static uint get_InvalidId();
    // 0x06000042  slot 8  RVA 0x04F3A0FC
    public virtual bool IsValid();
    // 0x06000043  slot 65535  RVA 0x04F3A3C8
    public bool Validate();
    // 0x06000044  slot 65535  RVA 0x04F3A4B8
    protected void Verify(AKRESULT result);
    // 0x06000045  slot 3  RVA 0x04F3A4BC
    public virtual string ToString();
    // 0x06000046  slot 65535  RVA 0x04F3A568
    public int get_ID();
    // 0x06000047  slot 65535  RVA 0x04F3A56C
    public byte[] get_valueGuid();
    // 0x06000048  slot 65535  RVA 0x04F39BBC
    protected void .ctor();
    // 0x17000022
    public T ObjectReference { get; set; }
    // 0x17000023
    public T WwiseObjectType { get; set; }
    // 0x17000024
    public T Name { get; set; }
    // 0x17000025
    public T Id { get; set; }
    // 0x17000026
    public T InvalidId { get; set; }
    // 0x17000027
    public T ID { get; set; }
    // 0x17000028
    public T valueGuid { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000014
  public class CallbackFlags
  {
    // 0x0400001E
    uint value;
    // 0x06000049  slot 65535  RVA 0x04F3A624
    public void .ctor();
  }
}

namespace AK.Wwise
{
  // token 0x02000015
  public class Event : AK.Wwise.BaseType
  {
    // 0x0400001F
    WwiseEventReference WwiseObjectReference;
    // 0x04000020
    uint m_playingId;
    // 0x0600004A  slot 65535  RVA 0x04F3A62C
    public uint get_PlayingId();
    // 0x0600004B  slot 4  RVA 0x04F3A634
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x0600004C  slot 5  RVA 0x04F3A63C
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x0600004D  slot 6  RVA 0x04F3A6C8
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600004E  slot 65535  RVA 0x04F3A6D0
    private void VerifyPlayingID(uint playingId);
    // 0x0600004F  slot 65535  RVA 0x04F3A6D4
    public uint Post(UnityEngine.GameObject gameObject);
    // 0x06000050  slot 65535  RVA 0x04F3A77C
    public uint Post(UnityEngine.GameObject gameObject, AK.Wwise.CallbackFlags flags, EventCallback callback, object cookie);
    // 0x06000051  slot 65535  RVA 0x04F3A84C
    public uint Post(UnityEngine.GameObject gameObject, uint flags, EventCallback callback, object cookie);
    // 0x06000052  slot 65535  RVA 0x04F3A914
    public void Stop(UnityEngine.GameObject gameObject, int transitionDuration, AkCurveInterpolation curveInterpolation);
    // 0x06000053  slot 65535  RVA 0x04F3A924
    public void ExecuteAction(UnityEngine.GameObject gameObject, AkActionOnEventType actionOnEventType, int transitionDuration, AkCurveInterpolation curveInterpolation);
    // 0x06000054  slot 65535  RVA 0x04F3A9F0
    public void PostMIDI(UnityEngine.GameObject gameObject, AkMIDIPostArray array);
    // 0x06000055  slot 65535  RVA 0x04F3AA60
    public void PostMIDI(UnityEngine.GameObject gameObject, AkMIDIPostArray array, int count);
    // 0x06000056  slot 65535  RVA 0x04F3AAD8
    public void StopMIDI(UnityEngine.GameObject gameObject);
    // 0x06000057  slot 65535  RVA 0x04F3AB80
    public void StopMIDI();
    // 0x06000058  slot 65535  RVA 0x04F3AC14
    public void .ctor();
    // 0x17000029
    public T PlayingId { get; set; }
    // 0x1700002A
    public T ObjectReference { get; set; }
    // 0x1700002B
    public T WwiseObjectType { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000016
  public class RTPC : AK.Wwise.BaseType
  {
    // 0x04000021
    WwiseRtpcReference WwiseObjectReference;
    // 0x06000059  slot 4  RVA 0x04F3AC1C
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x0600005A  slot 5  RVA 0x04F3AC24
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x0600005B  slot 6  RVA 0x04F3ACB0
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600005C  slot 65535  RVA 0x04F3ACB8
    public void SetValue(UnityEngine.GameObject gameObject, float value);
    // 0x0600005D  slot 65535  RVA 0x04F3AD74
    public float GetValue(UnityEngine.GameObject gameObject);
    // 0x0600005E  slot 65535  RVA 0x04F3AE70
    public void SetGlobalValue(float value);
    // 0x0600005F  slot 65535  RVA 0x04F3AF18
    public float GetGlobalValue();
    // 0x06000060  slot 65535  RVA 0x04F3AF20
    public void .ctor();
    // 0x1700002C
    public T ObjectReference { get; set; }
    // 0x1700002D
    public T WwiseObjectType { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000017
  public class State : AK.Wwise.BaseGroupType
  {
    // 0x04000022
    WwiseStateReference WwiseObjectReference;
    // 0x06000061  slot 4  RVA 0x04F3AF28
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x06000062  slot 5  RVA 0x04F3AF30
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x06000063  slot 6  RVA 0x04F3AFBC
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000064  slot 9  RVA 0x04F3AFC4
    public virtual WwiseObjectType get_WwiseObjectGroupType();
    // 0x06000065  slot 65535  RVA 0x04F3AFCC
    public void SetValue();
    // 0x06000066  slot 65535  RVA 0x04F3B070
    public void .ctor();
    // 0x1700002E
    public T ObjectReference { get; set; }
    // 0x1700002F
    public T WwiseObjectType { get; set; }
    // 0x17000030
    public T WwiseObjectGroupType { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000018
  public class Switch : AK.Wwise.BaseGroupType
  {
    // 0x04000023
    WwiseSwitchReference WwiseObjectReference;
    // 0x06000067  slot 4  RVA 0x04F3B078
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x06000068  slot 5  RVA 0x04F3B080
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x06000069  slot 6  RVA 0x04F3B10C
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x0600006A  slot 9  RVA 0x04F3B114
    public virtual WwiseObjectType get_WwiseObjectGroupType();
    // 0x0600006B  slot 65535  RVA 0x04F3B11C
    public void SetValue(UnityEngine.GameObject gameObject);
    // 0x0600006C  slot 65535  RVA 0x04F3B1D4
    public void .ctor();
    // 0x17000031
    public T ObjectReference { get; set; }
    // 0x17000032
    public T WwiseObjectType { get; set; }
    // 0x17000033
    public T WwiseObjectGroupType { get; set; }
  }
}

namespace AK.Wwise
{
  // token 0x02000019
  public class Trigger : AK.Wwise.BaseType
  {
    // 0x04000024
    WwiseTriggerReference WwiseObjectReference;
    // 0x0600006D  slot 4  RVA 0x04F3B1DC
    public virtual WwiseObjectReference get_ObjectReference();
    // 0x0600006E  slot 5  RVA 0x04F3B1E4
    public virtual void set_ObjectReference(WwiseObjectReference value);
    // 0x0600006F  slot 6  RVA 0x04F3B270
    public virtual WwiseObjectType get_WwiseObjectType();
    // 0x06000070  slot 65535  RVA 0x04F3B278
    public void Post(UnityEngine.GameObject gameObject);
    // 0x06000071  slot 65535  RVA 0x04F3B320
    public void .ctor();
    // 0x17000034
    public T ObjectReference { get; set; }
    // 0x17000035
    public T WwiseObjectType { get; set; }
  }
}