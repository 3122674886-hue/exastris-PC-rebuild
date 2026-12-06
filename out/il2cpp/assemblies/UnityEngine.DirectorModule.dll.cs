// UnityEngine.DirectorModule.dll (2 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.Playables
{
  // token 0x02000002
  public class PlayableDirector : UnityEngine.Behaviour
  {
    // 0x04000001
    System.Action<UnityEngine.Playables.PlayableDirector> played;
    // 0x04000002
    System.Action<UnityEngine.Playables.PlayableDirector> paused;
    // 0x04000003
    System.Action<UnityEngine.Playables.PlayableDirector> stopped;
    // 0x06000001  slot 65535  RVA 0x04F4A5E0
    public UnityEngine.Playables.DirectorWrapMode get_extrapolationMode();
    // 0x06000002  slot 65535  RVA 0x04F4A660
    public UnityEngine.Playables.PlayableAsset get_playableAsset();
    // 0x06000003  slot 65535  RVA 0x04F4A744
    public UnityEngine.Playables.PlayableGraph get_playableGraph();
    // 0x06000004  slot 65535  RVA 0x04F4A7A0
    public void SetGenericBinding(UnityEngine.Object key, UnityEngine.Object value);
    // 0x06000005  slot 65535  RVA 0x04F4A850
    public void set_time(double value);
    // 0x06000006  slot 65535  RVA 0x04F4A8A0
    public double get_time();
    // 0x06000007  slot 65535  RVA 0x04F4A8E0
    public double get_duration();
    // 0x06000008  slot 65535  RVA 0x04F4A920
    public void Evaluate();
    // 0x06000009  slot 65535  RVA 0x04F4A960
    public void Play();
    // 0x0600000A  slot 65535  RVA 0x04F4A9A0
    public void Stop();
    // 0x0600000B  slot 65535  RVA 0x04F4A9E0
    public void Pause();
    // 0x0600000C  slot 65535  RVA 0x04F4AA20
    public void RebuildGraph();
    // 0x0600000D  slot 5  RVA 0x04F4AA60
    public virtual sealed void SetReferenceValue(UnityEngine.PropertyName id, UnityEngine.Object value);
    // 0x0600000E  slot 4  RVA 0x04F4AB14
    public virtual sealed UnityEngine.Object GetReferenceValue(UnityEngine.PropertyName id, bool idValid);
    // 0x0600000F  slot 65535  RVA 0x04F4ABC8
    public UnityEngine.Object GetGenericBinding(UnityEngine.Object key);
    // 0x06000010  slot 65535  RVA 0x04F4A620
    private UnityEngine.Playables.DirectorWrapMode GetWrapMode();
    // 0x06000011  slot 65535  RVA 0x04F4A748
    private UnityEngine.Playables.PlayableGraph GetGraphHandle();
    // 0x06000012  slot 65535  RVA 0x04F4A7F8
    private void Internal_SetGenericBinding(UnityEngine.Object key, UnityEngine.Object value);
    // 0x06000013  slot 65535  RVA 0x04F4A704
    private UnityEngine.ScriptableObject Internal_GetPlayableAsset();
    // 0x06000014  slot 65535  RVA 0x04F4AC68
    private void SendOnPlayableDirectorPlay();
    // 0x06000015  slot 65535  RVA 0x04F4ACC8
    private void SendOnPlayableDirectorPause();
    // 0x06000016  slot 65535  RVA 0x04F4AD28
    private void SendOnPlayableDirectorStop();
    // 0x06000017  slot 6  RVA 0x04F4AABC
    private virtual sealed void SetReferenceValue_Injected(UnityEngine.PropertyName id, UnityEngine.Object value);
    // 0x06000018  slot 7  RVA 0x04F4AB70
    private virtual sealed UnityEngine.Object GetReferenceValue_Injected(UnityEngine.PropertyName id, bool idValid);
    // 0x06000019  slot 65535  RVA 0x04F4AC18
    private void GetGraphHandle_Injected(UnityEngine.Playables.PlayableGraph ret);
    // 0x17000001
    public T extrapolationMode { get; set; }
    // 0x17000002
    public T playableAsset { get; set; }
    // 0x17000003
    public T playableGraph { get; set; }
    // 0x17000004
    public T time { get; set; }
    // 0x17000005
    public T duration { get; set; }
  }
}