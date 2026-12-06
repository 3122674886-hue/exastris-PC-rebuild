// BezierSolution.Runtime.dll (29 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace BezierSolution
{
  // token 0x02000002
  public class MinMaxRangeAttribute : UnityEngine.PropertyAttribute
  {
    // 0x04000001
    float min;
    // 0x04000002
    float max;
    // 0x06000001  slot 65535  RVA 0x04E3FF1C
    public void .ctor(float min, float max);
  }
}

  // token 0x02000004
  public sealed enum HandleMode
  {
    // 0x0400000F
    int value__;
    // 0x04000010
    HandleMode Free;
    // 0x04000011
    HandleMode Aligned;
    // 0x04000012
    HandleMode Mirrored;
  }

  // token 0x02000005
  public sealed struct ExtraData
  {
    // 0x04000013
    float c1;
    // 0x04000014
    float c2;
    // 0x04000015
    float c3;
    // 0x04000016
    float c4;
    // 0x06000030  slot 65535  RVA 0x04E40634
    public void .ctor(float c1, float c2, float c3, float c4);
    // 0x06000031  slot 65535  RVA 0x04E40640
    public static ExtraData LerpUnclamped(ExtraData a, ExtraData b, float t);
    // 0x06000032  slot 65535  RVA 0x04E3E7C4
    public static ExtraData op_Implicit(UnityEngine.Quaternion q);
    // 0x06000033  slot 65535  RVA 0x04E40678
    public static UnityEngine.Vector4 op_Implicit(ExtraData v);
    // 0x06000034  slot 65535  RVA 0x04E3E794
    public static UnityEngine.Quaternion op_Implicit(ExtraData v);
    // 0x06000035  slot 65535  RVA 0x04E375FC
    public static bool op_Equality(ExtraData d1, ExtraData d2);
    // 0x06000036  slot 0  RVA 0x04E406A8
    public virtual bool Equals(object obj);
    // 0x06000037  slot 2  RVA 0x04E4076C
    public virtual int GetHashCode();
    // 0x06000038  slot 3  RVA 0x04E407BC
    public virtual string ToString();
  }

namespace BezierSolution
{
  // token 0x02000003
  public class BezierPoint : UnityEngine.MonoBehaviour
  {
    // 0x04000003
    UnityEngine.Vector3 m_position;
    // 0x04000004
    UnityEngine.Vector3 m_precedingControlPointLocalPosition;
    // 0x04000005
    UnityEngine.Vector3 m_precedingControlPointPosition;
    // 0x04000006
    UnityEngine.Vector3 m_followingControlPointLocalPosition;
    // 0x04000007
    UnityEngine.Vector3 m_followingControlPointPosition;
    // 0x04000008
    HandleMode m_handleMode;
    // 0x04000009
    UnityEngine.Vector3 m_normal;
    // 0x0400000A
    float m_autoCalculatedNormalAngleOffset;
    // 0x0400000B
    UnityEngine.Vector3[] m_intermediateNormals;
    // 0x0400000C
    ExtraData m_extraData;
    // 0x0400000D
    BezierSolution.BezierSpline <spline>k__BackingField;
    // 0x0400000E
    int <index>k__BackingField;
    // 0x06000002  slot 65535  RVA 0x04E36794
    public UnityEngine.Vector3 get_localPosition();
    // 0x06000003  slot 65535  RVA 0x04E367B8
    public void set_localPosition(UnityEngine.Vector3 value);
    // 0x06000004  slot 65535  RVA 0x04E36858
    public UnityEngine.Vector3 get_position();
    // 0x06000005  slot 65535  RVA 0x04E36864
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000006  slot 65535  RVA 0x04E36904
    public UnityEngine.Quaternion get_localRotation();
    // 0x06000007  slot 65535  RVA 0x04E36928
    public void set_localRotation(UnityEngine.Quaternion value);
    // 0x06000008  slot 65535  RVA 0x04E35BF4
    public UnityEngine.Quaternion get_rotation();
    // 0x06000009  slot 65535  RVA 0x04E369D4
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x0600000A  slot 65535  RVA 0x04E36A80
    public UnityEngine.Vector3 get_localEulerAngles();
    // 0x0600000B  slot 65535  RVA 0x04E36AA4
    public void set_localEulerAngles(UnityEngine.Vector3 value);
    // 0x0600000C  slot 65535  RVA 0x04E36B44
    public UnityEngine.Vector3 get_eulerAngles();
    // 0x0600000D  slot 65535  RVA 0x04E36B68
    public void set_eulerAngles(UnityEngine.Vector3 value);
    // 0x0600000E  slot 65535  RVA 0x04E36C08
    public UnityEngine.Vector3 get_localScale();
    // 0x0600000F  slot 65535  RVA 0x04E36C2C
    public void set_localScale(UnityEngine.Vector3 value);
    // 0x06000010  slot 65535  RVA 0x04E36CCC
    public UnityEngine.Vector3 get_precedingControlPointLocalPosition();
    // 0x06000011  slot 65535  RVA 0x04E36CD8
    public void set_precedingControlPointLocalPosition(UnityEngine.Vector3 value);
    // 0x06000012  slot 65535  RVA 0x04E36E18
    public UnityEngine.Vector3 get_precedingControlPointPosition();
    // 0x06000013  slot 65535  RVA 0x04E36E24
    public void set_precedingControlPointPosition(UnityEngine.Vector3 value);
    // 0x06000014  slot 65535  RVA 0x04E37054
    public UnityEngine.Vector3 get_followingControlPointLocalPosition();
    // 0x06000015  slot 65535  RVA 0x04E37060
    public void set_followingControlPointLocalPosition(UnityEngine.Vector3 value);
    // 0x06000016  slot 65535  RVA 0x04E371A0
    public UnityEngine.Vector3 get_followingControlPointPosition();
    // 0x06000017  slot 65535  RVA 0x04E371AC
    public void set_followingControlPointPosition(UnityEngine.Vector3 value);
    // 0x06000018  slot 65535  RVA 0x04E373DC
    public HandleMode get_handleMode();
    // 0x06000019  slot 65535  RVA 0x04E373E4
    public void set_handleMode(HandleMode value);
    // 0x0600001A  slot 65535  RVA 0x04E3747C
    public UnityEngine.Vector3 get_normal();
    // 0x0600001B  slot 65535  RVA 0x04E37488
    public void set_normal(UnityEngine.Vector3 value);
    // 0x0600001C  slot 65535  RVA 0x04E37504
    public float get_autoCalculatedNormalAngleOffset();
    // 0x0600001D  slot 65535  RVA 0x04E3750C
    public void set_autoCalculatedNormalAngleOffset(float value);
    // 0x0600001E  slot 65535  RVA 0x04E37544
    public UnityEngine.Vector3[] get_intermediateNormals();
    // 0x0600001F  slot 65535  RVA 0x04E3754C
    public void set_intermediateNormals(UnityEngine.Vector3[] value);
    // 0x06000020  slot 65535  RVA 0x04E37590
    public ExtraData get_extraData();
    // 0x06000021  slot 65535  RVA 0x04E3759C
    public void set_extraData(ExtraData value);
    // 0x06000022  slot 65535  RVA 0x04E3762C
    public BezierSolution.BezierSpline get_spline();
    // 0x06000023  slot 65535  RVA 0x04E37634
    internal void set_spline(BezierSolution.BezierSpline value);
    // 0x06000024  slot 65535  RVA 0x04E3763C
    public int get_index();
    // 0x06000025  slot 65535  RVA 0x04E37644
    internal void set_index(int value);
    // 0x06000026  slot 65535  RVA 0x04E3764C
    public BezierSolution.BezierPoint get_previousPoint();
    // 0x06000027  slot 65535  RVA 0x04E37754
    public BezierSolution.BezierPoint get_nextPoint();
    // 0x06000028  slot 65535  RVA 0x04E37850
    private void Awake();
    // 0x06000029  slot 65535  RVA 0x04E37878
    private void OnDestroy();
    // 0x0600002A  slot 65535  RVA 0x04E37900
    public void CopyTo(BezierSolution.BezierPoint other);
    // 0x0600002B  slot 65535  RVA 0x04E37A20
    public void Refresh();
    // 0x0600002C  slot 65535  RVA 0x04E37AC4
    internal void RefreshIfChanged();
    // 0x0600002D  slot 65535  RVA 0x04E37B18
    internal void SetNormalAndResetIntermediateNormals(UnityEngine.Vector3 normal, string undo);
    // 0x0600002E  slot 65535  RVA 0x04E37C4C
    public void Reset();
    // 0x0600002F  slot 65535  RVA 0x04E37CEC
    public void .ctor();
    // 0x17000001
    public T localPosition { get; set; }
    // 0x17000002
    public T position { get; set; }
    // 0x17000003
    public T localRotation { get; set; }
    // 0x17000004
    public T rotation { get; set; }
    // 0x17000005
    public T localEulerAngles { get; set; }
    // 0x17000006
    public T eulerAngles { get; set; }
    // 0x17000007
    public TProcessor localScale { get; set; }
    // 0x17000008
    public FieldType precedingControlPointLocalPosition { get; set; }
    // 0x17000009
    public ReturnType precedingControlPointPosition { get; set; }
    // 0x1700000A
    public FieldType followingControlPointLocalPosition { get; set; }
    // 0x1700000B
    public FieldType followingControlPointPosition { get; set; }
    // 0x1700000C
    public ReturnType handleMode { get; set; }
    // 0x1700000D
    public ReturnType normal { get; set; }
    // 0x1700000E
    public T autoCalculatedNormalAngleOffset { get; set; }
    // 0x1700000F
    public FieldType intermediateNormals { get; set; }
    // 0x17000010
    public FieldType extraData { get; set; }
    // 0x17000011
    public T spline { get; set; }
    // 0x17000012
    public T index { get; set; }
    // 0x17000013
    public T previousPoint { get; set; }
    // 0x17000014
    public T nextPoint { get; set; }
  }
}

  // token 0x02000007
  public sealed struct Segment
  {
    // 0x0400002F
    BezierSolution.BezierPoint point1;
    // 0x04000030
    BezierSolution.BezierPoint point2;
    // 0x04000031
    float localT;
    // 0x0600007B  slot 65535  RVA 0x04E366BC
    public void .ctor(BezierSolution.BezierPoint point1, BezierSolution.BezierPoint point2, float localT);
    // 0x0600007C  slot 65535  RVA 0x04E3DA80
    public float GetNormalizedT(float localT);
    // 0x0600007D  slot 65535  RVA 0x04E350F4
    public UnityEngine.Vector3 GetPoint();
    // 0x0600007E  slot 65535  RVA 0x04E366C8
    public UnityEngine.Vector3 GetPoint(float localT);
    // 0x0600007F  slot 65535  RVA 0x04E350FC
    public UnityEngine.Vector3 GetTangent();
    // 0x06000080  slot 65535  RVA 0x04E3D9D0
    public UnityEngine.Vector3 GetTangent(float localT);
    // 0x06000081  slot 65535  RVA 0x04E35104
    public UnityEngine.Vector3 GetNormal();
    // 0x06000082  slot 65535  RVA 0x04E407F4
    public UnityEngine.Vector3 GetNormal(float localT);
    // 0x06000083  slot 65535  RVA 0x04E3DFA0
    public ExtraData GetExtraData(BezierSolution.ExtraDataLerpFunction lerpFunction);
  }

  // token 0x02000008
  public class EvenlySpacedPointsHolder
  {
    // 0x04000032
    BezierSolution.BezierSpline spline;
    // 0x04000033
    float splineLength;
    // 0x04000034
    float[] uniformNormalizedTs;
    // 0x06000084  slot 65535  RVA 0x04E3DAD8
    public void .ctor(BezierSolution.BezierSpline spline, float splineLength, float[] uniformNormalizedTs);
    // 0x06000085  slot 65535  RVA 0x04E34DDC
    public float GetNormalizedTAtPercentage(float percentage);
    // 0x06000086  slot 65535  RVA 0x04E3EEE0
    public float GetPercentageAtNormalizedT(float normalizedT);
  }

  // token 0x02000009
  public class PointCache
  {
    // 0x04000035
    UnityEngine.Vector3[] positions;
    // 0x04000036
    UnityEngine.Vector3[] normals;
    // 0x04000037
    UnityEngine.Vector3[] tangents;
    // 0x04000038
    UnityEngine.Vector3[] bitangents;
    // 0x04000039
    ExtraData[] extraDatas;
    // 0x0400003A
    bool loop;
    // 0x06000087  slot 65535  RVA 0x04E3DF38
    public void .ctor(UnityEngine.Vector3[] positions, UnityEngine.Vector3[] normals, UnityEngine.Vector3[] tangents, UnityEngine.Vector3[] bitangents, ExtraData[] extraDatas, bool loop);
  }

namespace BezierSolution
{
  // token 0x02000006
  public class BezierSpline : UnityEngine.MonoBehaviour
  {
    // 0x04000017
    System.Collections.Generic.List<BezierSolution.BezierPoint> endPoints;
    // 0x04000018
    System.Nullable<float> m_length;
    // 0x04000019
    bool m_loop;
    // 0x0400001A
    bool drawGizmos;
    // 0x0400001B
    UnityEngine.Color gizmoColor;
    // 0x0400001C
    int gizmoSmoothness;
    // 0x0400001D
    UnityEngine.Material gizmoMaterial;
    // 0x0400001E
    BezierSolution.SplineAutoConstructMode m_autoConstructMode;
    // 0x0400001F
    UnityEngine.Vector3[] autoConstructedSplineRhs;
    // 0x04000020
    UnityEngine.Vector3[] autoConstructedSplineControlPoints;
    // 0x04000021
    float[] autoConstructedSplineTmp;
    // 0x04000022
    bool m_autoCalculateNormals;
    // 0x04000023
    float m_autoCalculatedNormalsAngle;
    // 0x04000024
    int m_autoCalculatedIntermediateNormalsCount;
    // 0x04000025
    EvenlySpacedPointsHolder m_evenlySpacedPoints;
    // 0x04000026
    PointCache m_pointCache;
    // 0x04000027
    float m_evenlySpacedPointsResolution;
    // 0x04000028
    float m_evenlySpacedPointsAccuracy;
    // 0x04000029
    int m_pointCacheResolution;
    // 0x0400002A
    BezierSolution.SplineChangeDelegate onSplineChanged;
    // 0x0400002B
    int <version>k__BackingField;
    // 0x0400002C
    BezierSolution.InternalDirtyFlags dirtyFlags;
    // 0x0400002D
    bool isStatic;
    // 0x0400002E
    BezierSolution.ExtraDataLerpFunction defaultExtraDataLerpFunction;
    // 0x06000039  slot 65535  RVA 0x04E35BA8
    public int get_Count();
    // 0x0600003A  slot 65535  RVA 0x04E36648
    public BezierSolution.BezierPoint get_Item(int index);
    // 0x0600003B  slot 65535  RVA 0x04E37D48
    public float get_length();
    // 0x0600003C  slot 65535  RVA 0x04E37F4C
    public float get_Length();
    // 0x0600003D  slot 65535  RVA 0x04E37F50
    public bool get_loop();
    // 0x0600003E  slot 65535  RVA 0x04E37F58
    public void set_loop(bool value);
    // 0x0600003F  slot 65535  RVA 0x04E37F84
    public BezierSolution.SplineAutoConstructMode get_autoConstructMode();
    // 0x06000040  slot 65535  RVA 0x04E37F8C
    public void set_autoConstructMode(BezierSolution.SplineAutoConstructMode value);
    // 0x06000041  slot 65535  RVA 0x04E37FB0
    public bool get_autoCalculateNormals();
    // 0x06000042  slot 65535  RVA 0x04E37FB8
    public void set_autoCalculateNormals(bool value);
    // 0x06000043  slot 65535  RVA 0x04E37FE4
    public float get_autoCalculatedNormalsAngle();
    // 0x06000044  slot 65535  RVA 0x04E37FEC
    public void set_autoCalculatedNormalsAngle(float value);
    // 0x06000045  slot 65535  RVA 0x04E3800C
    public int get_autoCalculatedIntermediateNormalsCount();
    // 0x06000046  slot 65535  RVA 0x04E38014
    public void set_autoCalculatedIntermediateNormalsCount(int value);
    // 0x06000047  slot 65535  RVA 0x04E34B60
    public EvenlySpacedPointsHolder get_evenlySpacedPoints();
    // 0x06000048  slot 65535  RVA 0x04E385F4
    public PointCache get_pointCache();
    // 0x06000049  slot 65535  RVA 0x04E386D8
    public float get_evenlySpacedPointsResolution();
    // 0x0600004A  slot 65535  RVA 0x04E386E0
    public void set_evenlySpacedPointsResolution(float value);
    // 0x0600004B  slot 65535  RVA 0x04E3872C
    public float get_evenlySpacedPointsAccuracy();
    // 0x0600004C  slot 65535  RVA 0x04E38734
    public void set_evenlySpacedPointsAccuracy(float value);
    // 0x0600004D  slot 65535  RVA 0x04E38780
    public int get_pointCacheResolution();
    // 0x0600004E  slot 65535  RVA 0x04E38788
    public void set_pointCacheResolution(int value);
    // 0x0600004F  slot 65535  RVA 0x04E33868
    public void add_onSplineChanged(BezierSolution.SplineChangeDelegate value);
    // 0x06000050  slot 65535  RVA 0x04E337C8
    public void remove_onSplineChanged(BezierSolution.SplineChangeDelegate value);
    // 0x06000051  slot 65535  RVA 0x04E387D8
    public int get_version();
    // 0x06000052  slot 65535  RVA 0x04E387E0
    private void set_version(int value);
    // 0x06000053  slot 65535  RVA 0x04E387E8
    private void Awake();
    // 0x06000054  slot 65535  RVA 0x04E38900
    private void LateUpdate();
    // 0x06000055  slot 65535  RVA 0x04E3897C
    internal void CheckDirty();
    // 0x06000056  slot 65535  RVA 0x04E3ADBC
    public void Initialize(int endPointsCount);
    // 0x06000057  slot 65535  RVA 0x04E387EC
    public void Refresh();
    // 0x06000058  slot 65535  RVA 0x04E3AFDC
    public BezierSolution.BezierPoint InsertNewPointAt(int index);
    // 0x06000059  slot 65535  RVA 0x04E3B454
    public BezierSolution.BezierPoint DuplicatePointAt(int index);
    // 0x0600005A  slot 65535  RVA 0x04E3B6E8
    public void RemovePointAt(int index);
    // 0x0600005B  slot 65535  RVA 0x04E3BA78
    public void SwapPointsAt(int index1, int index2);
    // 0x0600005C  slot 65535  RVA 0x04E3BDA4
    public void ChangePointIndex(int previousIndex, int newIndex);
    // 0x0600005D  slot 65535  RVA 0x04E3BDA8
    internal void ChangePointIndex(int previousIndex, int newIndex, string undo);
    // 0x0600005E  slot 65535  RVA 0x04E3C1D4
    public void InvertSpline();
    // 0x0600005F  slot 65535  RVA 0x04E3C1D8
    internal void InvertSpline(string undo);
    // 0x06000060  slot 65535  RVA 0x04E34B94
    public UnityEngine.Vector3 GetPoint(float normalizedT);
    // 0x06000061  slot 65535  RVA 0x04E3C560
    public UnityEngine.Vector3 GetTangent(float normalizedT);
    // 0x06000062  slot 65535  RVA 0x04E3C844
    public UnityEngine.Vector3 GetNormal(float normalizedT);
    // 0x06000063  slot 65535  RVA 0x04E3CB74
    public ExtraData GetExtraData(float normalizedT);
    // 0x06000064  slot 65535  RVA 0x04E3CBF0
    public ExtraData GetExtraData(float normalizedT, BezierSolution.ExtraDataLerpFunction lerpFunction);
    // 0x06000065  slot 65535  RVA 0x04E37DFC
    public float GetLengthApproximately(float startNormalizedT, float endNormalizedT, float accuracy);
    // 0x06000066  slot 65535  RVA 0x04E34EC8
    public Segment GetSegmentAt(float normalizedT);
    // 0x06000067  slot 65535  RVA 0x04E3D190
    public Segment GetNearestPointIndicesTo(float normalizedT);
    // 0x06000068  slot 65535  RVA 0x04E3D1CC
    public UnityEngine.Vector3 FindNearestPointTo(UnityEngine.Vector3 worldPos, float accuracy, int secondPassIterations, float secondPassExtents);
    // 0x06000069  slot 65535  RVA 0x04E3D1F4
    public UnityEngine.Vector3 FindNearestPointTo(UnityEngine.Vector3 worldPos, float normalizedT, float accuracy, int secondPassIterations, float secondPassExtents);
    // 0x0600006A  slot 65535  RVA 0x04E3D474
    public UnityEngine.Vector3 FindNearestPointToLine(UnityEngine.Vector3 lineStart, UnityEngine.Vector3 lineEnd, float accuracy, int secondPassIterations, float secondPassExtents);
    // 0x0600006B  slot 65535  RVA 0x04E3D4A8
    public UnityEngine.Vector3 FindNearestPointToLine(UnityEngine.Vector3 lineStart, UnityEngine.Vector3 lineEnd, UnityEngine.Vector3 pointOnLine, float normalizedT, float accuracy, int secondPassIterations, float secondPassExtents);
    // 0x0600006C  slot 65535  RVA 0x04E3D8F4
    public UnityEngine.Vector3 MoveAlongSpline(float normalizedT, float deltaMovement, int accuracy);
    // 0x0600006D  slot 65535  RVA 0x04E38BF0
    public void ConstructLinearPath();
    // 0x0600006E  slot 65535  RVA 0x04E38EE0
    public void AutoConstructSpline();
    // 0x0600006F  slot 65535  RVA 0x04E39B14
    public void AutoConstructSpline2();
    // 0x06000070  slot 65535  RVA 0x04E3A038
    public void AutoCalculateNormals(float normalAngle, int smoothness, bool calculateIntermediateNormals);
    // 0x06000071  slot 65535  RVA 0x04E38060
    public EvenlySpacedPointsHolder CalculateEvenlySpacedPoints(float resolution, float accuracy);
    // 0x06000072  slot 65535  RVA 0x04E3862C
    public PointCache GeneratePointCache(BezierSolution.PointCacheFlags cachedData, int resolution);
    // 0x06000073  slot 65535  RVA 0x04E3DB24
    public PointCache GeneratePointCache(EvenlySpacedPointsHolder lookupTable, BezierSolution.ExtraDataLerpFunction extraDataLerpFunction, BezierSolution.PointCacheFlags cachedData, int resolution);
    // 0x06000074  slot 65535  RVA 0x04E3DFF4
    public void ClearIntermediateNormals();
    // 0x06000075  slot 65535  RVA 0x04E3D15C
    private float AccuracyToStepSize(float accuracy);
    // 0x06000076  slot 65535  RVA 0x04E3E094
    private void OnRenderObject();
    // 0x06000077  slot 4  RVA 0x04E3E430
    private virtual sealed System.Collections.Generic.IEnumerator<BezierSolution.BezierPoint> System.Collections.Generic.IEnumerable<BezierSolution.BezierPoint>.GetEnumerator();
    // 0x06000078  slot 5  RVA 0x04E3E4C4
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000079  slot 65535  RVA 0x04E3E558
    public void .ctor();
    // 0x0600007A  slot 65535  RVA 0x04E3E60C
    private static void .cctor();
    // 0x17000015
    public T Count { get; set; }
    // 0x17000016
    public T Item { get; set; }
    // 0x17000017
    public T length { get; set; }
    // 0x17000018
    public T Length { get; set; }
    // 0x17000019
    public T loop { get; set; }
    // 0x1700001A
    public T autoConstructMode { get; set; }
    // 0x1700001B
    public T autoCalculateNormals { get; set; }
    // 0x1700001C
    public T autoCalculatedNormalsAngle { get; set; }
    // 0x1700001D
    public TProcessor autoCalculatedIntermediateNormalsCount { get; set; }
    // 0x1700001E
    public FieldType evenlySpacedPoints { get; set; }
    // 0x1700001F
    public ReturnType pointCache { get; set; }
    // 0x17000020
    public ReturnType evenlySpacedPointsResolution { get; set; }
    // 0x17000021
    public FieldType evenlySpacedPointsAccuracy { get; set; }
    // 0x17000022
    public FieldType pointCacheResolution { get; set; }
    // 0x17000023
    public ReturnType version { get; set; }
    // 0x14000001
    public event BezierSolution.SplineChangeDelegate onSplineChanged;
  }
}

namespace BezierSolution
{
  // token 0x0200000A
  public sealed enum SplineAutoConstructMode
  {
    // 0x0400003B
    int value__;
    // 0x0400003C
    BezierSolution.SplineAutoConstructMode None;
    // 0x0400003D
    BezierSolution.SplineAutoConstructMode Linear;
    // 0x0400003E
    BezierSolution.SplineAutoConstructMode Smooth1;
    // 0x0400003F
    BezierSolution.SplineAutoConstructMode Smooth2;
  }
}

namespace BezierSolution
{
  // token 0x0200000B
  internal sealed enum InternalDirtyFlags
  {
    // 0x04000040
    int value__;
    // 0x04000041
    BezierSolution.InternalDirtyFlags None;
    // 0x04000042
    BezierSolution.InternalDirtyFlags EndPointTransformChange;
    // 0x04000043
    BezierSolution.InternalDirtyFlags ControlPointPositionChange;
    // 0x04000044
    BezierSolution.InternalDirtyFlags NormalChange;
    // 0x04000045
    BezierSolution.InternalDirtyFlags NormalOffsetChange;
    // 0x04000046
    BezierSolution.InternalDirtyFlags ExtraDataChange;
    // 0x04000047
    BezierSolution.InternalDirtyFlags All;
  }
}

namespace BezierSolution
{
  // token 0x0200000C
  public sealed enum DirtyFlags
  {
    // 0x04000048
    int value__;
    // 0x04000049
    BezierSolution.DirtyFlags None;
    // 0x0400004A
    BezierSolution.DirtyFlags SplineShapeChanged;
    // 0x0400004B
    BezierSolution.DirtyFlags NormalsChanged;
    // 0x0400004C
    BezierSolution.DirtyFlags ExtraDataChanged;
    // 0x0400004D
    BezierSolution.DirtyFlags All;
  }
}

namespace BezierSolution
{
  // token 0x0200000D
  public sealed enum PointCacheFlags
  {
    // 0x0400004E
    int value__;
    // 0x0400004F
    BezierSolution.PointCacheFlags None;
    // 0x04000050
    BezierSolution.PointCacheFlags Positions;
    // 0x04000051
    BezierSolution.PointCacheFlags Normals;
    // 0x04000052
    BezierSolution.PointCacheFlags Tangents;
    // 0x04000053
    BezierSolution.PointCacheFlags Bitangents;
    // 0x04000054
    BezierSolution.PointCacheFlags ExtraDatas;
    // 0x04000055
    BezierSolution.PointCacheFlags All;
  }
}

namespace BezierSolution
{
  // token 0x0200000E
  public sealed class SplineChangeDelegate : System.MulticastDelegate
  {
    // 0x06000088  slot 65535  RVA 0x04E33768
    public void .ctor(object object, System.IntPtr method);
    // 0x06000089  slot 13  RVA 0x04E3AA28
    public virtual void Invoke(BezierSolution.BezierSpline spline, BezierSolution.DirtyFlags dirtyFlags);
    // 0x0600008A  slot 14  RVA 0x04E40590
    public virtual System.IAsyncResult BeginInvoke(BezierSolution.BezierSpline spline, BezierSolution.DirtyFlags dirtyFlags, System.AsyncCallback callback, object object);
    // 0x0600008B  slot 15  RVA 0x04E40628
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace BezierSolution
{
  // token 0x0200000F
  public sealed class ExtraDataLerpFunction : System.MulticastDelegate
  {
    // 0x0600008C  slot 65535  RVA 0x04E3E698
    public void .ctor(object object, System.IntPtr method);
    // 0x0600008D  slot 13  RVA 0x04E3CDEC
    public virtual ExtraData Invoke(ExtraData data1, ExtraData data2, float normalizedT);
    // 0x0600008E  slot 14  RVA 0x04E3FE1C
    public virtual System.IAsyncResult BeginInvoke(ExtraData data1, ExtraData data2, float normalizedT, System.AsyncCallback callback, object object);
    // 0x0600008F  slot 15  RVA 0x04E3FEEC
    public virtual ExtraData EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x02000011
  public sealed enum VectorMode
  {
    // 0x0400006B
    int value__;
    // 0x0400006C
    VectorMode DontModify;
    // 0x0400006D
    VectorMode ModifyOriginals;
    // 0x0400006E
    VectorMode RecalculateFromScratch;
  }

  // token 0x02000012
  public sealed enum Axis
  {
    // 0x0400006F
    int value__;
    // 0x04000070
    Axis X;
    // 0x04000071
    Axis Y;
    // 0x04000072
    Axis Z;
  }

namespace BezierSolution
{
  // token 0x02000010
  public class BendMeshAlongBezier : UnityEngine.MonoBehaviour
  {
    // 0x04000056
    BezierSolution.BezierSpline m_spline;
    // 0x04000057
    UnityEngine.Vector2 m_splineSampleRange;
    // 0x04000058
    bool m_highQuality;
    // 0x04000059
    Axis m_bendAxis;
    // 0x0400005A
    float m_extraRotation;
    // 0x0400005B
    bool m_invertDirection;
    // 0x0400005C
    UnityEngine.Vector2 m_thicknessMultiplier;
    // 0x0400005D
    VectorMode m_normalsMode;
    // 0x0400005E
    VectorMode m_tangentsMode;
    // 0x0400005F
    bool m_autoRefresh;
    // 0x04000060
    UnityEngine.Mesh originalMesh;
    // 0x04000061
    UnityEngine.MeshFilter meshFilter;
    // 0x04000062
    UnityEngine.Mesh mesh;
    // 0x04000063
    UnityEngine.Vector3[] vertices;
    // 0x04000064
    UnityEngine.Vector3[] originalVertices;
    // 0x04000065
    UnityEngine.Vector3[] normals;
    // 0x04000066
    UnityEngine.Vector3[] originalNormals;
    // 0x04000067
    UnityEngine.Vector4[] tangents;
    // 0x04000068
    UnityEngine.Vector4[] originalTangents;
    // 0x04000069
    float minVertex;
    // 0x0400006A
    float _1OverVertexRange;
    // 0x06000090  slot 65535  RVA 0x04E33590
    public BezierSolution.BezierSpline get_spline();
    // 0x06000091  slot 65535  RVA 0x04E33598
    public void set_spline(BezierSolution.BezierSpline value);
    // 0x06000092  slot 65535  RVA 0x04E33920
    public UnityEngine.Vector2 get_SplineSampleRange();
    // 0x06000093  slot 65535  RVA 0x04E33928
    public void set_SplineSampleRange(UnityEngine.Vector2 value);
    // 0x06000094  slot 65535  RVA 0x04E339B0
    public bool get_highQuality();
    // 0x06000095  slot 65535  RVA 0x04E339B8
    public void set_highQuality(bool value);
    // 0x06000096  slot 65535  RVA 0x04E339E4
    public Axis get_bendAxis();
    // 0x06000097  slot 65535  RVA 0x04E339EC
    public void set_bendAxis(Axis value);
    // 0x06000098  slot 65535  RVA 0x04E33BCC
    public float get_extraRotation();
    // 0x06000099  slot 65535  RVA 0x04E33BD4
    public void set_extraRotation(float value);
    // 0x0600009A  slot 65535  RVA 0x04E33C2C
    public bool get_invertDirection();
    // 0x0600009B  slot 65535  RVA 0x04E33C34
    public void set_invertDirection(bool value);
    // 0x0600009C  slot 65535  RVA 0x04E33C60
    public UnityEngine.Vector2 get_thicknessMultiplier();
    // 0x0600009D  slot 65535  RVA 0x04E33C68
    public void set_thicknessMultiplier(UnityEngine.Vector2 value);
    // 0x0600009E  slot 65535  RVA 0x04E33CA4
    public VectorMode get_normalsMode();
    // 0x0600009F  slot 65535  RVA 0x04E33CAC
    public void set_normalsMode(VectorMode value);
    // 0x060000A0  slot 65535  RVA 0x04E33D8C
    public VectorMode get_tangentsMode();
    // 0x060000A1  slot 65535  RVA 0x04E33D94
    public void set_tangentsMode(VectorMode value);
    // 0x060000A2  slot 65535  RVA 0x04E33E74
    public bool get_autoRefresh();
    // 0x060000A3  slot 65535  RVA 0x04E33E7C
    public void set_autoRefresh(bool value);
    // 0x060000A4  slot 65535  RVA 0x04E33EA4
    private void OnEnable();
    // 0x060000A5  slot 65535  RVA 0x04E33FC8
    private void OnDisable();
    // 0x060000A6  slot 65535  RVA 0x04E340A4
    private void OnDestroy();
    // 0x060000A7  slot 65535  RVA 0x04E341C4
    public void Activate();
    // 0x060000A8  slot 65535  RVA 0x04E341D0
    public void Deactivate();
    // 0x060000A9  slot 65535  RVA 0x04E33908
    private void OnSplineChanged(BezierSolution.BezierSpline spline, BezierSolution.DirtyFlags dirtyFlags);
    // 0x060000AA  slot 65535  RVA 0x04E34984
    private void Initialize();
    // 0x060000AB  slot 65535  RVA 0x04E33A34
    private void RecalculateVertexRange();
    // 0x060000AC  slot 65535  RVA 0x04E341FC
    public void Refresh();
    // 0x060000AD  slot 65535  RVA 0x04E3510C
    public void .ctor();
    // 0x17000024
    public T spline { get; set; }
    // 0x17000025
    public T SplineSampleRange { get; set; }
    // 0x17000026
    public T highQuality { get; set; }
    // 0x17000027
    public T bendAxis { get; set; }
    // 0x17000028
    public T extraRotation { get; set; }
    // 0x17000029
    public T invertDirection { get; set; }
    // 0x1700002A
    public TProcessor thicknessMultiplier { get; set; }
    // 0x1700002B
    public FieldType normalsMode { get; set; }
    // 0x1700002C
    public ReturnType tangentsMode { get; set; }
    // 0x1700002D
    public FieldType autoRefresh { get; set; }
  }
}

  // token 0x02000014
  public sealed enum RotationMode
  {
    // 0x04000079
    int value__;
    // 0x0400007A
    RotationMode No;
    // 0x0400007B
    RotationMode UseSplineNormals;
    // 0x0400007C
    RotationMode UseEndPointRotations;
  }

namespace BezierSolution
{
  // token 0x02000013
  public class BezierAttachment : UnityEngine.MonoBehaviour
  {
    // 0x04000073
    BezierSolution.BezierSpline m_spline;
    // 0x04000074
    float m_normalizedT;
    // 0x04000075
    bool m_updatePosition;
    // 0x04000076
    UnityEngine.Vector3 m_positionOffset;
    // 0x04000077
    RotationMode m_updateRotation;
    // 0x04000078
    UnityEngine.Vector3 m_rotationOffset;
    // 0x060000AE  slot 65535  RVA 0x04E3515C
    public BezierSolution.BezierSpline get_spline();
    // 0x060000AF  slot 65535  RVA 0x04E35164
    public void set_spline(BezierSolution.BezierSpline value);
    // 0x060000B0  slot 65535  RVA 0x04E35338
    public float get_normalizedT();
    // 0x060000B1  slot 65535  RVA 0x04E35340
    public void set_normalizedT(float value);
    // 0x060000B2  slot 65535  RVA 0x04E35398
    public bool get_updatePosition();
    // 0x060000B3  slot 65535  RVA 0x04E353A0
    public void set_updatePosition(bool value);
    // 0x060000B4  slot 65535  RVA 0x04E35400
    public UnityEngine.Vector3 get_positionOffset();
    // 0x060000B5  slot 65535  RVA 0x04E3540C
    public void set_positionOffset(UnityEngine.Vector3 value);
    // 0x060000B6  slot 65535  RVA 0x04E354A4
    public RotationMode get_updateRotation();
    // 0x060000B7  slot 65535  RVA 0x04E354AC
    public void set_updateRotation(RotationMode value);
    // 0x060000B8  slot 65535  RVA 0x04E35500
    public UnityEngine.Vector3 get_rotationOffset();
    // 0x060000B9  slot 65535  RVA 0x04E3550C
    public void set_rotationOffset(UnityEngine.Vector3 value);
    // 0x060000BA  slot 65535  RVA 0x04E355A4
    private void OnEnable();
    // 0x060000BB  slot 65535  RVA 0x04E356C4
    private void OnDisable();
    // 0x060000BC  slot 65535  RVA 0x04E35330
    private void OnSplineChanged(BezierSolution.BezierSpline spline, BezierSolution.DirtyFlags dirtyFlags);
    // 0x060000BD  slot 65535  RVA 0x04E35BA0
    public void Refresh();
    // 0x060000BE  slot 65535  RVA 0x04E357A0
    private void RefreshInternal(BezierSolution.DirtyFlags dirtyFlags);
    // 0x060000BF  slot 65535  RVA 0x04E35C18
    public void .ctor();
    // 0x1700002E
    public T spline { get; set; }
    // 0x1700002F
    public T normalizedT { get; set; }
    // 0x17000030
    public T updatePosition { get; set; }
    // 0x17000031
    public T positionOffset { get; set; }
    // 0x17000032
    public T updateRotation { get; set; }
    // 0x17000033
    public T rotationOffset { get; set; }
  }
}

namespace BezierSolution
{
  // token 0x02000015
  public class BezierLineRenderer : UnityEngine.MonoBehaviour
  {
    // 0x0400007D
    BezierSolution.BezierSpline m_spline;
    // 0x0400007E
    UnityEngine.Vector2 m_splineSampleRange;
    // 0x0400007F
    int m_smoothness;
    // 0x04000080
    UnityEngine.LineRenderer lineRenderer;
    // 0x04000081
    UnityEngine.Vector3[] lineRendererPoints;
    // 0x04000082
    UnityEngine.Vector3 offset;
    // 0x060000C0  slot 65535  RVA 0x04E35C2C
    public BezierSolution.BezierSpline get_spline();
    // 0x060000C1  slot 65535  RVA 0x04E35C34
    public void set_spline(BezierSolution.BezierSpline value);
    // 0x060000C2  slot 65535  RVA 0x04E35E10
    public UnityEngine.Vector2 get_SplineSampleRange();
    // 0x060000C3  slot 65535  RVA 0x04E35E18
    public void set_SplineSampleRange(UnityEngine.Vector2 value);
    // 0x060000C4  slot 65535  RVA 0x04E35EAC
    public int get_smoothness();
    // 0x060000C5  slot 65535  RVA 0x04E35EB4
    public void set_smoothness(int value);
    // 0x060000C6  slot 65535  RVA 0x04E35F00
    private void OnEnable();
    // 0x060000C7  slot 65535  RVA 0x04E36020
    private void OnDisable();
    // 0x060000C8  slot 65535  RVA 0x04E35E00
    private void OnSplineChanged(BezierSolution.BezierSpline spline, BezierSolution.DirtyFlags dirtyFlags);
    // 0x060000C9  slot 65535  RVA 0x04E360FC
    public void Refresh(int smoothness);
    // 0x060000CA  slot 65535  RVA 0x04E36778
    public void .ctor();
    // 0x17000034
    public T spline { get; set; }
    // 0x17000035
    public T SplineSampleRange { get; set; }
    // 0x17000036
    public T smoothness { get; set; }
  }
}

namespace BezierSolution
{
  // token 0x02000016
  public sealed enum TravelMode
  {
    // 0x04000083
    int value__;
    // 0x04000084
    BezierSolution.TravelMode Once;
    // 0x04000085
    BezierSolution.TravelMode Loop;
    // 0x04000086
    BezierSolution.TravelMode PingPong;
  }
}

namespace BezierSolution
{
  // token 0x02000017
  public sealed enum LookAtMode
  {
    // 0x04000087
    int value__;
    // 0x04000088
    BezierSolution.LookAtMode None;
    // 0x04000089
    BezierSolution.LookAtMode Forward;
    // 0x0400008A
    BezierSolution.LookAtMode SplineExtraData;
  }
}

namespace BezierSolution
{
  // token 0x02000018
  public interface BezierWalker : UnityEngine.MonoBehaviour
  {
    // 0x0400008B
    BezierSolution.ExtraDataLerpFunction extraDataLerpAsQuaternionFunction;
    // 0x060000CB  slot 4  no body
    public virtual BezierSolution.BezierSpline get_Spline();
    // 0x060000CC  slot 5  no body
    public virtual bool get_MovingForward();
    // 0x060000CD  slot 6  no body
    public virtual float get_NormalizedT();
    // 0x060000CE  slot 7  no body
    public virtual void set_NormalizedT(float value);
    // 0x060000CF  slot 8  no body
    public virtual void Execute(float deltaTime);
    // 0x060000D0  slot 65535  RVA 0x04E3E6F8
    private static ExtraData InterpolateExtraDataAsQuaternion(ExtraData data1, ExtraData data2, float normalizedT);
    // 0x060000D1  slot 65535  RVA 0x04E3E7C8
    protected void .ctor();
    // 0x060000D2  slot 65535  RVA 0x04E3E7D0
    private static void .cctor();
    // 0x17000037
    public T Spline { get; set; }
    // 0x17000038
    public T MovingForward { get; set; }
    // 0x17000039
    public T NormalizedT { get; set; }
  }
}

namespace BezierSolution
{
  // token 0x02000019
  public class BezierWalkerLocomotion : BezierSolution.BezierWalker
  {
    // 0x0400008C
    BezierSolution.BezierWalker walker;
    // 0x0400008D
    System.Collections.Generic.List<UnityEngine.Transform> tailObjects;
    // 0x0400008E
    System.Collections.Generic.List<float> tailObjectDistances;
    // 0x0400008F
    bool highQuality;
    // 0x04000090
    float movementLerpModifier;
    // 0x04000091
    float rotationLerpModifier;
    // 0x04000092
    BezierSolution.LookAtMode lookAt;
    // 0x060000D3  slot 65535  RVA 0x04E3E85C
    public System.Collections.Generic.List<UnityEngine.Transform> get_Tail();
    // 0x060000D4  slot 65535  RVA 0x04E3E864
    public System.Collections.Generic.List<float> get_TailDistances();
    // 0x060000D5  slot 4  RVA 0x04E3E86C
    public virtual BezierSolution.BezierSpline get_Spline();
    // 0x060000D6  slot 5  RVA 0x04E3E88C
    public virtual bool get_MovingForward();
    // 0x060000D7  slot 6  RVA 0x04E3E8AC
    public virtual float get_NormalizedT();
    // 0x060000D8  slot 7  RVA 0x04E3E8CC
    public virtual void set_NormalizedT(float value);
    // 0x060000D9  slot 65535  RVA 0x04E3E8EC
    private void Start();
    // 0x060000DA  slot 65535  RVA 0x04E3EA80
    private void LateUpdate();
    // 0x060000DB  slot 8  RVA 0x04E3EAB0
    public virtual void Execute(float deltaTime);
    // 0x060000DC  slot 65535  RVA 0x04E3F004
    public void AddToTail(UnityEngine.Transform transform, float distanceToPreviousObject);
    // 0x060000DD  slot 65535  RVA 0x04E3F138
    public void InsertIntoTail(int index, UnityEngine.Transform transform, float distanceToPreviousObject);
    // 0x060000DE  slot 65535  RVA 0x04E3F278
    public void RemoveFromTail(UnityEngine.Transform transform);
    // 0x060000DF  slot 65535  RVA 0x04E3F444
    public void .ctor();
    // 0x1700003A
    public T Tail { get; set; }
    // 0x1700003B
    public T TailDistances { get; set; }
    // 0x1700003C
    public T Spline { get; set; }
    // 0x1700003D
    public T MovingForward { get; set; }
    // 0x1700003E
    public T NormalizedT { get; set; }
  }
}

namespace BezierSolution
{
  // token 0x0200001A
  public class BezierWalkerWithSpeed : BezierSolution.BezierWalker
  {
    // 0x04000093
    BezierSolution.BezierSpline spline;
    // 0x04000094
    BezierSolution.TravelMode travelMode;
    // 0x04000095
    float speed;
    // 0x04000096
    float m_normalizedT;
    // 0x04000097
    float rotationLerpModifier;
    // 0x04000098
    BezierSolution.LookAtMode lookAt;
    // 0x04000099
    bool isGoingForward;
    // 0x0400009A
    UnityEngine.Events.UnityEvent onPathCompleted;
    // 0x0400009B
    bool onPathCompletedCalledAt1;
    // 0x0400009C
    bool onPathCompletedCalledAt0;
    // 0x060000E0  slot 4  RVA 0x04E3F4BC
    public virtual BezierSolution.BezierSpline get_Spline();
    // 0x060000E1  slot 6  RVA 0x04E3F4C4
    public virtual float get_NormalizedT();
    // 0x060000E2  slot 7  RVA 0x04E3F4CC
    public virtual void set_NormalizedT(float value);
    // 0x060000E3  slot 5  RVA 0x04E3F4D4
    public virtual bool get_MovingForward();
    // 0x060000E4  slot 65535  RVA 0x04E3F4F4
    private void Update();
    // 0x060000E5  slot 8  RVA 0x04E3F524
    public virtual void Execute(float deltaTime);
    // 0x060000E6  slot 65535  RVA 0x04E3F894
    public void .ctor();
    // 0x1700003F
    public T Spline { get; set; }
    // 0x17000040
    public T NormalizedT { get; set; }
    // 0x17000041
    public T MovingForward { get; set; }
  }
}

namespace BezierSolution
{
  // token 0x0200001B
  public class BezierWalkerWithTime : BezierSolution.BezierWalker
  {
    // 0x0400009D
    BezierSolution.BezierSpline spline;
    // 0x0400009E
    BezierSolution.TravelMode travelMode;
    // 0x0400009F
    float travelTime;
    // 0x040000A0
    float m_normalizedT;
    // 0x040000A1
    bool highQuality;
    // 0x040000A2
    float movementLerpModifier;
    // 0x040000A3
    float rotationLerpModifier;
    // 0x040000A4
    BezierSolution.LookAtMode lookAt;
    // 0x040000A5
    bool isGoingForward;
    // 0x040000A6
    UnityEngine.Events.UnityEvent onPathCompleted;
    // 0x040000A7
    bool onPathCompletedCalledAt1;
    // 0x040000A8
    bool onPathCompletedCalledAt0;
    // 0x060000E7  slot 4  RVA 0x04E3F940
    public virtual BezierSolution.BezierSpline get_Spline();
    // 0x060000E8  slot 6  RVA 0x04E3F948
    public virtual float get_NormalizedT();
    // 0x060000E9  slot 7  RVA 0x04E3F950
    public virtual void set_NormalizedT(float value);
    // 0x060000EA  slot 5  RVA 0x04E3F958
    public virtual bool get_MovingForward();
    // 0x060000EB  slot 65535  RVA 0x04E3F960
    private void Update();
    // 0x060000EC  slot 8  RVA 0x04E3F990
    public virtual void Execute(float deltaTime);
    // 0x060000ED  slot 65535  RVA 0x04E3FD70
    public void .ctor();
    // 0x17000042
    public T Spline { get; set; }
    // 0x17000043
    public T NormalizedT { get; set; }
    // 0x17000044
    public T MovingForward { get; set; }
  }
}

  // token 0x0200001D
  public sealed enum FollowMode
  {
    // 0x040000B1
    int value__;
    // 0x040000B2
    FollowMode Relaxed;
    // 0x040000B3
    FollowMode Strict;
  }

namespace BezierSolution
{
  // token 0x0200001C
  public class ParticlesFollowBezier : UnityEngine.MonoBehaviour
  {
    // 0x040000A9
    int MAX_PARTICLE_COUNT;
    // 0x040000AA
    BezierSolution.BezierSpline spline;
    // 0x040000AB
    FollowMode followMode;
    // 0x040000AC
    UnityEngine.Transform cachedTransform;
    // 0x040000AD
    UnityEngine.ParticleSystem cachedPS;
    // 0x040000AE
    MainModule cachedMainModule;
    // 0x040000AF
    Particle[] particles;
    // 0x040000B0
    System.Collections.Generic.List<UnityEngine.Vector4> particleData;
    // 0x060000EE  slot 65535  RVA 0x04E3FF54
    private void Awake();
    // 0x060000EF  slot 65535  RVA 0x04E40060
    private void FixedUpdate();
    // 0x060000F0  slot 65535  RVA 0x04E40588
    public void .ctor();
  }
}