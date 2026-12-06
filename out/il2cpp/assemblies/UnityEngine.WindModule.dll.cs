// UnityEngine.WindModule.dll (3 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed enum WindZoneMode
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.WindZoneMode Directional;
    // 0x04000003
    UnityEngine.WindZoneMode Spherical;
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public class WindZone : UnityEngine.Component
  {
    // 0x06000001  slot 65535  RVA 0x04F4C604
    public UnityEngine.WindZoneMode get_mode();
    // 0x06000002  slot 65535  RVA 0x04F4C644
    public float get_windMain();
    // 0x06000003  slot 65535  RVA 0x04F4C684
    public void set_windMain(float value);
    // 0x06000004  slot 65535  RVA 0x04F4C6D4
    public float get_windTurbulence();
    // 0x06000005  slot 65535  RVA 0x04F4C714
    public void set_windTurbulence(float value);
    // 0x06000006  slot 65535  RVA 0x04F4C764
    public float get_windPulseFrequency();
    // 0x06000007  slot 65535  RVA 0x04F4C7A4
    public void set_windPulseFrequency(float value);
    // 0x17000001
    public T mode { get; set; }
    // 0x17000002
    public T windMain { get; set; }
    // 0x17000003
    public T windTurbulence { get; set; }
    // 0x17000004
    public T windPulseFrequency { get; set; }
  }
}