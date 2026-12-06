// UnityEngine.ParticleSystemModule.dll (36 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  public sealed struct MainModule
  {
    // 0x04000001
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x06000034  slot 65535  RVA 0x04EEF0C4
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x06000035  slot 65535  RVA 0x04EEFF30
    public float get_duration();
    // 0x06000036  slot 65535  RVA 0x04EEFFB0
    public void set_duration(float value);
    // 0x06000037  slot 65535  RVA 0x04EF0050
    public bool get_loop();
    // 0x06000038  slot 65535  RVA 0x04EF00D0
    public MinMaxCurve get_startLifetime();
    // 0x06000039  slot 65535  RVA 0x04EF018C
    public MinMaxCurve get_startSpeed();
    // 0x0600003A  slot 65535  RVA 0x04EF0248
    public MinMaxCurve get_startSize();
    // 0x0600003B  slot 65535  RVA 0x04EF0304
    public MinMaxCurve get_startRotation();
    // 0x0600003C  slot 65535  RVA 0x04EF03C0
    public MinMaxGradient get_startColor();
    // 0x0600003D  slot 65535  RVA 0x04EF0494
    public MinMaxCurve get_gravityModifier();
    // 0x0600003E  slot 65535  RVA 0x04EF0550
    public UnityEngine.ParticleSystemSimulationSpace get_simulationSpace();
    // 0x0600003F  slot 65535  RVA 0x04EF05D0
    public float get_simulationSpeed();
    // 0x06000040  slot 65535  RVA 0x04EF0650
    public void set_simulationSpeed(float value);
    // 0x06000041  slot 65535  RVA 0x04EF06F0
    public bool get_useUnscaledTime();
    // 0x06000042  slot 65535  RVA 0x04EF0770
    public UnityEngine.ParticleSystemScalingMode get_scalingMode();
    // 0x06000043  slot 65535  RVA 0x04EF07F0
    public void set_scalingMode(UnityEngine.ParticleSystemScalingMode value);
    // 0x06000044  slot 65535  RVA 0x04EF0890
    public int get_maxParticles();
    // 0x06000045  slot 65535  RVA 0x04EF0910
    public void set_maxParticles(int value);
    // 0x06000046  slot 65535  RVA 0x04EEFF70
    private static float get_duration_Injected(MainModule _unity_self);
    // 0x06000047  slot 65535  RVA 0x04EF0000
    private static void set_duration_Injected(MainModule _unity_self, float value);
    // 0x06000048  slot 65535  RVA 0x04EF0090
    private static bool get_loop_Injected(MainModule _unity_self);
    // 0x06000049  slot 65535  RVA 0x04EF013C
    private static void get_startLifetime_Injected(MainModule _unity_self, MinMaxCurve ret);
    // 0x0600004A  slot 65535  RVA 0x04EF01F8
    private static void get_startSpeed_Injected(MainModule _unity_self, MinMaxCurve ret);
    // 0x0600004B  slot 65535  RVA 0x04EF02B4
    private static void get_startSize_Injected(MainModule _unity_self, MinMaxCurve ret);
    // 0x0600004C  slot 65535  RVA 0x04EF0370
    private static void get_startRotation_Injected(MainModule _unity_self, MinMaxCurve ret);
    // 0x0600004D  slot 65535  RVA 0x04EF0444
    private static void get_startColor_Injected(MainModule _unity_self, MinMaxGradient ret);
    // 0x0600004E  slot 65535  RVA 0x04EF0500
    private static void get_gravityModifier_Injected(MainModule _unity_self, MinMaxCurve ret);
    // 0x0600004F  slot 65535  RVA 0x04EF0590
    private static UnityEngine.ParticleSystemSimulationSpace get_simulationSpace_Injected(MainModule _unity_self);
    // 0x06000050  slot 65535  RVA 0x04EF0610
    private static float get_simulationSpeed_Injected(MainModule _unity_self);
    // 0x06000051  slot 65535  RVA 0x04EF06A0
    private static void set_simulationSpeed_Injected(MainModule _unity_self, float value);
    // 0x06000052  slot 65535  RVA 0x04EF0730
    private static bool get_useUnscaledTime_Injected(MainModule _unity_self);
    // 0x06000053  slot 65535  RVA 0x04EF07B0
    private static UnityEngine.ParticleSystemScalingMode get_scalingMode_Injected(MainModule _unity_self);
    // 0x06000054  slot 65535  RVA 0x04EF0840
    private static void set_scalingMode_Injected(MainModule _unity_self, UnityEngine.ParticleSystemScalingMode value);
    // 0x06000055  slot 65535  RVA 0x04EF08D0
    private static int get_maxParticles_Injected(MainModule _unity_self);
    // 0x06000056  slot 65535  RVA 0x04EF0960
    private static void set_maxParticles_Injected(MainModule _unity_self, int value);
    // 0x17000013
    public T duration { get; set; }
    // 0x17000014
    public T loop { get; set; }
    // 0x17000015
    public T startLifetime { get; set; }
    // 0x17000016
    public T startSpeed { get; set; }
    // 0x17000017
    public T startSize { get; set; }
    // 0x17000018
    public T startRotation { get; set; }
    // 0x17000019
    public T startColor { get; set; }
    // 0x1700001A
    public T gravityModifier { get; set; }
    // 0x1700001B
    public T simulationSpace { get; set; }
    // 0x1700001C
    public T simulationSpeed { get; set; }
    // 0x1700001D
    public ArrayType useUnscaledTime { get; set; }
    // 0x1700001E
    public FieldType scalingMode { get; set; }
    // 0x1700001F
    public ReturnType maxParticles { get; set; }
  }

  // token 0x02000004
  public sealed struct EmissionModule
  {
    // 0x04000002
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x06000057  slot 65535  RVA 0x04EEF0D0
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x06000058  slot 65535  RVA 0x04EEF474
    public bool get_enabled();
    // 0x06000059  slot 65535  RVA 0x04EEF4F4
    public MinMaxCurve get_rateOverTime();
    // 0x0600005A  slot 65535  RVA 0x04EEF5B0
    public MinMaxCurve get_rateOverDistance();
    // 0x0600005B  slot 65535  RVA 0x04EEF66C
    public int GetBursts(Burst[] bursts);
    // 0x0600005C  slot 65535  RVA 0x04EEF7F4
    public Burst GetBurst(int index);
    // 0x0600005D  slot 65535  RVA 0x04EEF7B4
    public int get_burstCount();
    // 0x0600005E  slot 65535  RVA 0x04EEF4B4
    private static bool get_enabled_Injected(EmissionModule _unity_self);
    // 0x0600005F  slot 65535  RVA 0x04EEF560
    private static void get_rateOverTime_Injected(EmissionModule _unity_self, MinMaxCurve ret);
    // 0x06000060  slot 65535  RVA 0x04EEF61C
    private static void get_rateOverDistance_Injected(EmissionModule _unity_self, MinMaxCurve ret);
    // 0x06000061  slot 65535  RVA 0x04EEF888
    private static void GetBurst_Injected(EmissionModule _unity_self, int index, Burst ret);
    // 0x06000062  slot 65535  RVA 0x04EEF8E0
    private static int get_burstCount_Injected(EmissionModule _unity_self);
    // 0x17000020
    public T enabled { get; set; }
    // 0x17000021
    public T rateOverTime { get; set; }
    // 0x17000022
    public T rateOverDistance { get; set; }
    // 0x17000023
    public T burstCount { get; set; }
  }

  // token 0x02000005
  public sealed struct ShapeModule
  {
    // 0x04000003
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x06000063  slot 65535  RVA 0x04EEF0DC
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x06000064  slot 65535  RVA 0x04EF1078
    public bool get_enabled();
    // 0x06000065  slot 65535  RVA 0x04EF10F8
    public UnityEngine.ParticleSystemShapeType get_shapeType();
    // 0x06000066  slot 65535  RVA 0x04EF1178
    public float get_radius();
    // 0x06000067  slot 65535  RVA 0x04EF11F8
    public float get_radiusThickness();
    // 0x06000068  slot 65535  RVA 0x04EF1278
    public float get_angle();
    // 0x06000069  slot 65535  RVA 0x04EF12F8
    public UnityEngine.ParticleSystemMeshShapeType get_meshShapeType();
    // 0x0600006A  slot 65535  RVA 0x04EF1378
    public UnityEngine.Mesh get_mesh();
    // 0x0600006B  slot 65535  RVA 0x04EF13F8
    public UnityEngine.SkinnedMeshRenderer get_skinnedMeshRenderer();
    // 0x0600006C  slot 65535  RVA 0x04EF1478
    public void set_skinnedMeshRenderer(UnityEngine.SkinnedMeshRenderer value);
    // 0x0600006D  slot 65535  RVA 0x04EF1518
    public float get_arc();
    // 0x0600006E  slot 65535  RVA 0x04EF1598
    public UnityEngine.Vector3 get_position();
    // 0x0600006F  slot 65535  RVA 0x04EF1648
    public UnityEngine.Vector3 get_rotation();
    // 0x06000070  slot 65535  RVA 0x04EF16F8
    public UnityEngine.Vector3 get_scale();
    // 0x06000071  slot 65535  RVA 0x04EF10B8
    private static bool get_enabled_Injected(ShapeModule _unity_self);
    // 0x06000072  slot 65535  RVA 0x04EF1138
    private static UnityEngine.ParticleSystemShapeType get_shapeType_Injected(ShapeModule _unity_self);
    // 0x06000073  slot 65535  RVA 0x04EF11B8
    private static float get_radius_Injected(ShapeModule _unity_self);
    // 0x06000074  slot 65535  RVA 0x04EF1238
    private static float get_radiusThickness_Injected(ShapeModule _unity_self);
    // 0x06000075  slot 65535  RVA 0x04EF12B8
    private static float get_angle_Injected(ShapeModule _unity_self);
    // 0x06000076  slot 65535  RVA 0x04EF1338
    private static UnityEngine.ParticleSystemMeshShapeType get_meshShapeType_Injected(ShapeModule _unity_self);
    // 0x06000077  slot 65535  RVA 0x04EF13B8
    private static UnityEngine.Mesh get_mesh_Injected(ShapeModule _unity_self);
    // 0x06000078  slot 65535  RVA 0x04EF1438
    private static UnityEngine.SkinnedMeshRenderer get_skinnedMeshRenderer_Injected(ShapeModule _unity_self);
    // 0x06000079  slot 65535  RVA 0x04EF14C8
    private static void set_skinnedMeshRenderer_Injected(ShapeModule _unity_self, UnityEngine.SkinnedMeshRenderer value);
    // 0x0600007A  slot 65535  RVA 0x04EF1558
    private static float get_arc_Injected(ShapeModule _unity_self);
    // 0x0600007B  slot 65535  RVA 0x04EF15F8
    private static void get_position_Injected(ShapeModule _unity_self, UnityEngine.Vector3 ret);
    // 0x0600007C  slot 65535  RVA 0x04EF16A8
    private static void get_rotation_Injected(ShapeModule _unity_self, UnityEngine.Vector3 ret);
    // 0x0600007D  slot 65535  RVA 0x04EF1758
    private static void get_scale_Injected(ShapeModule _unity_self, UnityEngine.Vector3 ret);
    // 0x17000024
    public T enabled { get; set; }
    // 0x17000025
    public T shapeType { get; set; }
    // 0x17000026
    public T radius { get; set; }
    // 0x17000027
    public T radiusThickness { get; set; }
    // 0x17000028
    public T angle { get; set; }
    // 0x17000029
    public T meshShapeType { get; set; }
    // 0x1700002A
    public T mesh { get; set; }
    // 0x1700002B
    public T skinnedMeshRenderer { get; set; }
    // 0x1700002C
    public T arc { get; set; }
    // 0x1700002D
    public T position { get; set; }
    // 0x1700002E
    public TProcessor rotation { get; set; }
    // 0x1700002F
    public ArrayType scale { get; set; }
  }

  // token 0x02000006
  public sealed struct SubEmittersModule
  {
    // 0x04000004
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x0600007E  slot 65535  RVA 0x04EEF130
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x0600007F  slot 65535  RVA 0x04EF18E4
    public int get_subEmittersCount();
    // 0x06000080  slot 65535  RVA 0x04EF1964
    public UnityEngine.ParticleSystem GetSubEmitterSystem(int index);
    // 0x06000081  slot 65535  RVA 0x04EF1924
    private static int get_subEmittersCount_Injected(SubEmittersModule _unity_self);
    // 0x06000082  slot 65535  RVA 0x04EF19B4
    private static UnityEngine.ParticleSystem GetSubEmitterSystem_Injected(SubEmittersModule _unity_self, int index);
    // 0x17000030
    public T subEmittersCount { get; set; }
  }

  // token 0x02000007
  public sealed struct TextureSheetAnimationModule
  {
    // 0x04000005
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x06000083  slot 65535  RVA 0x04EEF13C
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x06000084  slot 65535  RVA 0x04EF1A04
    public bool get_enabled();
    // 0x06000085  slot 65535  RVA 0x04EF1A84
    public int get_numTilesX();
    // 0x06000086  slot 65535  RVA 0x04EF1B04
    public int get_numTilesY();
    // 0x06000087  slot 65535  RVA 0x04EF1B84
    public UnityEngine.ParticleSystemAnimationType get_animation();
    // 0x06000088  slot 65535  RVA 0x04EF1C04
    public MinMaxCurve get_frameOverTime();
    // 0x06000089  slot 65535  RVA 0x04EF1CC0
    public int get_cycleCount();
    // 0x0600008A  slot 65535  RVA 0x04EF1D40
    public int get_rowIndex();
    // 0x0600008B  slot 65535  RVA 0x04EF1A44
    private static bool get_enabled_Injected(TextureSheetAnimationModule _unity_self);
    // 0x0600008C  slot 65535  RVA 0x04EF1AC4
    private static int get_numTilesX_Injected(TextureSheetAnimationModule _unity_self);
    // 0x0600008D  slot 65535  RVA 0x04EF1B44
    private static int get_numTilesY_Injected(TextureSheetAnimationModule _unity_self);
    // 0x0600008E  slot 65535  RVA 0x04EF1BC4
    private static UnityEngine.ParticleSystemAnimationType get_animation_Injected(TextureSheetAnimationModule _unity_self);
    // 0x0600008F  slot 65535  RVA 0x04EF1C70
    private static void get_frameOverTime_Injected(TextureSheetAnimationModule _unity_self, MinMaxCurve ret);
    // 0x06000090  slot 65535  RVA 0x04EF1D00
    private static int get_cycleCount_Injected(TextureSheetAnimationModule _unity_self);
    // 0x06000091  slot 65535  RVA 0x04EF1D80
    private static int get_rowIndex_Injected(TextureSheetAnimationModule _unity_self);
    // 0x17000031
    public T enabled { get; set; }
    // 0x17000032
    public T numTilesX { get; set; }
    // 0x17000033
    public T numTilesY { get; set; }
    // 0x17000034
    public T animation { get; set; }
    // 0x17000035
    public T frameOverTime { get; set; }
    // 0x17000036
    public T cycleCount { get; set; }
    // 0x17000037
    public T rowIndex { get; set; }
  }

  // token 0x02000008
  public sealed struct Particle
  {
    // 0x04000006
    UnityEngine.Vector3 m_Position;
    // 0x04000007
    UnityEngine.Vector3 m_Velocity;
    // 0x04000008
    UnityEngine.Vector3 m_AnimatedVelocity;
    // 0x04000009
    UnityEngine.Vector3 m_InitialVelocity;
    // 0x0400000A
    UnityEngine.Vector3 m_AxisOfRotation;
    // 0x0400000B
    UnityEngine.Vector3 m_Rotation;
    // 0x0400000C
    UnityEngine.Vector3 m_AngularVelocity;
    // 0x0400000D
    UnityEngine.Vector3 m_StartSize;
    // 0x0400000E
    UnityEngine.Color32 m_StartColor;
    // 0x0400000F
    uint m_RandomSeed;
    // 0x04000010
    uint m_ParentRandomSeed;
    // 0x04000011
    float m_Lifetime;
    // 0x04000012
    float m_StartLifetime;
    // 0x04000013
    int m_MeshIndex;
    // 0x04000014
    float m_EmitAccumulator0;
    // 0x04000015
    float m_EmitAccumulator1;
    // 0x04000016
    uint m_Flags;
    // 0x06000092  slot 65535  RVA 0x04EEE354
    public void set_lifetime(float value);
    // 0x06000093  slot 65535  RVA 0x04EF0F88
    public UnityEngine.Vector3 get_position();
    // 0x06000094  slot 65535  RVA 0x04EEE33C
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000095  slot 65535  RVA 0x04EEE348
    public void set_velocity(UnityEngine.Vector3 value);
    // 0x06000096  slot 65535  RVA 0x04EF0F94
    public float get_remainingLifetime();
    // 0x06000097  slot 65535  RVA 0x04EF0F80
    public void set_remainingLifetime(float value);
    // 0x06000098  slot 65535  RVA 0x04EF0F9C
    public float get_startLifetime();
    // 0x06000099  slot 65535  RVA 0x04EEE35C
    public void set_startLifetime(float value);
    // 0x0600009A  slot 65535  RVA 0x04EEE3C8
    public void set_startColor(UnityEngine.Color32 value);
    // 0x0600009B  slot 65535  RVA 0x04EEE3D0
    public void set_randomSeed(uint value);
    // 0x0600009C  slot 65535  RVA 0x04EEE364
    public void set_startSize(float value);
    // 0x0600009D  slot 65535  RVA 0x04EF0FA4
    public float get_rotation();
    // 0x0600009E  slot 65535  RVA 0x04EEE370
    public void set_rotation3D(UnityEngine.Vector3 value);
    // 0x0600009F  slot 65535  RVA 0x04EEE39C
    public void set_angularVelocity3D(UnityEngine.Vector3 value);
    // 0x060000A0  slot 65535  RVA 0x04EF0FB8
    public float GetCurrentSize(UnityEngine.ParticleSystem system);
    // 0x060000A1  slot 65535  RVA 0x04EF1010
    public UnityEngine.Color32 GetCurrentColor(UnityEngine.ParticleSystem system);
    // 0x17000038
    public void lifetime { get; set; }
    // 0x17000039
    public T position { get; set; }
    // 0x1700003A
    public void velocity { get; set; }
    // 0x1700003B
    public T remainingLifetime { get; set; }
    // 0x1700003C
    public T startLifetime { get; set; }
    // 0x1700003D
    public void startColor { get; set; }
    // 0x1700003E
    public void randomSeed { get; set; }
    // 0x1700003F
    public void startSize { get; set; }
    // 0x17000040
    public T rotation { get; set; }
    // 0x17000041
    public void rotation3D { get; set; }
    // 0x17000042
    public void angularVelocity3D { get; set; }
  }

  // token 0x02000009
  public sealed struct Burst
  {
    // 0x04000017
    float m_Time;
    // 0x04000018
    MinMaxCurve m_Count;
    // 0x04000019
    int m_RepeatCount;
    // 0x0400001A
    float m_RepeatInterval;
    // 0x0400001B
    float m_InvProbability;
    // 0x060000A2  slot 65535  RVA 0x04EEF2EC
    public float get_time();
    // 0x060000A3  slot 65535  RVA 0x04EEF2F4
    public void set_time(float value);
    // 0x060000A4  slot 65535  RVA 0x04EEF2FC
    public MinMaxCurve get_count();
    // 0x060000A5  slot 65535  RVA 0x04EEF30C
    public int get_cycleCount();
    // 0x060000A6  slot 65535  RVA 0x04EEF318
    public float get_repeatInterval();
    // 0x17000043
    public T time { get; set; }
    // 0x17000044
    public T count { get; set; }
    // 0x17000045
    public T cycleCount { get; set; }
    // 0x17000046
    public T repeatInterval { get; set; }
  }

  // token 0x0200000A
  public sealed struct MinMaxCurve
  {
    // 0x0400001C
    UnityEngine.ParticleSystemCurveMode m_Mode;
    // 0x0400001D
    float m_CurveMultiplier;
    // 0x0400001E
    UnityEngine.AnimationCurve m_CurveMin;
    // 0x0400001F
    UnityEngine.AnimationCurve m_CurveMax;
    // 0x04000020
    float m_ConstantMin;
    // 0x04000021
    float m_ConstantMax;
    // 0x060000A7  slot 65535  RVA 0x04EF09B0
    public void .ctor(float constant);
    // 0x060000A8  slot 65535  RVA 0x04EF09C4
    public UnityEngine.ParticleSystemCurveMode get_mode();
    // 0x060000A9  slot 65535  RVA 0x04EF09CC
    public UnityEngine.AnimationCurve get_curveMin();
    // 0x060000AA  slot 65535  RVA 0x04EF09D4
    public float get_constantMax();
    // 0x060000AB  slot 65535  RVA 0x04EF09DC
    public float get_constant();
    // 0x060000AC  slot 65535  RVA 0x04EF09E4
    public UnityEngine.AnimationCurve get_curve();
    // 0x060000AD  slot 65535  RVA 0x04EF09EC
    public float Evaluate(float time);
    // 0x060000AE  slot 65535  RVA 0x04EF09F4
    public float Evaluate(float time, float lerpFactor);
    // 0x060000AF  slot 65535  RVA 0x04EF0ACC
    public static MinMaxCurve op_Implicit(float constant);
    // 0x17000047
    public T mode { get; set; }
    // 0x17000048
    public T curveMin { get; set; }
    // 0x17000049
    public T constantMax { get; set; }
    // 0x1700004A
    public T constant { get; set; }
    // 0x1700004B
    public T curve { get; set; }
  }

  // token 0x0200000B
  public sealed struct MinMaxGradient
  {
    // 0x04000022
    UnityEngine.ParticleSystemGradientMode m_Mode;
    // 0x04000023
    UnityEngine.Gradient m_GradientMin;
    // 0x04000024
    UnityEngine.Gradient m_GradientMax;
    // 0x04000025
    UnityEngine.Color m_ColorMin;
    // 0x04000026
    UnityEngine.Color m_ColorMax;
    // 0x060000B0  slot 65535  RVA 0x04EF0AE0
    public UnityEngine.ParticleSystemGradientMode get_mode();
    // 0x060000B1  slot 65535  RVA 0x04EF0AE8
    public UnityEngine.Gradient get_gradientMax();
    // 0x060000B2  slot 65535  RVA 0x04EF0AF0
    public UnityEngine.Gradient get_gradientMin();
    // 0x060000B3  slot 65535  RVA 0x04EF0AF8
    public UnityEngine.Color get_colorMax();
    // 0x060000B4  slot 65535  RVA 0x04EF0B04
    public UnityEngine.Color get_colorMin();
    // 0x1700004C
    public T mode { get; set; }
    // 0x1700004D
    public T gradientMax { get; set; }
    // 0x1700004E
    public T gradientMin { get; set; }
    // 0x1700004F
    public T colorMax { get; set; }
    // 0x17000050
    public T colorMin { get; set; }
  }

  // token 0x0200000C
  public sealed struct EmitParams
  {
    // 0x04000027
    Particle m_Particle;
    // 0x04000028
    bool m_PositionSet;
    // 0x04000029
    bool m_VelocitySet;
    // 0x0400002A
    bool m_AxisOfRotationSet;
    // 0x0400002B
    bool m_RotationSet;
    // 0x0400002C
    bool m_AngularVelocitySet;
    // 0x0400002D
    bool m_StartSizeSet;
    // 0x0400002E
    bool m_StartColorSet;
    // 0x0400002F
    bool m_RandomSeedSet;
    // 0x04000030
    bool m_StartLifetimeSet;
    // 0x04000031
    bool m_MeshIndexSet;
    // 0x04000032
    bool m_ApplyShapeToPosition;
  }

  // token 0x0200000D
  public sealed struct VelocityOverLifetimeModule
  {
    // 0x04000033
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x060000B5  slot 65535  RVA 0x04EEF0E8
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x060000B6  slot 65535  RVA 0x04EF1DC0
    public bool get_enabled();
    // 0x060000B7  slot 65535  RVA 0x04EF1E40
    public MinMaxCurve get_x();
    // 0x060000B8  slot 65535  RVA 0x04EF1EFC
    public MinMaxCurve get_y();
    // 0x060000B9  slot 65535  RVA 0x04EF1FB8
    public MinMaxCurve get_z();
    // 0x060000BA  slot 65535  RVA 0x04EF2074
    public MinMaxCurve get_orbitalX();
    // 0x060000BB  slot 65535  RVA 0x04EF2130
    public MinMaxCurve get_orbitalY();
    // 0x060000BC  slot 65535  RVA 0x04EF21EC
    public MinMaxCurve get_orbitalZ();
    // 0x060000BD  slot 65535  RVA 0x04EF22A8
    public MinMaxCurve get_orbitalOffsetX();
    // 0x060000BE  slot 65535  RVA 0x04EF2364
    public MinMaxCurve get_orbitalOffsetY();
    // 0x060000BF  slot 65535  RVA 0x04EF2420
    public MinMaxCurve get_orbitalOffsetZ();
    // 0x060000C0  slot 65535  RVA 0x04EF24DC
    public MinMaxCurve get_radial();
    // 0x060000C1  slot 65535  RVA 0x04EF2598
    public MinMaxCurve get_speedModifier();
    // 0x060000C2  slot 65535  RVA 0x04EF1E00
    private static bool get_enabled_Injected(VelocityOverLifetimeModule _unity_self);
    // 0x060000C3  slot 65535  RVA 0x04EF1EAC
    private static void get_x_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000C4  slot 65535  RVA 0x04EF1F68
    private static void get_y_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000C5  slot 65535  RVA 0x04EF2024
    private static void get_z_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000C6  slot 65535  RVA 0x04EF20E0
    private static void get_orbitalX_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000C7  slot 65535  RVA 0x04EF219C
    private static void get_orbitalY_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000C8  slot 65535  RVA 0x04EF2258
    private static void get_orbitalZ_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000C9  slot 65535  RVA 0x04EF2314
    private static void get_orbitalOffsetX_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000CA  slot 65535  RVA 0x04EF23D0
    private static void get_orbitalOffsetY_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000CB  slot 65535  RVA 0x04EF248C
    private static void get_orbitalOffsetZ_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000CC  slot 65535  RVA 0x04EF2548
    private static void get_radial_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000CD  slot 65535  RVA 0x04EF2604
    private static void get_speedModifier_Injected(VelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x17000051
    public T enabled { get; set; }
    // 0x17000052
    public T x { get; set; }
    // 0x17000053
    public T y { get; set; }
    // 0x17000054
    public T z { get; set; }
    // 0x17000055
    public T orbitalX { get; set; }
    // 0x17000056
    public T orbitalY { get; set; }
    // 0x17000057
    public T orbitalZ { get; set; }
    // 0x17000058
    public T orbitalOffsetX { get; set; }
    // 0x17000059
    public T orbitalOffsetY { get; set; }
    // 0x1700005A
    public T orbitalOffsetZ { get; set; }
    // 0x1700005B
    public T radial { get; set; }
    // 0x1700005C
    public TProcessor speedModifier { get; set; }
  }

  // token 0x0200000E
  public sealed struct LimitVelocityOverLifetimeModule
  {
    // 0x04000034
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x060000CE  slot 65535  RVA 0x04EEF0F4
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x060000CF  slot 65535  RVA 0x04EEFA40
    public bool get_enabled();
    // 0x060000D0  slot 65535  RVA 0x04EEFAC0
    public MinMaxCurve get_limitX();
    // 0x060000D1  slot 65535  RVA 0x04EEFB7C
    public MinMaxCurve get_limitY();
    // 0x060000D2  slot 65535  RVA 0x04EEFC38
    public MinMaxCurve get_limitZ();
    // 0x060000D3  slot 65535  RVA 0x04EEFCF4
    public float get_limitMultiplier();
    // 0x060000D4  slot 65535  RVA 0x04EEFD74
    public float get_dampen();
    // 0x060000D5  slot 65535  RVA 0x04EEFDF4
    public bool get_separateAxes();
    // 0x060000D6  slot 65535  RVA 0x04EEFE74
    public MinMaxCurve get_drag();
    // 0x060000D7  slot 65535  RVA 0x04EEFA80
    private static bool get_enabled_Injected(LimitVelocityOverLifetimeModule _unity_self);
    // 0x060000D8  slot 65535  RVA 0x04EEFB2C
    private static void get_limitX_Injected(LimitVelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000D9  slot 65535  RVA 0x04EEFBE8
    private static void get_limitY_Injected(LimitVelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000DA  slot 65535  RVA 0x04EEFCA4
    private static void get_limitZ_Injected(LimitVelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x060000DB  slot 65535  RVA 0x04EEFD34
    private static float get_limitMultiplier_Injected(LimitVelocityOverLifetimeModule _unity_self);
    // 0x060000DC  slot 65535  RVA 0x04EEFDB4
    private static float get_dampen_Injected(LimitVelocityOverLifetimeModule _unity_self);
    // 0x060000DD  slot 65535  RVA 0x04EEFE34
    private static bool get_separateAxes_Injected(LimitVelocityOverLifetimeModule _unity_self);
    // 0x060000DE  slot 65535  RVA 0x04EEFEE0
    private static void get_drag_Injected(LimitVelocityOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x1700005D
    public T enabled { get; set; }
    // 0x1700005E
    public T limitX { get; set; }
    // 0x1700005F
    public T limitY { get; set; }
    // 0x17000060
    public T limitZ { get; set; }
    // 0x17000061
    public T limitMultiplier { get; set; }
    // 0x17000062
    public T dampen { get; set; }
    // 0x17000063
    public T separateAxes { get; set; }
    // 0x17000064
    public T drag { get; set; }
  }

  // token 0x0200000F
  public sealed struct ColorOverLifetimeModule
  {
    // 0x04000035
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x060000DF  slot 65535  RVA 0x04EEF100
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x060000E0  slot 65535  RVA 0x04EEF320
    public bool get_enabled();
    // 0x060000E1  slot 65535  RVA 0x04EEF3A0
    public MinMaxGradient get_color();
    // 0x060000E2  slot 65535  RVA 0x04EEF360
    private static bool get_enabled_Injected(ColorOverLifetimeModule _unity_self);
    // 0x060000E3  slot 65535  RVA 0x04EEF424
    private static void get_color_Injected(ColorOverLifetimeModule _unity_self, MinMaxGradient ret);
    // 0x17000065
    public T enabled { get; set; }
    // 0x17000066
    public T color { get; set; }
  }

  // token 0x02000010
  public sealed struct SizeOverLifetimeModule
  {
    // 0x04000036
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x060000E4  slot 65535  RVA 0x04EEF10C
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x060000E5  slot 65535  RVA 0x04EF17A8
    public bool get_enabled();
    // 0x060000E6  slot 65535  RVA 0x04EF1828
    public MinMaxCurve get_size();
    // 0x060000E7  slot 65535  RVA 0x04EF17E8
    private static bool get_enabled_Injected(SizeOverLifetimeModule _unity_self);
    // 0x060000E8  slot 65535  RVA 0x04EF1894
    private static void get_size_Injected(SizeOverLifetimeModule _unity_self, MinMaxCurve ret);
    // 0x17000067
    public T enabled { get; set; }
    // 0x17000068
    public T size { get; set; }
  }

  // token 0x02000011
  public sealed struct ExternalForcesModule
  {
    // 0x04000037
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x060000E9  slot 65535  RVA 0x04EEF118
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x060000EA  slot 65535  RVA 0x04EEF920
    public void AddInfluence(UnityEngine.ParticleSystemForceField field);
    // 0x060000EB  slot 65535  RVA 0x04EEF9C0
    public void RemoveAllInfluences();
    // 0x060000EC  slot 65535  RVA 0x04EEF970
    private static void AddInfluence_Injected(ExternalForcesModule _unity_self, UnityEngine.ParticleSystemForceField field);
    // 0x060000ED  slot 65535  RVA 0x04EEFA00
    private static void RemoveAllInfluences_Injected(ExternalForcesModule _unity_self);
  }

  // token 0x02000012
  public sealed struct NoiseModule
  {
    // 0x04000038
    UnityEngine.ParticleSystem m_ParticleSystem;
    // 0x060000EE  slot 65535  RVA 0x04EEF124
    internal void .ctor(UnityEngine.ParticleSystem particleSystem);
    // 0x060000EF  slot 65535  RVA 0x04EF0B10
    public bool get_enabled();
    // 0x060000F0  slot 65535  RVA 0x04EF0B90
    public bool get_separateAxes();
    // 0x060000F1  slot 65535  RVA 0x04EF0C10
    public MinMaxCurve get_strength();
    // 0x060000F2  slot 65535  RVA 0x04EF0CCC
    public MinMaxCurve get_strengthX();
    // 0x060000F3  slot 65535  RVA 0x04EF0D88
    public MinMaxCurve get_strengthY();
    // 0x060000F4  slot 65535  RVA 0x04EF0E44
    public MinMaxCurve get_strengthZ();
    // 0x060000F5  slot 65535  RVA 0x04EF0F00
    public float get_frequency();
    // 0x060000F6  slot 65535  RVA 0x04EF0B50
    private static bool get_enabled_Injected(NoiseModule _unity_self);
    // 0x060000F7  slot 65535  RVA 0x04EF0BD0
    private static bool get_separateAxes_Injected(NoiseModule _unity_self);
    // 0x060000F8  slot 65535  RVA 0x04EF0C7C
    private static void get_strength_Injected(NoiseModule _unity_self, MinMaxCurve ret);
    // 0x060000F9  slot 65535  RVA 0x04EF0D38
    private static void get_strengthX_Injected(NoiseModule _unity_self, MinMaxCurve ret);
    // 0x060000FA  slot 65535  RVA 0x04EF0DF4
    private static void get_strengthY_Injected(NoiseModule _unity_self, MinMaxCurve ret);
    // 0x060000FB  slot 65535  RVA 0x04EF0EB0
    private static void get_strengthZ_Injected(NoiseModule _unity_self, MinMaxCurve ret);
    // 0x060000FC  slot 65535  RVA 0x04EF0F40
    private static float get_frequency_Injected(NoiseModule _unity_self);
    // 0x17000069
    public T enabled { get; set; }
    // 0x1700006A
    public T separateAxes { get; set; }
    // 0x1700006B
    public T strength { get; set; }
    // 0x1700006C
    public T strengthX { get; set; }
    // 0x1700006D
    public T strengthY { get; set; }
    // 0x1700006E
    public T strengthZ { get; set; }
    // 0x1700006F
    public T frequency { get; set; }
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed class ParticleSystem : UnityEngine.Component
  {
    // 0x06000001  slot 65535  RVA 0x04EEE224
    public void Emit(UnityEngine.Vector3 position, UnityEngine.Vector3 velocity, float size, float lifetime, UnityEngine.Color32 color);
    // 0x06000002  slot 65535  RVA 0x04EEE428
    public void Emit(Particle particle);
    // 0x06000003  slot 65535  RVA 0x04EEE478
    public bool get_isPlaying();
    // 0x06000004  slot 65535  RVA 0x04EEE4B8
    public bool get_isStopped();
    // 0x06000005  slot 65535  RVA 0x04EEE4F8
    public bool get_isPaused();
    // 0x06000006  slot 65535  RVA 0x04EEE538
    public int get_particleCount();
    // 0x06000007  slot 65535  RVA 0x04EEE578
    public float get_time();
    // 0x06000008  slot 65535  RVA 0x04EEE5B8
    public uint get_randomSeed();
    // 0x06000009  slot 65535  RVA 0x04EEE5F8
    public void set_randomSeed(uint value);
    // 0x0600000A  slot 65535  RVA 0x04EEE648
    public bool get_useAutoRandomSeed();
    // 0x0600000B  slot 65535  RVA 0x04EEE688
    public void set_useAutoRandomSeed(bool value);
    // 0x0600000C  slot 65535  RVA 0x04EEE6D8
    public static int GetActiveGpuParticlesCount();
    // 0x0600000D  slot 65535  RVA 0x04EEE70C
    private static void GetActiveGpuParticlesNoAlloc(UnityEngine.ParticleSystem[] particleSystems);
    // 0x0600000E  slot 65535  RVA 0x04EEE74C
    public static void GetActiveGpuParticles(System.Collections.Generic.List<UnityEngine.ParticleSystem> particleSystems);
    // 0x0600000F  slot 65535  RVA 0x04EEE888
    internal float GetParticleCurrentSize(Particle particle);
    // 0x06000010  slot 65535  RVA 0x04EEE8D8
    internal UnityEngine.Color32 GetParticleCurrentColor(Particle particle);
    // 0x06000011  slot 65535  RVA 0x04EEE990
    public void SetParticles(Particle[] particles, int size, int offset);
    // 0x06000012  slot 65535  RVA 0x04EEE9F8
    public void SetParticles(Particle[] particles, int size);
    // 0x06000013  slot 65535  RVA 0x04EEEA54
    public int GetParticles(Particle[] particles, int size, int offset);
    // 0x06000014  slot 65535  RVA 0x04EEEABC
    public int GetParticles(Particle[] particles, int size);
    // 0x06000015  slot 65535  RVA 0x04EEEB18
    public int GetParticles(Particle[] particles);
    // 0x06000016  slot 65535  RVA 0x04EEEB70
    public void SetCustomParticleData(System.Collections.Generic.List<UnityEngine.Vector4> customData, UnityEngine.ParticleSystemCustomData streamIndex);
    // 0x06000017  slot 65535  RVA 0x04EEEBC8
    public int GetCustomParticleData(System.Collections.Generic.List<UnityEngine.Vector4> customData, UnityEngine.ParticleSystemCustomData streamIndex);
    // 0x06000018  slot 65535  RVA 0x04EEEC20
    public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep);
    // 0x06000019  slot 65535  RVA 0x04EEEC98
    public void Simulate(float t, bool withChildren, bool restart);
    // 0x0600001A  slot 65535  RVA 0x04EEED04
    public void Play(bool withChildren);
    // 0x0600001B  slot 65535  RVA 0x04EEED54
    public void Play();
    // 0x0600001C  slot 65535  RVA 0x04EEED98
    public void Pause(bool withChildren);
    // 0x0600001D  slot 65535  RVA 0x04EEEDE8
    public void Pause();
    // 0x0600001E  slot 65535  RVA 0x04EEEE2C
    public void Stop(bool withChildren, UnityEngine.ParticleSystemStopBehavior stopBehavior);
    // 0x0600001F  slot 65535  RVA 0x04EEEE84
    public void Stop(bool withChildren);
    // 0x06000020  slot 65535  RVA 0x04EEEED8
    public void Stop();
    // 0x06000021  slot 65535  RVA 0x04EEEF20
    public void Clear(bool withChildren);
    // 0x06000022  slot 65535  RVA 0x04EEEF70
    public void Emit(int count);
    // 0x06000023  slot 65535  RVA 0x04EEEFC0
    private void Emit_Internal(int count);
    // 0x06000024  slot 65535  RVA 0x04EEF010
    public void Emit(EmitParams emitParams, int count);
    // 0x06000025  slot 65535  RVA 0x04EEE3D8
    private void EmitOld_Internal(Particle particle);
    // 0x06000026  slot 65535  RVA 0x04EEF0C0
    public MainModule get_main();
    // 0x06000027  slot 65535  RVA 0x04EEF0CC
    public EmissionModule get_emission();
    // 0x06000028  slot 65535  RVA 0x04EEF0D8
    public ShapeModule get_shape();
    // 0x06000029  slot 65535  RVA 0x04EEF0E4
    public VelocityOverLifetimeModule get_velocityOverLifetime();
    // 0x0600002A  slot 65535  RVA 0x04EEF0F0
    public LimitVelocityOverLifetimeModule get_limitVelocityOverLifetime();
    // 0x0600002B  slot 65535  RVA 0x04EEF0FC
    public ColorOverLifetimeModule get_colorOverLifetime();
    // 0x0600002C  slot 65535  RVA 0x04EEF108
    public SizeOverLifetimeModule get_sizeOverLifetime();
    // 0x0600002D  slot 65535  RVA 0x04EEF114
    public ExternalForcesModule get_externalForces();
    // 0x0600002E  slot 65535  RVA 0x04EEF120
    public NoiseModule get_noise();
    // 0x0600002F  slot 65535  RVA 0x04EEF12C
    public SubEmittersModule get_subEmitters();
    // 0x06000030  slot 65535  RVA 0x04EEF138
    public TextureSheetAnimationModule get_textureSheetAnimation();
    // 0x06000031  slot 65535  RVA 0x04EEF144
    public void .ctor();
    // 0x06000032  slot 65535  RVA 0x04EEE938
    private void GetParticleCurrentColor_Injected(Particle particle, UnityEngine.Color32 ret);
    // 0x06000033  slot 65535  RVA 0x04EEF068
    private void Emit_Injected(EmitParams emitParams, int count);
    // 0x17000001
    public T isPlaying { get; set; }
    // 0x17000002
    public T isStopped { get; set; }
    // 0x17000003
    public T isPaused { get; set; }
    // 0x17000004
    public T particleCount { get; set; }
    // 0x17000005
    public T time { get; set; }
    // 0x17000006
    public T randomSeed { get; set; }
    // 0x17000007
    public T useAutoRandomSeed { get; set; }
    // 0x17000008
    public T main { get; set; }
    // 0x17000009
    public T emission { get; set; }
    // 0x1700000A
    public T shape { get; set; }
    // 0x1700000B
    public T velocityOverLifetime { get; set; }
    // 0x1700000C
    public T limitVelocityOverLifetime { get; set; }
    // 0x1700000D
    public T colorOverLifetime { get; set; }
    // 0x1700000E
    public T sizeOverLifetime { get; set; }
    // 0x1700000F
    public T externalForces { get; set; }
    // 0x17000010
    public T noise { get; set; }
    // 0x17000011
    public T subEmitters { get; set; }
    // 0x17000012
    public T textureSheetAnimation { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000013
  public sealed interface ParticlePhysicsExtensions
  {
    // 0x060000FD  slot 65535  RVA 0x04EEE174
    public static int GetCollisionEvents(UnityEngine.ParticleSystem ps, UnityEngine.GameObject go, System.Collections.Generic.List<UnityEngine.ParticleCollisionEvent> collisionEvents);
  }
}

namespace UnityEngine
{
  // token 0x02000014
  public sealed enum ParticleSystemRenderMode
  {
    // 0x04000039
    int value__;
    // 0x0400003A
    UnityEngine.ParticleSystemRenderMode Billboard;
    // 0x0400003B
    UnityEngine.ParticleSystemRenderMode Stretch;
    // 0x0400003C
    UnityEngine.ParticleSystemRenderMode HorizontalBillboard;
    // 0x0400003D
    UnityEngine.ParticleSystemRenderMode VerticalBillboard;
    // 0x0400003E
    UnityEngine.ParticleSystemRenderMode Mesh;
    // 0x0400003F
    UnityEngine.ParticleSystemRenderMode None;
  }
}

namespace UnityEngine
{
  // token 0x02000015
  public sealed enum ParticleSystemCurveMode
  {
    // 0x04000040
    int value__;
    // 0x04000041
    UnityEngine.ParticleSystemCurveMode Constant;
    // 0x04000042
    UnityEngine.ParticleSystemCurveMode Curve;
    // 0x04000043
    UnityEngine.ParticleSystemCurveMode TwoCurves;
    // 0x04000044
    UnityEngine.ParticleSystemCurveMode TwoConstants;
  }
}

namespace UnityEngine
{
  // token 0x02000016
  public sealed enum ParticleSystemGradientMode
  {
    // 0x04000045
    int value__;
    // 0x04000046
    UnityEngine.ParticleSystemGradientMode Color;
    // 0x04000047
    UnityEngine.ParticleSystemGradientMode Gradient;
    // 0x04000048
    UnityEngine.ParticleSystemGradientMode TwoColors;
    // 0x04000049
    UnityEngine.ParticleSystemGradientMode TwoGradients;
    // 0x0400004A
    UnityEngine.ParticleSystemGradientMode RandomColor;
  }
}

namespace UnityEngine
{
  // token 0x02000017
  public sealed enum ParticleSystemShapeType
  {
    // 0x0400004B
    int value__;
    // 0x0400004C
    UnityEngine.ParticleSystemShapeType Sphere;
    // 0x0400004D
    UnityEngine.ParticleSystemShapeType SphereShell;
    // 0x0400004E
    UnityEngine.ParticleSystemShapeType Hemisphere;
    // 0x0400004F
    UnityEngine.ParticleSystemShapeType HemisphereShell;
    // 0x04000050
    UnityEngine.ParticleSystemShapeType Cone;
    // 0x04000051
    UnityEngine.ParticleSystemShapeType Box;
    // 0x04000052
    UnityEngine.ParticleSystemShapeType Mesh;
    // 0x04000053
    UnityEngine.ParticleSystemShapeType ConeShell;
    // 0x04000054
    UnityEngine.ParticleSystemShapeType ConeVolume;
    // 0x04000055
    UnityEngine.ParticleSystemShapeType ConeVolumeShell;
    // 0x04000056
    UnityEngine.ParticleSystemShapeType Circle;
    // 0x04000057
    UnityEngine.ParticleSystemShapeType CircleEdge;
    // 0x04000058
    UnityEngine.ParticleSystemShapeType SingleSidedEdge;
    // 0x04000059
    UnityEngine.ParticleSystemShapeType MeshRenderer;
    // 0x0400005A
    UnityEngine.ParticleSystemShapeType SkinnedMeshRenderer;
    // 0x0400005B
    UnityEngine.ParticleSystemShapeType BoxShell;
    // 0x0400005C
    UnityEngine.ParticleSystemShapeType BoxEdge;
    // 0x0400005D
    UnityEngine.ParticleSystemShapeType Donut;
    // 0x0400005E
    UnityEngine.ParticleSystemShapeType Rectangle;
    // 0x0400005F
    UnityEngine.ParticleSystemShapeType Sprite;
    // 0x04000060
    UnityEngine.ParticleSystemShapeType SpriteRenderer;
  }
}

namespace UnityEngine
{
  // token 0x02000018
  public sealed enum ParticleSystemMeshShapeType
  {
    // 0x04000061
    int value__;
    // 0x04000062
    UnityEngine.ParticleSystemMeshShapeType Vertex;
    // 0x04000063
    UnityEngine.ParticleSystemMeshShapeType Edge;
    // 0x04000064
    UnityEngine.ParticleSystemMeshShapeType Triangle;
  }
}

namespace UnityEngine
{
  // token 0x02000019
  public sealed enum ParticleSystemAnimationType
  {
    // 0x04000065
    int value__;
    // 0x04000066
    UnityEngine.ParticleSystemAnimationType WholeSheet;
    // 0x04000067
    UnityEngine.ParticleSystemAnimationType SingleRow;
  }
}

namespace UnityEngine
{
  // token 0x0200001A
  public sealed enum ParticleSystemSimulationSpace
  {
    // 0x04000068
    int value__;
    // 0x04000069
    UnityEngine.ParticleSystemSimulationSpace Local;
    // 0x0400006A
    UnityEngine.ParticleSystemSimulationSpace World;
    // 0x0400006B
    UnityEngine.ParticleSystemSimulationSpace Custom;
  }
}

namespace UnityEngine
{
  // token 0x0200001B
  public sealed enum ParticleSystemStopBehavior
  {
    // 0x0400006C
    int value__;
    // 0x0400006D
    UnityEngine.ParticleSystemStopBehavior StopEmittingAndClear;
    // 0x0400006E
    UnityEngine.ParticleSystemStopBehavior StopEmitting;
  }
}

namespace UnityEngine
{
  // token 0x0200001C
  public sealed enum ParticleSystemScalingMode
  {
    // 0x0400006F
    int value__;
    // 0x04000070
    UnityEngine.ParticleSystemScalingMode Hierarchy;
    // 0x04000071
    UnityEngine.ParticleSystemScalingMode Local;
    // 0x04000072
    UnityEngine.ParticleSystemScalingMode Shape;
  }
}

namespace UnityEngine
{
  // token 0x0200001D
  public sealed enum ParticleSystemCustomData
  {
    // 0x04000073
    int value__;
    // 0x04000074
    UnityEngine.ParticleSystemCustomData Custom1;
    // 0x04000075
    UnityEngine.ParticleSystemCustomData Custom2;
  }
}

namespace UnityEngine
{
  // token 0x0200001E
  public sealed class ParticleSystemRenderer : UnityEngine.Renderer
  {
    // 0x060000FE  slot 65535  RVA 0x04EEF14C
    public UnityEngine.ParticleSystemRenderMode get_renderMode();
    // 0x060000FF  slot 65535  RVA 0x04EEF18C
    public float get_lengthScale();
    // 0x06000100  slot 65535  RVA 0x04EEF1CC
    public float get_velocityScale();
    // 0x06000101  slot 65535  RVA 0x04EEF20C
    public UnityEngine.Mesh get_mesh();
    // 0x06000102  slot 65535  RVA 0x04EEF24C
    public void set_mesh(UnityEngine.Mesh value);
    // 0x06000103  slot 65535  RVA 0x04EEF29C
    public int GetMeshes(UnityEngine.Mesh[] meshes);
    // 0x17000070
    public T renderMode { get; set; }
    // 0x17000071
    public T lengthScale { get; set; }
    // 0x17000072
    public T velocityScale { get; set; }
    // 0x17000073
    public T mesh { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200001F
  public sealed struct ParticleCollisionEvent
  {
    // 0x04000076
    UnityEngine.Vector3 m_Intersection;
    // 0x04000077
    UnityEngine.Vector3 m_Normal;
    // 0x04000078
    UnityEngine.Vector3 m_Velocity;
    // 0x04000079
    int m_ColliderInstanceID;
    // 0x06000104  slot 65535  RVA 0x04EEE150
    public UnityEngine.Vector3 get_intersection();
    // 0x06000105  slot 65535  RVA 0x04EEE15C
    public UnityEngine.Vector3 get_normal();
    // 0x06000106  slot 65535  RVA 0x04EEE168
    public UnityEngine.Vector3 get_velocity();
    // 0x17000074
    public T intersection { get; set; }
    // 0x17000075
    public T normal { get; set; }
    // 0x17000076
    public T velocity { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000020
  internal class ParticleSystemExtensionsImpl
  {
    // 0x06000107  slot 65535  RVA 0x04EEE1CC
    internal static int GetCollisionEvents(UnityEngine.ParticleSystem ps, UnityEngine.GameObject go, System.Collections.Generic.List<UnityEngine.ParticleCollisionEvent> collisionEvents);
  }
}

namespace UnityEngine
{
  // token 0x02000021
  public class ParticleSystemForceField : UnityEngine.Behaviour
  {
  }
}

namespace UnityEngine.ParticleSystemJobs
{
  // token 0x02000022
  public sealed struct ParticleSystemNativeArray3
  {
    // 0x0400007A
    Unity.Collections.NativeArray<float> x;
    // 0x0400007B
    Unity.Collections.NativeArray<float> y;
    // 0x0400007C
    Unity.Collections.NativeArray<float> z;
  }
}

namespace UnityEngine.ParticleSystemJobs
{
  // token 0x02000023
  public sealed struct ParticleSystemNativeArray4
  {
    // 0x0400007D
    Unity.Collections.NativeArray<float> x;
    // 0x0400007E
    Unity.Collections.NativeArray<float> y;
    // 0x0400007F
    Unity.Collections.NativeArray<float> z;
    // 0x04000080
    Unity.Collections.NativeArray<float> w;
  }
}

namespace UnityEngine.ParticleSystemJobs
{
  // token 0x02000024
  public sealed struct ParticleSystemJobData
  {
    // 0x04000081
    int <count>k__BackingField;
    // 0x04000082
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray3 <positions>k__BackingField;
    // 0x04000083
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray3 <velocities>k__BackingField;
    // 0x04000084
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray3 <axisOfRotations>k__BackingField;
    // 0x04000085
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray3 <rotations>k__BackingField;
    // 0x04000086
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray3 <rotationalSpeeds>k__BackingField;
    // 0x04000087
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray3 <sizes>k__BackingField;
    // 0x04000088
    Unity.Collections.NativeArray<UnityEngine.Color32> <startColors>k__BackingField;
    // 0x04000089
    Unity.Collections.NativeArray<float> <aliveTimePercent>k__BackingField;
    // 0x0400008A
    Unity.Collections.NativeArray<float> <inverseStartLifetimes>k__BackingField;
    // 0x0400008B
    Unity.Collections.NativeArray<uint> <randomSeeds>k__BackingField;
    // 0x0400008C
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray4 <customData1>k__BackingField;
    // 0x0400008D
    UnityEngine.ParticleSystemJobs.ParticleSystemNativeArray4 <customData2>k__BackingField;
    // 0x0400008E
    Unity.Collections.NativeArray<int> <meshIndices>k__BackingField;
  }
}