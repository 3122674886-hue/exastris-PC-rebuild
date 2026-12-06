// UnityEngine.AudioModule.dll (24 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed enum AudioDataLoadState
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.AudioDataLoadState Unloaded;
    // 0x04000003
    UnityEngine.AudioDataLoadState Loading;
    // 0x04000004
    UnityEngine.AudioDataLoadState Loaded;
    // 0x04000005
    UnityEngine.AudioDataLoadState Failed;
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public sealed enum AudioClipLoadType
  {
    // 0x04000006
    int value__;
    // 0x04000007
    UnityEngine.AudioClipLoadType DecompressOnLoad;
    // 0x04000008
    UnityEngine.AudioClipLoadType CompressedInMemory;
    // 0x04000009
    UnityEngine.AudioClipLoadType Streaming;
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed enum AudioVelocityUpdateMode
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    UnityEngine.AudioVelocityUpdateMode Auto;
    // 0x0400000C
    UnityEngine.AudioVelocityUpdateMode Fixed;
    // 0x0400000D
    UnityEngine.AudioVelocityUpdateMode Dynamic;
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed enum FFTWindow
  {
    // 0x0400000E
    int value__;
    // 0x0400000F
    UnityEngine.FFTWindow Rectangular;
    // 0x04000010
    UnityEngine.FFTWindow Triangle;
    // 0x04000011
    UnityEngine.FFTWindow Hamming;
    // 0x04000012
    UnityEngine.FFTWindow Hanning;
    // 0x04000013
    UnityEngine.FFTWindow Blackman;
    // 0x04000014
    UnityEngine.FFTWindow BlackmanHarris;
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed enum AudioRolloffMode
  {
    // 0x04000015
    int value__;
    // 0x04000016
    UnityEngine.AudioRolloffMode Logarithmic;
    // 0x04000017
    UnityEngine.AudioRolloffMode Linear;
    // 0x04000018
    UnityEngine.AudioRolloffMode Custom;
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed enum AudioSourceCurveType
  {
    // 0x04000019
    int value__;
    // 0x0400001A
    UnityEngine.AudioSourceCurveType CustomRolloff;
    // 0x0400001B
    UnityEngine.AudioSourceCurveType SpatialBlend;
    // 0x0400001C
    UnityEngine.AudioSourceCurveType ReverbZoneMix;
    // 0x0400001D
    UnityEngine.AudioSourceCurveType Spread;
  }
}

  // token 0x02000009
  public sealed class AudioConfigurationChangeHandler : System.MulticastDelegate
  {
    // 0x06000006  slot 65535  RVA 0x04F20D68
    public void .ctor(object object, System.IntPtr method);
    // 0x06000007  slot 13  RVA 0x04F1E7C4
    public virtual void Invoke(bool deviceWasChanged);
    // 0x06000008  slot 14  RVA 0x04F20DC8
    public virtual System.IAsyncResult BeginInvoke(bool deviceWasChanged, System.AsyncCallback callback, object object);
    // 0x06000009  slot 15  RVA 0x04F20E54
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000A
  public sealed interface Mobile
  {
    // 0x04000021
    bool <muteState>k__BackingField;
    // 0x04000022
    bool _stopAudioOutputOnMute;
    // 0x04000023
    System.Action<bool> OnMuteStateChanged;
    // 0x0600000A  slot 65535  RVA 0x04F20E60
    public static bool get_muteState();
    // 0x0600000B  slot 65535  RVA 0x04F20EC4
    private static void set_muteState(bool value);
    // 0x0600000C  slot 65535  RVA 0x04F20F30
    public static bool get_stopAudioOutputOnMute();
    // 0x0600000D  slot 65535  RVA 0x04F20F94
    internal static void InvokeOnMuteStateChanged(bool mute);
    // 0x0600000E  slot 65535  RVA 0x04F2126C
    internal static bool InvokeIsStopAudioOutputOnMuteEnabled();
    // 0x0600000F  slot 65535  RVA 0x04F21238
    public static void StartAudioOutput();
    // 0x06000010  slot 65535  RVA 0x04F21204
    public static void StopAudioOutput();
    // 0x06000011  slot 65535  RVA 0x04F212C4
    private static void .cctor();
    // 0x17000001
    public T muteState { get; set; }
    // 0x17000002
    public T stopAudioOutputOnMute { get; set; }
  }

namespace UnityEngine
{
  // token 0x02000008
  public sealed class AudioSettings
  {
    // 0x0400001E
    AudioConfigurationChangeHandler OnAudioConfigurationChanged;
    // 0x0400001F
    System.Action OnAudioSystemShuttingDown;
    // 0x04000020
    System.Action OnAudioSystemStartedUp;
    // 0x06000001  slot 65535  RVA 0x04F1E760
    internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged);
    // 0x06000002  slot 65535  RVA 0x04F1E9F0
    internal static void InvokeOnAudioSystemShuttingDown();
    // 0x06000003  slot 65535  RVA 0x04F1EA50
    internal static void InvokeOnAudioSystemStartedUp();
    // 0x06000004  slot 65535  RVA 0x04F1EAB0
    internal static bool StartAudioOutput();
    // 0x06000005  slot 65535  RVA 0x04F1EAE4
    internal static bool StopAudioOutput();
  }
}

  // token 0x0200000C
  public sealed class PCMReaderCallback : System.MulticastDelegate
  {
    // 0x06000032  slot 65535  RVA 0x04F20AE0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000033  slot 13  RVA 0x04F1D334
    public virtual void Invoke(float[] data);
    // 0x06000034  slot 14  RVA 0x04F20B40
    public virtual System.IAsyncResult BeginInvoke(float[] data, System.AsyncCallback callback, object object);
    // 0x06000035  slot 15  RVA 0x04F20B64
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000D
  public sealed class PCMSetPositionCallback : System.MulticastDelegate
  {
    // 0x06000036  slot 65535  RVA 0x04F20B70
    public void .ctor(object object, System.IntPtr method);
    // 0x06000037  slot 13  RVA 0x04F1D6BC
    public virtual void Invoke(int position);
    // 0x06000038  slot 14  RVA 0x04F20BD0
    public virtual System.IAsyncResult BeginInvoke(int position, System.AsyncCallback callback, object object);
    // 0x06000039  slot 15  RVA 0x04F20C58
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x0200000B
  public sealed class AudioClip
  {
    // 0x04000024
    PCMReaderCallback m_PCMReaderCallback;
    // 0x04000025
    PCMSetPositionCallback m_PCMSetPositionCallback;
    // 0x06000012  slot 65535  RVA 0x04F1C5A4
    private void .ctor();
    // 0x06000013  slot 65535  RVA 0x04F1C60C
    private static bool GetData(UnityEngine.AudioClip clip, float[] data, int numSamples, int samplesOffset);
    // 0x06000014  slot 65535  RVA 0x04F1C674
    private static bool SetData(UnityEngine.AudioClip clip, float[] data, int numsamples, int samplesOffset);
    // 0x06000015  slot 65535  RVA 0x04F1C6DC
    private static UnityEngine.AudioClip Construct_Internal();
    // 0x06000016  slot 65535  RVA 0x04F1C710
    private string GetName();
    // 0x06000017  slot 65535  RVA 0x04F1C750
    private void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream);
    // 0x06000018  slot 65535  RVA 0x04F1C7D0
    public float get_length();
    // 0x06000019  slot 65535  RVA 0x04F1C810
    public int get_samples();
    // 0x0600001A  slot 65535  RVA 0x04F1C850
    public int get_channels();
    // 0x0600001B  slot 65535  RVA 0x04F1C890
    public int get_frequency();
    // 0x0600001C  slot 65535  RVA 0x04F1C8D0
    public bool get_isReadyToPlay();
    // 0x0600001D  slot 65535  RVA 0x04F1C910
    public UnityEngine.AudioClipLoadType get_loadType();
    // 0x0600001E  slot 65535  RVA 0x04F1C950
    public bool LoadAudioData();
    // 0x0600001F  slot 65535  RVA 0x04F1C990
    public bool UnloadAudioData();
    // 0x06000020  slot 65535  RVA 0x04F1C9D0
    public bool get_preloadAudioData();
    // 0x06000021  slot 65535  RVA 0x04F1CA10
    public bool get_ambisonic();
    // 0x06000022  slot 65535  RVA 0x04F1CA50
    public bool get_loadInBackground();
    // 0x06000023  slot 65535  RVA 0x04F1CA90
    public UnityEngine.AudioDataLoadState get_loadState();
    // 0x06000024  slot 65535  RVA 0x04F1CAD0
    public bool GetData(float[] data, int offsetSamples);
    // 0x06000025  slot 65535  RVA 0x04F1CC70
    public bool SetData(float[] data, int offsetSamples);
    // 0x06000026  slot 65535  RVA 0x04F1CEAC
    public static UnityEngine.AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream);
    // 0x06000027  slot 65535  RVA 0x04F1CECC
    public static UnityEngine.AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback);
    // 0x06000028  slot 65535  RVA 0x04F1D088
    public static UnityEngine.AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback);
    // 0x06000029  slot 65535  RVA 0x04F1CEBC
    public static UnityEngine.AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream);
    // 0x0600002A  slot 65535  RVA 0x04F1D098
    public static UnityEngine.AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback);
    // 0x0600002B  slot 65535  RVA 0x04F1CEDC
    public static UnityEngine.AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback);
    // 0x0600002C  slot 65535  RVA 0x04F1D0A4
    private void add_m_PCMReaderCallback(PCMReaderCallback value);
    // 0x0600002D  slot 65535  RVA 0x04F1D1E4
    private void remove_m_PCMReaderCallback(PCMReaderCallback value);
    // 0x0600002E  slot 65535  RVA 0x04F1D144
    private void add_m_PCMSetPositionCallback(PCMSetPositionCallback value);
    // 0x0600002F  slot 65535  RVA 0x04F1D284
    private void remove_m_PCMSetPositionCallback(PCMSetPositionCallback value);
    // 0x06000030  slot 65535  RVA 0x04F1D324
    private void InvokePCMReaderCallback_Internal(float[] data);
    // 0x06000031  slot 65535  RVA 0x04F1D6AC
    private void InvokePCMSetPositionCallback_Internal(int position);
    // 0x17000003
    public T length { get; set; }
    // 0x17000004
    public T samples { get; set; }
    // 0x17000005
    public T channels { get; set; }
    // 0x17000006
    public T frequency { get; set; }
    // 0x17000007
    public T isReadyToPlay { get; set; }
    // 0x17000008
    public T loadType { get; set; }
    // 0x17000009
    public FieldType preloadAudioData { get; set; }
    // 0x1700000A
    public ReturnType ambisonic { get; set; }
    // 0x1700000B
    public ReturnType loadInBackground { get; set; }
    // 0x1700000C
    public FieldType loadState { get; set; }
    // 0x14000001
    public event PCMReaderCallback m_PCMReaderCallback;
    // 0x14000002
    public event PCMSetPositionCallback m_PCMSetPositionCallback;
  }
}

namespace UnityEngine
{
  // token 0x0200000E
  public class AudioBehaviour : UnityEngine.Behaviour
  {
    // 0x0600003A  slot 65535  RVA 0x04F1C59C
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x0200000F
  public sealed class AudioSource : UnityEngine.AudioBehaviour
  {
    // 0x0600003B  slot 65535  RVA 0x04F1EB18
    private static float GetPitch(UnityEngine.AudioSource source);
    // 0x0600003C  slot 65535  RVA 0x04F1EB58
    private static void SetPitch(UnityEngine.AudioSource source, float pitch);
    // 0x0600003D  slot 65535  RVA 0x04F1EBA8
    private static void PlayHelper(UnityEngine.AudioSource source, ulong delay);
    // 0x0600003E  slot 65535  RVA 0x04F1EBF8
    private void Play(double delay);
    // 0x0600003F  slot 65535  RVA 0x04F1EC48
    private static void PlayOneShotHelper(UnityEngine.AudioSource source, UnityEngine.AudioClip clip, float volumeScale);
    // 0x06000040  slot 65535  RVA 0x04F1ECA8
    private void Stop(bool stopOneShots);
    // 0x06000041  slot 65535  RVA 0x04F1ECF8
    private static void SetCustomCurveHelper(UnityEngine.AudioSource source, UnityEngine.AudioSourceCurveType type, UnityEngine.AnimationCurve curve);
    // 0x06000042  slot 65535  RVA 0x04F1ED50
    private static UnityEngine.AnimationCurve GetCustomCurveHelper(UnityEngine.AudioSource source, UnityEngine.AudioSourceCurveType type);
    // 0x06000043  slot 65535  RVA 0x04F1EDA0
    private static void GetOutputDataHelper(UnityEngine.AudioSource source, float[] samples, int channel);
    // 0x06000044  slot 65535  RVA 0x04F1EDF8
    private static void GetSpectrumDataHelper(UnityEngine.AudioSource source, float[] samples, int channel, UnityEngine.FFTWindow window);
    // 0x06000045  slot 65535  RVA 0x04F1EE60
    public float get_volume();
    // 0x06000046  slot 65535  RVA 0x04F1EEA0
    public void set_volume(float value);
    // 0x06000047  slot 65535  RVA 0x04F1EEF0
    public float get_pitch();
    // 0x06000048  slot 65535  RVA 0x04F1EF30
    public void set_pitch(float value);
    // 0x06000049  slot 65535  RVA 0x04F1EF80
    public float get_time();
    // 0x0600004A  slot 65535  RVA 0x04F1EFC0
    public void set_time(float value);
    // 0x0600004B  slot 65535  RVA 0x04F1F010
    public int get_timeSamples();
    // 0x0600004C  slot 65535  RVA 0x04F1F050
    public void set_timeSamples(int value);
    // 0x0600004D  slot 65535  RVA 0x04F1F0A0
    public UnityEngine.AudioClip get_clip();
    // 0x0600004E  slot 65535  RVA 0x04F1F0E0
    public void set_clip(UnityEngine.AudioClip value);
    // 0x0600004F  slot 65535  RVA 0x04F1F130
    public UnityEngine.Audio.AudioMixerGroup get_outputAudioMixerGroup();
    // 0x06000050  slot 65535  RVA 0x04F1F170
    public void set_outputAudioMixerGroup(UnityEngine.Audio.AudioMixerGroup value);
    // 0x06000051  slot 65535  RVA 0x04F1F1C0
    public void Play();
    // 0x06000052  slot 65535  RVA 0x04F1F204
    public void Play(ulong delay);
    // 0x06000053  slot 65535  RVA 0x04F1F254
    public void PlayDelayed(float delay);
    // 0x06000054  slot 65535  RVA 0x04F1F2BC
    public void PlayScheduled(double time);
    // 0x06000055  slot 65535  RVA 0x04F1F318
    public void PlayOneShot(UnityEngine.AudioClip clip);
    // 0x06000056  slot 65535  RVA 0x04F1F320
    public void PlayOneShot(UnityEngine.AudioClip clip, float volumeScale);
    // 0x06000057  slot 65535  RVA 0x04F1F430
    public void SetScheduledStartTime(double time);
    // 0x06000058  slot 65535  RVA 0x04F1F480
    public void SetScheduledEndTime(double time);
    // 0x06000059  slot 65535  RVA 0x04F1F4D0
    public void Stop();
    // 0x0600005A  slot 65535  RVA 0x04F1F514
    public void Pause();
    // 0x0600005B  slot 65535  RVA 0x04F1F554
    public void UnPause();
    // 0x0600005C  slot 65535  RVA 0x04F1F594
    public bool get_isPlaying();
    // 0x0600005D  slot 65535  RVA 0x04F1F5D4
    public bool get_isVirtual();
    // 0x0600005E  slot 65535  RVA 0x04F1F614
    public static void PlayClipAtPoint(UnityEngine.AudioClip clip, UnityEngine.Vector3 position);
    // 0x0600005F  slot 65535  RVA 0x04F1F61C
    public static void PlayClipAtPoint(UnityEngine.AudioClip clip, UnityEngine.Vector3 position, float volume);
    // 0x06000060  slot 65535  RVA 0x04F1F900
    public bool get_loop();
    // 0x06000061  slot 65535  RVA 0x04F1F940
    public void set_loop(bool value);
    // 0x06000062  slot 65535  RVA 0x04F1F990
    public bool get_ignoreListenerVolume();
    // 0x06000063  slot 65535  RVA 0x04F1F9D0
    public void set_ignoreListenerVolume(bool value);
    // 0x06000064  slot 65535  RVA 0x04F1FA20
    public bool get_playOnAwake();
    // 0x06000065  slot 65535  RVA 0x04F1FA60
    public void set_playOnAwake(bool value);
    // 0x06000066  slot 65535  RVA 0x04F1FAB0
    public bool get_ignoreListenerPause();
    // 0x06000067  slot 65535  RVA 0x04F1FAF0
    public void set_ignoreListenerPause(bool value);
    // 0x06000068  slot 65535  RVA 0x04F1FB40
    public UnityEngine.AudioVelocityUpdateMode get_velocityUpdateMode();
    // 0x06000069  slot 65535  RVA 0x04F1FB80
    public void set_velocityUpdateMode(UnityEngine.AudioVelocityUpdateMode value);
    // 0x0600006A  slot 65535  RVA 0x04F1FBD0
    public float get_panStereo();
    // 0x0600006B  slot 65535  RVA 0x04F1FC10
    public void set_panStereo(float value);
    // 0x0600006C  slot 65535  RVA 0x04F1FC60
    public float get_spatialBlend();
    // 0x0600006D  slot 65535  RVA 0x04F1F8B0
    public void set_spatialBlend(float value);
    // 0x0600006E  slot 65535  RVA 0x04F1FCA0
    public bool get_spatialize();
    // 0x0600006F  slot 65535  RVA 0x04F1FCE0
    public void set_spatialize(bool value);
    // 0x06000070  slot 65535  RVA 0x04F1FD30
    public bool get_spatializePostEffects();
    // 0x06000071  slot 65535  RVA 0x04F1FD70
    public void set_spatializePostEffects(bool value);
    // 0x06000072  slot 65535  RVA 0x04F1FDC0
    public void SetCustomCurve(UnityEngine.AudioSourceCurveType type, UnityEngine.AnimationCurve curve);
    // 0x06000073  slot 65535  RVA 0x04F1FE18
    public UnityEngine.AnimationCurve GetCustomCurve(UnityEngine.AudioSourceCurveType type);
    // 0x06000074  slot 65535  RVA 0x04F1FE68
    public float get_reverbZoneMix();
    // 0x06000075  slot 65535  RVA 0x04F1FEA8
    public void set_reverbZoneMix(float value);
    // 0x06000076  slot 65535  RVA 0x04F1FEF8
    public bool get_bypassEffects();
    // 0x06000077  slot 65535  RVA 0x04F1FF38
    public void set_bypassEffects(bool value);
    // 0x06000078  slot 65535  RVA 0x04F1FF88
    public bool get_bypassListenerEffects();
    // 0x06000079  slot 65535  RVA 0x04F1FFC8
    public void set_bypassListenerEffects(bool value);
    // 0x0600007A  slot 65535  RVA 0x04F20018
    public bool get_bypassReverbZones();
    // 0x0600007B  slot 65535  RVA 0x04F20058
    public void set_bypassReverbZones(bool value);
    // 0x0600007C  slot 65535  RVA 0x04F200A8
    public float get_dopplerLevel();
    // 0x0600007D  slot 65535  RVA 0x04F200E8
    public void set_dopplerLevel(float value);
    // 0x0600007E  slot 65535  RVA 0x04F20138
    public float get_spread();
    // 0x0600007F  slot 65535  RVA 0x04F20178
    public void set_spread(float value);
    // 0x06000080  slot 65535  RVA 0x04F201C8
    public int get_priority();
    // 0x06000081  slot 65535  RVA 0x04F20208
    public void set_priority(int value);
    // 0x06000082  slot 65535  RVA 0x04F20258
    public bool get_mute();
    // 0x06000083  slot 65535  RVA 0x04F20298
    public void set_mute(bool value);
    // 0x06000084  slot 65535  RVA 0x04F202E8
    public float get_minDistance();
    // 0x06000085  slot 65535  RVA 0x04F20328
    public void set_minDistance(float value);
    // 0x06000086  slot 65535  RVA 0x04F20378
    public float get_maxDistance();
    // 0x06000087  slot 65535  RVA 0x04F203B8
    public void set_maxDistance(float value);
    // 0x06000088  slot 65535  RVA 0x04F20408
    public UnityEngine.AudioRolloffMode get_rolloffMode();
    // 0x06000089  slot 65535  RVA 0x04F20448
    public void set_rolloffMode(UnityEngine.AudioRolloffMode value);
    // 0x0600008A  slot 65535  RVA 0x04F20498
    public float[] GetOutputData(int numSamples, int channel);
    // 0x0600008B  slot 65535  RVA 0x04F20530
    public void GetOutputData(float[] samples, int channel);
    // 0x0600008C  slot 65535  RVA 0x04F20588
    public float[] GetSpectrumData(int numSamples, int channel, UnityEngine.FFTWindow window);
    // 0x0600008D  slot 65535  RVA 0x04F20630
    public void GetSpectrumData(float[] samples, int channel, UnityEngine.FFTWindow window);
    // 0x0600008E  slot 65535  RVA 0x04F20698
    public float get_minVolume();
    // 0x0600008F  slot 65535  RVA 0x04F20714
    public void set_minVolume(float value);
    // 0x06000090  slot 65535  RVA 0x04F20788
    public float get_maxVolume();
    // 0x06000091  slot 65535  RVA 0x04F20804
    public void set_maxVolume(float value);
    // 0x06000092  slot 65535  RVA 0x04F20878
    public float get_rolloffFactor();
    // 0x06000093  slot 65535  RVA 0x04F208F4
    public void set_rolloffFactor(float value);
    // 0x06000094  slot 65535  RVA 0x04F20968
    public bool SetSpatializerFloat(int index, float value);
    // 0x06000095  slot 65535  RVA 0x04F209C8
    public bool GetSpatializerFloat(int index, float value);
    // 0x06000096  slot 65535  RVA 0x04F20A20
    public bool GetAmbisonicDecoderFloat(int index, float value);
    // 0x06000097  slot 65535  RVA 0x04F20A78
    public bool SetAmbisonicDecoderFloat(int index, float value);
    // 0x06000098  slot 65535  RVA 0x04F20AD8
    public void .ctor();
    // 0x1700000D
    public T volume { get; set; }
    // 0x1700000E
    public TProcessor pitch { get; set; }
    // 0x1700000F
    public FieldType time { get; set; }
    // 0x17000010
    public ReturnType timeSamples { get; set; }
    // 0x17000011
    public FieldType clip { get; set; }
    // 0x17000012
    public FieldType outputAudioMixerGroup { get; set; }
    // 0x17000013
    public U isPlaying { get; set; }
    // 0x17000014
    public T isVirtual { get; set; }
    // 0x17000015
    public T loop { get; set; }
    // 0x17000016
    public T ignoreListenerVolume { get; set; }
    // 0x17000017
    public T playOnAwake { get; set; }
    // 0x17000018
    public T ignoreListenerPause { get; set; }
    // 0x17000019
    public T velocityUpdateMode { get; set; }
    // 0x1700001A
    public T panStereo { get; set; }
    // 0x1700001B
    public T spatialBlend { get; set; }
    // 0x1700001C
    public T spatialize { get; set; }
    // 0x1700001D
    public T spatializePostEffects { get; set; }
    // 0x1700001E
    public T reverbZoneMix { get; set; }
    // 0x1700001F
    public T bypassEffects { get; set; }
    // 0x17000020
    public T bypassListenerEffects { get; set; }
    // 0x17000021
    public T bypassReverbZones { get; set; }
    // 0x17000022
    public T dopplerLevel { get; set; }
    // 0x17000023
    public T spread { get; set; }
    // 0x17000024
    public T priority { get; set; }
    // 0x17000025
    public T mute { get; set; }
    // 0x17000026
    public T minDistance { get; set; }
    // 0x17000027
    public T maxDistance { get; set; }
    // 0x17000028
    public T rolloffMode { get; set; }
    // 0x17000029
    public T minVolume { get; set; }
    // 0x1700002A
    public T maxVolume { get; set; }
    // 0x1700002B
    public T rolloffFactor { get; set; }
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000010
  public sealed struct AudioClipPlayable
  {
    // 0x04000026
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x06000099  slot 4  RVA 0x04F1D8E8
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x0600009A  slot 5  RVA 0x04F1D8F4
    public virtual sealed bool Equals(UnityEngine.Audio.AudioClipPlayable other);
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000011
  public sealed enum AudioMixerUpdateMode
  {
    // 0x04000027
    int value__;
    // 0x04000028
    UnityEngine.Audio.AudioMixerUpdateMode Normal;
    // 0x04000029
    UnityEngine.Audio.AudioMixerUpdateMode UnscaledTime;
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000012
  public class AudioMixer
  {
    // 0x0600009B  slot 65535  RVA 0x04F1D978
    internal void .ctor();
    // 0x0600009C  slot 65535  RVA 0x04F1D9DC
    public UnityEngine.Audio.AudioMixerGroup get_outputAudioMixerGroup();
    // 0x0600009D  slot 65535  RVA 0x04F1DA1C
    public void set_outputAudioMixerGroup(UnityEngine.Audio.AudioMixerGroup value);
    // 0x0600009E  slot 65535  RVA 0x04F1DA6C
    public UnityEngine.Audio.AudioMixerSnapshot FindSnapshot(string name);
    // 0x0600009F  slot 65535  RVA 0x04F1DABC
    public UnityEngine.Audio.AudioMixerGroup[] FindMatchingGroups(string subPath);
    // 0x060000A0  slot 65535  RVA 0x04F1DB0C
    internal void TransitionToSnapshot(UnityEngine.Audio.AudioMixerSnapshot snapshot, float timeToReach);
    // 0x060000A1  slot 65535  RVA 0x04F1DE28
    private void TransitionToSnapshotInternal(UnityEngine.Audio.AudioMixerSnapshot snapshot, float timeToReach);
    // 0x060000A2  slot 65535  RVA 0x04F1DE88
    public void TransitionToSnapshots(UnityEngine.Audio.AudioMixerSnapshot[] snapshots, float[] weights, float timeToReach);
    // 0x060000A3  slot 65535  RVA 0x04F1DEF0
    public UnityEngine.Audio.AudioMixerUpdateMode get_updateMode();
    // 0x060000A4  slot 65535  RVA 0x04F1DF30
    public void set_updateMode(UnityEngine.Audio.AudioMixerUpdateMode value);
    // 0x060000A5  slot 65535  RVA 0x04F1DF80
    public bool SetFloat(string name, float value);
    // 0x060000A6  slot 65535  RVA 0x04F1DFE0
    public bool ClearFloat(string name);
    // 0x060000A7  slot 65535  RVA 0x04F1E030
    public bool GetFloat(string name, float value);
    // 0x1700002C
    public T outputAudioMixerGroup { get; set; }
    // 0x1700002D
    public T updateMode { get; set; }
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000013
  public class AudioMixerGroup
  {
    // 0x060000A8  slot 65535  RVA 0x04F1E088
    internal void .ctor();
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000014
  public sealed struct AudioMixerPlayable
  {
    // 0x0400002A
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x060000A9  slot 4  RVA 0x04F1E0EC
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060000AA  slot 5  RVA 0x04F1E0F8
    public virtual sealed bool Equals(UnityEngine.Audio.AudioMixerPlayable other);
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000015
  public class AudioMixerSnapshot
  {
    // 0x060000AB  slot 65535  RVA 0x04F1E17C
    internal void .ctor();
    // 0x060000AC  slot 65535  RVA 0x04F1DDE8
    public UnityEngine.Audio.AudioMixer get_audioMixer();
    // 0x1700002E
    public T audioMixer { get; set; }
  }
}

namespace UnityEngine.Audio
{
  // token 0x02000016
  public sealed struct AudioPlayableOutput
  {
    // 0x0400002B
    UnityEngine.Playables.PlayableOutputHandle m_Handle;
    // 0x060000AD  slot 65535  RVA 0x04F1E1E0
    internal void .ctor(UnityEngine.Playables.PlayableOutputHandle handle);
    // 0x060000AE  slot 4  RVA 0x04F1E2A0
    public virtual sealed UnityEngine.Playables.PlayableOutputHandle GetHandle();
    // 0x060000AF  slot 65535  RVA 0x04F1E2AC
    public static UnityEngine.Audio.AudioPlayableOutput op_Explicit(UnityEngine.Playables.PlayableOutput output);
    // 0x060000B0  slot 65535  RVA 0x04F1E2F4
    public void SetEvaluateOnSeek(bool value);
    // 0x060000B1  slot 65535  RVA 0x04F1E344
    private static void InternalSetEvaluateOnSeek(UnityEngine.Playables.PlayableOutputHandle output, bool value);
  }
}

  // token 0x02000018
  public sealed class SampleFramesHandler : System.MulticastDelegate
  {
    // 0x060000B4  slot 65535  RVA 0x04F20C64
    public void .ctor(object object, System.IntPtr method);
    // 0x060000B5  slot 13  RVA 0x04F1E3B0
    public virtual void Invoke(UnityEngine.Experimental.Audio.AudioSampleProvider provider, uint sampleFrameCount);
    // 0x060000B6  slot 14  RVA 0x04F20CC4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Experimental.Audio.AudioSampleProvider provider, uint sampleFrameCount, System.AsyncCallback callback, object object);
    // 0x060000B7  slot 15  RVA 0x04F20D5C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.Experimental.Audio
{
  // token 0x02000017
  public class AudioSampleProvider
  {
    // 0x0400002C
    SampleFramesHandler sampleFramesAvailable;
    // 0x0400002D
    SampleFramesHandler sampleFramesOverflow;
    // 0x060000B2  slot 65535  RVA 0x04F1E394
    private void InvokeSampleFramesAvailable(int sampleFrameCount);
    // 0x060000B3  slot 65535  RVA 0x04F1E744
    private void InvokeSampleFramesOverflow(int droppedSampleFrameCount);
  }
}