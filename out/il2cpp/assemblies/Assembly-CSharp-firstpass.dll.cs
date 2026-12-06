// Assembly-CSharp-firstpass.dll (106 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class LightControlBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000001
    UnityEngine.Color color;
    // 0x04000002
    float intensity;
    // 0x04000003
    float bounceIntensity;
    // 0x04000004
    float range;
    // 0x06000001  slot 65535  RVA 0x03F3CBF8
    public void .ctor();
  }

  // token 0x02000003
  public class LightControlClip : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000005
    LightControlBehaviour template;
    // 0x06000002  slot 9  RVA 0x03F3CC3C
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000003  slot 6  RVA 0x03F3CC44
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000004  slot 65535  RVA 0x03F3CCF8
    public void .ctor();
    // 0x17000001
    public T clipCaps { get; set; }
  }

  // token 0x02000004
  public class LightControlMixerBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000006
    UnityEngine.Color m_DefaultColor;
    // 0x04000007
    float m_DefaultIntensity;
    // 0x04000008
    float m_DefaultBounceIntensity;
    // 0x04000009
    float m_DefaultRange;
    // 0x0400000A
    UnityEngine.Light m_TrackBinding;
    // 0x0400000B
    bool m_FirstFrameHappened;
    // 0x06000005  slot 20  RVA 0x03F3CD58
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000006  slot 16  RVA 0x03F3D150
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06000007  slot 65535  RVA 0x03F3D228
    public void .ctor();
  }

  // token 0x02000005
  public class LightControlTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000008  slot 23  RVA 0x03F3D230
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000009  slot 28  RVA 0x03F3D2DC
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x0600000A  slot 65535  RVA 0x03F3D2E4
    public void .ctor();
  }

  // token 0x02000006
  public class NavMeshAgentControlBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400000C
    UnityEngine.Transform destination;
    // 0x0400000D
    bool destinationSet;
    // 0x0600000B  slot 15  RVA 0x03F3E0F8
    public virtual void OnPlayableCreate(UnityEngine.Playables.Playable playable);
    // 0x0600000C  slot 65535  RVA 0x03F3E100
    public void .ctor();
  }

  // token 0x02000007
  public class NavMeshAgentControlClip : UnityEngine.Playables.PlayableAsset
  {
    // 0x0400000E
    UnityEngine.ExposedReference<UnityEngine.Transform> destination;
    // 0x0400000F
    NavMeshAgentControlBehaviour template;
    // 0x0600000D  slot 9  RVA 0x03F3E108
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x0600000E  slot 6  RVA 0x03F3E110
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x0600000F  slot 65535  RVA 0x03F3E248
    public void .ctor();
    // 0x17000002
    public T clipCaps { get; set; }
  }

  // token 0x02000008
  public class NavMeshAgentControlMixerBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x06000010  slot 20  RVA 0x03F3E2AC
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000011  slot 65535  RVA 0x03F3E52C
    public void .ctor();
  }

  // token 0x02000009
  public class NavMeshAgentControlTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000012  slot 23  RVA 0x03F3E534
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000013  slot 65535  RVA 0x03F3E5E0
    public void .ctor();
  }

  // token 0x0200000A
  public class ScreenFaderBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000010
    UnityEngine.Color color;
    // 0x06000014  slot 65535  RVA 0x0482C17C
    public void .ctor();
  }

  // token 0x0200000B
  public class ScreenFaderClip : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000011
    ScreenFaderBehaviour template;
    // 0x06000015  slot 9  RVA 0x0482C1B0
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000016  slot 6  RVA 0x0482C1B8
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000017  slot 65535  RVA 0x0482C26C
    public void .ctor();
    // 0x17000003
    public T clipCaps { get; set; }
  }

  // token 0x0200000C
  public class ScreenFaderMixerBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000012
    UnityEngine.Color m_DefaultColor;
    // 0x04000013
    UnityEngine.UI.Image m_TrackBinding;
    // 0x04000014
    bool m_FirstFrameHappened;
    // 0x06000018  slot 20  RVA 0x0482C2CC
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000019  slot 16  RVA 0x0482C610
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x0600001A  slot 65535  RVA 0x0482C6B4
    public void .ctor();
  }

  // token 0x0200000D
  public class ScreenFaderTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x0600001B  slot 23  RVA 0x0482C6BC
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x0600001C  slot 28  RVA 0x0482C768
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x0600001D  slot 65535  RVA 0x0482C770
    public void .ctor();
  }

  // token 0x0200000E
  public class TextSwitcherBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000015
    UnityEngine.Color color;
    // 0x04000016
    int fontSize;
    // 0x04000017
    string text;
    // 0x0600001E  slot 65535  RVA 0x04833134
    public void .ctor();
  }

  // token 0x0200000F
  public class TextSwitcherClip : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000018
    TextSwitcherBehaviour template;
    // 0x0600001F  slot 9  RVA 0x04833170
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000020  slot 6  RVA 0x04833178
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000021  slot 65535  RVA 0x0483322C
    public void .ctor();
    // 0x17000004
    public T clipCaps { get; set; }
  }

  // token 0x02000010
  public class TextSwitcherMixerBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000019
    UnityEngine.Color m_DefaultColor;
    // 0x0400001A
    int m_DefaultFontSize;
    // 0x0400001B
    string m_DefaultText;
    // 0x0400001C
    UnityEngine.UI.Text m_TrackBinding;
    // 0x0400001D
    bool m_FirstFrameHappened;
    // 0x06000022  slot 20  RVA 0x0483328C
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000023  slot 16  RVA 0x048336D0
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06000024  slot 65535  RVA 0x048337A4
    public void .ctor();
  }

  // token 0x02000011
  public class TextSwitcherTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000025  slot 23  RVA 0x048337AC
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000026  slot 28  RVA 0x04833858
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x06000027  slot 65535  RVA 0x04833860
    public void .ctor();
  }

  // token 0x02000012
  public class TimeDilationBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400001E
    float timeScale;
    // 0x06000028  slot 65535  RVA 0x048338C4
    public void .ctor();
  }

  // token 0x02000013
  public class TimeDilationClip : UnityEngine.Playables.PlayableAsset
  {
    // 0x0400001F
    TimeDilationBehaviour template;
    // 0x06000029  slot 9  RVA 0x048338D4
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x0600002A  slot 6  RVA 0x048338DC
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x0600002B  slot 65535  RVA 0x04833990
    public void .ctor();
    // 0x17000005
    public T clipCaps { get; set; }
  }

  // token 0x02000014
  public class TimeDilationMixerBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000020
    float defaultTimeScale;
    // 0x0600002C  slot 20  RVA 0x048339FC
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x0600002D  slot 18  RVA 0x04833C00
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600002E  slot 14  RVA 0x04833C0C
    public virtual void OnGraphStop(UnityEngine.Playables.Playable playable);
    // 0x0600002F  slot 16  RVA 0x04833C18
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06000030  slot 65535  RVA 0x04833C24
    public void .ctor();
  }

  // token 0x02000015
  public class TimeDilationTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000031  slot 23  RVA 0x04833C34
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000032  slot 65535  RVA 0x04833CE0
    public void .ctor();
  }

  // token 0x02000017
  public sealed enum TweenType
  {
    // 0x0400002D
    int value__;
    // 0x0400002E
    TweenType Linear;
    // 0x0400002F
    TweenType Deceleration;
    // 0x04000030
    TweenType Harmonic;
    // 0x04000031
    TweenType Custom;
  }

  // token 0x02000016
  public class TransformTweenBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000021
    UnityEngine.Transform startLocation;
    // 0x04000022
    UnityEngine.Transform endLocation;
    // 0x04000023
    bool tweenPosition;
    // 0x04000024
    bool tweenRotation;
    // 0x04000025
    TweenType tweenType;
    // 0x04000026
    UnityEngine.AnimationCurve customCurve;
    // 0x04000027
    UnityEngine.Vector3 startingPosition;
    // 0x04000028
    UnityEngine.Quaternion startingRotation;
    // 0x04000029
    UnityEngine.AnimationCurve m_LinearCurve;
    // 0x0400002A
    UnityEngine.AnimationCurve m_DecelerationCurve;
    // 0x0400002B
    UnityEngine.AnimationCurve m_HarmonicCurve;
    // 0x0400002C
    float k_RightAngleInRads;
    // 0x06000033  slot 19  RVA 0x04833D44
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000034  slot 65535  RVA 0x04833DE8
    public float EvaluateCurrentCurve(float time);
    // 0x06000035  slot 65535  RVA 0x04833EE8
    private bool IsCustomCurveNormalised();
    // 0x06000036  slot 65535  RVA 0x04834064
    public void .ctor();
  }

  // token 0x02000018
  public class TransformTweenClip : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000032
    TransformTweenBehaviour template;
    // 0x04000033
    UnityEngine.ExposedReference<UnityEngine.Transform> startLocation;
    // 0x04000034
    UnityEngine.ExposedReference<UnityEngine.Transform> endLocation;
    // 0x06000037  slot 9  RVA 0x0483423C
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000038  slot 6  RVA 0x04834244
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000039  slot 65535  RVA 0x048343A0
    public void .ctor();
    // 0x17000006
    public T clipCaps { get; set; }
  }

  // token 0x02000019
  public class TransformTweenMixerBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000035
    bool m_FirstFrameHappened;
    // 0x0600003A  slot 20  RVA 0x04834400
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x0600003B  slot 16  RVA 0x04834AF0
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x0600003C  slot 65535  RVA 0x04834ADC
    private static UnityEngine.Quaternion AddQuaternions(UnityEngine.Quaternion first, UnityEngine.Quaternion second);
    // 0x0600003D  slot 65535  RVA 0x04834AC8
    private static UnityEngine.Quaternion ScaleQuaternion(UnityEngine.Quaternion rotation, float multiplier);
    // 0x0600003E  slot 65535  RVA 0x04834AF8
    private static float QuaternionMagnitude(UnityEngine.Quaternion rotation);
    // 0x0600003F  slot 65535  RVA 0x048349C4
    private static UnityEngine.Quaternion NormalizeQuaternion(UnityEngine.Quaternion rotation);
    // 0x06000040  slot 65535  RVA 0x04834B38
    public void .ctor();
  }

  // token 0x0200001A
  public class TransformTweenTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000041  slot 23  RVA 0x04834B40
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000042  slot 28  RVA 0x04834BEC
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x06000043  slot 65535  RVA 0x04834BF4
    public void .ctor();
  }

  // token 0x0200001B
  public class E3DMeshPainter : UnityEngine.MonoBehaviour
  {
    // 0x06000044  slot 65535  RVA 0x03F3A61C
    public void .ctor();
  }

  // token 0x0200001C
  public class MeshPainterStringUtility
  {
    // 0x04000036
    string meshPaintShader_1;
    // 0x04000037
    string meshPaintShader_2;
    // 0x04000038
    string meshPaintShader_3;
    // 0x04000039
    string meshPaintShader_4;
    // 0x0400003A
    string meshPaintShader_5;
    // 0x0400003B
    string meshPaintShader_9;
    // 0x0400003C
    string meshPaintShader_6;
    // 0x0400003D
    string meshPaintShader_6_1;
    // 0x0400003E
    string meshPaintShader_7;
    // 0x0400003F
    string meshPaintShader_8;
    // 0x04000040
    string meshPaintShader_10;
    // 0x04000041
    string meshPaintShader_11;
    // 0x04000042
    string meshPaintShader_12;
    // 0x04000043
    string meshPaintEditorFolder;
    // 0x04000044
    string contolTexFolder;
    // 0x04000045
    string shaderNameDatas;
    // 0x04000046
    string idleShaderNameDatas;
    // 0x04000047
    string fileExr;
    // 0x04000048
    string tex_1;
    // 0x04000049
    string tex_2;
    // 0x0400004A
    string tex_3;
    // 0x0400004B
    string tex_4;
    // 0x0400004C
    string rayCastLayer;
    // 0x0400004D
    string shaderControlTexName;
    // 0x06000045  slot 65535  RVA 0x03F3D48C
    private static string[] GetDirectories(string dir, string regexPattern, bool recurse, bool throwEx);
    // 0x06000046  slot 65535  RVA 0x03F3D8AC
    public static bool Exists(string str);
    // 0x06000047  slot 65535  RVA 0x03F3D94C
    public static string FindPath(string root, string condition);
    // 0x06000048  slot 65535  RVA 0x03F3DAD8
    public static string RelativePath(string path);
    // 0x06000049  slot 65535  RVA 0x03F3DB20
    public void .ctor();
    // 0x0600004A  slot 65535  RVA 0x03F3DB28
    private static void .cctor();
  }

  // token 0x0200001D
  public class MeshShaderType : UnityEngine.ScriptableObject
  {
    // 0x0400004E
    System.Collections.Generic.List<string> layers;
    // 0x0400004F
    System.Collections.Generic.List<CustomData> shaders;
    // 0x0600004B  slot 65535  RVA 0x03F3DE58
    public System.Collections.Generic.List<string> UpdateLayers(System.Collections.Generic.List<string> list);
    // 0x0600004C  slot 65535  RVA 0x03F3DF4C
    public System.Collections.Generic.List<CustomData> UpdateShaders(System.Collections.Generic.List<CustomData> list);
    // 0x0600004D  slot 65535  RVA 0x03F3E040
    public void .ctor();
  }

  // token 0x0200001E
  public class CustomData
  {
    // 0x04000050
    string shaderName;
    // 0x0600004E  slot 65535  RVA 0x03F3A580
    public void .ctor();
  }

namespace RVO
{
  // token 0x0200001F
  internal class Agent
  {
    // 0x04000051
    System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<float, RVO.Agent>> agentNeighbors_;
    // 0x04000052
    System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<float, RVO.Obstacle>> obstacleNeighbors_;
    // 0x04000053
    System.Collections.Generic.IList<RVO.Line> orcaLines_;
    // 0x04000054
    UnityEngine.Vector2 position_;
    // 0x04000055
    float agentHeight_;
    // 0x04000056
    float curHeight_;
    // 0x04000057
    UnityEngine.Vector2 prefVelocity_;
    // 0x04000058
    UnityEngine.Vector2 velocity_;
    // 0x04000059
    float tanHeight;
    // 0x0400005A
    int id_;
    // 0x0400005B
    int maxNeighbors_;
    // 0x0400005C
    float maxSpeed_;
    // 0x0400005D
    float neighborDist_;
    // 0x0400005E
    float radius_;
    // 0x0400005F
    float timeHorizon_;
    // 0x04000060
    float timeHorizonObst_;
    // 0x04000061
    bool isKinematic_;
    // 0x04000062
    bool isSleep_;
    // 0x04000063
    UnityEngine.Vector2 newVelocity_;
    // 0x04000064
    bool needDelete_;
    // 0x0600004F  slot 65535  RVA 0x03F2CEF0
    internal void computeNeighbors();
    // 0x06000050  slot 65535  RVA 0x03F2D18C
    internal void computeNewVelocity();
    // 0x06000051  slot 65535  RVA 0x03F2F5C8
    internal void insertAgentNeighbor(RVO.Agent agent, float rangeSq);
    // 0x06000052  slot 65535  RVA 0x03F2FBA4
    internal void insertObstacleNeighbor(RVO.Obstacle obstacle, float rangeSq);
    // 0x06000053  slot 65535  RVA 0x03F30058
    internal void update();
    // 0x06000054  slot 65535  RVA 0x03F301AC
    private bool linearProgram1(System.Collections.Generic.IList<RVO.Line> lines, int lineNo, float radius, UnityEngine.Vector2 optVelocity, bool directionOpt, UnityEngine.Vector2 result);
    // 0x06000055  slot 65535  RVA 0x03F2E68C
    private int linearProgram2(System.Collections.Generic.IList<RVO.Line> lines, float radius, UnityEngine.Vector2 optVelocity, bool directionOpt, UnityEngine.Vector2 result);
    // 0x06000056  slot 65535  RVA 0x03F2E9A0
    private void linearProgram3(System.Collections.Generic.IList<RVO.Line> lines, int numObstLines, int beginLine, float radius, UnityEngine.Vector2 result);
    // 0x06000057  slot 65535  RVA 0x03F30BF4
    public void .ctor();
  }
}

  // token 0x02000021
  private sealed struct AgentTreeNode
  {
    // 0x04000069
    int begin_;
    // 0x0400006A
    int end_;
    // 0x0400006B
    int left_;
    // 0x0400006C
    int right_;
    // 0x0400006D
    float maxX_;
    // 0x0400006E
    float maxY_;
    // 0x0400006F
    float minX_;
    // 0x04000070
    float minY_;
  }

  // token 0x02000022
  private sealed struct FloatPair
  {
    // 0x04000071
    float a_;
    // 0x04000072
    float b_;
    // 0x06000063  slot 65535  RVA 0x0483B984
    internal void .ctor(float a, float b);
    // 0x06000064  slot 65535  RVA 0x0483B98C
    public static bool op_LessThan(FloatPair pair1, FloatPair pair2);
    // 0x06000065  slot 65535  RVA 0x0483B9B4
    public static bool op_LessThanOrEqual(FloatPair pair1, FloatPair pair2);
    // 0x06000066  slot 65535  RVA 0x0483B9F8
    public static bool op_GreaterThan(FloatPair pair1, FloatPair pair2);
    // 0x06000067  slot 65535  RVA 0x0483BA3C
    public static bool op_GreaterThanOrEqual(FloatPair pair1, FloatPair pair2);
  }

  // token 0x02000023
  private class ObstacleTreeNode
  {
    // 0x04000073
    RVO.Obstacle obstacle_;
    // 0x04000074
    ObstacleTreeNode left_;
    // 0x04000075
    ObstacleTreeNode right_;
    // 0x06000068  slot 65535  RVA 0x0483BA64
    public void .ctor();
  }

namespace RVO
{
  // token 0x02000020
  internal class KdTree
  {
    // 0x04000065
    int MAX_LEAF_SIZE;
    // 0x04000066
    RVO.Agent[] agents_;
    // 0x04000067
    AgentTreeNode[] agentTree_;
    // 0x04000068
    ObstacleTreeNode obstacleTree_;
    // 0x06000058  slot 65535  RVA 0x03F3A884
    internal void buildAgentTree();
    // 0x06000059  slot 65535  RVA 0x03F3B190
    internal void buildObstacleTree();
    // 0x0600005A  slot 65535  RVA 0x03F2D184
    internal void computeAgentNeighbors(RVO.Agent agent, float rangeSq);
    // 0x0600005B  slot 65535  RVA 0x03F2D17C
    internal void computeObstacleNeighbors(RVO.Agent agent, float rangeSq);
    // 0x0600005C  slot 65535  RVA 0x03F3C984
    internal bool queryVisibility(UnityEngine.Vector2 q1, UnityEngine.Vector2 q2, float radius);
    // 0x0600005D  slot 65535  RVA 0x03F3ACB0
    private void buildAgentTreeRecursive(int begin, int end, int node);
    // 0x0600005E  slot 65535  RVA 0x03F3B570
    private ObstacleTreeNode buildObstacleTreeRecursive(System.Collections.Generic.IList<RVO.Obstacle> obstacles);
    // 0x0600005F  slot 65535  RVA 0x03F3C480
    private void queryAgentTreeRecursive(RVO.Agent agent, float rangeSq, int node);
    // 0x06000060  slot 65535  RVA 0x03F3C888
    private void queryObstacleTreeRecursive(RVO.Agent agent, float rangeSq, ObstacleTreeNode node);
    // 0x06000061  slot 65535  RVA 0x03F3C98C
    private bool queryVisibilityRecursive(UnityEngine.Vector2 q1, UnityEngine.Vector2 q2, float radius, ObstacleTreeNode node);
    // 0x06000062  slot 65535  RVA 0x03F3CBF0
    public void .ctor();
  }
}

namespace RVO
{
  // token 0x02000024
  public sealed struct Line
  {
    // 0x04000076
    UnityEngine.Vector2 direction;
    // 0x04000077
    UnityEngine.Vector2 point;
  }
}

namespace RVO
{
  // token 0x02000025
  internal class Obstacle
  {
    // 0x04000078
    RVO.Obstacle next_;
    // 0x04000079
    RVO.Obstacle previous_;
    // 0x0400007A
    UnityEngine.Vector2 direction_;
    // 0x0400007B
    UnityEngine.Vector2 point_;
    // 0x0400007C
    float curHeight_;
    // 0x0400007D
    float ObsHeight_;
    // 0x0400007E
    int id_;
    // 0x0400007F
    bool convex_;
    // 0x06000069  slot 65535  RVA 0x03F3CBE8
    public void .ctor();
  }
}

namespace RVO
{
  // token 0x02000026
  public sealed struct RVOMath
  {
    // 0x04000080
    float RVO_EPSILON;
    // 0x0600006A  slot 65535  RVA 0x03F2E668
    public static float abs(UnityEngine.Vector2 vector);
    // 0x0600006B  slot 65535  RVA 0x03F2E5F4
    public static float absSq(UnityEngine.Vector2 vector);
    // 0x0600006C  slot 65535  RVA 0x03F2E604
    public static UnityEngine.Vector2 normalize(UnityEngine.Vector2 vector);
    // 0x0600006D  slot 65535  RVA 0x03F2E5E4
    internal static float det(UnityEngine.Vector2 vector1, UnityEngine.Vector2 vector2);
    // 0x0600006E  slot 65535  RVA 0x03F2FFD8
    internal static float distSqPointLineSegment(UnityEngine.Vector2 vector1, UnityEngine.Vector2 vector2, UnityEngine.Vector2 vector3);
    // 0x0600006F  slot 65535  RVA 0x03F30BEC
    internal static float fabs(float scalar);
    // 0x06000070  slot 65535  RVA 0x03F3CBC8
    internal static float leftOf(UnityEngine.Vector2 a, UnityEngine.Vector2 b, UnityEngine.Vector2 c);
    // 0x06000071  slot 65535  RVA 0x03F2D174
    internal static float sqr(float scalar);
    // 0x06000072  slot 65535  RVA 0x03F2E650
    internal static float sqrt(float scalar);
  }
}

  // token 0x02000028
  private class Worker
  {
    // 0x04000092
    System.Threading.ManualResetEvent doneEvent_;
    // 0x04000093
    int end_;
    // 0x04000094
    int start_;
    // 0x060000AB  slot 65535  RVA 0x04830078
    internal void .ctor(int start, int end, System.Threading.ManualResetEvent doneEvent);
    // 0x060000AC  slot 65535  RVA 0x048300B8
    internal void config(int start, int end);
    // 0x060000AD  slot 65535  RVA 0x0483BE34
    internal void step(object obj);
    // 0x060000AE  slot 65535  RVA 0x0483C058
    internal void update(object obj);
  }

namespace RVO
{
  // token 0x02000027
  public class Simulator
  {
    // 0x04000081
    System.Collections.Generic.IDictionary<int, int> agentNo2indexDict_;
    // 0x04000082
    System.Collections.Generic.IDictionary<int, int> index2agentNoDict_;
    // 0x04000083
    System.Collections.Generic.IList<RVO.Agent> agents_;
    // 0x04000084
    System.Collections.Generic.IList<RVO.Obstacle> obstacles_;
    // 0x04000085
    RVO.KdTree kdTree_;
    // 0x04000086
    float timeStep_;
    // 0x04000087
    float minTimeStep_;
    // 0x04000088
    float remaingingTimeStep_;
    // 0x04000089
    RVO.Simulator instance_;
    // 0x0400008A
    RVO.Agent defaultAgent_;
    // 0x0400008B
    System.Threading.ManualResetEvent[] doneEvents_;
    // 0x0400008C
    Worker[] workers_;
    // 0x0400008D
    int numWorkers_;
    // 0x0400008E
    int workerAgentCount_;
    // 0x0400008F
    bool obstacleIsDirty;
    // 0x04000090
    bool HasDoSteped;
    // 0x04000091
    int s_totalID;
    // 0x06000073  slot 65535  RVA 0x0482DE3C
    public static RVO.Simulator get_Instance();
    // 0x06000074  slot 65535  RVA 0x0482DEA0
    public static void ClearWorker();
    // 0x06000075  slot 65535  RVA 0x0482DF10
    public void delAgent(int agentNo);
    // 0x06000076  slot 65535  RVA 0x0482E060
    private void updateDeleteAgent();
    // 0x06000077  slot 65535  RVA 0x0482E5A0
    public int addAgent(UnityEngine.Vector3 position);
    // 0x06000078  slot 65535  RVA 0x0482E250
    private void onDelAgent();
    // 0x06000079  slot 65535  RVA 0x0482E788
    private void onAddAgent();
    // 0x0600007A  slot 65535  RVA 0x0482EA4C
    public int addAgentUnsafe();
    // 0x0600007B  slot 65535  RVA 0x0482EB90
    public int addAgent(UnityEngine.Vector3 position, float agentHeight, float neighborDist, int maxNeighbors, float timeHorizon, float timeHorizonObst, float radius, float maxSpeed, UnityEngine.Vector2 velocity, bool isKinematic, bool isSleep);
    // 0x0600007C  slot 65535  RVA 0x0482ED5C
    public int addObstacle(System.Collections.Generic.IList<UnityEngine.Vector3> vertices3, float height);
    // 0x0600007D  slot 65535  RVA 0x0482F5D4
    public void removeObstacle(int obstacleNo);
    // 0x0600007E  slot 65535  RVA 0x0482F900
    public void Clear();
    // 0x0600007F  slot 65535  RVA 0x0482FAAC
    public void Update(float deltaTime);
    // 0x06000080  slot 65535  RVA 0x0482FAD0
    public void doStep();
    // 0x06000081  slot 65535  RVA 0x048300C0
    public int getAgentAgentNeighbor(int agentNo, int neighborNo);
    // 0x06000082  slot 65535  RVA 0x048302A0
    public int getAgentMaxNeighbors(int agentNo);
    // 0x06000083  slot 65535  RVA 0x048303EC
    public float getAgentMaxSpeed(int agentNo);
    // 0x06000084  slot 65535  RVA 0x04830538
    public float getAgentNeighborDist(int agentNo);
    // 0x06000085  slot 65535  RVA 0x04830684
    public int getAgentNumAgentNeighbors(int agentNo);
    // 0x06000086  slot 65535  RVA 0x04830844
    public int getAgentNumObstacleNeighbors(int agentNo);
    // 0x06000087  slot 65535  RVA 0x04830A04
    public int getAgentObstacleNeighbor(int agentNo, int neighborNo);
    // 0x06000088  slot 65535  RVA 0x04830BE4
    public System.Collections.Generic.IList<RVO.Line> getAgentOrcaLines(int agentNo);
    // 0x06000089  slot 65535  RVA 0x04830D30
    public UnityEngine.Vector3 getAgentPosition(int agentNo);
    // 0x0600008A  slot 65535  RVA 0x04830F74
    public UnityEngine.Vector2 getAgentPrefVelocity(int agentNo);
    // 0x0600008B  slot 65535  RVA 0x048310C0
    public float getAgentRadius(int agentNo);
    // 0x0600008C  slot 65535  RVA 0x0483120C
    public float getAgentTimeHorizon(int agentNo);
    // 0x0600008D  slot 65535  RVA 0x04831358
    public float getAgentTimeHorizonObst(int agentNo);
    // 0x0600008E  slot 65535  RVA 0x048314A4
    public UnityEngine.Vector3 getAgentVelocity(int agentNo);
    // 0x0600008F  slot 65535  RVA 0x04831770
    public bool getAgentSleep(int agentNo);
    // 0x06000090  slot 65535  RVA 0x048318BC
    public bool getAgentKinematic(int agentNo);
    // 0x06000091  slot 65535  RVA 0x0482FFCC
    public int getNumAgents();
    // 0x06000092  slot 65535  RVA 0x04831A08
    public int getNumObstacleVertices();
    // 0x06000093  slot 65535  RVA 0x04831AB4
    public int GetNumWorkers();
    // 0x06000094  slot 65535  RVA 0x04831ABC
    public UnityEngine.Vector2 getObstacleVertex(int vertexNo);
    // 0x06000095  slot 65535  RVA 0x04831B84
    public int getNextObstacleVertexNo(int vertexNo);
    // 0x06000096  slot 65535  RVA 0x04831C54
    public int getPrevObstacleVertexNo(int vertexNo);
    // 0x06000097  slot 65535  RVA 0x04831D24
    public float getTimeStep();
    // 0x06000098  slot 65535  RVA 0x04831D2C
    public void processObstacles();
    // 0x06000099  slot 65535  RVA 0x04831D38
    public bool queryVisibility(UnityEngine.Vector2 point1, UnityEngine.Vector2 point2, float radius);
    // 0x0600009A  slot 65535  RVA 0x04831D54
    public void setAgentDefaults(float neighborDist, int maxNeighbors, float timeHorizon, float timeHorizonObst, float radius, float maxSpeed, UnityEngine.Vector2 velocity);
    // 0x0600009B  slot 65535  RVA 0x04831E54
    public void setAgentMaxNeighbors(int agentNo, int maxNeighbors);
    // 0x0600009C  slot 65535  RVA 0x04831FA4
    public void setAgentMaxSpeed(int agentNo, float maxSpeed);
    // 0x0600009D  slot 65535  RVA 0x048320FC
    public void setAgentNeighborDist(int agentNo, float neighborDist);
    // 0x0600009E  slot 65535  RVA 0x04832254
    public void setAgentPosition(int agentNo, UnityEngine.Vector3 position);
    // 0x0600009F  slot 65535  RVA 0x04832430
    public void setAgentPrefVelocity(int agentNo, UnityEngine.Vector3 prefVelocity);
    // 0x060000A0  slot 65535  RVA 0x04832724
    public void setAgentSleep(int agentNo, bool sleep);
    // 0x060000A1  slot 65535  RVA 0x04832878
    public void setAgentKinematic(int agentNo, bool isKinematic);
    // 0x060000A2  slot 65535  RVA 0x048329CC
    public void setAgentRadius(int agentNo, float radius);
    // 0x060000A3  slot 65535  RVA 0x04832B24
    public void setAgentHeight(int agentNo, float height);
    // 0x060000A4  slot 65535  RVA 0x04832C7C
    public void setAgentTimeHorizon(int agentNo, float timeHorizon);
    // 0x060000A5  slot 65535  RVA 0x04832DD4
    public void setAgentTimeHorizonObst(int agentNo, float timeHorizonObst);
    // 0x060000A6  slot 65535  RVA 0x04832F2C
    public void setAgentVelocity(int agentNo, UnityEngine.Vector2 velocity);
    // 0x060000A7  slot 65535  RVA 0x0482FA70
    public void SetNumWorkers(int numWorkers);
    // 0x060000A8  slot 65535  RVA 0x04833088
    public void setMinTimeStep(float minTimeStep);
    // 0x060000A9  slot 65535  RVA 0x04833090
    private void .ctor();
    // 0x060000AA  slot 65535  RVA 0x048330B8
    private static void .cctor();
    // 0x17000007
    public T Instance { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000029
  public class AmbiguousCommandCallException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x04000095
    SickDev.CommandSystem.ParsedCommand command;
    // 0x04000096
    SickDev.CommandSystem.Command[] matches;
    // 0x060000AF  slot 5  RVA 0x03F30CEC
    public virtual string get_Message();
    // 0x060000B0  slot 65535  RVA 0x03F30E30
    public void .ctor(SickDev.CommandSystem.ParsedCommand command, SickDev.CommandSystem.Command[] matches);
    // 0x17000008
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x0200002A
  public class AmbiguousExplicitCastException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x04000097
    string cast;
    // 0x04000098
    System.Type[] conflicts;
    // 0x060000B1  slot 5  RVA 0x03F30EC8
    public virtual string get_Message();
    // 0x060000B2  slot 65535  RVA 0x03F31110
    public void .ctor(string cast, System.Type[] conflicts);
    // 0x17000009
    public T Message { get; set; }
  }
}

  // token 0x0200002C
  private sealed class <>c
  {
    // 0x0400009C
    <>c <>9;
    // 0x0400009D
    System.Converter<System.Collections.Generic.KeyValuePair<System.Type, System.Reflection.MethodInfo>, string> <>9__7_0;
    // 0x060000BC  slot 65535  RVA 0x0483AB3C
    private static void .cctor();
    // 0x060000BD  slot 65535  RVA 0x0483AB9C
    public void .ctor();
    // 0x060000BE  slot 65535  RVA 0x0483ABA4
    internal string <Load>b__7_0(System.Collections.Generic.KeyValuePair<System.Type, System.Reflection.MethodInfo> x);
  }

namespace SickDev.CommandSystem
{
  // token 0x0200002B
  internal class ArgumentsParser
  {
    // 0x04000099
    System.Collections.Generic.Dictionary<System.Type, System.Reflection.MethodInfo> parsers;
    // 0x0400009A
    SickDev.CommandSystem.ReflectionFinder finder;
    // 0x0400009B
    bool <dataLoaded>k__BackingField;
    // 0x060000B3  slot 65535  RVA 0x03F31144
    public bool get_dataLoaded();
    // 0x060000B4  slot 65535  RVA 0x03F3114C
    private void set_dataLoaded(bool value);
    // 0x060000B5  slot 65535  RVA 0x03F31158
    public void .ctor(SickDev.CommandSystem.ReflectionFinder finder, SickDev.CommandSystem.Configuration configuration);
    // 0x060000B6  slot 65535  RVA 0x03F31248
    private void Load();
    // 0x060000B7  slot 65535  RVA 0x03F31910
    public object Parse(SickDev.CommandSystem.ParsedArgument argument, System.Type type);
    // 0x060000B8  slot 65535  RVA 0x03F31A58
    private object Parse(string value, System.Type type);
    // 0x060000B9  slot 65535  RVA 0x03F31B7C
    private object HandleArrayType(string value, System.Type type);
    // 0x060000BA  slot 65535  RVA 0x03F31D98
    private bool HasParserForType(System.Type type);
    // 0x060000BB  slot 65535  RVA 0x03F31DFC
    private object CallParser(System.Type type, string value);
    // 0x1700000A
    public T dataLoaded { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x0200002D
  internal sealed interface BuiltInCommands
  {
    // 0x060000BF  slot 65535  RVA 0x03F33160
    private static string GetEnumValues(string enumName);
  }
}

namespace SickDev.CommandSystem
{
  // token 0x0200002E
  public class Command
  {
    // 0x0400009E
    System.Reflection.MethodInfo method;
    // 0x0400009F
    SickDev.CommandSystem.Signature signature;
    // 0x040000A0
    bool isAnonymous;
    // 0x040000A1
    System.Collections.Generic.List<System.Type> paraTypes;
    // 0x040000A2
    string _className;
    // 0x040000A3
    string _description;
    // 0x040000A4
    bool <useClassName>k__BackingField;
    // 0x040000A5
    string <alias>k__BackingField;
    // 0x060000C0  slot 65535  RVA 0x03F377D0
    public bool get_useClassName();
    // 0x060000C1  slot 65535  RVA 0x03F377D8
    public void set_useClassName(bool value);
    // 0x060000C2  slot 65535  RVA 0x03F377E4
    public string get_alias();
    // 0x060000C3  slot 65535  RVA 0x03F377EC
    public void set_alias(string value);
    // 0x060000C4  slot 65535  RVA 0x03F377F4
    public bool get_hasReturnValue();
    // 0x060000C5  slot 65535  RVA 0x03F378A4
    public string get_name();
    // 0x060000C6  slot 65535  RVA 0x03F379C8
    public string get_description();
    // 0x060000C7  slot 65535  RVA 0x03F379D0
    public void set_description(string value);
    // 0x060000C8  slot 65535  RVA 0x03F37968
    public string get_className();
    // 0x060000C9  slot 65535  RVA 0x03F379D8
    public void set_className(string value);
    // 0x060000CA  slot 65535  RVA 0x03F379E8
    public void .ctor(System.Reflection.MethodInfo _method);
    // 0x060000CB  slot 65535  RVA 0x03F37BEC
    public bool IsOverloadOf(SickDev.CommandSystem.ParsedCommand parsedCommand);
    // 0x060000CC  slot 65535  RVA 0x03F37C4C
    public bool IsOverloadOf(SickDev.CommandSystem.Command command);
    // 0x060000CD  slot 65535  RVA 0x03F37C20
    public bool IsOverloadOf(string commandName);
    // 0x060000CE  slot 65535  RVA 0x03F37C90
    public object Execute(object[] args);
    // 0x060000CF  slot 0  RVA 0x03F37CB4
    public virtual bool Equals(object obj);
    // 0x060000D0  slot 2  RVA 0x03F37D5C
    public virtual int GetHashCode();
    // 0x1700000B
    public T useClassName { get; set; }
    // 0x1700000C
    public T alias { get; set; }
    // 0x1700000D
    public T hasReturnValue { get; set; }
    // 0x1700000E
    public T name { get; set; }
    // 0x1700000F
    public T description { get; set; }
    // 0x17000010
    public T className { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x0200002F
  public class CommandAttribute : System.Attribute
  {
    // 0x040000A6
    string <description>k__BackingField;
    // 0x040000A7
    string <alias>k__BackingField;
    // 0x040000A8
    string <className>k__BackingField;
    // 0x040000A9
    bool <useClassName>k__BackingField;
    // 0x060000D1  slot 65535  RVA 0x03F37D7C
    public string get_description();
    // 0x060000D2  slot 65535  RVA 0x03F37D84
    public void set_description(string value);
    // 0x060000D3  slot 65535  RVA 0x03F37D8C
    public string get_alias();
    // 0x060000D4  slot 65535  RVA 0x03F37D94
    public void set_alias(string value);
    // 0x060000D5  slot 65535  RVA 0x03F37D9C
    public string get_className();
    // 0x060000D6  slot 65535  RVA 0x03F37DA4
    public void set_className(string value);
    // 0x060000D7  slot 65535  RVA 0x03F37DAC
    public bool get_useClassName();
    // 0x060000D8  slot 65535  RVA 0x03F37DB4
    public void set_useClassName(bool value);
    // 0x060000D9  slot 65535  RVA 0x03F37DC0
    public void .ctor();
    // 0x17000011
    public T description { get; set; }
    // 0x17000012
    public T alias { get; set; }
    // 0x17000013
    public T className { get; set; }
    // 0x17000014
    public T useClassName { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000030
  internal class CommandAttributeLoader
  {
    // 0x040000AA
    System.Collections.Generic.List<SickDev.CommandSystem.Command> commands;
    // 0x040000AB
    System.Type[] types;
    // 0x060000DA  slot 65535  RVA 0x03F37DC8
    public void .ctor(SickDev.CommandSystem.ReflectionFinder finder);
    // 0x060000DB  slot 65535  RVA 0x03F37E64
    public SickDev.CommandSystem.Command[] LoadCommands();
    // 0x060000DC  slot 65535  RVA 0x03F37F30
    public SickDev.CommandSystem.Command[] LoadCommandsInType(System.Type type);
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000031
  internal class CommandAttributeVerifier
  {
    // 0x040000AC
    System.Reflection.MethodInfo method;
    // 0x040000AD
    SickDev.CommandSystem.CommandAttribute attribute;
    // 0x060000DD  slot 65535  RVA 0x03F38228
    public bool get_hasCommandAttribute();
    // 0x060000DE  slot 65535  RVA 0x03F38238
    public bool get_isDeclarationSupported();
    // 0x060000DF  slot 65535  RVA 0x03F380FC
    public void .ctor(System.Reflection.MethodInfo method);
    // 0x060000E0  slot 65535  RVA 0x03F382B0
    public SickDev.CommandSystem.Command ExtractCommand();
    // 0x17000015
    public T hasCommandAttribute { get; set; }
    // 0x17000016
    public T isDeclarationSupported { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000032
  public class CommandBuildingException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000AE
    System.Type type;
    // 0x040000AF
    System.Reflection.MemberInfo member;
    // 0x060000E1  slot 5  RVA 0x03F383CC
    public virtual string get_Message();
    // 0x060000E2  slot 65535  RVA 0x03F38728
    public void .ctor(System.Type type, System.Reflection.MemberInfo member, System.Exception innerException);
    // 0x17000017
    public T Message { get; set; }
  }
}

  // token 0x02000034
  public sealed struct Match
  {
    // 0x040000B4
    SickDev.CommandSystem.Command command;
    // 0x040000B5
    object[] parameters;
    // 0x060000EC  slot 65535  RVA 0x0483ACCC
    public void .ctor(SickDev.CommandSystem.Command command, object[] parameters);
  }

  // token 0x02000035
  private sealed class <>c
  {
    // 0x040000B6
    <>c <>9;
    // 0x040000B7
    System.Converter<Match, SickDev.CommandSystem.Command> <>9__16_0;
    // 0x060000ED  slot 65535  RVA 0x0483AC5C
    private static void .cctor();
    // 0x060000EE  slot 65535  RVA 0x0483ACBC
    public void .ctor();
    // 0x060000EF  slot 65535  RVA 0x0483ACC4
    internal SickDev.CommandSystem.Command <GetMatch>b__16_0(Match x);
  }

namespace SickDev.CommandSystem
{
  // token 0x02000033
  public class CommandExecuter
  {
    // 0x040000B0
    System.Collections.Generic.List<SickDev.CommandSystem.Command> commands;
    // 0x040000B1
    SickDev.CommandSystem.ParsedCommand parsedCommand;
    // 0x040000B2
    System.Collections.Generic.List<SickDev.CommandSystem.Command> overloads;
    // 0x040000B3
    System.Collections.Generic.List<Match> matches;
    // 0x060000E3  slot 65535  RVA 0x03F387F8
    public bool get_isValidCommand();
    // 0x060000E4  slot 65535  RVA 0x03F3884C
    public bool get_canBeExecuted();
    // 0x060000E5  slot 65535  RVA 0x03F388A0
    public bool get_hasReturnValue();
    // 0x060000E6  slot 65535  RVA 0x03F38920
    internal void .ctor(System.Collections.Generic.List<SickDev.CommandSystem.Command> commands, SickDev.CommandSystem.ParsedCommand parsedCommand, SickDev.CommandSystem.ArgumentsParser parser);
    // 0x060000E7  slot 65535  RVA 0x03F38A0C
    private void FilterOverloads();
    // 0x060000E8  slot 65535  RVA 0x03F38B04
    private void FilterMatches(SickDev.CommandSystem.ArgumentsParser parser);
    // 0x060000E9  slot 65535  RVA 0x03F38DBC
    public object Execute();
    // 0x060000EA  slot 65535  RVA 0x03F390F0
    public SickDev.CommandSystem.Command[] GetOverloads();
    // 0x060000EB  slot 65535  RVA 0x03F38E6C
    public Match GetMatch();
    // 0x17000018
    public T isValidCommand { get; set; }
    // 0x17000019
    public T canBeExecuted { get; set; }
    // 0x1700001A
    public T hasReturnValue { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000036
  public class CommandNotFoundException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000B8
    SickDev.CommandSystem.ParsedCommand command;
    // 0x060000F0  slot 5  RVA 0x03F391A0
    public virtual string get_Message();
    // 0x060000F1  slot 65535  RVA 0x03F39144
    public void .ctor(SickDev.CommandSystem.ParsedCommand command);
    // 0x1700001B
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000037
  public class CommandSystemException : System.Exception
  {
    // 0x060000F2  slot 65535  RVA 0x03F30E64
    public void .ctor();
    // 0x060000F3  slot 65535  RVA 0x03F38760
    public void .ctor(System.Exception innerException);
  }
}

  // token 0x02000039
  public sealed class OnExceptionThrown : System.MulticastDelegate
  {
    // 0x06000110  slot 65535  RVA 0x0483B174
    public void .ctor(object object, System.IntPtr method);
    // 0x06000111  slot 13  RVA 0x0483B1D4
    public virtual void Invoke(System.Exception exception);
    // 0x06000112  slot 14  RVA 0x0483B54C
    public virtual System.IAsyncResult BeginInvoke(System.Exception exception, System.AsyncCallback callback, object object);
    // 0x06000113  slot 15  RVA 0x0483B570
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200003A
  public sealed class OnMessage : System.MulticastDelegate
  {
    // 0x06000114  slot 65535  RVA 0x0483B57C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000115  slot 13  RVA 0x0483B5DC
    public virtual void Invoke(string message);
    // 0x06000116  slot 14  RVA 0x0483B954
    public virtual System.IAsyncResult BeginInvoke(string message, System.AsyncCallback callback, object object);
    // 0x06000117  slot 15  RVA 0x0483B978
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200003B
  public sealed class OnCommandModified : System.MulticastDelegate
  {
    // 0x06000118  slot 65535  RVA 0x0483AD6C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000119  slot 13  RVA 0x0483ADCC
    public virtual void Invoke(SickDev.CommandSystem.Command command);
    // 0x0600011A  slot 14  RVA 0x0483B144
    public virtual System.IAsyncResult BeginInvoke(SickDev.CommandSystem.Command command, System.AsyncCallback callback, object object);
    // 0x0600011B  slot 15  RVA 0x0483B168
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200003C
  private sealed class <>c__DisplayClass30_0
  {
    // 0x040000C3
    SickDev.CommandSystem.Command command;
    // 0x0600011C  slot 65535  RVA 0x0483ACD4
    public void .ctor();
    // 0x0600011D  slot 65535  RVA 0x0483ACDC
    internal bool <Remove>b__0(SickDev.CommandSystem.Command x);
  }

  // token 0x0200003D
  private sealed class <>c__DisplayClass32_0
  {
    // 0x040000C4
    SickDev.CommandSystem.Command command;
    // 0x0600011E  slot 65535  RVA 0x0483ACFC
    public void .ctor();
    // 0x0600011F  slot 65535  RVA 0x0483AD04
    internal bool <RemoveOverloads>b__0(SickDev.CommandSystem.Command x);
  }

  // token 0x0200003E
  private sealed class <>c__DisplayClass33_0
  {
    // 0x040000C5
    SickDev.CommandSystem.Command command;
    // 0x06000120  slot 65535  RVA 0x0483AD20
    public void .ctor();
    // 0x06000121  slot 65535  RVA 0x0483AD28
    internal bool <IsCommandAdded>b__0(SickDev.CommandSystem.Command x);
  }

  // token 0x0200003F
  private sealed class <>c__DisplayClass34_0
  {
    // 0x040000C6
    SickDev.CommandSystem.Command command;
    // 0x06000122  slot 65535  RVA 0x0483AD48
    public void .ctor();
    // 0x06000123  slot 65535  RVA 0x0483AD50
    internal bool <IsCommandOverloadAdded>b__0(SickDev.CommandSystem.Command x);
  }

namespace SickDev.CommandSystem
{
  // token 0x02000038
  public class CommandsManager
  {
    // 0x040000B9
    object block;
    // 0x040000BA
    System.Collections.Generic.List<SickDev.CommandSystem.Command> commands;
    // 0x040000BB
    SickDev.CommandSystem.Configuration configuration;
    // 0x040000BC
    SickDev.CommandSystem.ReflectionFinder finder;
    // 0x040000BD
    SickDev.CommandSystem.ArgumentsParser parser;
    // 0x040000BE
    SickDev.CommandSystem.CommandAttributeLoader loader;
    // 0x040000BF
    OnCommandModified onCommandAdded;
    // 0x040000C0
    OnCommandModified onCommandRemoved;
    // 0x040000C1
    OnExceptionThrown onExceptionThrown;
    // 0x040000C2
    OnMessage onMessage;
    // 0x060000F4  slot 65535  RVA 0x03F39214
    public bool get_allDataLoaded();
    // 0x060000F5  slot 65535  RVA 0x03F39230
    public void add_onCommandAdded(OnCommandModified value);
    // 0x060000F6  slot 65535  RVA 0x03F392D0
    public void remove_onCommandAdded(OnCommandModified value);
    // 0x060000F7  slot 65535  RVA 0x03F39370
    public void add_onCommandRemoved(OnCommandModified value);
    // 0x060000F8  slot 65535  RVA 0x03F39410
    public void remove_onCommandRemoved(OnCommandModified value);
    // 0x060000F9  slot 65535  RVA 0x03F394B0
    public static void add_onExceptionThrown(OnExceptionThrown value);
    // 0x060000FA  slot 65535  RVA 0x03F3956C
    public static void remove_onExceptionThrown(OnExceptionThrown value);
    // 0x060000FB  slot 65535  RVA 0x03F39628
    public static void add_onMessage(OnMessage value);
    // 0x060000FC  slot 65535  RVA 0x03F396E8
    public static void remove_onMessage(OnMessage value);
    // 0x060000FD  slot 65535  RVA 0x03F397A8
    public void .ctor(SickDev.CommandSystem.Configuration configuration);
    // 0x060000FE  slot 65535  RVA 0x03F39968
    public void LoadCommands();
    // 0x060000FF  slot 65535  RVA 0x03F39A38
    private void LoadCommandsInternal();
    // 0x06000100  slot 65535  RVA 0x03F39AE4
    public void AddType(System.Type type);
    // 0x06000101  slot 65535  RVA 0x03F39A6C
    public void Add(SickDev.CommandSystem.Command[] commands);
    // 0x06000102  slot 65535  RVA 0x03F39B18
    public void Add(SickDev.CommandSystem.Command command);
    // 0x06000103  slot 65535  RVA 0x03F39D34
    public void Remove(SickDev.CommandSystem.Command[] commands);
    // 0x06000104  slot 65535  RVA 0x03F39DAC
    public void Remove(SickDev.CommandSystem.Command command);
    // 0x06000105  slot 65535  RVA 0x03F39FC4
    public void RemoveOverloads(SickDev.CommandSystem.Command[] commands);
    // 0x06000106  slot 65535  RVA 0x03F3A03C
    public void RemoveOverloads(SickDev.CommandSystem.Command command);
    // 0x06000107  slot 65535  RVA 0x03F39C48
    public bool IsCommandAdded(SickDev.CommandSystem.Command command);
    // 0x06000108  slot 65535  RVA 0x03F3A10C
    public bool IsCommandOverloadAdded(SickDev.CommandSystem.Command command);
    // 0x06000109  slot 65535  RVA 0x03F39E7C
    private void RemoveInternal(System.Predicate<SickDev.CommandSystem.Command> predicate);
    // 0x0600010A  slot 65535  RVA 0x03F3A1F8
    public SickDev.CommandSystem.Command[] GetCommands();
    // 0x0600010B  slot 65535  RVA 0x03F3A24C
    public object Execute(string text);
    // 0x0600010C  slot 65535  RVA 0x03F3A268
    public SickDev.CommandSystem.CommandExecuter GetCommandExecuter(string text);
    // 0x0600010D  slot 65535  RVA 0x03F3A2D4
    public SickDev.CommandSystem.CommandExecuter GetCommandExecuter(SickDev.CommandSystem.ParsedCommand parsedCommand);
    // 0x0600010E  slot 65535  RVA 0x03F31840
    public static void SendException(System.Exception exception);
    // 0x0600010F  slot 65535  RVA 0x03F318A8
    public static void SendMessage(string message);
    // 0x1700001C
    public T allDataLoaded { get; set; }
    // 0x14000001
    public event OnCommandModified onCommandAdded;
    // 0x14000002
    public event OnCommandModified onCommandRemoved;
    // 0x14000003
    public event OnExceptionThrown onExceptionThrown;
    // 0x14000004
    public event OnMessage onMessage;
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000040
  public class Configuration
  {
    // 0x040000C7
    System.Collections.Generic.List<string> _registeredAssemblies;
    // 0x040000C8
    bool <allowThreading>k__BackingField;
    // 0x06000124  slot 65535  RVA 0x03F3A34C
    public bool get_allowThreading();
    // 0x06000125  slot 65535  RVA 0x03F3A354
    private void set_allowThreading(bool value);
    // 0x06000126  slot 65535  RVA 0x03F3A360
    public string[] get_registeredAssemblies();
    // 0x06000127  slot 65535  RVA 0x03F3A3B4
    public void .ctor(bool allowThreading);
    // 0x06000128  slot 65535  RVA 0x03F3A500
    public void .ctor(bool allowThreading, string[] assembliesToRegister);
    // 0x06000129  slot 65535  RVA 0x03F3A460
    public void RegisterAssembly(string assembly);
    // 0x1700001D
    public T allowThreading { get; set; }
    // 0x1700001E
    public T registeredAssemblies { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000041
  public class DuplicatedParserException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000C9
    SickDev.CommandSystem.ParserAttribute parser;
    // 0x0600012A  slot 5  RVA 0x03F3A588
    public virtual string get_Message();
    // 0x0600012B  slot 65535  RVA 0x03F31818
    public void .ctor(SickDev.CommandSystem.ParserAttribute parser);
    // 0x1700001F
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000042
  public class ExplicitCastMismatchException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000CA
    System.Type castType;
    // 0x040000CB
    System.Type argumentType;
    // 0x0600012C  slot 5  RVA 0x03F3A624
    public virtual string get_Message();
    // 0x0600012D  slot 65535  RVA 0x03F31A24
    public void .ctor(System.Type castType, System.Type argumentType);
    // 0x17000020
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000043
  public class ExplicitCastNotFoundException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000CC
    string cast;
    // 0x0600012E  slot 5  RVA 0x03F3A6C8
    public virtual string get_Message();
    // 0x0600012F  slot 65535  RVA 0x03F3A730
    public void .ctor(string cast);
    // 0x17000021
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000044
  internal sealed interface FlagsEnumExtensions
  {
    // 0x06000130  slot 65535  RVA 0x03F3A758
    public static bool HasFlag(System.Enum variable, System.Enum value);
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000045
  public class InvalidArgumentFormatException`1 : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000CD
    string argument;
    // 0x06000131  slot 5  no body
    public virtual string get_Message();
    // 0x06000132  slot 65535  no body
    public void .ctor(string argument);
    // 0x17000022
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000046
  public class InvalidCommandTypeConstructorException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000CE
    System.Type type;
    // 0x06000133  slot 5  RVA 0x03F3A7F8
    public virtual string get_Message();
    // 0x06000134  slot 65535  RVA 0x03F3A85C
    public void .ctor(System.Type type);
    // 0x17000023
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000047
  public class MatchNotFoundException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000CF
    SickDev.CommandSystem.ParsedCommand command;
    // 0x040000D0
    SickDev.CommandSystem.Command[] overloads;
    // 0x06000135  slot 5  RVA 0x03F3D348
    public virtual string get_Message();
    // 0x06000136  slot 65535  RVA 0x03F3916C
    public void .ctor(SickDev.CommandSystem.ParsedCommand command, SickDev.CommandSystem.Command[] overloads);
    // 0x17000024
    public T Message { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000048
  public class NoValidParserFoundException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000D1
    System.Type type;
    // 0x06000137  slot 5  RVA 0x03F3E644
    public virtual string get_Message();
    // 0x06000138  slot 65535  RVA 0x03F31EE8
    public void .ctor(System.Type type);
    // 0x17000025
    public T Message { get; set; }
  }
}

  // token 0x0200004A
  private sealed struct CastInfo
  {
    // 0x040000D7
    System.Type type;
    // 0x040000D8
    string name;
    // 0x040000D9
    string fullName;
    // 0x06000148  slot 65535  RVA 0x0483BB5C
    public void .ctor(System.Type type, string name, string fullName);
  }

  // token 0x0200004B
  private sealed struct CachedCast
  {
    // 0x040000DA
    string cast;
    // 0x040000DB
    System.Collections.Generic.List<CastInfo> nameMatches;
    // 0x06000149  slot 65535  RVA 0x0483BADC
    public void .ctor(string cast);
  }

  // token 0x0200004C
  private sealed class <>c
  {
    // 0x040000DC
    <>c <>9;
    // 0x040000DD
    System.Converter<CastInfo, System.Type> <>9__22_0;
    // 0x0600014A  slot 65535  RVA 0x0483BA6C
    private static void .cctor();
    // 0x0600014B  slot 65535  RVA 0x0483BACC
    public void .ctor();
    // 0x0600014C  slot 65535  RVA 0x0483BAD4
    internal System.Type <GetCastType>b__22_0(CastInfo x);
  }

namespace SickDev.CommandSystem
{
  // token 0x02000049
  public class ParsedArgument
  {
    // 0x040000D2
    CastInfo[] _castInfo;
    // 0x040000D3
    System.Collections.Generic.Dictionary<string, CachedCast> cachedCasts;
    // 0x040000D4
    string <raw>k__BackingField;
    // 0x040000D5
    string <argument>k__BackingField;
    // 0x040000D6
    System.Type <type>k__BackingField;
    // 0x06000139  slot 65535  RVA 0x03F3E6C8
    private static CastInfo[] get_castInfo();
    // 0x0600013A  slot 65535  RVA 0x03F3EAC0
    public string get_raw();
    // 0x0600013B  slot 65535  RVA 0x03F3EAC8
    private void set_raw(string value);
    // 0x0600013C  slot 65535  RVA 0x03F3EAD0
    public string get_argument();
    // 0x0600013D  slot 65535  RVA 0x03F3EAD8
    private void set_argument(string value);
    // 0x0600013E  slot 65535  RVA 0x03F3EAE0
    public System.Type get_type();
    // 0x0600013F  slot 65535  RVA 0x03F3EAE8
    private void set_type(System.Type value);
    // 0x06000140  slot 65535  RVA 0x03F3EAF0
    public bool get_isTypeSpecified();
    // 0x06000141  slot 65535  RVA 0x03F3EB5C
    public void .ctor(string raw);
    // 0x06000142  slot 65535  RVA 0x03F3EBF4
    private void ParseComplex();
    // 0x06000143  slot 65535  RVA 0x03F3F010
    private System.Type GetCastType(string cast);
    // 0x06000144  slot 65535  RVA 0x03F3ED1C
    private void CreateCachedCast(string cast);
    // 0x06000145  slot 65535  RVA 0x03F3ED10
    private void ParseSimple();
    // 0x06000146  slot 65535  RVA 0x03F3E778
    private static CastInfo[] CreateCastInfo();
    // 0x06000147  slot 65535  RVA 0x03F3F320
    private static void .cctor();
    // 0x17000026
    public T castInfo { get; set; }
    // 0x17000027
    public T raw { get; set; }
    // 0x17000028
    public T argument { get; set; }
    // 0x17000029
    public T type { get; set; }
    // 0x1700002A
    public T isTypeSpecified { get; set; }
  }
}

  // token 0x0200004E
  private sealed class <>c
  {
    // 0x040000E3
    <>c <>9;
    // 0x040000E4
    System.Converter<string, SickDev.CommandSystem.ParsedArgument> <>9__16_0;
    // 0x06000157  slot 65535  RVA 0x0483BB68
    private static void .cctor();
    // 0x06000158  slot 65535  RVA 0x0483BBC8
    public void .ctor();
    // 0x06000159  slot 65535  RVA 0x0483BBD0
    internal SickDev.CommandSystem.ParsedArgument <GetArgs>b__16_0(string x);
  }

namespace SickDev.CommandSystem
{
  // token 0x0200004D
  public class ParsedCommand
  {
    // 0x040000DE
    char[] groupifiers;
    // 0x040000DF
    char separator;
    // 0x040000E0
    string <raw>k__BackingField;
    // 0x040000E1
    string <command>k__BackingField;
    // 0x040000E2
    SickDev.CommandSystem.ParsedArgument[] <args>k__BackingField;
    // 0x0600014D  slot 65535  RVA 0x03F3F3A8
    public string get_raw();
    // 0x0600014E  slot 65535  RVA 0x03F3F3B0
    private void set_raw(string value);
    // 0x0600014F  slot 65535  RVA 0x03F3F3B8
    public string get_command();
    // 0x06000150  slot 65535  RVA 0x03F3F3C0
    private void set_command(string value);
    // 0x06000151  slot 65535  RVA 0x03F3F3C8
    public SickDev.CommandSystem.ParsedArgument[] get_args();
    // 0x06000152  slot 65535  RVA 0x03F3F3D0
    private void set_args(SickDev.CommandSystem.ParsedArgument[] value);
    // 0x06000153  slot 65535  RVA 0x03F31F10
    public void .ctor(string raw);
    // 0x06000154  slot 65535  RVA 0x03F3F3D8
    private void GetCommand();
    // 0x06000155  slot 65535  RVA 0x03F3F478
    private void GetArgs();
    // 0x06000156  slot 65535  RVA 0x03F3F98C
    private static void .cctor();
    // 0x1700002B
    public T raw { get; set; }
    // 0x1700002C
    public T command { get; set; }
    // 0x1700002D
    public T args { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x0200004F
  public class ParserAttribute : System.Attribute
  {
    // 0x040000E5
    System.Type type;
    // 0x0600015A  slot 65535  RVA 0x03F3FA2C
    public void .ctor(System.Type type);
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000050
  internal sealed interface Parsers
  {
    // 0x040000E6
    string nullObject;
    // 0x0600015B  slot 65535  RVA 0x03F3FA58
    private static object ParseObject(string value);
    // 0x0600015C  slot 65535  RVA 0x03F3FA5C
    private static string ParseString(string value);
    // 0x0600015D  slot 65535  RVA 0x03F3FAC0
    private static byte ParseByte(string value);
    // 0x0600015E  slot 65535  RVA 0x03F3FAE4
    private static System.Nullable<byte> ParseNullableByte(string value);
    // 0x0600015F  slot 65535  RVA 0x03F3FB8C
    private static sbyte ParseSbyte(string value);
    // 0x06000160  slot 65535  RVA 0x03F3FBB0
    private static System.Nullable<sbyte> ParseNullableSbyte(string value);
    // 0x06000161  slot 65535  RVA 0x03F3FC58
    private static short ParseShort(string value);
    // 0x06000162  slot 65535  RVA 0x03F3FC7C
    private static System.Nullable<short> ParseNullableShort(string value);
    // 0x06000163  slot 65535  RVA 0x03F3FD24
    private static ushort ParseUshort(string value);
    // 0x06000164  slot 65535  RVA 0x03F3FD48
    private static System.Nullable<ushort> ParseNullableUshort(string value);
    // 0x06000165  slot 65535  RVA 0x03F3FDF0
    private static int ParseInt(string value);
    // 0x06000166  slot 65535  RVA 0x03F3FE14
    private static System.Nullable<int> ParseNullableInt(string value);
    // 0x06000167  slot 65535  RVA 0x03F3FEBC
    private static uint ParseUint(string value);
    // 0x06000168  slot 65535  RVA 0x03F3FEE0
    private static System.Nullable<uint> ParseNullableUint(string value);
    // 0x06000169  slot 65535  RVA 0x03F3FF88
    private static long ParseLong(string value);
    // 0x0600016A  slot 65535  RVA 0x03F3FFAC
    private static System.Nullable<long> ParseNullableLong(string value);
    // 0x0600016B  slot 65535  RVA 0x03F40050
    private static ulong ParseUlong(string value);
    // 0x0600016C  slot 65535  RVA 0x03F40074
    private static System.Nullable<ulong> ParseNullableUlong(string value);
    // 0x0600016D  slot 65535  RVA 0x03F40118
    private static float ParseFloat(string value);
    // 0x0600016E  slot 65535  RVA 0x03F4013C
    private static System.Nullable<float> ParseNullableFloat(string value);
    // 0x0600016F  slot 65535  RVA 0x03F401E0
    private static double ParseDouble(string value);
    // 0x06000170  slot 65535  RVA 0x03F40260
    private static System.Nullable<double> ParseNullableDouble(string value);
    // 0x06000171  slot 65535  RVA 0x03F40300
    private static System.Decimal ParseDecimal(string value);
    // 0x06000172  slot 65535  RVA 0x03F40380
    private static System.Nullable<System.Decimal> ParseNullableDecimal(string value);
    // 0x06000173  slot 65535  RVA 0x03F40440
    private static bool ParseBool(string value);
    // 0x06000174  slot 65535  RVA 0x03F40640
    private static System.Nullable<bool> ParseNullableBool(string value);
    // 0x06000175  slot 65535  RVA 0x03F406E8
    private static char ParseChar(string value);
    // 0x06000176  slot 65535  RVA 0x03F4074C
    private static System.Nullable<char> ParseNullableChar(string value);
  }
}

  // token 0x02000052
  private sealed class <>c
  {
    // 0x040000EA
    <>c <>9;
    // 0x040000EB
    System.Func<System.Type, bool> <>9__6_0;
    // 0x040000EC
    System.Converter<System.Reflection.Assembly, string> <>9__9_0;
    // 0x040000ED
    System.Func<System.Type, bool> <>9__10_0;
    // 0x0600017E  slot 65535  RVA 0x0483BC30
    private static void .cctor();
    // 0x0600017F  slot 65535  RVA 0x0483BC90
    public void .ctor();
    // 0x06000180  slot 65535  RVA 0x0483BC98
    internal bool <get_enumTypes>b__6_0(System.Type x);
    // 0x06000181  slot 65535  RVA 0x0483BCBC
    internal string <LoadUserTypes>b__9_0(System.Reflection.Assembly x);
    // 0x06000182  slot 65535  RVA 0x0483BD30
    internal bool <GetUserClassesAndStructs>b__10_0(System.Type x);
  }

namespace SickDev.CommandSystem
{
  // token 0x02000051
  internal class ReflectionFinder
  {
    // 0x040000E7
    SickDev.CommandSystem.Configuration configuration;
    // 0x040000E8
    System.Type[] userTypes;
    // 0x040000E9
    System.Type[] _allTypes;
    // 0x06000177  slot 65535  RVA 0x03F3F290
    public static System.Type[] get_allTypes();
    // 0x06000178  slot 65535  RVA 0x03F33440
    public static System.Type[] get_enumTypes();
    // 0x06000179  slot 65535  RVA 0x03F398EC
    public void .ctor(SickDev.CommandSystem.Configuration configuration);
    // 0x0600017A  slot 65535  RVA 0x03F40B68
    private static System.Collections.Generic.List<System.Type> LoadAllTypes();
    // 0x0600017B  slot 65535  RVA 0x03F40C74
    private System.Collections.Generic.List<System.Type> LoadUserTypes();
    // 0x0600017C  slot 65535  RVA 0x03F316E0
    public System.Type[] GetUserClassesAndStructs();
    // 0x0600017D  slot 65535  RVA 0x03F40F24
    private System.Reflection.Assembly[] GetAssembliesWithCommands();
    // 0x1700002E
    public T allTypes { get; set; }
    // 0x1700002F
    public T enumTypes { get; set; }
  }
}

  // token 0x02000054
  private sealed class <>c
  {
    // 0x040000F1
    <>c <>9;
    // 0x040000F2
    System.Func<System.Reflection.ParameterInfo, bool> <>9__9_0;
    // 0x06000189  slot 65535  RVA 0x0483BDA0
    private static void .cctor();
    // 0x0600018A  slot 65535  RVA 0x0483BE00
    public void .ctor();
    // 0x0600018B  slot 65535  RVA 0x0483BE08
    internal bool <Matches>b__9_0(System.Reflection.ParameterInfo x);
  }

namespace SickDev.CommandSystem
{
  // token 0x02000053
  public class Signature
  {
    // 0x040000EE
    SickDev.CommandSystem.Command command;
    // 0x040000EF
    string _raw;
    // 0x040000F0
    System.Reflection.ParameterInfo[] <parameters>k__BackingField;
    // 0x06000183  slot 65535  RVA 0x0482C81C
    public System.Reflection.ParameterInfo[] get_parameters();
    // 0x06000184  slot 65535  RVA 0x0482C824
    private void set_parameters(System.Reflection.ParameterInfo[] value);
    // 0x06000185  slot 65535  RVA 0x0482C82C
    public string get_raw();
    // 0x06000186  slot 65535  RVA 0x0482CB34
    internal void .ctor(SickDev.CommandSystem.Command command);
    // 0x06000187  slot 65535  RVA 0x0482CC10
    internal bool Matches(SickDev.CommandSystem.ParsedArgument[] args);
    // 0x06000188  slot 65535  RVA 0x0482CD78
    internal object[] Convert(SickDev.CommandSystem.ParsedArgument[] args, SickDev.CommandSystem.ArgumentsParser parser);
    // 0x17000030
    public T parameters { get; set; }
    // 0x17000031
    public T raw { get; set; }
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000055
  internal sealed interface SignatureBuilder
  {
    // 0x040000F3
    System.Collections.Generic.Dictionary<System.Type, string> aliases;
    // 0x0600018C  slot 65535  RVA 0x0482C8C8
    public static string Build(System.Reflection.MethodInfo method, string name);
    // 0x0600018D  slot 65535  RVA 0x0482D254
    private static void AddParameters(System.Text.StringBuilder signature, System.Reflection.ParameterInfo[] parameters);
    // 0x0600018E  slot 65535  RVA 0x0482D384
    private static void AddParameter(System.Text.StringBuilder signature, System.Reflection.ParameterInfo parameter);
    // 0x0600018F  slot 65535  RVA 0x0482CEF8
    public static string TypeToString(System.Type type);
    // 0x06000190  slot 65535  RVA 0x0482D588
    private static void .cctor();
  }
}

namespace SickDev.CommandSystem
{
  // token 0x02000056
  public class UnsupportedCommandDeclarationException : SickDev.CommandSystem.CommandSystemException
  {
    // 0x040000F4
    System.Reflection.MethodInfo method;
    // 0x06000191  slot 65535  RVA 0x04839444
    private string get_methodPath();
    // 0x06000192  slot 65535  RVA 0x048394E0
    private string get_header();
    // 0x06000193  slot 65535  RVA 0x0483953C
    private string get_tail();
    // 0x06000194  slot 5  RVA 0x04839580
    public virtual string get_Message();
    // 0x06000195  slot 65535  RVA 0x048396E0
    public void .ctor(System.Reflection.MethodInfo method);
    // 0x17000032
    public T methodPath { get; set; }
    // 0x17000033
    public T header { get; set; }
    // 0x17000034
    public T tail { get; set; }
    // 0x17000035
    public T Message { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000057
  public class CUIBezierCurve : UnityEngine.MonoBehaviour
  {
    // 0x040000F5
    int CubicBezierCurvePtNum;
    // 0x040000F6
    UnityEngine.Vector3[] controlPoints;
    // 0x040000F7
    System.Action OnRefresh;
    // 0x06000196  slot 65535  RVA 0x03F33580
    public UnityEngine.Vector3[] get_ControlPoints();
    // 0x06000197  slot 65535  RVA 0x03F33588
    public void Refresh();
    // 0x06000198  slot 65535  RVA 0x03F3359C
    public UnityEngine.Vector3 GetPoint(float _time);
    // 0x06000199  slot 65535  RVA 0x03F33670
    public UnityEngine.Vector3 GetTangent(float _time);
    // 0x0600019A  slot 65535  RVA 0x03F33740
    public void ReportSet();
    // 0x0600019B  slot 65535  RVA 0x03F3388C
    public void .ctor();
    // 0x0600019C  slot 65535  RVA 0x03F33894
    private static void .cctor();
    // 0x17000036
    public T ControlPoints { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000058
  public class CUIGraphic : UnityEngine.UI.BaseMeshEffect
  {
    // 0x040000F8
    int bottomCurveIdx;
    // 0x040000F9
    int topCurveIdx;
    // 0x040000FA
    bool isCurved;
    // 0x040000FB
    bool isLockWithRatio;
    // 0x040000FC
    float resolution;
    // 0x040000FD
    UnityEngine.RectTransform rectTrans;
    // 0x040000FE
    UnityEngine.UI.Graphic uiGraphic;
    // 0x040000FF
    UnityEngine.UI.Extensions.CUIGraphic refCUIGraphic;
    // 0x04000100
    UnityEngine.UI.Extensions.CUIBezierCurve[] refCurves;
    // 0x04000101
    UnityEngine.UI.Extensions.Vector3_Array2D[] refCurvesControlRatioPoints;
    // 0x04000102
    System.Collections.Generic.List<UnityEngine.UIVertex> reuse_quads;
    // 0x04000103
    System.Collections.Generic.List<UnityEngine.UIVertex> vertexListReuse;
    // 0x0600019D  slot 65535  RVA 0x03F338E4
    public bool get_IsCurved();
    // 0x0600019E  slot 65535  RVA 0x03F338EC
    public bool get_IsLockWithRatio();
    // 0x0600019F  slot 65535  RVA 0x03F338F4
    public UnityEngine.RectTransform get_RectTrans();
    // 0x060001A0  slot 65535  RVA 0x03F338FC
    public UnityEngine.UI.Graphic get_UIGraphic();
    // 0x060001A1  slot 65535  RVA 0x03F33904
    public UnityEngine.UI.Extensions.CUIGraphic get_RefCUIGraphic();
    // 0x060001A2  slot 65535  RVA 0x03F3390C
    public UnityEngine.UI.Extensions.CUIBezierCurve[] get_RefCurves();
    // 0x060001A3  slot 65535  RVA 0x03F33914
    public UnityEngine.UI.Extensions.Vector3_Array2D[] get_RefCurvesControlRatioPoints();
    // 0x060001A4  slot 65535  RVA 0x03F3391C
    protected void solveDoubleEquationWithVector(float _x_1, float _y_1, float _x_2, float _y_2, UnityEngine.Vector3 _constant_1, UnityEngine.Vector3 _contant_2, UnityEngine.Vector3 _x, UnityEngine.Vector3 _y);
    // 0x060001A5  slot 65535  RVA 0x03F33A38
    protected UnityEngine.UIVertex uiVertexLerp(UnityEngine.UIVertex _a, UnityEngine.UIVertex _b, float _time);
    // 0x060001A6  slot 65535  RVA 0x03F33D44
    protected UnityEngine.UIVertex uiVertexBerp(UnityEngine.UIVertex v_bottomLeft, UnityEngine.UIVertex v_topLeft, UnityEngine.UIVertex v_topRight, UnityEngine.UIVertex v_bottomRight, float _xTime, float _yTime);
    // 0x060001A7  slot 65535  RVA 0x03F33E64
    protected void tessellateQuad(System.Collections.Generic.List<UnityEngine.UIVertex> _quads, int _thisQuadIdx);
    // 0x060001A8  slot 65535  RVA 0x03F345D0
    protected void tessellateGraphic(System.Collections.Generic.List<UnityEngine.UIVertex> _verts);
    // 0x060001A9  slot 10  RVA 0x03F34AF4
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060001AA  slot 65535  RVA 0x03F34D3C
    public void Refresh();
    // 0x060001AB  slot 4  RVA 0x03F34FFC
    protected virtual void Awake();
    // 0x060001AC  slot 5  RVA 0x03F3502C
    protected virtual void OnEnable();
    // 0x060001AD  slot 21  RVA 0x03F3505C
    public virtual void ReportSet();
    // 0x060001AE  slot 65535  RVA 0x03F354E8
    public void FixTextToRectTrans();
    // 0x060001AF  slot 65535  RVA 0x03F35760
    public void ReferenceCUIForBCurves();
    // 0x060001B0  slot 19  RVA 0x03F35EDC
    public virtual void ModifyMesh(UnityEngine.Mesh _mesh);
    // 0x060001B1  slot 20  RVA 0x03F36068
    public virtual void ModifyMesh(UnityEngine.UI.VertexHelper _vh);
    // 0x060001B2  slot 22  RVA 0x03F36180
    protected virtual void modifyVertices(System.Collections.Generic.List<UnityEngine.UIVertex> _verts);
    // 0x060001B3  slot 65535  RVA 0x03F34B04
    public void UpdateCurveControlPointPositions();
    // 0x060001B4  slot 65535  RVA 0x03F35E24
    public UnityEngine.Vector3 GetBCurveSandwichSpacePoint(float _xTime, float _yTime);
    // 0x060001B5  slot 65535  RVA 0x03F363D8
    public UnityEngine.Vector3 GetBCurveSandwichSpaceTangent(float _xTime, float _yTime);
    // 0x060001B6  slot 65535  RVA 0x03F36490
    public void .ctor();
    // 0x060001B7  slot 65535  RVA 0x03F36518
    private static void .cctor();
    // 0x17000037
    public T IsCurved { get; set; }
    // 0x17000038
    public T IsLockWithRatio { get; set; }
    // 0x17000039
    public T RectTrans { get; set; }
    // 0x1700003A
    public T UIGraphic { get; set; }
    // 0x1700003B
    public T RefCUIGraphic { get; set; }
    // 0x1700003C
    public T RefCurves { get; set; }
    // 0x1700003D
    public T RefCurvesControlRatioPoints { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000059
  public class CUIImage : UnityEngine.UI.Extensions.CUIGraphic
  {
    // 0x04000104
    int SlicedImageCornerRefVertexIdx;
    // 0x04000105
    int FilledImageCornerRefVertexIdx;
    // 0x04000106
    UnityEngine.Vector2 cornerPosRatio;
    // 0x04000107
    UnityEngine.Vector2 oriCornerPosRatio;
    // 0x060001B8  slot 65535  RVA 0x03F365BC
    public static int ImageTypeCornerRefVertexIdx(Type _type);
    // 0x060001B9  slot 65535  RVA 0x03F3664C
    public UnityEngine.Vector2 get_OriCornerPosRatio();
    // 0x060001BA  slot 65535  RVA 0x03F36654
    public UnityEngine.UI.Image get_UIImage();
    // 0x060001BB  slot 21  RVA 0x03F366D0
    public virtual void ReportSet();
    // 0x060001BC  slot 22  RVA 0x03F3676C
    protected virtual void modifyVertices(System.Collections.Generic.List<UnityEngine.UIVertex> _verts);
    // 0x060001BD  slot 65535  RVA 0x03F36D90
    public void .ctor();
    // 0x060001BE  slot 65535  RVA 0x03F36E18
    private static void .cctor();
    // 0x1700003E
    public T OriCornerPosRatio { get; set; }
    // 0x1700003F
    public T UIImage { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x0200005A
  public sealed struct Vector3_Array2D
  {
    // 0x04000108
    UnityEngine.Vector3[] array;
    // 0x060001BF  slot 65535  RVA 0x0483970C
    public UnityEngine.Vector3 get_Item(int _idx);
    // 0x060001C0  slot 65535  RVA 0x04839754
    public void set_Item(int _idx, UnityEngine.Vector3 value);
    // 0x17000040
    public T Item { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x0200005B
  public class CUIText : UnityEngine.UI.Extensions.CUIGraphic
  {
    // 0x060001C1  slot 21  RVA 0x03F36E74
    public virtual void ReportSet();
    // 0x060001C2  slot 65535  RVA 0x03F36F10
    public void .ctor();
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x0200005C
  public class UIParticleSystem : UnityEngine.UI.MaskableGraphic
  {
    // 0x04000109
    bool fixedTime;
    // 0x0400010A
    UnityEngine.Transform _transform;
    // 0x0400010B
    UnityEngine.ParticleSystem pSystem;
    // 0x0400010C
    Particle[] particles;
    // 0x0400010D
    UnityEngine.UIVertex[] _quad;
    // 0x0400010E
    UnityEngine.Vector4 imageUV;
    // 0x0400010F
    TextureSheetAnimationModule textureSheetAnimation;
    // 0x04000110
    int textureSheetAnimationFrames;
    // 0x04000111
    UnityEngine.Vector2 textureSheetAnimationFrameSize;
    // 0x04000112
    UnityEngine.ParticleSystemRenderer pRenderer;
    // 0x04000113
    UnityEngine.Material currentMaterial;
    // 0x04000114
    UnityEngine.Texture currentTexture;
    // 0x04000115
    MainModule mainModule;
    // 0x060001C3  slot 35  RVA 0x04836F48
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x060001C4  slot 65535  RVA 0x04836F50
    protected bool Initialize();
    // 0x060001C5  slot 4  RVA 0x048373F8
    protected virtual void Awake();
    // 0x060001C6  slot 44  RVA 0x04837440
    protected virtual void OnPopulateMesh(UnityEngine.UI.VertexHelper vh);
    // 0x060001C7  slot 65535  RVA 0x04837D38
    private void Update();
    // 0x060001C8  slot 65535  RVA 0x04837F4C
    private void LateUpdate();
    // 0x060001C9  slot 65535  RVA 0x048381D8
    public void .ctor();
    // 0x17000041
    public T mainTexture { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x0200005D
  public class RadialLayout : UnityEngine.UI.LayoutGroup
  {
    // 0x04000116
    float fDistance;
    // 0x04000117
    float MinAngle;
    // 0x04000118
    float MaxAngle;
    // 0x04000119
    float StartAngle;
    // 0x0400011A
    bool OnlyLayoutVisible;
    // 0x060001CA  slot 5  RVA 0x03F407F4
    protected virtual void OnEnable();
    // 0x060001CB  slot 37  RVA 0x03F40B50
    public virtual void SetLayoutHorizontal();
    // 0x060001CC  slot 38  RVA 0x03F40B54
    public virtual void SetLayoutVertical();
    // 0x060001CD  slot 29  RVA 0x03F40B58
    public virtual void CalculateLayoutInputVertical();
    // 0x060001CE  slot 28  RVA 0x03F40B5C
    public virtual void CalculateLayoutInputHorizontal();
    // 0x060001CF  slot 65535  RVA 0x03F4081C
    private void CalculateRadial();
    // 0x060001D0  slot 65535  RVA 0x03F40B60
    public void .ctor();
  }
}

  // token 0x0200005F
  private sealed enum SegmentType
  {
    // 0x04000133
    int value__;
    // 0x04000134
    SegmentType Start;
    // 0x04000135
    SegmentType Middle;
    // 0x04000136
    SegmentType End;
    // 0x04000137
    SegmentType Full;
  }

  // token 0x02000060
  public sealed enum JoinType
  {
    // 0x04000138
    int value__;
    // 0x04000139
    JoinType Bevel;
    // 0x0400013A
    JoinType Miter;
  }

  // token 0x02000061
  public sealed enum BezierType
  {
    // 0x0400013B
    int value__;
    // 0x0400013C
    BezierType None;
    // 0x0400013D
    BezierType Quick;
    // 0x0400013E
    BezierType Basic;
    // 0x0400013F
    BezierType Improved;
    // 0x04000140
    BezierType Catenary;
  }

namespace UnityEngine.UI.Extensions
{
  // token 0x0200005E
  public class UILineRenderer : UnityEngine.UI.Extensions.UIPrimitiveBase
  {
    // 0x0400011B
    float MIN_MITER_JOIN;
    // 0x0400011C
    float MIN_BEVEL_NICE_JOIN;
    // 0x0400011D
    UnityEngine.Vector2 UV_TOP_LEFT;
    // 0x0400011E
    UnityEngine.Vector2 UV_BOTTOM_LEFT;
    // 0x0400011F
    UnityEngine.Vector2 UV_TOP_CENTER_LEFT;
    // 0x04000120
    UnityEngine.Vector2 UV_TOP_CENTER_RIGHT;
    // 0x04000121
    UnityEngine.Vector2 UV_BOTTOM_CENTER_LEFT;
    // 0x04000122
    UnityEngine.Vector2 UV_BOTTOM_CENTER_RIGHT;
    // 0x04000123
    UnityEngine.Vector2 UV_TOP_RIGHT;
    // 0x04000124
    UnityEngine.Vector2 UV_BOTTOM_RIGHT;
    // 0x04000125
    UnityEngine.Vector2[] startUvs;
    // 0x04000126
    UnityEngine.Vector2[] middleUvs;
    // 0x04000127
    UnityEngine.Vector2[] endUvs;
    // 0x04000128
    UnityEngine.Vector2[] fullUvs;
    // 0x04000129
    UnityEngine.Vector2[] m_points;
    // 0x0400012A
    System.Collections.Generic.List<UnityEngine.Vector2[]> m_segments;
    // 0x0400012B
    float lineThickness;
    // 0x0400012C
    bool relativeSize;
    // 0x0400012D
    bool lineList;
    // 0x0400012E
    bool lineCaps;
    // 0x0400012F
    int bezierSegmentsPerCurve;
    // 0x04000130
    JoinType LineJoins;
    // 0x04000131
    BezierType BezierMode;
    // 0x04000132
    bool drivenExternally;
    // 0x060001D1  slot 65535  RVA 0x04834C58
    public float get_LineThickness();
    // 0x060001D2  slot 65535  RVA 0x04834C60
    public void set_LineThickness(float value);
    // 0x060001D3  slot 65535  RVA 0x04834C74
    public bool get_RelativeSize();
    // 0x060001D4  slot 65535  RVA 0x04834C7C
    public void set_RelativeSize(bool value);
    // 0x060001D5  slot 65535  RVA 0x04834C94
    public bool get_LineList();
    // 0x060001D6  slot 65535  RVA 0x04834C9C
    public void set_LineList(bool value);
    // 0x060001D7  slot 65535  RVA 0x04834CB4
    public bool get_LineCaps();
    // 0x060001D8  slot 65535  RVA 0x04834CBC
    public void set_LineCaps(bool value);
    // 0x060001D9  slot 65535  RVA 0x04834CD4
    public int get_BezierSegmentsPerCurve();
    // 0x060001DA  slot 65535  RVA 0x04834CDC
    public void set_BezierSegmentsPerCurve(int value);
    // 0x060001DB  slot 65535  RVA 0x04834CE4
    public UnityEngine.Vector2[] get_Points();
    // 0x060001DC  slot 65535  RVA 0x04834CEC
    public void set_Points(UnityEngine.Vector2[] value);
    // 0x060001DD  slot 65535  RVA 0x04834D10
    public System.Collections.Generic.List<UnityEngine.Vector2[]> get_Segments();
    // 0x060001DE  slot 65535  RVA 0x04834D18
    public void set_Segments(System.Collections.Generic.List<UnityEngine.Vector2[]> value);
    // 0x060001DF  slot 65535  RVA 0x04834D2C
    private void PopulateMesh(UnityEngine.UI.VertexHelper vh, UnityEngine.Vector2[] pointsToDraw);
    // 0x060001E0  slot 44  RVA 0x04836098
    protected virtual void OnPopulateMesh(UnityEngine.UI.VertexHelper vh);
    // 0x060001E1  slot 65535  RVA 0x04835C50
    private UnityEngine.UIVertex[] CreateLineCap(UnityEngine.Vector2 start, UnityEngine.Vector2 end, SegmentType type);
    // 0x060001E2  slot 65535  RVA 0x04835DAC
    private UnityEngine.UIVertex[] CreateLineSegment(UnityEngine.Vector2 start, UnityEngine.Vector2 end, SegmentType type, UnityEngine.UIVertex[] previousVert);
    // 0x060001E3  slot 75  RVA 0x048363DC
    protected virtual void GeneratedUVs();
    // 0x060001E4  slot 76  RVA 0x04836824
    protected virtual void ResolutionToNativeSize(float distance);
    // 0x060001E5  slot 65535  RVA 0x048369F0
    private int GetSegmentPointCount();
    // 0x060001E6  slot 65535  RVA 0x04836B34
    public UnityEngine.Vector2 GetPosition(int index, int segmentIndex);
    // 0x060001E7  slot 65535  RVA 0x04836D24
    public UnityEngine.Vector2 GetPositionBySegment(int index, int segment);
    // 0x060001E8  slot 65535  RVA 0x04836DC8
    public UnityEngine.Vector2 GetClosestPoint(UnityEngine.Vector2 p1, UnityEngine.Vector2 p2, UnityEngine.Vector2 p3);
    // 0x060001E9  slot 65535  RVA 0x04836E50
    public void .ctor();
    // 0x17000042
    public T LineThickness { get; set; }
    // 0x17000043
    public T RelativeSize { get; set; }
    // 0x17000044
    public T LineList { get; set; }
    // 0x17000045
    public T LineCaps { get; set; }
    // 0x17000046
    public T BezierSegmentsPerCurve { get; set; }
    // 0x17000047
    public T Points { get; set; }
    // 0x17000048
    public TProcessor Segments { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000062
  public sealed enum ResolutionMode
  {
    // 0x04000141
    int value__;
    // 0x04000142
    UnityEngine.UI.Extensions.ResolutionMode None;
    // 0x04000143
    UnityEngine.UI.Extensions.ResolutionMode PerSegment;
    // 0x04000144
    UnityEngine.UI.Extensions.ResolutionMode PerLine;
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000063
  public class UIPrimitiveBase : UnityEngine.UI.MaskableGraphic
  {
    // 0x04000145
    UnityEngine.Material s_ETC1DefaultUI;
    // 0x04000146
    System.Collections.Generic.List<UnityEngine.Vector2> outputList;
    // 0x04000147
    UnityEngine.Sprite m_Sprite;
    // 0x04000148
    UnityEngine.Sprite m_OverrideSprite;
    // 0x04000149
    float m_EventAlphaThreshold;
    // 0x0400014A
    UnityEngine.UI.Extensions.ResolutionMode m_improveResolution;
    // 0x0400014B
    float m_Resolution;
    // 0x0400014C
    bool m_useNativeSize;
    // 0x060001EA  slot 65535  RVA 0x04838250
    public UnityEngine.Sprite get_sprite();
    // 0x060001EB  slot 65535  RVA 0x04838258
    public void set_sprite(UnityEngine.Sprite value);
    // 0x060001EC  slot 65535  RVA 0x048382E0
    public UnityEngine.Sprite get_overrideSprite();
    // 0x060001ED  slot 65535  RVA 0x048382E4
    public void set_overrideSprite(UnityEngine.Sprite value);
    // 0x060001EE  slot 65535  RVA 0x048367A0
    protected UnityEngine.Sprite get_activeSprite();
    // 0x060001EF  slot 65535  RVA 0x0483836C
    public float get_eventAlphaThreshold();
    // 0x060001F0  slot 65535  RVA 0x04838374
    public void set_eventAlphaThreshold(float value);
    // 0x060001F1  slot 65535  RVA 0x0483837C
    public UnityEngine.UI.Extensions.ResolutionMode get_ImproveResolution();
    // 0x060001F2  slot 65535  RVA 0x04838384
    public void set_ImproveResolution(UnityEngine.UI.Extensions.ResolutionMode value);
    // 0x060001F3  slot 65535  RVA 0x04838398
    public float get_Resoloution();
    // 0x060001F4  slot 65535  RVA 0x048383A0
    public void set_Resoloution(float value);
    // 0x060001F5  slot 65535  RVA 0x048383B4
    public bool get_UseNativeSize();
    // 0x060001F6  slot 65535  RVA 0x048383BC
    public void set_UseNativeSize(bool value);
    // 0x060001F7  slot 65535  RVA 0x04836EC0
    protected void .ctor();
    // 0x060001F8  slot 65535  RVA 0x048383D4
    public static UnityEngine.Material get_defaultETC1GraphicMaterial();
    // 0x060001F9  slot 35  RVA 0x048384D4
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x060001FA  slot 65535  RVA 0x04838678
    public bool get_hasBorder();
    // 0x060001FB  slot 65535  RVA 0x048368DC
    public float get_pixelsPerUnit();
    // 0x060001FC  slot 32  RVA 0x04838740
    public virtual UnityEngine.Material get_material();
    // 0x060001FD  slot 33  RVA 0x048388A0
    public virtual void set_material(UnityEngine.Material value);
    // 0x060001FE  slot 65535  RVA 0x048361C8
    protected UnityEngine.UIVertex[] SetVbo(UnityEngine.Vector2[] vertices, UnityEngine.Vector2[] uvs);
    // 0x060001FF  slot 65535  RVA 0x04835BA8
    protected UnityEngine.Vector2[] IncreaseResolution(UnityEngine.Vector2[] input);
    // 0x06000200  slot 65535  RVA 0x048388A8
    protected System.Collections.Generic.List<UnityEngine.Vector2> IncreaseResolution(System.Collections.Generic.List<UnityEngine.Vector2> input);
    // 0x06000201  slot 75  RVA 0x04838C98
    protected virtual void GeneratedUVs();
    // 0x06000202  slot 76  RVA 0x04838C9C
    protected virtual void ResolutionToNativeSize(float distance);
    // 0x06000203  slot 77  RVA 0x04838CA0
    public virtual void CalculateLayoutInputHorizontal();
    // 0x06000204  slot 78  RVA 0x04838CA4
    public virtual void CalculateLayoutInputVertical();
    // 0x06000205  slot 79  RVA 0x04838CA8
    public virtual float get_minWidth();
    // 0x06000206  slot 80  RVA 0x04838CB0
    public virtual float get_preferredWidth();
    // 0x06000207  slot 81  RVA 0x04838D84
    public virtual float get_flexibleWidth();
    // 0x06000208  slot 82  RVA 0x04838D8C
    public virtual float get_minHeight();
    // 0x06000209  slot 83  RVA 0x04838D94
    public virtual float get_preferredHeight();
    // 0x0600020A  slot 84  RVA 0x04838E68
    public virtual float get_flexibleHeight();
    // 0x0600020B  slot 85  RVA 0x04838E70
    public virtual int get_layoutPriority();
    // 0x0600020C  slot 86  RVA 0x04838E78
    public virtual bool IsRaycastLocationValid(UnityEngine.Vector2 screenPoint, UnityEngine.Camera eventCamera);
    // 0x0600020D  slot 65535  RVA 0x0483927C
    private UnityEngine.Vector2 MapCoordinate(UnityEngine.Vector2 local, UnityEngine.Rect rect);
    // 0x0600020E  slot 65535  RVA 0x048392F0
    private UnityEngine.Vector4 GetAdjustedBorders(UnityEngine.Vector4 border, UnityEngine.Rect rect);
    // 0x0600020F  slot 5  RVA 0x0483940C
    protected virtual void OnEnable();
    // 0x06000210  slot 65535  RVA 0x04839440
    private static void .cctor();
    // 0x17000049
    public T sprite { get; set; }
    // 0x1700004A
    public T overrideSprite { get; set; }
    // 0x1700004B
    public T activeSprite { get; set; }
    // 0x1700004C
    public T eventAlphaThreshold { get; set; }
    // 0x1700004D
    public T ImproveResolution { get; set; }
    // 0x1700004E
    public T Resoloution { get; set; }
    // 0x1700004F
    public T UseNativeSize { get; set; }
    // 0x17000050
    public FieldType defaultETC1GraphicMaterial { get; set; }
    // 0x17000051
    public ReturnType mainTexture { get; set; }
    // 0x17000052
    public ReturnType hasBorder { get; set; }
    // 0x17000053
    public FieldType pixelsPerUnit { get; set; }
    // 0x17000054
    public FieldType material { get; set; }
    // 0x17000055
    public T minWidth { get; set; }
    // 0x17000056
    public FieldType preferredWidth { get; set; }
    // 0x17000057
    public FieldType flexibleWidth { get; set; }
    // 0x17000058
    public FieldType minHeight { get; set; }
    // 0x17000059
    public FieldType preferredHeight { get; set; }
    // 0x1700005A
    public T flexibleHeight { get; set; }
    // 0x1700005B
    public U layoutPriority { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000064
  public class BezierPath
  {
    // 0x0400014D
    int SegmentsPerCurve;
    // 0x0400014E
    float MINIMUM_SQR_DISTANCE;
    // 0x0400014F
    float DIVISION_THRESHOLD;
    // 0x04000150
    System.Collections.Generic.List<UnityEngine.Vector2> controlPoints;
    // 0x04000151
    int curveCount;
    // 0x06000211  slot 65535  RVA 0x03F31F48
    public void .ctor();
    // 0x06000212  slot 65535  RVA 0x03F31FD8
    public void SetControlPoints(System.Collections.Generic.List<UnityEngine.Vector2> newControlPoints);
    // 0x06000213  slot 65535  RVA 0x03F3209C
    public void SetControlPoints(UnityEngine.Vector2[] newControlPoints);
    // 0x06000214  slot 65535  RVA 0x03F32160
    public System.Collections.Generic.List<UnityEngine.Vector2> GetControlPoints();
    // 0x06000215  slot 65535  RVA 0x03F32168
    public void Interpolate(System.Collections.Generic.List<UnityEngine.Vector2> segmentPoints, float scale);
    // 0x06000216  slot 65535  RVA 0x03F32484
    public void SamplePoints(System.Collections.Generic.List<UnityEngine.Vector2> sourcePoints, float minSqrDistance, float maxSqrDistance, float scale);
    // 0x06000217  slot 65535  RVA 0x03F327F4
    public UnityEngine.Vector2 CalculateBezierPoint(int curveIndex, float t);
    // 0x06000218  slot 65535  RVA 0x03F329C0
    public System.Collections.Generic.List<UnityEngine.Vector2> GetDrawingPoints0();
    // 0x06000219  slot 65535  RVA 0x03F32AE4
    public System.Collections.Generic.List<UnityEngine.Vector2> GetDrawingPoints1();
    // 0x0600021A  slot 65535  RVA 0x03F32D58
    public System.Collections.Generic.List<UnityEngine.Vector2> GetDrawingPoints2();
    // 0x0600021B  slot 65535  RVA 0x03F32E60
    private System.Collections.Generic.List<UnityEngine.Vector2> FindDrawingPoints(int curveIndex);
    // 0x0600021C  slot 65535  RVA 0x03F32F7C
    private int FindDrawingPoints(int curveIndex, float t0, float t1, System.Collections.Generic.List<UnityEngine.Vector2> pointList, int insertionIndex);
    // 0x0600021D  slot 65535  RVA 0x03F32954
    private UnityEngine.Vector2 CalculateBezierPoint(float t, UnityEngine.Vector2 p0, UnityEngine.Vector2 p1, UnityEngine.Vector2 p2, UnityEngine.Vector2 p3);
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000065
  public class CableCurve
  {
    // 0x04000152
    UnityEngine.Vector2 m_start;
    // 0x04000153
    UnityEngine.Vector2 m_end;
    // 0x04000154
    float m_slack;
    // 0x04000155
    int m_steps;
    // 0x04000156
    bool m_regen;
    // 0x04000157
    UnityEngine.Vector2[] emptyCurve;
    // 0x04000158
    UnityEngine.Vector2[] points;
    // 0x0600021E  slot 65535  RVA 0x03F36F70
    public bool get_regenPoints();
    // 0x0600021F  slot 65535  RVA 0x03F36F78
    public void set_regenPoints(bool value);
    // 0x06000220  slot 65535  RVA 0x03F36F84
    public UnityEngine.Vector2 get_start();
    // 0x06000221  slot 65535  RVA 0x03F36F8C
    public void set_start(UnityEngine.Vector2 value);
    // 0x06000222  slot 65535  RVA 0x03F36FC4
    public UnityEngine.Vector2 get_end();
    // 0x06000223  slot 65535  RVA 0x03F36FCC
    public void set_end(UnityEngine.Vector2 value);
    // 0x06000224  slot 65535  RVA 0x03F37004
    public float get_slack();
    // 0x06000225  slot 65535  RVA 0x03F3700C
    public void set_slack(float value);
    // 0x06000226  slot 65535  RVA 0x03F37050
    public int get_steps();
    // 0x06000227  slot 65535  RVA 0x03F37058
    public void set_steps(int value);
    // 0x06000228  slot 65535  RVA 0x03F37098
    public UnityEngine.Vector2 get_midPoint();
    // 0x06000229  slot 65535  RVA 0x03F37154
    public void .ctor();
    // 0x0600022A  slot 65535  RVA 0x03F37218
    public void .ctor(UnityEngine.Vector2[] inputPoints);
    // 0x0600022B  slot 65535  RVA 0x03F3728C
    public void .ctor(System.Collections.Generic.List<UnityEngine.Vector2> inputPoints);
    // 0x0600022C  slot 65535  RVA 0x03F37358
    public void .ctor(UnityEngine.UI.Extensions.CableCurve v);
    // 0x0600022D  slot 65535  RVA 0x03F373BC
    public UnityEngine.Vector2[] Points();
    // 0x0600022E  slot 65535  RVA 0x03F37738
    private static void .cctor();
    // 0x1700005C
    public T regenPoints { get; set; }
    // 0x1700005D
    public T start { get; set; }
    // 0x1700005E
    public T end { get; set; }
    // 0x1700005F
    public T slack { get; set; }
    // 0x17000060
    public T steps { get; set; }
    // 0x17000061
    public T midPoint { get; set; }
  }
}

namespace UnityEngine.UI.Extensions
{
  // token 0x02000066
  internal sealed interface SetPropertyUtility
  {
    // 0x0600022F  slot 65535  RVA 0x0482C7D4
    public static bool SetColor(UnityEngine.Color currentValue, UnityEngine.Color newValue);
    // 0x06000230  slot 65535  no body
    public static bool SetStruct(T currentValue, T newValue);
    // 0x06000231  slot 65535  no body
    public static bool SetClass(T currentValue, T newValue);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000067
  public class VideoPlayableBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000159
    UnityEngine.Video.VideoPlayer videoPlayer;
    // 0x0400015A
    UnityEngine.Video.VideoClip videoClip;
    // 0x0400015B
    bool mute;
    // 0x0400015C
    bool loop;
    // 0x0400015D
    double preloadTime;
    // 0x0400015E
    double clipInTime;
    // 0x0400015F
    bool playedOnce;
    // 0x04000160
    bool preparing;
    // 0x06000232  slot 65535  RVA 0x0483979C
    public void PrepareVideo();
    // 0x06000233  slot 65535  RVA 0x04839B64
    private void LoopPointReached(UnityEngine.Video.VideoPlayer vp);
    // 0x06000234  slot 19  RVA 0x04839B74
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000235  slot 17  RVA 0x04839E70
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000236  slot 18  RVA 0x04839FC8
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000237  slot 20  RVA 0x0483A0F4
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000238  slot 13  RVA 0x0483A2E4
    public virtual void OnGraphStart(UnityEngine.Playables.Playable playable);
    // 0x06000239  slot 14  RVA 0x0483A2EC
    public virtual void OnGraphStop(UnityEngine.Playables.Playable playable);
    // 0x0600023A  slot 16  RVA 0x0483A324
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x0600023B  slot 65535  RVA 0x04839F20
    public void PlayVideo();
    // 0x0600023C  slot 65535  RVA 0x0483A068
    public void PauseVideo();
    // 0x0600023D  slot 65535  RVA 0x04839AD4
    public void StopVideo();
    // 0x0600023E  slot 65535  RVA 0x04839CF0
    private void SyncVideoToPlayable(UnityEngine.Playables.Playable playable);
    // 0x0600023F  slot 65535  RVA 0x0483A328
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000068
  public sealed class VideoSchedulerPlayableBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000161
    System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TimelineClip> m_Clips;
    // 0x04000162
    UnityEngine.Playables.PlayableDirector m_Director;
    // 0x06000240  slot 65535  RVA 0x0483A344
    internal UnityEngine.Playables.PlayableDirector get_director();
    // 0x06000241  slot 65535  RVA 0x0483A34C
    internal void set_director(UnityEngine.Playables.PlayableDirector value);
    // 0x06000242  slot 65535  RVA 0x0483A354
    internal System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TimelineClip> get_clips();
    // 0x06000243  slot 65535  RVA 0x0483A35C
    internal void set_clips(System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TimelineClip> value);
    // 0x06000244  slot 20  RVA 0x0483A364
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000245  slot 65535  RVA 0x0483A7F8
    public void .ctor();
    // 0x17000062
    public T director { get; set; }
    // 0x17000063
    public T clips { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000069
  public class VideoScriptPlayableAsset : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000163
    UnityEngine.ExposedReference<UnityEngine.Video.VideoPlayer> videoPlayer;
    // 0x04000164
    UnityEngine.Video.VideoClip videoClip;
    // 0x04000165
    bool mute;
    // 0x04000166
    bool loop;
    // 0x04000167
    double preloadTime;
    // 0x04000168
    double clipInTime;
    // 0x06000246  slot 6  RVA 0x0483A800
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x06000247  slot 65535  RVA 0x0483A958
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200006A
  public class VideoScriptPlayableTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000248  slot 23  RVA 0x0483A974
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000249  slot 65535  RVA 0x0483AAD8
    public void .ctor();
  }
}