// Unity.RenderPipeline.Universal.ShaderLibrary.dll (4 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  public sealed struct LightData
  {
    // 0x04000001
    UnityEngine.Vector4 position;
    // 0x04000002
    UnityEngine.Vector4 color;
    // 0x04000003
    UnityEngine.Vector4 attenuation;
    // 0x04000004
    UnityEngine.Vector4 spotDirection;
    // 0x04000005
    UnityEngine.Vector4 occlusionProbeChannels;
  }

  // token 0x02000004
  public sealed struct ShadowData
  {
    // 0x04000006
    UnityEngine.Matrix4x4 worldToShadowMatrix;
    // 0x04000007
    UnityEngine.Vector4 shadowParams;
  }

namespace UnityEngine.Rendering.Universal
{
  // token 0x02000002
  public sealed interface ShaderInput
  {
  }
}