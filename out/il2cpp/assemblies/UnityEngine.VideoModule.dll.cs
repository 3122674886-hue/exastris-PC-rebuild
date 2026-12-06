// UnityEngine.VideoModule.dll (15 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.Experimental.Video
{
  // token 0x02000002
  public sealed struct VideoClipPlayable
  {
    // 0x04000001
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x06000001  slot 4  RVA 0x04F42F50
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x06000002  slot 5  RVA 0x04F42F5C
    public virtual sealed bool Equals(UnityEngine.Experimental.Video.VideoClipPlayable other);
  }
}

namespace UnityEngine.Video
{
  // token 0x02000003
  public sealed class VideoClip
  {
    // 0x06000003  slot 65535  RVA 0x04F42E6C
    private void .ctor();
    // 0x06000004  slot 65535  RVA 0x04F42ED0
    public double get_length();
    // 0x06000005  slot 65535  RVA 0x04F42F10
    public ushort get_audioTrackCount();
    // 0x17000001
    public T length { get; set; }
    // 0x17000002
    public T audioTrackCount { get; set; }
  }
}

namespace UnityEngine.Video
{
  // token 0x02000004
  public sealed enum VideoRenderMode
  {
    // 0x04000002
    int value__;
    // 0x04000003
    UnityEngine.Video.VideoRenderMode CameraFarPlane;
    // 0x04000004
    UnityEngine.Video.VideoRenderMode CameraNearPlane;
    // 0x04000005
    UnityEngine.Video.VideoRenderMode RenderTexture;
    // 0x04000006
    UnityEngine.Video.VideoRenderMode MaterialOverride;
    // 0x04000007
    UnityEngine.Video.VideoRenderMode APIOnly;
  }
}

namespace UnityEngine.Video
{
  // token 0x02000005
  public sealed enum Video3DLayout
  {
    // 0x04000008
    int value__;
    // 0x04000009
    UnityEngine.Video.Video3DLayout No3D;
    // 0x0400000A
    UnityEngine.Video.Video3DLayout SideBySide3D;
    // 0x0400000B
    UnityEngine.Video.Video3DLayout OverUnder3D;
  }
}

namespace UnityEngine.Video
{
  // token 0x02000006
  public sealed enum VideoAspectRatio
  {
    // 0x0400000C
    int value__;
    // 0x0400000D
    UnityEngine.Video.VideoAspectRatio NoScaling;
    // 0x0400000E
    UnityEngine.Video.VideoAspectRatio FitVertically;
    // 0x0400000F
    UnityEngine.Video.VideoAspectRatio FitHorizontally;
    // 0x04000010
    UnityEngine.Video.VideoAspectRatio FitInside;
    // 0x04000011
    UnityEngine.Video.VideoAspectRatio FitOutside;
    // 0x04000012
    UnityEngine.Video.VideoAspectRatio Stretch;
  }
}

namespace UnityEngine.Video
{
  // token 0x02000007
  public sealed enum VideoTimeSource
  {
    // 0x04000013
    int value__;
    // 0x04000014
    UnityEngine.Video.VideoTimeSource AudioDSPTimeSource;
    // 0x04000015
    UnityEngine.Video.VideoTimeSource GameTimeSource;
  }
}

namespace UnityEngine.Video
{
  // token 0x02000008
  public sealed enum VideoTimeReference
  {
    // 0x04000016
    int value__;
    // 0x04000017
    UnityEngine.Video.VideoTimeReference Freerun;
    // 0x04000018
    UnityEngine.Video.VideoTimeReference InternalTime;
    // 0x04000019
    UnityEngine.Video.VideoTimeReference ExternalTime;
  }
}

namespace UnityEngine.Video
{
  // token 0x02000009
  public sealed enum VideoSource
  {
    // 0x0400001A
    int value__;
    // 0x0400001B
    UnityEngine.Video.VideoSource VideoClip;
    // 0x0400001C
    UnityEngine.Video.VideoSource Url;
  }
}

namespace UnityEngine.Video
{
  // token 0x0200000A
  public sealed enum VideoAudioOutputMode
  {
    // 0x0400001D
    int value__;
    // 0x0400001E
    UnityEngine.Video.VideoAudioOutputMode None;
    // 0x0400001F
    UnityEngine.Video.VideoAudioOutputMode AudioSource;
    // 0x04000020
    UnityEngine.Video.VideoAudioOutputMode Direct;
    // 0x04000021
    UnityEngine.Video.VideoAudioOutputMode APIOnly;
  }
}

  // token 0x0200000C
  public sealed class EventHandler : System.MulticastDelegate
  {
    // 0x0600002A  slot 65535  RVA 0x04F44950
    public void .ctor(object object, System.IntPtr method);
    // 0x0600002B  slot 13  RVA 0x04F4397C
    public virtual void Invoke(UnityEngine.Video.VideoPlayer source);
    // 0x0600002C  slot 14  RVA 0x04F449B0
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Video.VideoPlayer source, System.AsyncCallback callback, object object);
    // 0x0600002D  slot 15  RVA 0x04F449D4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000D
  public sealed class ErrorEventHandler : System.MulticastDelegate
  {
    // 0x0600002E  slot 65535  RVA 0x04F448B4
    public void .ctor(object object, System.IntPtr method);
    // 0x0600002F  slot 13  RVA 0x04F44144
    public virtual void Invoke(UnityEngine.Video.VideoPlayer source, string message);
    // 0x06000030  slot 14  RVA 0x04F44914
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Video.VideoPlayer source, string message, System.AsyncCallback callback, object object);
    // 0x06000031  slot 15  RVA 0x04F44944
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000E
  public sealed class FrameReadyEventHandler : System.MulticastDelegate
  {
    // 0x06000032  slot 65535  RVA 0x04F449E0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000033  slot 13  RVA 0x04F43D1C
    public virtual void Invoke(UnityEngine.Video.VideoPlayer source, long frameIdx);
    // 0x06000034  slot 14  RVA 0x04F44A40
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Video.VideoPlayer source, long frameIdx, System.AsyncCallback callback, object object);
    // 0x06000035  slot 15  RVA 0x04F44AD4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000F
  public sealed class TimeEventHandler : System.MulticastDelegate
  {
    // 0x06000036  slot 65535  RVA 0x04F44AE0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000037  slot 13  RVA 0x04F44520
    public virtual void Invoke(UnityEngine.Video.VideoPlayer source, double seconds);
    // 0x06000038  slot 14  RVA 0x04F44B40
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Video.VideoPlayer source, double seconds, System.AsyncCallback callback, object object);
    // 0x06000039  slot 15  RVA 0x04F44BD8
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.Video
{
  // token 0x0200000B
  public sealed class VideoPlayer : UnityEngine.Behaviour
  {
    // 0x04000022
    EventHandler prepareCompleted;
    // 0x04000023
    EventHandler loopPointReached;
    // 0x04000024
    EventHandler started;
    // 0x04000025
    EventHandler frameDropped;
    // 0x04000026
    ErrorEventHandler errorReceived;
    // 0x04000027
    EventHandler seekCompleted;
    // 0x04000028
    TimeEventHandler clockResyncOccurred;
    // 0x04000029
    FrameReadyEventHandler frameReady;
    // 0x06000006  slot 65535  RVA 0x04F42FE0
    public void set_source(UnityEngine.Video.VideoSource value);
    // 0x06000007  slot 65535  RVA 0x04F43030
    public void set_url(string value);
    // 0x06000008  slot 65535  RVA 0x04F43080
    public UnityEngine.Video.VideoClip get_clip();
    // 0x06000009  slot 65535  RVA 0x04F430C0
    public void set_clip(UnityEngine.Video.VideoClip value);
    // 0x0600000A  slot 65535  RVA 0x04F43110
    public UnityEngine.RenderTexture get_targetTexture();
    // 0x0600000B  slot 65535  RVA 0x04F43150
    public void set_targetCameraAlpha(float value);
    // 0x0600000C  slot 65535  RVA 0x04F431A0
    public void Prepare();
    // 0x0600000D  slot 65535  RVA 0x04F431E0
    public bool get_isPrepared();
    // 0x0600000E  slot 65535  RVA 0x04F43220
    public void set_waitForFirstFrame(bool value);
    // 0x0600000F  slot 65535  RVA 0x04F43270
    public void set_playOnAwake(bool value);
    // 0x06000010  slot 65535  RVA 0x04F432C0
    public void Play();
    // 0x06000011  slot 65535  RVA 0x04F43300
    public void Pause();
    // 0x06000012  slot 65535  RVA 0x04F43340
    public void Stop();
    // 0x06000013  slot 65535  RVA 0x04F43380
    public bool get_isPlaying();
    // 0x06000014  slot 65535  RVA 0x04F433C0
    public void set_time(double value);
    // 0x06000015  slot 65535  RVA 0x04F43410
    public void set_frame(long value);
    // 0x06000016  slot 65535  RVA 0x04F43460
    public float get_playbackSpeed();
    // 0x06000017  slot 65535  RVA 0x04F434A0
    public void set_isLooping(bool value);
    // 0x06000018  slot 65535  RVA 0x04F434F0
    public void set_timeReference(UnityEngine.Video.VideoTimeReference value);
    // 0x06000019  slot 65535  RVA 0x04F43540
    public void set_externalReferenceTime(double value);
    // 0x0600001A  slot 65535  RVA 0x04F43590
    public UnityEngine.Video.VideoAudioOutputMode get_audioOutputMode();
    // 0x0600001B  slot 65535  RVA 0x04F435D0
    public void SetDirectAudioVolume(ushort trackIndex, float volume);
    // 0x0600001C  slot 65535  RVA 0x04F43630
    public void SetDirectAudioMute(ushort trackIndex, bool mute);
    // 0x0600001D  slot 65535  RVA 0x04F43688
    public UnityEngine.AudioSource GetTargetAudioSource(ushort trackIndex);
    // 0x0600001E  slot 65535  RVA 0x04F436D8
    public void add_loopPointReached(EventHandler value);
    // 0x0600001F  slot 65535  RVA 0x04F43778
    public void remove_loopPointReached(EventHandler value);
    // 0x06000020  slot 65535  RVA 0x04F43818
    public void add_errorReceived(ErrorEventHandler value);
    // 0x06000021  slot 65535  RVA 0x04F438B8
    public void remove_errorReceived(ErrorEventHandler value);
    // 0x06000022  slot 65535  RVA 0x04F43958
    private static void InvokePrepareCompletedCallback_Internal(UnityEngine.Video.VideoPlayer source);
    // 0x06000023  slot 65535  RVA 0x04F43CF4
    private static void InvokeFrameReadyCallback_Internal(UnityEngine.Video.VideoPlayer source, long frameIdx);
    // 0x06000024  slot 65535  RVA 0x04F440B0
    private static void InvokeLoopPointReachedCallback_Internal(UnityEngine.Video.VideoPlayer source);
    // 0x06000025  slot 65535  RVA 0x04F440D4
    private static void InvokeStartedCallback_Internal(UnityEngine.Video.VideoPlayer source);
    // 0x06000026  slot 65535  RVA 0x04F440F8
    private static void InvokeFrameDroppedCallback_Internal(UnityEngine.Video.VideoPlayer source);
    // 0x06000027  slot 65535  RVA 0x04F4411C
    private static void InvokeErrorReceivedCallback_Internal(UnityEngine.Video.VideoPlayer source, string errorStr);
    // 0x06000028  slot 65535  RVA 0x04F444D8
    private static void InvokeSeekCompletedCallback_Internal(UnityEngine.Video.VideoPlayer source);
    // 0x06000029  slot 65535  RVA 0x04F444FC
    private static void InvokeClockResyncOccurredCallback_Internal(UnityEngine.Video.VideoPlayer source, double seconds);
    // 0x17000003
    public void source { get; set; }
    // 0x17000004
    public void url { get; set; }
    // 0x17000005
    public T clip { get; set; }
    // 0x17000006
    public T targetTexture { get; set; }
    // 0x17000007
    public void targetCameraAlpha { get; set; }
    // 0x17000008
    public T isPrepared { get; set; }
    // 0x17000009
    public void waitForFirstFrame { get; set; }
    // 0x1700000A
    public void playOnAwake { get; set; }
    // 0x1700000B
    public ArrayType isPlaying { get; set; }
    // 0x1700000C
    public void time { get; set; }
    // 0x1700000D
    public void frame { get; set; }
    // 0x1700000E
    public ReturnType playbackSpeed { get; set; }
    // 0x1700000F
    public void isLooping { get; set; }
    // 0x17000010
    public void timeReference { get; set; }
    // 0x17000011
    public void externalReferenceTime { get; set; }
    // 0x17000012
    public FieldType audioOutputMode { get; set; }
    // 0x14000001
    public event EventHandler loopPointReached;
    // 0x14000002
    public event ErrorEventHandler errorReceived;
  }
}