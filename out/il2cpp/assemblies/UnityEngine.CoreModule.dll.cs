// UnityEngine.CoreModule.dll (730 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x03A97CF0
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x03A9DDDC
    public void .ctor();
  }
}

namespace AOT
{
  // token 0x02000004
  public class MonoPInvokeCallbackAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x02A9FE54
    public void .ctor(System.Type type);
  }
}

namespace UnityEngineInternal
{
  // token 0x02000005
  internal sealed enum LightmapType
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngineInternal.LightmapType NoLightmap;
    // 0x04000003
    UnityEngineInternal.LightmapType StaticLightmap;
    // 0x04000004
    UnityEngineInternal.LightmapType DynamicLightmap;
  }
}

namespace UnityEngineInternal
{
  // token 0x02000006
  public sealed struct MathfInternal
  {
    // 0x04000005
    float FloatMinNormal;
    // 0x04000006
    float FloatMinDenormal;
    // 0x04000007
    bool IsFlushToZeroEnabled;
    // 0x06000004  slot 65535  RVA 0x03AAA310
    private static void .cctor();
  }
}

namespace UnityEngineInternal
{
  // token 0x02000007
  public sealed enum TypeInferenceRules
  {
    // 0x04000008
    int value__;
    // 0x04000009
    UnityEngineInternal.TypeInferenceRules TypeReferencedByFirstArgument;
    // 0x0400000A
    UnityEngineInternal.TypeInferenceRules TypeReferencedBySecondArgument;
    // 0x0400000B
    UnityEngineInternal.TypeInferenceRules ArrayOfTypeReferencedByFirstArgument;
    // 0x0400000C
    UnityEngineInternal.TypeInferenceRules TypeOfFirstArgument;
  }
}

namespace UnityEngineInternal
{
  // token 0x02000008
  public class TypeInferenceRuleAttribute : System.Attribute
  {
    // 0x0400000D
    string _rule;
    // 0x06000005  slot 65535  RVA 0x03638274
    public void .ctor(UnityEngineInternal.TypeInferenceRules rule);
    // 0x06000006  slot 65535  RVA 0x0363830C
    public void .ctor(string rule);
    // 0x06000007  slot 3  RVA 0x03638338
    public virtual string ToString();
  }
}

namespace UnityEngineInternal
{
  // token 0x02000009
  public class GenericStack : System.Collections.Stack
  {
    // 0x06000008  slot 65535  RVA 0x03A99A64
    public void .ctor();
  }
}

namespace Unity.Profiling
{
  // token 0x0200000A
  public sealed struct ProfilerCategory
  {
    // 0x0400000E
    ushort m_CategoryId;
    // 0x06000009  slot 65535  RVA 0x02AA9CBC
    internal void .ctor(ushort category);
    // 0x0600000A  slot 65535  RVA 0x02AA9CC4
    public string get_Name();
    // 0x0600000B  slot 3  RVA 0x02AA9E8C
    public virtual string ToString();
    // 0x0600000C  slot 65535  RVA 0x02AA9E90
    public static Unity.Profiling.ProfilerCategory get_Render();
    // 0x0600000D  slot 65535  RVA 0x02AA9E98
    public static Unity.Profiling.ProfilerCategory get_Ai();
    // 0x0600000E  slot 65535  RVA 0x02AA9EA0
    public static Unity.Profiling.ProfilerCategory get_Memory();
    // 0x0600000F  slot 65535  RVA 0x02AA9EA8
    public static ushort op_Implicit(Unity.Profiling.ProfilerCategory category);
    // 0x17000001
    public T Name { get; set; }
    // 0x17000002
    public T Render { get; set; }
    // 0x17000003
    public T Ai { get; set; }
    // 0x17000004
    public T Memory { get; set; }
  }
}

  // token 0x0200000C
  public sealed struct AutoScope
  {
    // 0x04000010
    System.IntPtr m_Ptr;
    // 0x06000013  slot 65535  RVA 0x04EBEBB0
    internal void .ctor(System.IntPtr markerPtr);
    // 0x06000014  slot 4  RVA 0x04EBEC28
    public virtual sealed void Dispose();
  }

namespace Unity.Profiling
{
  // token 0x0200000B
  public sealed struct ProfilerMarker
  {
    // 0x0400000F
    System.IntPtr m_Ptr;
    // 0x06000010  slot 65535  RVA 0x02AA9EAC
    public void .ctor(string name);
    // 0x06000011  slot 65535  RVA 0x02AA9F74
    public void .ctor(Unity.Profiling.ProfilerCategory category, string name);
    // 0x06000012  slot 65535  RVA 0x02AA9FD8
    public AutoScope Auto();
  }
}

namespace Unity.Profiling
{
  // token 0x0200000D
  public sealed enum ProfilerRecorderOptions
  {
    // 0x04000011
    int value__;
    // 0x04000012
    Unity.Profiling.ProfilerRecorderOptions None;
    // 0x04000013
    Unity.Profiling.ProfilerRecorderOptions StartImmediately;
    // 0x04000014
    Unity.Profiling.ProfilerRecorderOptions KeepAliveDuringDomainReload;
    // 0x04000015
    Unity.Profiling.ProfilerRecorderOptions CollectOnlyOnCurrentThread;
    // 0x04000016
    Unity.Profiling.ProfilerRecorderOptions WrapAroundWhenCapacityReached;
    // 0x04000017
    Unity.Profiling.ProfilerRecorderOptions SumAllSamplesInFrame;
    // 0x04000018
    Unity.Profiling.ProfilerRecorderOptions Default;
  }
}

  // token 0x0200000F
  internal sealed enum ControlOptions
  {
    // 0x0400001A
    int value__;
    // 0x0400001B
    ControlOptions Start;
    // 0x0400001C
    ControlOptions Stop;
    // 0x0400001D
    ControlOptions Reset;
    // 0x0400001E
    ControlOptions Release;
  }

namespace Unity.Profiling
{
  // token 0x0200000E
  public sealed struct ProfilerRecorder
  {
    // 0x04000019
    ulong handle;
    // 0x06000015  slot 65535  RVA 0x02AAA054
    public void .ctor(Unity.Profiling.ProfilerCategory category, char* statName, int statNameLen, int capacity, Unity.Profiling.ProfilerRecorderOptions options);
    // 0x06000016  slot 65535  RVA 0x02AAA108
    public static Unity.Profiling.ProfilerRecorder StartNew(Unity.Profiling.ProfilerCategory category, string statName, int capacity, Unity.Profiling.ProfilerRecorderOptions options);
    // 0x06000017  slot 65535  RVA 0x02AAA164
    public bool get_Valid();
    // 0x06000018  slot 65535  RVA 0x02AAA204
    public long get_LastValue();
    // 0x06000019  slot 65535  RVA 0x02AAA0A0
    private static Unity.Profiling.ProfilerRecorder Create(Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle statHandle, int maxSampleCount, Unity.Profiling.ProfilerRecorderOptions options);
    // 0x0600001A  slot 65535  RVA 0x02AAA360
    private static void Control(Unity.Profiling.ProfilerRecorder handle, ControlOptions options);
    // 0x0600001B  slot 65535  RVA 0x02AAA2B4
    private static long GetLastValue(Unity.Profiling.ProfilerRecorder handle);
    // 0x0600001C  slot 65535  RVA 0x02AAA1BC
    private static bool GetValid(Unity.Profiling.ProfilerRecorder handle);
    // 0x0600001D  slot 4  RVA 0x02AAA484
    public virtual sealed void Dispose();
    // 0x0600001E  slot 65535  RVA 0x02AAA254
    private void CheckInitializedAndThrow();
    // 0x0600001F  slot 65535  RVA 0x02AAA2F8
    private static void Create_Injected(Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle statHandle, int maxSampleCount, Unity.Profiling.ProfilerRecorderOptions options, Unity.Profiling.ProfilerRecorder ret);
    // 0x06000020  slot 65535  RVA 0x02AAA3B4
    private static void Control_Injected(Unity.Profiling.ProfilerRecorder handle, ControlOptions options);
    // 0x06000021  slot 65535  RVA 0x02AAA404
    private static long GetLastValue_Injected(Unity.Profiling.ProfilerRecorder handle);
    // 0x06000022  slot 65535  RVA 0x02AAA444
    private static bool GetValid_Injected(Unity.Profiling.ProfilerRecorder handle);
    // 0x17000005
    public T Valid { get; set; }
    // 0x17000006
    public T LastValue { get; set; }
  }
}

namespace Unity.Profiling
{
  // token 0x02000010
  internal sealed class ProfilerRecorderDebugView
  {
  }
}

namespace Unity.Profiling.LowLevel
{
  // token 0x02000011
  public sealed enum MarkerFlags
  {
    // 0x0400001F
    ushort value__;
    // 0x04000020
    Unity.Profiling.LowLevel.MarkerFlags Default;
    // 0x04000021
    Unity.Profiling.LowLevel.MarkerFlags Script;
    // 0x04000022
    Unity.Profiling.LowLevel.MarkerFlags ScriptInvoke;
    // 0x04000023
    Unity.Profiling.LowLevel.MarkerFlags ScriptDeepProfiler;
    // 0x04000024
    Unity.Profiling.LowLevel.MarkerFlags AvailabilityEditor;
    // 0x04000025
    Unity.Profiling.LowLevel.MarkerFlags Warning;
    // 0x04000026
    Unity.Profiling.LowLevel.MarkerFlags Counter;
  }
}

namespace Unity.Profiling.LowLevel.Unsafe
{
  // token 0x02000012
  public sealed struct ProfilerRecorderHandle
  {
    // 0x04000027
    ulong handle;
    // 0x06000023  slot 65535  RVA 0x02AAA4E4
    internal static Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle GetByName(Unity.Profiling.ProfilerCategory category, char* name, int nameLen);
    // 0x06000024  slot 65535  RVA 0x02AAA4EC
    private static Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle GetByName_Unsafe(Unity.Profiling.ProfilerCategory category, char* name, int nameLen);
    // 0x06000025  slot 65535  RVA 0x02AAA554
    private static void GetByName_Unsafe_Injected(Unity.Profiling.ProfilerCategory category, char* name, int nameLen, Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle ret);
  }
}

namespace Unity.Profiling.LowLevel.Unsafe
{
  // token 0x02000013
  public sealed struct ProfilerCategoryDescription
  {
    // 0x04000028
    ushort Id;
    // 0x04000029
    UnityEngine.Color32 Color;
    // 0x0400002A
    int reserved0;
    // 0x0400002B
    int NameUtf8Len;
    // 0x0400002C
    byte* NameUtf8;
  }
}

namespace Unity.Profiling.LowLevel.Unsafe
{
  // token 0x02000014
  public sealed interface ProfilerUnsafeUtility
  {
    // 0x06000026  slot 65535  RVA 0x02AA9D28
    public static Unity.Profiling.LowLevel.Unsafe.ProfilerCategoryDescription GetCategoryDescription(ushort categoryId);
    // 0x06000027  slot 65535  RVA 0x02AA9F0C
    public static System.IntPtr CreateMarker(string name, ushort categoryId, Unity.Profiling.LowLevel.MarkerFlags flags, int metadataCount);
    // 0x06000028  slot 65535  RVA 0x02AAA60C
    public static void BeginSample(System.IntPtr markerPtr);
    // 0x06000029  slot 65535  RVA 0x02AAA64C
    public static void EndSample(System.IntPtr markerPtr);
    // 0x0600002A  slot 65535  RVA 0x02AA9D94
    internal static string Utf8ToString(byte* chars, int charsLen);
    // 0x0600002B  slot 65535  RVA 0x02AAA5BC
    private static void GetCategoryDescription_Injected(ushort categoryId, Unity.Profiling.LowLevel.Unsafe.ProfilerCategoryDescription ret);
  }
}

namespace Unity.Jobs
{
  // token 0x02000015
  public interface IJob
  {
    // 0x0600002C  slot 0  no body
    public virtual void Execute();
  }
}

  // token 0x02000018
  public sealed class ExecuteJobFunction : System.MulticastDelegate
  {
    // 0x06000031  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000032  slot 13  no body
    public virtual void Invoke(T data, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex);
    // 0x06000033  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T data, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex, System.AsyncCallback callback, object object);
    // 0x06000034  slot 15  no body
    public virtual void EndInvoke(T data, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, System.IAsyncResult result);
  }

  // token 0x02000017
  internal sealed struct JobStruct`1
  {
    // 0x0400002D
    System.IntPtr jobReflectionData;
    // 0x0600002F  slot 65535  no body
    public static System.IntPtr Initialize();
    // 0x06000030  slot 65535  no body
    public static void Execute(T data, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex);
  }

namespace Unity.Jobs
{
  // token 0x02000016
  public sealed interface IJobExtensions
  {
    // 0x0600002D  slot 65535  no body
    public static Unity.Jobs.JobHandle Schedule(T jobData, Unity.Jobs.JobHandle dependsOn);
    // 0x0600002E  slot 65535  no body
    public static void Run(T jobData);
  }
}

namespace Unity.Jobs
{
  // token 0x02000019
  public interface IJobParallelFor
  {
    // 0x06000035  slot 0  no body
    public virtual void Execute(int index);
  }
}

  // token 0x0200001C
  public sealed class ExecuteJobFunction : System.MulticastDelegate
  {
    // 0x0600003A  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600003B  slot 13  no body
    public virtual void Invoke(T data, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex);
    // 0x0600003C  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T data, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex, System.AsyncCallback callback, object object);
    // 0x0600003D  slot 15  no body
    public virtual void EndInvoke(T data, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, System.IAsyncResult result);
  }

  // token 0x0200001B
  internal sealed struct ParallelForJobStruct`1
  {
    // 0x0400002E
    System.IntPtr jobReflectionData;
    // 0x06000038  slot 65535  no body
    public static System.IntPtr Initialize();
    // 0x06000039  slot 65535  no body
    public static void Execute(T jobData, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex);
  }

namespace Unity.Jobs
{
  // token 0x0200001A
  public sealed interface IJobParallelForExtensions
  {
    // 0x06000036  slot 65535  no body
    public static Unity.Jobs.JobHandle Schedule(T jobData, int arrayLength, int innerloopBatchCount, Unity.Jobs.JobHandle dependsOn);
    // 0x06000037  slot 65535  no body
    public static void Run(T jobData, int arrayLength);
  }
}

namespace Unity.Jobs
{
  // token 0x0200001D
  public sealed struct JobHandle
  {
    // 0x0400002F
    System.IntPtr jobGroup;
    // 0x04000030
    int version;
    // 0x0600003E  slot 65535  RVA 0x03A9DDE4
    public void Complete();
    // 0x0600003F  slot 65535  RVA 0x03A9DEA4
    public static void CompleteAll(Unity.Collections.NativeArray<Unity.Jobs.JobHandle> jobs);
    // 0x06000040  slot 65535  RVA 0x03A9DF80
    public static void ScheduleBatchedJobs();
    // 0x06000041  slot 65535  RVA 0x03A9DE64
    private static void ScheduleBatchedJobsAndComplete(Unity.Jobs.JobHandle job);
    // 0x06000042  slot 65535  RVA 0x03A9DF30
    private static void ScheduleBatchedJobsAndCompleteAll(void* jobs, int count);
    // 0x06000043  slot 65535  RVA 0x03A9DFB4
    public static Unity.Jobs.JobHandle CombineDependencies(Unity.Jobs.JobHandle job0, Unity.Jobs.JobHandle job1, Unity.Jobs.JobHandle job2);
    // 0x06000044  slot 65535  RVA 0x03A9DFE8
    private static Unity.Jobs.JobHandle CombineDependenciesInternal3(Unity.Jobs.JobHandle job0, Unity.Jobs.JobHandle job1, Unity.Jobs.JobHandle job2);
    // 0x06000045  slot 65535  RVA 0x03A9E058
    private static void CombineDependenciesInternal3_Injected(Unity.Jobs.JobHandle job0, Unity.Jobs.JobHandle job1, Unity.Jobs.JobHandle job2, Unity.Jobs.JobHandle ret);
  }
}

namespace Unity.Jobs.LowLevel.Unsafe
{
  // token 0x0200001E
  public sealed class JobProducerTypeAttribute : System.Attribute
  {
    // 0x04000031
    System.Type <ProducerType>k__BackingField;
    // 0x06000046  slot 65535  RVA 0x03A9E0C0
    public void .ctor(System.Type producerType);
  }
}

namespace Unity.Jobs.LowLevel.Unsafe
{
  // token 0x0200001F
  public sealed struct JobRanges
  {
    // 0x04000032
    int BatchSize;
    // 0x04000033
    int NumJobs;
    // 0x04000034
    int TotalIterationCount;
    // 0x04000035
    int NumPhases;
    // 0x04000036
    System.IntPtr StartEndIndex;
    // 0x04000037
    System.IntPtr PhaseData;
  }
}

namespace Unity.Jobs.LowLevel.Unsafe
{
  // token 0x02000020
  public sealed enum ScheduleMode
  {
    // 0x04000038
    int value__;
    // 0x04000039
    Unity.Jobs.LowLevel.Unsafe.ScheduleMode Run;
    // 0x0400003A
    Unity.Jobs.LowLevel.Unsafe.ScheduleMode Batched;
    // 0x0400003B
    Unity.Jobs.LowLevel.Unsafe.ScheduleMode Parallel;
    // 0x0400003C
    Unity.Jobs.LowLevel.Unsafe.ScheduleMode Single;
  }
}

  // token 0x02000022
  public sealed struct JobScheduleParameters
  {
    // 0x0400003E
    Unity.Jobs.JobHandle Dependency;
    // 0x0400003F
    int ScheduleMode;
    // 0x04000040
    System.IntPtr ReflectionData;
    // 0x04000041
    System.IntPtr JobDataPtr;
    // 0x06000058  slot 65535  RVA 0x04EBD5D8
    public void .ctor(void* i_jobData, System.IntPtr i_reflectionData, Unity.Jobs.JobHandle i_dependency, Unity.Jobs.LowLevel.Unsafe.ScheduleMode i_scheduleMode);
  }

  // token 0x02000023
  internal sealed class PanicFunction_ : System.MulticastDelegate
  {
    // 0x06000059  slot 65535  RVA 0x04EBD61C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600005A  slot 13  RVA 0x04EBD67C
    public virtual void Invoke();
    // 0x0600005B  slot 14  RVA 0x04EBD888
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600005C  slot 15  RVA 0x04EBD8B4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace Unity.Jobs.LowLevel.Unsafe
{
  // token 0x02000021
  public sealed interface JobsUtility
  {
    // 0x0400003D
    PanicFunction_ PanicFunction;
    // 0x06000047  slot 65535  RVA 0x03A9E0EC
    public static void GetJobRange(Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex, int beginIndex, int endIndex);
    // 0x06000048  slot 65535  RVA 0x03A9E140
    public static bool GetWorkStealingRange(Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex, int beginIndex, int endIndex);
    // 0x06000049  slot 65535  RVA 0x03A9E1A8
    public static Unity.Jobs.JobHandle Schedule(JobScheduleParameters parameters);
    // 0x0600004A  slot 65535  RVA 0x03A9E250
    public static Unity.Jobs.JobHandle ScheduleParallelFor(JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount);
    // 0x0600004B  slot 65535  RVA 0x03A9E328
    public static Unity.Jobs.JobHandle ScheduleParallelForTransform(JobScheduleParameters parameters, System.IntPtr transfromAccesssArray);
    // 0x0600004C  slot 65535  RVA 0x03A9E3E8
    public static Unity.Jobs.JobHandle ScheduleParallelForTransformNoFence(JobScheduleParameters parameters, System.IntPtr transfromAccesssArray);
    // 0x0600004D  slot 65535  RVA 0x03A9E4A8
    public static Unity.Jobs.JobHandle ScheduleParallelForTransformReadOnly(JobScheduleParameters parameters, System.IntPtr transfromAccesssArray, int innerloopBatchCount);
    // 0x0600004E  slot 65535  RVA 0x03A9E580
    private static System.IntPtr CreateJobReflectionData(System.Type wrapperJobType, System.Type userJobType, object managedJobFunction0, object managedJobFunction1, object managedJobFunction2);
    // 0x0600004F  slot 65535  RVA 0x03A9E5F0
    public static System.IntPtr CreateJobReflectionData(System.Type type, object managedJobFunction0, object managedJobFunction1, object managedJobFunction2);
    // 0x06000050  slot 65535  RVA 0x03A9E65C
    public static void set_JobCompilerEnabled(bool value);
    // 0x06000051  slot 65535  RVA 0x03A9E69C
    public static int get_JobWorkerMaximumCount();
    // 0x06000052  slot 65535  RVA 0x03A9E6D0
    private static void InvokePanicFunction();
    // 0x06000053  slot 65535  RVA 0x03A9E200
    private static void Schedule_Injected(JobScheduleParameters parameters, Unity.Jobs.JobHandle ret);
    // 0x06000054  slot 65535  RVA 0x03A9E2C0
    private static void ScheduleParallelFor_Injected(JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount, Unity.Jobs.JobHandle ret);
    // 0x06000055  slot 65535  RVA 0x03A9E390
    private static void ScheduleParallelForTransform_Injected(JobScheduleParameters parameters, System.IntPtr transfromAccesssArray, Unity.Jobs.JobHandle ret);
    // 0x06000056  slot 65535  RVA 0x03A9E450
    private static void ScheduleParallelForTransformNoFence_Injected(JobScheduleParameters parameters, System.IntPtr transfromAccesssArray, Unity.Jobs.JobHandle ret);
    // 0x06000057  slot 65535  RVA 0x03A9E518
    private static void ScheduleParallelForTransformReadOnly_Injected(JobScheduleParameters parameters, System.IntPtr transfromAccesssArray, int innerloopBatchCount, Unity.Jobs.JobHandle ret);
    // 0x17000007
    public void JobCompilerEnabled { get; set; }
    // 0x17000008
    public T JobWorkerMaximumCount { get; set; }
  }
}

namespace Unity.IL2CPP.CompilerServices
{
  // token 0x02000024
  internal class Il2CppEagerStaticClassConstructionAttribute : System.Attribute
  {
    // 0x0600005D  slot 65535  RVA 0x03A9D590
    public void .ctor();
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x02000025
  public sealed enum FileState
  {
    // 0x04000042
    int value__;
    // 0x04000043
    Unity.IO.LowLevel.Unsafe.FileState Absent;
    // 0x04000044
    Unity.IO.LowLevel.Unsafe.FileState Exists;
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x02000026
  public sealed enum AssetLoadingSubsystem
  {
    // 0x04000045
    int value__;
    // 0x04000046
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem Other;
    // 0x04000047
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem Texture;
    // 0x04000048
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem VirtualTexture;
    // 0x04000049
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem Mesh;
    // 0x0400004A
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem Audio;
    // 0x0400004B
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem Scripts;
    // 0x0400004C
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem EntitiesScene;
    // 0x0400004D
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem EntitiesStreamBinaryReader;
    // 0x0400004E
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem FileInfo;
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x02000027
  public sealed enum Priority
  {
    // 0x0400004F
    int value__;
    // 0x04000050
    Unity.IO.LowLevel.Unsafe.Priority PriorityLow;
    // 0x04000051
    Unity.IO.LowLevel.Unsafe.Priority PriorityHigh;
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x02000028
  public sealed enum ProcessingState
  {
    // 0x04000052
    int value__;
    // 0x04000053
    Unity.IO.LowLevel.Unsafe.ProcessingState Unknown;
    // 0x04000054
    Unity.IO.LowLevel.Unsafe.ProcessingState InQueue;
    // 0x04000055
    Unity.IO.LowLevel.Unsafe.ProcessingState Reading;
    // 0x04000056
    Unity.IO.LowLevel.Unsafe.ProcessingState Completed;
    // 0x04000057
    Unity.IO.LowLevel.Unsafe.ProcessingState Failed;
    // 0x04000058
    Unity.IO.LowLevel.Unsafe.ProcessingState Canceled;
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x02000029
  public sealed enum FileReadType
  {
    // 0x04000059
    int value__;
    // 0x0400005A
    Unity.IO.LowLevel.Unsafe.FileReadType Sync;
    // 0x0400005B
    Unity.IO.LowLevel.Unsafe.FileReadType Async;
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x0200002A
  public sealed struct AsyncReadManagerRequestMetric
  {
    // 0x0400005C
    string <AssetName>k__BackingField;
    // 0x0400005D
    string <FileName>k__BackingField;
    // 0x0400005E
    ulong <OffsetBytes>k__BackingField;
    // 0x0400005F
    ulong <SizeBytes>k__BackingField;
    // 0x04000060
    ulong <AssetTypeId>k__BackingField;
    // 0x04000061
    ulong <CurrentBytesRead>k__BackingField;
    // 0x04000062
    uint <BatchReadCount>k__BackingField;
    // 0x04000063
    bool <IsBatchRead>k__BackingField;
    // 0x04000064
    Unity.IO.LowLevel.Unsafe.ProcessingState <State>k__BackingField;
    // 0x04000065
    Unity.IO.LowLevel.Unsafe.FileReadType <ReadType>k__BackingField;
    // 0x04000066
    Unity.IO.LowLevel.Unsafe.Priority <PriorityLevel>k__BackingField;
    // 0x04000067
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem <Subsystem>k__BackingField;
    // 0x04000068
    double <RequestTimeMicroseconds>k__BackingField;
    // 0x04000069
    double <TimeInQueueMicroseconds>k__BackingField;
    // 0x0400006A
    double <TotalTimeMicroseconds>k__BackingField;
  }
}

namespace Unity.IO.LowLevel.Unsafe
{
  // token 0x0200002B
  public class AsyncReadManagerMetricsFilters
  {
    // 0x0400006B
    ulong[] TypeIDs;
    // 0x0400006C
    Unity.IO.LowLevel.Unsafe.ProcessingState[] States;
    // 0x0400006D
    Unity.IO.LowLevel.Unsafe.FileReadType[] ReadTypes;
    // 0x0400006E
    Unity.IO.LowLevel.Unsafe.Priority[] PriorityLevels;
    // 0x0400006F
    Unity.IO.LowLevel.Unsafe.AssetLoadingSubsystem[] Subsystems;
  }
}

namespace Unity.Collections
{
  // token 0x0200002C
  public sealed class ReadOnlyAttribute : System.Attribute
  {
    // 0x0600005E  slot 65535  RVA 0x02AAD0C0
    public void .ctor();
  }
}

namespace Unity.Collections
{
  // token 0x0200002D
  public sealed class WriteOnlyAttribute : System.Attribute
  {
    // 0x0600005F  slot 65535  RVA 0x04EBB970
    public void .ctor();
  }
}

namespace Unity.Collections
{
  // token 0x0200002E
  public sealed class DeallocateOnJobCompletionAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections
{
  // token 0x0200002F
  public sealed class NativeFixedLengthAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000030
  public sealed class NativeMatchesParallelForLengthAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000031
  public sealed class NativeDisableParallelForRestrictionAttribute : System.Attribute
  {
    // 0x06000060  slot 65535  RVA 0x02A9FFA8
    public void .ctor();
  }
}

namespace Unity.Collections
{
  // token 0x02000032
  public sealed enum Allocator
  {
    // 0x04000070
    int value__;
    // 0x04000071
    Unity.Collections.Allocator Invalid;
    // 0x04000072
    Unity.Collections.Allocator None;
    // 0x04000073
    Unity.Collections.Allocator Temp;
    // 0x04000074
    Unity.Collections.Allocator TempJob;
    // 0x04000075
    Unity.Collections.Allocator Persistent;
    // 0x04000076
    Unity.Collections.Allocator AudioKernel;
  }
}

namespace Unity.Collections
{
  // token 0x02000033
  public sealed interface NativeLeakDetection
  {
    // 0x04000077
    int s_NativeLeakDetectionMode;
    // 0x06000061  slot 65535  RVA 0x02A9FFB8
    private static void Initialize();
  }
}

namespace Unity.Collections
{
  // token 0x02000034
  public sealed enum NativeArrayOptions
  {
    // 0x04000078
    int value__;
    // 0x04000079
    Unity.Collections.NativeArrayOptions UninitializedMemory;
    // 0x0400007A
    Unity.Collections.NativeArrayOptions ClearMemory;
  }
}

  // token 0x02000036
  public sealed struct Enumerator
  {
    // 0x0400007E
    Unity.Collections.NativeArray<T> m_Array;
    // 0x0400007F
    int m_Index;
    // 0x0600007A  slot 65535  no body
    public void .ctor(Unity.Collections.NativeArray<T> array);
    // 0x0600007B  slot 5  no body
    public virtual sealed void Dispose();
    // 0x0600007C  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x0600007D  slot 8  no body
    public virtual sealed void Reset();
    // 0x0600007E  slot 4  no body
    public virtual sealed T get_Current();
    // 0x0600007F  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700000C
    public T Current { get; set; }
    // 0x1700000D
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Unity.Collections
{
  // token 0x02000035
  public sealed struct NativeArray`1
  {
    // 0x0400007B
    void* m_Buffer;
    // 0x0400007C
    int m_Length;
    // 0x0400007D
    Unity.Collections.Allocator m_AllocatorLabel;
    // 0x06000062  slot 65535  no body
    public void .ctor(int length, Unity.Collections.Allocator allocator, Unity.Collections.NativeArrayOptions options);
    // 0x06000063  slot 65535  no body
    public void .ctor(T[] array, Unity.Collections.Allocator allocator);
    // 0x06000064  slot 65535  no body
    public void .ctor(Unity.Collections.NativeArray<T> array, Unity.Collections.Allocator allocator);
    // 0x06000065  slot 65535  no body
    private static void Allocate(int length, Unity.Collections.Allocator allocator, Unity.Collections.NativeArray<T> array);
    // 0x06000066  slot 65535  no body
    public int get_Length();
    // 0x06000067  slot 65535  no body
    public T get_Item(int index);
    // 0x06000068  slot 65535  no body
    public void set_Item(int index, T value);
    // 0x06000069  slot 65535  no body
    public bool get_IsCreated();
    // 0x0600006A  slot 4  no body
    public virtual sealed void Dispose();
    // 0x0600006B  slot 65535  no body
    public T[] ToArray();
    // 0x0600006C  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x0600006D  slot 5  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600006E  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600006F  slot 7  no body
    public virtual sealed bool Equals(Unity.Collections.NativeArray<T> other);
    // 0x06000070  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000071  slot 2  no body
    public virtual int GetHashCode();
    // 0x06000072  slot 65535  no body
    public static bool op_Inequality(Unity.Collections.NativeArray<T> left, Unity.Collections.NativeArray<T> right);
    // 0x06000073  slot 65535  no body
    public static void Copy(T[] src, Unity.Collections.NativeArray<T> dst);
    // 0x06000074  slot 65535  no body
    public static void Copy(Unity.Collections.NativeArray<T> src, T[] dst);
    // 0x06000075  slot 65535  no body
    public static void Copy(Unity.Collections.NativeArray<T> src, T[] dst, int length);
    // 0x06000076  slot 65535  no body
    public static void Copy(Unity.Collections.NativeArray<T> src, int srcIndex, Unity.Collections.NativeArray<T> dst, int dstIndex, int length);
    // 0x06000077  slot 65535  no body
    public static void Copy(T[] src, int srcIndex, Unity.Collections.NativeArray<T> dst, int dstIndex, int length);
    // 0x06000078  slot 65535  no body
    public static void Copy(Unity.Collections.NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length);
    // 0x06000079  slot 65535  no body
    public Unity.Collections.NativeArray<T> GetSubArray(int start, int length);
    // 0x17000009
    public T Length { get; set; }
    // 0x1700000A
    public T Item { get; set; }
    // 0x1700000B
    public T IsCreated { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000037
  internal sealed class NativeArrayDebugView`1
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000038
  public sealed class NativeContainerAttribute : System.Attribute
  {
    // 0x06000080  slot 65535  RVA 0x02A9FF80
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000039
  public sealed class NativeContainerIsReadOnlyAttribute : System.Attribute
  {
    // 0x06000081  slot 65535  RVA 0x02A9FF88
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200003A
  public sealed class NativeContainerIsAtomicWriteOnlyAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200003B
  public sealed class NativeContainerSupportsMinMaxWriteRestrictionAttribute : System.Attribute
  {
    // 0x06000082  slot 65535  RVA 0x02A9FFA0
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200003C
  public sealed class NativeContainerSupportsDeallocateOnJobCompletionAttribute : System.Attribute
  {
    // 0x06000083  slot 65535  RVA 0x02A9FF90
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200003D
  public sealed class NativeContainerSupportsDeferredConvertListToArray : System.Attribute
  {
    // 0x06000084  slot 65535  RVA 0x02A9FF98
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200003E
  public sealed class NativeSetThreadIndexAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200003F
  public sealed class NativeContainerNeedsThreadIndexAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000040
  public class WriteAccessRequiredAttribute : System.Attribute
  {
    // 0x06000085  slot 65535  RVA 0x04EBB968
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000041
  public sealed class NativeDisableUnsafePtrRestrictionAttribute : System.Attribute
  {
    // 0x06000086  slot 65535  RVA 0x02A9FFB0
    public void .ctor();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000042
  public sealed class NativeDisableContainerSafetyRestrictionAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000043
  public sealed class NativeSetClassTypeToNullOnScheduleAttribute : System.Attribute
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000044
  public sealed interface NativeArrayUnsafeUtility
  {
    // 0x06000087  slot 65535  no body
    public static Unity.Collections.NativeArray<T> ConvertExistingDataToNativeArray(void* dataPointer, int length, Unity.Collections.Allocator allocator);
    // 0x06000088  slot 65535  no body
    public static void* GetUnsafePtr(Unity.Collections.NativeArray<T> nativeArray);
    // 0x06000089  slot 65535  no body
    public static void* GetUnsafeReadOnlyPtr(Unity.Collections.NativeArray<T> nativeArray);
  }
}

  // token 0x02000046
  private sealed struct AlignOfHelper`1
  {
    // 0x04000080
    byte dummy;
    // 0x04000081
    T data;
  }

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000045
  public sealed interface UnsafeUtility
  {
    // 0x0600008A  slot 65535  no body
    public static bool IsBlittable();
    // 0x0600008B  slot 65535  RVA 0x0363A3CC
    public static void* Malloc(long size, int alignment, Unity.Collections.Allocator allocator);
    // 0x0600008C  slot 65535  RVA 0x0363A424
    public static void Free(void* memory, Unity.Collections.Allocator allocator);
    // 0x0600008D  slot 65535  RVA 0x03629308
    public static void MemCpy(void* destination, void* source, long size);
    // 0x0600008E  slot 65535  RVA 0x0363A474
    public static void MemSet(void* destination, byte value, long size);
    // 0x0600008F  slot 65535  RVA 0x0363A4CC
    public static void MemClear(void* destination, long size);
    // 0x06000090  slot 65535  RVA 0x0363A520
    public static int SizeOf(System.Type type);
    // 0x06000091  slot 65535  RVA 0x0363A560
    public static bool IsBlittable(System.Type type);
    // 0x06000092  slot 65535  RVA 0x0363A5A0
    private static bool IsBlittableValueType(System.Type t);
    // 0x06000093  slot 65535  RVA 0x0363A604
    private static string GetReasonForTypeNonBlittableImpl(System.Type t, string name);
    // 0x06000094  slot 65535  RVA 0x0363A7D8
    internal static bool IsArrayBlittable(System.Array arr);
    // 0x06000095  slot 65535  no body
    internal static bool IsGenericListBlittable();
    // 0x06000096  slot 65535  RVA 0x0363A80C
    internal static string GetReasonForArrayNonBlittable(System.Array arr);
    // 0x06000097  slot 65535  no body
    internal static string GetReasonForGenericListNonBlittable();
    // 0x06000098  slot 65535  no body
    public static int AlignOf();
    // 0x06000099  slot 65535  no body
    public static void CopyPtrToStructure(void* ptr, T output);
    // 0x0600009A  slot 65535  no body
    private static void InternalCopyPtrToStructure(void* ptr, T output);
    // 0x0600009B  slot 65535  no body
    public static T ReadArrayElement(void* source, int index);
    // 0x0600009C  slot 65535  no body
    public static void WriteArrayElement(void* destination, int index, T value);
    // 0x0600009D  slot 65535  no body
    public static void* AddressOf(T output);
    // 0x0600009E  slot 65535  no body
    public static int SizeOf();
    // 0x0600009F  slot 65535  no body
    public static T As(U from);
  }
}

namespace Unity.Burst
{
  // token 0x02000047
  public class BurstDiscardAttribute : System.Attribute
  {
    // 0x060000A0  slot 65535  RVA 0x0323DDEC
    public void .ctor();
  }
}

  // token 0x02000049
  public sealed enum BurstLogType
  {
    // 0x04000082
    int value__;
    // 0x04000083
    BurstLogType Info;
    // 0x04000084
    BurstLogType Warning;
    // 0x04000085
    BurstLogType Error;
  }

namespace Unity.Burst.LowLevel
{
  // token 0x02000048
  internal sealed interface BurstCompilerService
  {
    // 0x060000A1  slot 65535  RVA 0x0323DC94
    public static int CompileAsyncDelegateMethod(object delegateMethod, string compilerOptions);
    // 0x060000A2  slot 65535  RVA 0x0323DCE4
    public static void* GetAsyncCompiledAsyncDelegateMethod(int userID);
    // 0x060000A3  slot 65535  RVA 0x0323DD24
    public static void* GetOrCreateSharedMemory(UnityEngine.Hash128 key, uint size_of, uint alignment);
    // 0x060000A4  slot 65535  RVA 0x0323DD7C
    public static void Log(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber);
  }
}

namespace JetBrains.Annotations
{
  // token 0x0200004A
  public sealed class MeansImplicitUseAttribute : System.Attribute
  {
    // 0x04000086
    JetBrains.Annotations.ImplicitUseKindFlags <UseKindFlags>k__BackingField;
    // 0x04000087
    JetBrains.Annotations.ImplicitUseTargetFlags <TargetFlags>k__BackingField;
    // 0x060000A5  slot 65535  RVA 0x03AABFE4
    public void .ctor();
    // 0x060000A6  slot 65535  RVA 0x03AAC014
    public void .ctor(JetBrains.Annotations.ImplicitUseKindFlags useKindFlags, JetBrains.Annotations.ImplicitUseTargetFlags targetFlags);
  }
}

namespace JetBrains.Annotations
{
  // token 0x0200004B
  public sealed enum ImplicitUseKindFlags
  {
    // 0x04000088
    int value__;
    // 0x04000089
    JetBrains.Annotations.ImplicitUseKindFlags Default;
    // 0x0400008A
    JetBrains.Annotations.ImplicitUseKindFlags Access;
    // 0x0400008B
    JetBrains.Annotations.ImplicitUseKindFlags Assign;
    // 0x0400008C
    JetBrains.Annotations.ImplicitUseKindFlags InstantiatedWithFixedConstructorSignature;
    // 0x0400008D
    JetBrains.Annotations.ImplicitUseKindFlags InstantiatedNoFixedConstructorSignature;
  }
}

namespace JetBrains.Annotations
{
  // token 0x0200004C
  public sealed enum ImplicitUseTargetFlags
  {
    // 0x0400008E
    int value__;
    // 0x0400008F
    JetBrains.Annotations.ImplicitUseTargetFlags Default;
    // 0x04000090
    JetBrains.Annotations.ImplicitUseTargetFlags Itself;
    // 0x04000091
    JetBrains.Annotations.ImplicitUseTargetFlags Members;
    // 0x04000092
    JetBrains.Annotations.ImplicitUseTargetFlags WithMembers;
  }
}

namespace JetBrains.Annotations
{
  // token 0x0200004D
  public sealed class PureAttribute : System.Attribute
  {
    // 0x060000A7  slot 65535  RVA 0x02AAA7BC
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x0200004E
  public sealed enum SendMessageOptions
  {
    // 0x04000093
    int value__;
    // 0x04000094
    UnityEngine.SendMessageOptions RequireReceiver;
    // 0x04000095
    UnityEngine.SendMessageOptions DontRequireReceiver;
  }
}

namespace UnityEngine
{
  // token 0x0200004F
  public sealed enum PrimitiveType
  {
    // 0x04000096
    int value__;
    // 0x04000097
    UnityEngine.PrimitiveType Sphere;
    // 0x04000098
    UnityEngine.PrimitiveType Capsule;
    // 0x04000099
    UnityEngine.PrimitiveType Cylinder;
    // 0x0400009A
    UnityEngine.PrimitiveType Cube;
    // 0x0400009B
    UnityEngine.PrimitiveType Plane;
    // 0x0400009C
    UnityEngine.PrimitiveType Quad;
  }
}

namespace UnityEngine
{
  // token 0x02000050
  public sealed enum Space
  {
    // 0x0400009D
    int value__;
    // 0x0400009E
    UnityEngine.Space World;
    // 0x0400009F
    UnityEngine.Space Self;
  }
}

namespace UnityEngine
{
  // token 0x02000051
  public sealed enum RuntimePlatform
  {
    // 0x040000A0
    int value__;
    // 0x040000A1
    UnityEngine.RuntimePlatform OSXEditor;
    // 0x040000A2
    UnityEngine.RuntimePlatform OSXPlayer;
    // 0x040000A3
    UnityEngine.RuntimePlatform WindowsPlayer;
    // 0x040000A4
    UnityEngine.RuntimePlatform OSXWebPlayer;
    // 0x040000A5
    UnityEngine.RuntimePlatform OSXDashboardPlayer;
    // 0x040000A6
    UnityEngine.RuntimePlatform WindowsWebPlayer;
    // 0x040000A7
    UnityEngine.RuntimePlatform WindowsEditor;
    // 0x040000A8
    UnityEngine.RuntimePlatform IPhonePlayer;
    // 0x040000A9
    UnityEngine.RuntimePlatform XBOX360;
    // 0x040000AA
    UnityEngine.RuntimePlatform PS3;
    // 0x040000AB
    UnityEngine.RuntimePlatform Android;
    // 0x040000AC
    UnityEngine.RuntimePlatform NaCl;
    // 0x040000AD
    UnityEngine.RuntimePlatform FlashPlayer;
    // 0x040000AE
    UnityEngine.RuntimePlatform LinuxPlayer;
    // 0x040000AF
    UnityEngine.RuntimePlatform LinuxEditor;
    // 0x040000B0
    UnityEngine.RuntimePlatform WebGLPlayer;
    // 0x040000B1
    UnityEngine.RuntimePlatform MetroPlayerX86;
    // 0x040000B2
    UnityEngine.RuntimePlatform WSAPlayerX86;
    // 0x040000B3
    UnityEngine.RuntimePlatform MetroPlayerX64;
    // 0x040000B4
    UnityEngine.RuntimePlatform WSAPlayerX64;
    // 0x040000B5
    UnityEngine.RuntimePlatform MetroPlayerARM;
    // 0x040000B6
    UnityEngine.RuntimePlatform WSAPlayerARM;
    // 0x040000B7
    UnityEngine.RuntimePlatform WP8Player;
    // 0x040000B8
    UnityEngine.RuntimePlatform BlackBerryPlayer;
    // 0x040000B9
    UnityEngine.RuntimePlatform TizenPlayer;
    // 0x040000BA
    UnityEngine.RuntimePlatform PSP2;
    // 0x040000BB
    UnityEngine.RuntimePlatform PS4;
    // 0x040000BC
    UnityEngine.RuntimePlatform PSM;
    // 0x040000BD
    UnityEngine.RuntimePlatform XboxOne;
    // 0x040000BE
    UnityEngine.RuntimePlatform SamsungTVPlayer;
    // 0x040000BF
    UnityEngine.RuntimePlatform WiiU;
    // 0x040000C0
    UnityEngine.RuntimePlatform tvOS;
    // 0x040000C1
    UnityEngine.RuntimePlatform Switch;
    // 0x040000C2
    UnityEngine.RuntimePlatform Lumin;
    // 0x040000C3
    UnityEngine.RuntimePlatform Stadia;
    // 0x040000C4
    UnityEngine.RuntimePlatform CloudRendering;
    // 0x040000C5
    UnityEngine.RuntimePlatform GameCoreScarlett;
    // 0x040000C6
    UnityEngine.RuntimePlatform GameCoreXboxSeries;
    // 0x040000C7
    UnityEngine.RuntimePlatform GameCoreXboxOne;
    // 0x040000C8
    UnityEngine.RuntimePlatform PS5;
  }
}

namespace UnityEngine
{
  // token 0x02000052
  public sealed enum SystemLanguage
  {
    // 0x040000C9
    int value__;
    // 0x040000CA
    UnityEngine.SystemLanguage Afrikaans;
    // 0x040000CB
    UnityEngine.SystemLanguage Arabic;
    // 0x040000CC
    UnityEngine.SystemLanguage Basque;
    // 0x040000CD
    UnityEngine.SystemLanguage Belarusian;
    // 0x040000CE
    UnityEngine.SystemLanguage Bulgarian;
    // 0x040000CF
    UnityEngine.SystemLanguage Catalan;
    // 0x040000D0
    UnityEngine.SystemLanguage Chinese;
    // 0x040000D1
    UnityEngine.SystemLanguage Czech;
    // 0x040000D2
    UnityEngine.SystemLanguage Danish;
    // 0x040000D3
    UnityEngine.SystemLanguage Dutch;
    // 0x040000D4
    UnityEngine.SystemLanguage English;
    // 0x040000D5
    UnityEngine.SystemLanguage Estonian;
    // 0x040000D6
    UnityEngine.SystemLanguage Faroese;
    // 0x040000D7
    UnityEngine.SystemLanguage Finnish;
    // 0x040000D8
    UnityEngine.SystemLanguage French;
    // 0x040000D9
    UnityEngine.SystemLanguage German;
    // 0x040000DA
    UnityEngine.SystemLanguage Greek;
    // 0x040000DB
    UnityEngine.SystemLanguage Hebrew;
    // 0x040000DC
    UnityEngine.SystemLanguage Icelandic;
    // 0x040000DD
    UnityEngine.SystemLanguage Indonesian;
    // 0x040000DE
    UnityEngine.SystemLanguage Italian;
    // 0x040000DF
    UnityEngine.SystemLanguage Japanese;
    // 0x040000E0
    UnityEngine.SystemLanguage Korean;
    // 0x040000E1
    UnityEngine.SystemLanguage Latvian;
    // 0x040000E2
    UnityEngine.SystemLanguage Lithuanian;
    // 0x040000E3
    UnityEngine.SystemLanguage Norwegian;
    // 0x040000E4
    UnityEngine.SystemLanguage Polish;
    // 0x040000E5
    UnityEngine.SystemLanguage Portuguese;
    // 0x040000E6
    UnityEngine.SystemLanguage Romanian;
    // 0x040000E7
    UnityEngine.SystemLanguage Russian;
    // 0x040000E8
    UnityEngine.SystemLanguage SerboCroatian;
    // 0x040000E9
    UnityEngine.SystemLanguage Slovak;
    // 0x040000EA
    UnityEngine.SystemLanguage Slovenian;
    // 0x040000EB
    UnityEngine.SystemLanguage Spanish;
    // 0x040000EC
    UnityEngine.SystemLanguage Swedish;
    // 0x040000ED
    UnityEngine.SystemLanguage Thai;
    // 0x040000EE
    UnityEngine.SystemLanguage Turkish;
    // 0x040000EF
    UnityEngine.SystemLanguage Ukrainian;
    // 0x040000F0
    UnityEngine.SystemLanguage Vietnamese;
    // 0x040000F1
    UnityEngine.SystemLanguage ChineseSimplified;
    // 0x040000F2
    UnityEngine.SystemLanguage ChineseTraditional;
    // 0x040000F3
    UnityEngine.SystemLanguage Unknown;
    // 0x040000F4
    UnityEngine.SystemLanguage Hungarian;
  }
}

namespace UnityEngine
{
  // token 0x02000053
  public sealed enum LogType
  {
    // 0x040000F5
    int value__;
    // 0x040000F6
    UnityEngine.LogType Error;
    // 0x040000F7
    UnityEngine.LogType Assert;
    // 0x040000F8
    UnityEngine.LogType Warning;
    // 0x040000F9
    UnityEngine.LogType Log;
    // 0x040000FA
    UnityEngine.LogType Exception;
  }
}

namespace UnityEngine
{
  // token 0x02000054
  public sealed enum LogOption
  {
    // 0x040000FB
    int value__;
    // 0x040000FC
    UnityEngine.LogOption None;
    // 0x040000FD
    UnityEngine.LogOption NoStacktrace;
  }
}

namespace UnityEngine
{
  // token 0x02000055
  public sealed enum ThreadPriority
  {
    // 0x040000FE
    int value__;
    // 0x040000FF
    UnityEngine.ThreadPriority Low;
    // 0x04000100
    UnityEngine.ThreadPriority BelowNormal;
    // 0x04000101
    UnityEngine.ThreadPriority Normal;
    // 0x04000102
    UnityEngine.ThreadPriority High;
  }
}

namespace UnityEngine
{
  // token 0x02000056
  public sealed struct SortingLayer
  {
    // 0x04000103
    int m_Id;
    // 0x060000A8  slot 65535  RVA 0x03627ADC
    public static int GetLayerValueFromID(int id);
  }
}

namespace UnityEngine
{
  // token 0x02000057
  public sealed enum WeightedMode
  {
    // 0x04000104
    int value__;
    // 0x04000105
    UnityEngine.WeightedMode None;
    // 0x04000106
    UnityEngine.WeightedMode In;
    // 0x04000107
    UnityEngine.WeightedMode Out;
    // 0x04000108
    UnityEngine.WeightedMode Both;
  }
}

namespace UnityEngine
{
  // token 0x02000058
  public sealed struct Keyframe
  {
    // 0x04000109
    float m_Time;
    // 0x0400010A
    float m_Value;
    // 0x0400010B
    float m_InTangent;
    // 0x0400010C
    float m_OutTangent;
    // 0x0400010D
    int m_WeightedMode;
    // 0x0400010E
    float m_InWeight;
    // 0x0400010F
    float m_OutWeight;
    // 0x060000A9  slot 65535  RVA 0x03A9E730
    public void .ctor(float time, float value);
    // 0x060000AA  slot 65535  RVA 0x03A9E740
    public void .ctor(float time, float value, float inTangent, float outTangent);
    // 0x060000AB  slot 65535  RVA 0x03A9E754
    public void .ctor(float time, float value, float inTangent, float outTangent, float inWeight, float outWeight);
    // 0x060000AC  slot 65535  RVA 0x03A9E76C
    public float get_time();
    // 0x060000AD  slot 65535  RVA 0x03A9E774
    public void set_time(float value);
    // 0x060000AE  slot 65535  RVA 0x03A9E77C
    public float get_value();
    // 0x060000AF  slot 65535  RVA 0x03A9E784
    public void set_value(float value);
    // 0x060000B0  slot 65535  RVA 0x03A9E78C
    public float get_inTangent();
    // 0x060000B1  slot 65535  RVA 0x03A9E794
    public void set_inTangent(float value);
    // 0x060000B2  slot 65535  RVA 0x03A9E79C
    public float get_outTangent();
    // 0x060000B3  slot 65535  RVA 0x03A9E7A4
    public void set_outTangent(float value);
    // 0x060000B4  slot 65535  RVA 0x03A9E7AC
    public float get_inWeight();
    // 0x060000B5  slot 65535  RVA 0x03A9E7B4
    public void set_inWeight(float value);
    // 0x060000B6  slot 65535  RVA 0x03A9E7BC
    public float get_outWeight();
    // 0x060000B7  slot 65535  RVA 0x03A9E7C4
    public void set_outWeight(float value);
    // 0x060000B8  slot 65535  RVA 0x03A9E7CC
    public UnityEngine.WeightedMode get_weightedMode();
    // 0x060000B9  slot 65535  RVA 0x03A9E7D4
    public void set_weightedMode(UnityEngine.WeightedMode value);
    // 0x060000BA  slot 65535  RVA 0x03A9E7DC
    public int get_tangentMode();
    // 0x060000BB  slot 65535  RVA 0x03A9E7EC
    public void set_tangentMode(int value);
    // 0x060000BC  slot 65535  RVA 0x03A9E7E4
    internal int get_tangentModeInternal();
    // 0x060000BD  slot 65535  RVA 0x03A9E7F0
    internal void set_tangentModeInternal(int value);
    // 0x1700000E
    public T time { get; set; }
    // 0x1700000F
    public T value { get; set; }
    // 0x17000010
    public T inTangent { get; set; }
    // 0x17000011
    public T outTangent { get; set; }
    // 0x17000012
    public T inWeight { get; set; }
    // 0x17000013
    public ArrayType outWeight { get; set; }
    // 0x17000014
    public ReturnType weightedMode { get; set; }
    // 0x17000015
    public FieldType tangentMode { get; set; }
    // 0x17000016
    public FieldType tangentModeInternal { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000059
  public sealed enum WrapMode
  {
    // 0x04000110
    int value__;
    // 0x04000111
    UnityEngine.WrapMode Once;
    // 0x04000112
    UnityEngine.WrapMode Loop;
    // 0x04000113
    UnityEngine.WrapMode PingPong;
    // 0x04000114
    UnityEngine.WrapMode Default;
    // 0x04000115
    UnityEngine.WrapMode ClampForever;
    // 0x04000116
    UnityEngine.WrapMode Clamp;
  }
}

namespace UnityEngine
{
  // token 0x0200005A
  public class AnimationCurve
  {
    // 0x04000117
    System.IntPtr m_Ptr;
    // 0x060000BE  slot 65535  RVA 0x03236250
    private static void Internal_Destroy(System.IntPtr ptr);
    // 0x060000BF  slot 65535  RVA 0x03236290
    private static System.IntPtr Internal_Create(UnityEngine.Keyframe[] keys);
    // 0x060000C0  slot 65535  RVA 0x032362D0
    private bool Internal_Equals(System.IntPtr other);
    // 0x060000C1  slot 1  RVA 0x03236320
    protected virtual void Finalize();
    // 0x060000C2  slot 65535  RVA 0x032363BC
    public float Evaluate(float time);
    // 0x060000C3  slot 65535  RVA 0x0323640C
    public UnityEngine.Keyframe[] get_keys();
    // 0x060000C4  slot 65535  RVA 0x0323648C
    public void set_keys(UnityEngine.Keyframe[] value);
    // 0x060000C5  slot 65535  RVA 0x0323652C
    public int AddKey(float time, float value);
    // 0x060000C6  slot 65535  RVA 0x03236584
    public int AddKey(UnityEngine.Keyframe key);
    // 0x060000C7  slot 65535  RVA 0x032365E4
    private int AddKey_Internal(UnityEngine.Keyframe key);
    // 0x060000C8  slot 65535  RVA 0x03236684
    public int MoveKey(int index, UnityEngine.Keyframe key);
    // 0x060000C9  slot 65535  RVA 0x03236734
    public void RemoveKey(int index);
    // 0x060000CA  slot 65535  RVA 0x03236784
    public UnityEngine.Keyframe get_Item(int index);
    // 0x060000CB  slot 65535  RVA 0x032368A0
    public int get_length();
    // 0x060000CC  slot 65535  RVA 0x032364DC
    private void SetKeys(UnityEngine.Keyframe[] keys);
    // 0x060000CD  slot 65535  RVA 0x03236820
    private UnityEngine.Keyframe GetKey(int index);
    // 0x060000CE  slot 65535  RVA 0x0323644C
    private UnityEngine.Keyframe[] GetKeys();
    // 0x060000CF  slot 65535  RVA 0x03236938
    public void SmoothTangents(int index, float weight);
    // 0x060000D0  slot 65535  RVA 0x03236998
    public static UnityEngine.AnimationCurve Constant(float timeStart, float timeEnd, float value);
    // 0x060000D1  slot 65535  RVA 0x032369A8
    public static UnityEngine.AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd);
    // 0x060000D2  slot 65535  RVA 0x03236C00
    public static UnityEngine.AnimationCurve EaseInOut(float timeStart, float valueStart, float timeEnd, float valueEnd);
    // 0x060000D3  slot 65535  RVA 0x03236DE8
    public UnityEngine.WrapMode get_preWrapMode();
    // 0x060000D4  slot 65535  RVA 0x03236E28
    public void set_preWrapMode(UnityEngine.WrapMode value);
    // 0x060000D5  slot 65535  RVA 0x03236E78
    public UnityEngine.WrapMode get_postWrapMode();
    // 0x060000D6  slot 65535  RVA 0x03236EB8
    public void set_postWrapMode(UnityEngine.WrapMode value);
    // 0x060000D7  slot 65535  RVA 0x03236BA4
    public void .ctor(UnityEngine.Keyframe[] keys);
    // 0x060000D8  slot 65535  RVA 0x03236F08
    public void .ctor();
    // 0x060000D9  slot 0  RVA 0x03236F58
    public virtual bool Equals(object o);
    // 0x060000DA  slot 4  RVA 0x03237030
    public virtual sealed bool Equals(UnityEngine.AnimationCurve other);
    // 0x060000DB  slot 2  RVA 0x032370FC
    public virtual int GetHashCode();
    // 0x060000DC  slot 65535  RVA 0x03236634
    private int AddKey_Internal_Injected(UnityEngine.Keyframe key);
    // 0x060000DD  slot 65535  RVA 0x032366DC
    private int MoveKey_Injected(int index, UnityEngine.Keyframe key);
    // 0x060000DE  slot 65535  RVA 0x032368E0
    private void GetKey_Injected(int index, UnityEngine.Keyframe ret);
    // 0x17000017
    public T keys { get; set; }
    // 0x17000018
    public TProcessor Item { get; set; }
    // 0x17000019
    public ArrayType length { get; set; }
    // 0x1700001A
    public ReturnType preWrapMode { get; set; }
    // 0x1700001B
    public ReturnType postWrapMode { get; set; }
  }
}

  // token 0x0200005C
  public sealed class AdvertisingIdentifierCallback : System.MulticastDelegate
  {
    // 0x06000157  slot 65535  RVA 0x04EBB978
    public void .ctor(object object, System.IntPtr method);
    // 0x06000158  slot 13  RVA 0x04EBB9D8
    public virtual void Invoke(string advertisingId, bool trackingEnabled, string errorMsg);
    // 0x06000159  slot 14  RVA 0x04EBBD90
    public virtual System.IAsyncResult BeginInvoke(string advertisingId, bool trackingEnabled, string errorMsg, System.AsyncCallback callback, object object);
    // 0x0600015A  slot 15  RVA 0x04EBBE30
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200005D
  public sealed class LowMemoryCallback : System.MulticastDelegate
  {
    // 0x0600015B  slot 65535  RVA 0x04EBC2FC
    public void .ctor(object object, System.IntPtr method);
    // 0x0600015C  slot 13  RVA 0x04EBC35C
    public virtual void Invoke();
    // 0x0600015D  slot 14  RVA 0x04EBC568
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600015E  slot 15  RVA 0x04EBC594
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200005E
  public sealed class LogCallback : System.MulticastDelegate
  {
    // 0x0600015F  slot 65535  RVA 0x04EBBE3C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000160  slot 13  RVA 0x04EBBE9C
    public virtual void Invoke(string condition, string stackTrace, UnityEngine.LogType type);
    // 0x06000161  slot 14  RVA 0x04EBC254
    public virtual System.IAsyncResult BeginInvoke(string condition, string stackTrace, UnityEngine.LogType type, System.AsyncCallback callback, object object);
    // 0x06000162  slot 15  RVA 0x04EBC2F0
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x0200005B
  public class Application
  {
    // 0x04000118
    LowMemoryCallback lowMemory;
    // 0x04000119
    LogCallback s_LogCallbackHandler;
    // 0x0400011A
    LogCallback s_LogCallbackHandlerThreaded;
    // 0x0400011B
    AdvertisingIdentifierCallback OnAdvertisingIdentifierCallback;
    // 0x0400011C
    System.Action<bool> focusChanged;
    // 0x0400011D
    System.Action<string> deepLinkActivated;
    // 0x0400011E
    System.Func<bool> wantsToQuit;
    // 0x0400011F
    System.Action quitting;
    // 0x04000120
    System.Action unloading;
    // 0x04000121
    LogCallback s_RegisterLogCallbackDeprecated;
    // 0x060000DF  slot 65535  RVA 0x03237108
    public static void Quit(int exitCode);
    // 0x060000E0  slot 65535  RVA 0x03237148
    public static void Quit();
    // 0x060000E1  slot 65535  RVA 0x03237184
    public static void CancelQuit();
    // 0x060000E2  slot 65535  RVA 0x032371B8
    public static void Unload();
    // 0x060000E3  slot 65535  RVA 0x032371EC
    public static bool get_isLoadingLevel();
    // 0x060000E4  slot 65535  RVA 0x03237220
    public static float GetStreamProgressForLevel(int levelIndex);
    // 0x060000E5  slot 65535  RVA 0x0323729C
    public static float GetStreamProgressForLevel(string levelName);
    // 0x060000E6  slot 65535  RVA 0x032372A4
    public static int get_streamedBytes();
    // 0x060000E7  slot 65535  RVA 0x032372AC
    public static bool get_webSecurityEnabled();
    // 0x060000E8  slot 65535  RVA 0x032372B4
    public static bool CanStreamedLevelBeLoaded(int levelIndex);
    // 0x060000E9  slot 65535  RVA 0x0323732C
    public static bool CanStreamedLevelBeLoaded(string levelName);
    // 0x060000EA  slot 65535  RVA 0x0323736C
    public static bool get_isPlaying();
    // 0x060000EB  slot 65535  RVA 0x032373A0
    public static bool IsPlaying(UnityEngine.Object obj);
    // 0x060000EC  slot 65535  RVA 0x032373E0
    public static bool get_isFocused();
    // 0x060000ED  slot 65535  RVA 0x03237414
    public static string[] GetBuildTags();
    // 0x060000EE  slot 65535  RVA 0x03237448
    public static void SetBuildTags(string[] buildTags);
    // 0x060000EF  slot 65535  RVA 0x03237488
    public static string get_buildGUID();
    // 0x060000F0  slot 65535  RVA 0x032374BC
    public static bool get_runInBackground();
    // 0x060000F1  slot 65535  RVA 0x032374F0
    public static void set_runInBackground(bool value);
    // 0x060000F2  slot 65535  RVA 0x03237530
    public static bool HasProLicense();
    // 0x060000F3  slot 65535  RVA 0x03237564
    public static bool get_isBatchMode();
    // 0x060000F4  slot 65535  RVA 0x03237598
    internal static bool get_isTestRun();
    // 0x060000F5  slot 65535  RVA 0x032375CC
    internal static bool get_isHumanControllingUs();
    // 0x060000F6  slot 65535  RVA 0x03237600
    internal static bool HasARGV(string name);
    // 0x060000F7  slot 65535  RVA 0x03237640
    internal static string GetValueForARGV(string name);
    // 0x060000F8  slot 65535  RVA 0x03237680
    public static string get_dataPath();
    // 0x060000F9  slot 65535  RVA 0x032376B4
    public static string get_streamingAssetsPath();
    // 0x060000FA  slot 65535  RVA 0x032376E8
    public static string get_persistentDataPath();
    // 0x060000FB  slot 65535  RVA 0x0323771C
    public static string get_temporaryCachePath();
    // 0x060000FC  slot 65535  RVA 0x03237750
    public static string get_absoluteURL();
    // 0x060000FD  slot 65535  RVA 0x03237784
    public static void ExternalEval(string script);
    // 0x060000FE  slot 65535  RVA 0x0323782C
    private static void Internal_ExternalCall(string script);
    // 0x060000FF  slot 65535  RVA 0x0323786C
    public static string get_unityVersion();
    // 0x06000100  slot 65535  RVA 0x032378A0
    internal static int get_unityVersionVer();
    // 0x06000101  slot 65535  RVA 0x032378D4
    internal static int get_unityVersionMaj();
    // 0x06000102  slot 65535  RVA 0x03237908
    internal static int get_unityVersionMin();
    // 0x06000103  slot 65535  RVA 0x0323793C
    public static string get_version();
    // 0x06000104  slot 65535  RVA 0x03237970
    public static string get_installerName();
    // 0x06000105  slot 65535  RVA 0x032379A4
    public static string get_identifier();
    // 0x06000106  slot 65535  RVA 0x032379D8
    public static UnityEngine.ApplicationInstallMode get_installMode();
    // 0x06000107  slot 65535  RVA 0x03237A0C
    public static UnityEngine.ApplicationSandboxType get_sandboxType();
    // 0x06000108  slot 65535  RVA 0x03237A40
    public static string get_productName();
    // 0x06000109  slot 65535  RVA 0x03237A74
    public static string get_companyName();
    // 0x0600010A  slot 65535  RVA 0x03237AA8
    public static string get_cloudProjectId();
    // 0x0600010B  slot 65535  RVA 0x03237ADC
    public static bool RequestAdvertisingIdentifierAsync(AdvertisingIdentifierCallback delegateMethod);
    // 0x0600010C  slot 65535  RVA 0x03237B1C
    public static void OpenURL(string url);
    // 0x0600010D  slot 65535  RVA 0x03237B5C
    public static void ForceCrash(int mode);
    // 0x0600010E  slot 65535  RVA 0x03237B64
    public static int get_targetFrameRate();
    // 0x0600010F  slot 65535  RVA 0x03237B98
    public static void set_targetFrameRate(int value);
    // 0x06000110  slot 65535  RVA 0x03237BD8
    private static void SetLogCallbackDefined(bool defined);
    // 0x06000111  slot 65535  RVA 0x03237C18
    public static UnityEngine.StackTraceLogType get_stackTraceLogType();
    // 0x06000112  slot 65535  RVA 0x03237C4C
    public static void set_stackTraceLogType(UnityEngine.StackTraceLogType value);
    // 0x06000113  slot 65535  RVA 0x03237C8C
    public static UnityEngine.StackTraceLogType GetStackTraceLogType(UnityEngine.LogType logType);
    // 0x06000114  slot 65535  RVA 0x03237CCC
    public static void SetStackTraceLogType(UnityEngine.LogType logType, UnityEngine.StackTraceLogType stackTraceType);
    // 0x06000115  slot 65535  RVA 0x03237D1C
    public static string get_consoleLogPath();
    // 0x06000116  slot 65535  RVA 0x03237D50
    public static UnityEngine.ThreadPriority get_backgroundLoadingPriority();
    // 0x06000117  slot 65535  RVA 0x03237D84
    public static void set_backgroundLoadingPriority(UnityEngine.ThreadPriority value);
    // 0x06000118  slot 65535  RVA 0x03237DC4
    public static bool get_genuine();
    // 0x06000119  slot 65535  RVA 0x03237DF8
    public static bool get_genuineCheckAvailable();
    // 0x0600011A  slot 65535  RVA 0x03237E2C
    public static UnityEngine.AsyncOperation RequestUserAuthorization(UnityEngine.UserAuthorization mode);
    // 0x0600011B  slot 65535  RVA 0x03237E6C
    public static bool HasUserAuthorization(UnityEngine.UserAuthorization mode);
    // 0x0600011C  slot 65535  RVA 0x03237EAC
    internal static bool get_submitAnalytics();
    // 0x0600011D  slot 65535  RVA 0x03237EE0
    public static bool get_isShowingSplashScreen();
    // 0x0600011E  slot 65535  RVA 0x03237F00
    public static UnityEngine.RuntimePlatform get_platform();
    // 0x0600011F  slot 65535  RVA 0x03237F34
    public static bool get_isMobilePlatform();
    // 0x06000120  slot 65535  RVA 0x03237FAC
    public static bool get_isConsolePlatform();
    // 0x06000121  slot 65535  RVA 0x03238028
    public static UnityEngine.SystemLanguage get_systemLanguage();
    // 0x06000122  slot 65535  RVA 0x0323805C
    public static UnityEngine.NetworkReachability get_internetReachability();
    // 0x06000123  slot 65535  RVA 0x03238090
    public static void add_lowMemory(LowMemoryCallback value);
    // 0x06000124  slot 65535  RVA 0x0323814C
    public static void remove_lowMemory(LowMemoryCallback value);
    // 0x06000125  slot 65535  RVA 0x03238208
    internal static void CallLowMemory();
    // 0x06000126  slot 65535  RVA 0x03238268
    public static void add_logMessageReceived(LogCallback value);
    // 0x06000127  slot 65535  RVA 0x03238320
    public static void remove_logMessageReceived(LogCallback value);
    // 0x06000128  slot 65535  RVA 0x032383B4
    public static void add_logMessageReceivedThreaded(LogCallback value);
    // 0x06000129  slot 65535  RVA 0x0323846C
    public static void remove_logMessageReceivedThreaded(LogCallback value);
    // 0x0600012A  slot 65535  RVA 0x03238500
    private static void CallLogCallback(string logString, string stackTrace, UnityEngine.LogType type, bool invokedOnMainThread);
    // 0x0600012B  slot 65535  RVA 0x032385C4
    internal static void InvokeOnAdvertisingIdentifierCallback(string advertisingId, bool trackingEnabled);
    // 0x0600012C  slot 65535  RVA 0x03238660
    private static string ObjectToJSString(object o);
    // 0x0600012D  slot 65535  RVA 0x03238D08
    public static void ExternalCall(string functionName, object[] args);
    // 0x0600012E  slot 65535  RVA 0x03238D4C
    private static string BuildInvocationForArguments(string functionName, object[] args);
    // 0x0600012F  slot 65535  RVA 0x03238E8C
    public static bool get_isPlayer();
    // 0x06000130  slot 65535  RVA 0x03238E9C
    public static void DontDestroyOnLoad(UnityEngine.Object o);
    // 0x06000131  slot 65535  RVA 0x03238F38
    public static void CaptureScreenshot(string filename, int superSize);
    // 0x06000132  slot 65535  RVA 0x03238F8C
    public static void CaptureScreenshot(string filename);
    // 0x06000133  slot 65535  RVA 0x03238FE0
    public static void add_onBeforeRender(UnityEngine.Events.UnityAction value);
    // 0x06000134  slot 65535  RVA 0x032393B4
    public static void remove_onBeforeRender(UnityEngine.Events.UnityAction value);
    // 0x06000135  slot 65535  RVA 0x0323974C
    public static void add_focusChanged(System.Action<bool> value);
    // 0x06000136  slot 65535  RVA 0x0323980C
    public static void remove_focusChanged(System.Action<bool> value);
    // 0x06000137  slot 65535  RVA 0x032398CC
    public static void add_deepLinkActivated(System.Action<string> value);
    // 0x06000138  slot 65535  RVA 0x0323998C
    public static void remove_deepLinkActivated(System.Action<string> value);
    // 0x06000139  slot 65535  RVA 0x03239A4C
    public static void add_wantsToQuit(System.Func<bool> value);
    // 0x0600013A  slot 65535  RVA 0x03239B0C
    public static void remove_wantsToQuit(System.Func<bool> value);
    // 0x0600013B  slot 65535  RVA 0x03239BCC
    public static void add_quitting(System.Action value);
    // 0x0600013C  slot 65535  RVA 0x03239C8C
    public static void remove_quitting(System.Action value);
    // 0x0600013D  slot 65535  RVA 0x03239D4C
    public static void add_unloading(System.Action value);
    // 0x0600013E  slot 65535  RVA 0x03239E0C
    public static void remove_unloading(System.Action value);
    // 0x0600013F  slot 65535  RVA 0x03239ECC
    private static bool Internal_ApplicationWantsToQuit();
    // 0x06000140  slot 65535  RVA 0x0323A230
    private static void Internal_ApplicationQuit();
    // 0x06000141  slot 65535  RVA 0x0323A290
    private static void Internal_ApplicationUnload();
    // 0x06000142  slot 65535  RVA 0x0323A2F0
    internal static void InvokeOnBeforeRender();
    // 0x06000143  slot 65535  RVA 0x0323A4E8
    internal static void InvokeFocusChanged(bool focus);
    // 0x06000144  slot 65535  RVA 0x0323A564
    internal static void InvokeDeepLinkActivated(string url);
    // 0x06000145  slot 65535  RVA 0x0323A5E0
    public static void RegisterLogCallback(LogCallback handler);
    // 0x06000146  slot 65535  RVA 0x0323A6B8
    public static void RegisterLogCallbackThreaded(LogCallback handler);
    // 0x06000147  slot 65535  RVA 0x0323A5E8
    private static void RegisterLogCallback(LogCallback handler, bool threaded);
    // 0x06000148  slot 65535  RVA 0x0323A6C0
    public static int get_levelCount();
    // 0x06000149  slot 65535  RVA 0x0323A71C
    public static int get_loadedLevel();
    // 0x0600014A  slot 65535  RVA 0x0323A790
    public static string get_loadedLevelName();
    // 0x0600014B  slot 65535  RVA 0x0323A804
    public static void LoadLevel(int index);
    // 0x0600014C  slot 65535  RVA 0x0323A86C
    public static void LoadLevel(string name);
    // 0x0600014D  slot 65535  RVA 0x0323A8D4
    public static void LoadLevelAdditive(int index);
    // 0x0600014E  slot 65535  RVA 0x0323A93C
    public static void LoadLevelAdditive(string name);
    // 0x0600014F  slot 65535  RVA 0x0323A9A4
    public static UnityEngine.AsyncOperation LoadLevelAsync(int index);
    // 0x06000150  slot 65535  RVA 0x0323AA0C
    public static UnityEngine.AsyncOperation LoadLevelAsync(string levelName);
    // 0x06000151  slot 65535  RVA 0x0323AA74
    public static UnityEngine.AsyncOperation LoadLevelAdditiveAsync(int index);
    // 0x06000152  slot 65535  RVA 0x0323AADC
    public static UnityEngine.AsyncOperation LoadLevelAdditiveAsync(string levelName);
    // 0x06000153  slot 65535  RVA 0x0323AB44
    public static bool UnloadLevel(int index);
    // 0x06000154  slot 65535  RVA 0x0323ABA8
    public static bool UnloadLevel(string scenePath);
    // 0x06000155  slot 65535  RVA 0x03238E94
    public static bool get_isEditor();
    // 0x06000156  slot 65535  RVA 0x0323AC0C
    public void .ctor();
    // 0x1700001C
    public T isLoadingLevel { get; set; }
    // 0x1700001D
    public T streamedBytes { get; set; }
    // 0x1700001E
    public T webSecurityEnabled { get; set; }
    // 0x1700001F
    public T isPlaying { get; set; }
    // 0x17000020
    public ArrayType isFocused { get; set; }
    // 0x17000021
    public ReturnType buildGUID { get; set; }
    // 0x17000022
    public FieldType runInBackground { get; set; }
    // 0x17000023
    public FieldType isBatchMode { get; set; }
    // 0x17000024
    public ReturnType isTestRun { get; set; }
    // 0x17000025
    public ReturnType isHumanControllingUs { get; set; }
    // 0x17000026
    public ReturnType dataPath { get; set; }
    // 0x17000027
    public T streamingAssetsPath { get; set; }
    // 0x17000028
    public T persistentDataPath { get; set; }
    // 0x17000029
    public FieldType temporaryCachePath { get; set; }
    // 0x1700002A
    public FieldType absoluteURL { get; set; }
    // 0x1700002B
    public T unityVersion { get; set; }
    // 0x1700002C
    public U unityVersionVer { get; set; }
    // 0x1700002D
    public T unityVersionMaj { get; set; }
    // 0x1700002E
    public T unityVersionMin { get; set; }
    // 0x1700002F
    public T version { get; set; }
    // 0x17000030
    public T installerName { get; set; }
    // 0x17000031
    public T identifier { get; set; }
    // 0x17000032
    public T installMode { get; set; }
    // 0x17000033
    public T sandboxType { get; set; }
    // 0x17000034
    public T productName { get; set; }
    // 0x17000035
    public T companyName { get; set; }
    // 0x17000036
    public T cloudProjectId { get; set; }
    // 0x17000037
    public T targetFrameRate { get; set; }
    // 0x17000038
    public T stackTraceLogType { get; set; }
    // 0x17000039
    public T consoleLogPath { get; set; }
    // 0x1700003A
    public T backgroundLoadingPriority { get; set; }
    // 0x1700003B
    public T genuine { get; set; }
    // 0x1700003C
    public T genuineCheckAvailable { get; set; }
    // 0x1700003D
    public T submitAnalytics { get; set; }
    // 0x1700003E
    public T isShowingSplashScreen { get; set; }
    // 0x1700003F
    public T platform { get; set; }
    // 0x17000040
    public T isMobilePlatform { get; set; }
    // 0x17000041
    public T isConsolePlatform { get; set; }
    // 0x17000042
    public T systemLanguage { get; set; }
    // 0x17000043
    public T internetReachability { get; set; }
    // 0x17000044
    public T isPlayer { get; set; }
    // 0x17000045
    public T levelCount { get; set; }
    // 0x17000046
    public T loadedLevel { get; set; }
    // 0x17000047
    public TResult loadedLevelName { get; set; }
    // 0x17000048
    public TStateMachine isEditor { get; set; }
    // 0x14000001
    public event LowMemoryCallback lowMemory;
    // 0x14000002
    public event LogCallback logMessageReceived;
    // 0x14000003
    public event LogCallback logMessageReceivedThreaded;
    // 0x14000004
    public event UnityEngine.Events.UnityAction onBeforeRender;
    // 0x14000005
    public event System.Action<bool> focusChanged;
    // 0x14000006
    public event System.Action<string> deepLinkActivated;
    // 0x14000007
    public event System.Func<bool> wantsToQuit;
    // 0x14000008
    public event System.Action quitting;
    // 0x14000009
    public event System.Action unloading;
  }
}

namespace UnityEngine
{
  // token 0x0200005F
  public sealed enum StackTraceLogType
  {
    // 0x04000122
    int value__;
    // 0x04000123
    UnityEngine.StackTraceLogType None;
    // 0x04000124
    UnityEngine.StackTraceLogType ScriptOnly;
    // 0x04000125
    UnityEngine.StackTraceLogType Full;
  }
}

namespace UnityEngine
{
  // token 0x02000060
  public sealed enum NetworkReachability
  {
    // 0x04000126
    int value__;
    // 0x04000127
    UnityEngine.NetworkReachability NotReachable;
    // 0x04000128
    UnityEngine.NetworkReachability ReachableViaCarrierDataNetwork;
    // 0x04000129
    UnityEngine.NetworkReachability ReachableViaLocalAreaNetwork;
  }
}

namespace UnityEngine
{
  // token 0x02000061
  public sealed enum UserAuthorization
  {
    // 0x0400012A
    int value__;
    // 0x0400012B
    UnityEngine.UserAuthorization WebCam;
    // 0x0400012C
    UnityEngine.UserAuthorization Microphone;
  }
}

namespace UnityEngine
{
  // token 0x02000062
  public sealed enum ApplicationInstallMode
  {
    // 0x0400012D
    int value__;
    // 0x0400012E
    UnityEngine.ApplicationInstallMode Unknown;
    // 0x0400012F
    UnityEngine.ApplicationInstallMode Store;
    // 0x04000130
    UnityEngine.ApplicationInstallMode DeveloperBuild;
    // 0x04000131
    UnityEngine.ApplicationInstallMode Adhoc;
    // 0x04000132
    UnityEngine.ApplicationInstallMode Enterprise;
    // 0x04000133
    UnityEngine.ApplicationInstallMode Editor;
  }
}

namespace UnityEngine
{
  // token 0x02000063
  public sealed enum ApplicationSandboxType
  {
    // 0x04000134
    int value__;
    // 0x04000135
    UnityEngine.ApplicationSandboxType Unknown;
    // 0x04000136
    UnityEngine.ApplicationSandboxType NotSandboxed;
    // 0x04000137
    UnityEngine.ApplicationSandboxType Sandboxed;
    // 0x04000138
    UnityEngine.ApplicationSandboxType SandboxBroken;
  }
}

namespace UnityEngine
{
  // token 0x02000064
  internal class BootConfigData
  {
    // 0x04000139
    System.IntPtr m_Ptr;
    // 0x06000163  slot 65535  RVA 0x0323CA3C
    private static UnityEngine.BootConfigData WrapBootConfigData(System.IntPtr nativeHandle);
    // 0x06000164  slot 65535  RVA 0x0323CA98
    private void .ctor(System.IntPtr nativeHandle);
  }
}

  // token 0x02000066
  internal sealed enum ProjectionMatrixMode
  {
    // 0x0400013D
    int value__;
    // 0x0400013E
    ProjectionMatrixMode Explicit;
    // 0x0400013F
    ProjectionMatrixMode Implicit;
    // 0x04000140
    ProjectionMatrixMode PhysicalPropertiesBased;
  }

  // token 0x02000067
  public sealed enum GateFitMode
  {
    // 0x04000141
    int value__;
    // 0x04000142
    GateFitMode Vertical;
    // 0x04000143
    GateFitMode Horizontal;
    // 0x04000144
    GateFitMode Fill;
    // 0x04000145
    GateFitMode Overscan;
    // 0x04000146
    GateFitMode None;
  }

  // token 0x02000068
  public sealed struct GateFitParameters
  {
    // 0x04000147
    GateFitMode <mode>k__BackingField;
    // 0x04000148
    float <aspect>k__BackingField;
    // 0x06000265  slot 65535  RVA 0x04EBCFE4
    public GateFitMode get_mode();
    // 0x06000266  slot 65535  RVA 0x04EBCFEC
    public float get_aspect();
    // 0x1700008A
    public T mode { get; set; }
    // 0x1700008B
    public T aspect { get; set; }
  }

  // token 0x02000069
  public sealed enum StereoscopicEye
  {
    // 0x04000149
    int value__;
    // 0x0400014A
    StereoscopicEye Left;
    // 0x0400014B
    StereoscopicEye Right;
  }

  // token 0x0200006A
  public sealed enum MonoOrStereoscopicEye
  {
    // 0x0400014C
    int value__;
    // 0x0400014D
    MonoOrStereoscopicEye Left;
    // 0x0400014E
    MonoOrStereoscopicEye Right;
    // 0x0400014F
    MonoOrStereoscopicEye Mono;
  }

  // token 0x0200006B
  public sealed enum RenderRequestMode
  {
    // 0x04000150
    int value__;
    // 0x04000151
    RenderRequestMode None;
    // 0x04000152
    RenderRequestMode ObjectId;
    // 0x04000153
    RenderRequestMode Depth;
    // 0x04000154
    RenderRequestMode VertexNormal;
    // 0x04000155
    RenderRequestMode WorldPosition;
    // 0x04000156
    RenderRequestMode EntityId;
    // 0x04000157
    RenderRequestMode BaseColor;
    // 0x04000158
    RenderRequestMode SpecularColor;
    // 0x04000159
    RenderRequestMode Metallic;
    // 0x0400015A
    RenderRequestMode Emission;
    // 0x0400015B
    RenderRequestMode Normal;
    // 0x0400015C
    RenderRequestMode Smoothness;
    // 0x0400015D
    RenderRequestMode Occlusion;
    // 0x0400015E
    RenderRequestMode DiffuseColor;
  }

  // token 0x0200006C
  public sealed enum RenderRequestOutputSpace
  {
    // 0x0400015F
    int value__;
    // 0x04000160
    RenderRequestOutputSpace ScreenSpace;
    // 0x04000161
    RenderRequestOutputSpace UV0;
    // 0x04000162
    RenderRequestOutputSpace UV1;
    // 0x04000163
    RenderRequestOutputSpace UV2;
    // 0x04000164
    RenderRequestOutputSpace UV3;
    // 0x04000165
    RenderRequestOutputSpace UV4;
    // 0x04000166
    RenderRequestOutputSpace UV5;
    // 0x04000167
    RenderRequestOutputSpace UV6;
    // 0x04000168
    RenderRequestOutputSpace UV7;
    // 0x04000169
    RenderRequestOutputSpace UV8;
  }

  // token 0x0200006D
  public sealed struct RenderRequest
  {
    // 0x0400016A
    RenderRequestMode m_CameraRenderMode;
    // 0x0400016B
    UnityEngine.RenderTexture m_ResultRT;
    // 0x0400016C
    RenderRequestOutputSpace m_OutputSpace;
  }

  // token 0x0200006E
  public sealed class CameraCallback : System.MulticastDelegate
  {
    // 0x06000267  slot 65535  RVA 0x04EBCBDC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000268  slot 13  RVA 0x04EBCC3C
    public virtual void Invoke(UnityEngine.Camera cam);
    // 0x06000269  slot 14  RVA 0x04EBCFB4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Camera cam, System.AsyncCallback callback, object object);
    // 0x0600026A  slot 15  RVA 0x04EBCFD8
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x02000065
  public sealed class Camera : UnityEngine.Behaviour
  {
    // 0x0400013A
    CameraCallback onPreCull;
    // 0x0400013B
    CameraCallback onPreRender;
    // 0x0400013C
    CameraCallback onPostRender;
    // 0x06000165  slot 65535  RVA 0x0323DDF4
    public void .ctor();
    // 0x06000166  slot 65535  RVA 0x0323DDF8
    public float get_nearClipPlane();
    // 0x06000167  slot 65535  RVA 0x0323DE38
    public void set_nearClipPlane(float value);
    // 0x06000168  slot 65535  RVA 0x0323DE88
    public float get_farClipPlane();
    // 0x06000169  slot 65535  RVA 0x0323DEC8
    public void set_farClipPlane(float value);
    // 0x0600016A  slot 65535  RVA 0x0323DF18
    public float get_fieldOfView();
    // 0x0600016B  slot 65535  RVA 0x0323DF58
    public void set_fieldOfView(float value);
    // 0x0600016C  slot 65535  RVA 0x0323DFA8
    public UnityEngine.RenderingPath get_renderingPath();
    // 0x0600016D  slot 65535  RVA 0x0323DFE8
    public void set_renderingPath(UnityEngine.RenderingPath value);
    // 0x0600016E  slot 65535  RVA 0x0323E038
    public UnityEngine.RenderingPath get_actualRenderingPath();
    // 0x0600016F  slot 65535  RVA 0x0323E078
    public void Reset();
    // 0x06000170  slot 65535  RVA 0x0323E0B8
    public bool get_allowHDR();
    // 0x06000171  slot 65535  RVA 0x0323E0F8
    public void set_allowHDR(bool value);
    // 0x06000172  slot 65535  RVA 0x0323E148
    public bool get_allowMSAA();
    // 0x06000173  slot 65535  RVA 0x0323E188
    public void set_allowMSAA(bool value);
    // 0x06000174  slot 65535  RVA 0x0323E1D8
    public bool get_allowDynamicResolution();
    // 0x06000175  slot 65535  RVA 0x0323E218
    public void set_allowDynamicResolution(bool value);
    // 0x06000176  slot 65535  RVA 0x0323E268
    public bool get_forceIntoRenderTexture();
    // 0x06000177  slot 65535  RVA 0x0323E2A8
    public void set_forceIntoRenderTexture(bool value);
    // 0x06000178  slot 65535  RVA 0x0323E2F8
    public float get_orthographicSize();
    // 0x06000179  slot 65535  RVA 0x0323E338
    public void set_orthographicSize(float value);
    // 0x0600017A  slot 65535  RVA 0x0323E388
    public bool get_orthographic();
    // 0x0600017B  slot 65535  RVA 0x0323E3C8
    public void set_orthographic(bool value);
    // 0x0600017C  slot 65535  RVA 0x0323E418
    public UnityEngine.Rendering.OpaqueSortMode get_opaqueSortMode();
    // 0x0600017D  slot 65535  RVA 0x0323E458
    public void set_opaqueSortMode(UnityEngine.Rendering.OpaqueSortMode value);
    // 0x0600017E  slot 65535  RVA 0x0323E4A8
    public UnityEngine.TransparencySortMode get_transparencySortMode();
    // 0x0600017F  slot 65535  RVA 0x0323E4E8
    public void set_transparencySortMode(UnityEngine.TransparencySortMode value);
    // 0x06000180  slot 65535  RVA 0x0323E538
    public UnityEngine.Vector3 get_transparencySortAxis();
    // 0x06000181  slot 65535  RVA 0x0323E5E8
    public void set_transparencySortAxis(UnityEngine.Vector3 value);
    // 0x06000182  slot 65535  RVA 0x0323E690
    public void ResetTransparencySortSettings();
    // 0x06000183  slot 65535  RVA 0x0323E6D0
    public float get_depth();
    // 0x06000184  slot 65535  RVA 0x0323E710
    public void set_depth(float value);
    // 0x06000185  slot 65535  RVA 0x0323E760
    public float get_aspect();
    // 0x06000186  slot 65535  RVA 0x0323E7A0
    public void set_aspect(float value);
    // 0x06000187  slot 65535  RVA 0x0323E7F0
    public void ResetAspect();
    // 0x06000188  slot 65535  RVA 0x0323E830
    public UnityEngine.Vector3 get_velocity();
    // 0x06000189  slot 65535  RVA 0x0323E8E0
    public int get_cullingMask();
    // 0x0600018A  slot 65535  RVA 0x0323E920
    public void set_cullingMask(int value);
    // 0x0600018B  slot 65535  RVA 0x0323E970
    public int get_eventMask();
    // 0x0600018C  slot 65535  RVA 0x0323E9B0
    public void set_eventMask(int value);
    // 0x0600018D  slot 65535  RVA 0x0323EA00
    public int get_renderCullingMask();
    // 0x0600018E  slot 65535  RVA 0x0323EA40
    public void set_renderCullingMask(int value);
    // 0x0600018F  slot 65535  RVA 0x0323EA90
    public bool get_layerCullSpherical();
    // 0x06000190  slot 65535  RVA 0x0323EAD0
    public void set_layerCullSpherical(bool value);
    // 0x06000191  slot 65535  RVA 0x0323EB20
    public UnityEngine.CameraType get_cameraType();
    // 0x06000192  slot 65535  RVA 0x0323EB60
    public void set_cameraType(UnityEngine.CameraType value);
    // 0x06000193  slot 65535  RVA 0x0323EBB0
    public ulong get_overrideSceneCullingMask();
    // 0x06000194  slot 65535  RVA 0x0323EBF0
    public void set_overrideSceneCullingMask(ulong value);
    // 0x06000195  slot 65535  RVA 0x0323EC40
    internal ulong get_sceneCullingMask();
    // 0x06000196  slot 65535  RVA 0x0323EC80
    private float[] GetLayerCullDistances();
    // 0x06000197  slot 65535  RVA 0x0323ECC0
    private void SetLayerCullDistances(float[] d);
    // 0x06000198  slot 65535  RVA 0x0323ED10
    public float[] get_layerCullDistances();
    // 0x06000199  slot 65535  RVA 0x0323ED50
    public void set_layerCullDistances(float[] value);
    // 0x0600019A  slot 65535  RVA 0x0323EDFC
    internal static int get_PreviewCullingLayer();
    // 0x0600019B  slot 65535  RVA 0x0323EE30
    public bool get_useOcclusionCulling();
    // 0x0600019C  slot 65535  RVA 0x0323EE70
    public void set_useOcclusionCulling(bool value);
    // 0x0600019D  slot 65535  RVA 0x0323EEC0
    public UnityEngine.Matrix4x4 get_cullingMatrix();
    // 0x0600019E  slot 65535  RVA 0x0323EF88
    public void set_cullingMatrix(UnityEngine.Matrix4x4 value);
    // 0x0600019F  slot 65535  RVA 0x0323F028
    public void ResetCullingMatrix();
    // 0x060001A0  slot 65535  RVA 0x0323F068
    public int[] GetCustomCullResult(UnityEngine.Bounds[] aabbList);
    // 0x060001A1  slot 65535  RVA 0x0323F0B8
    private int GetCustomCullResultNoAlloc_Internal(UnityEngine.Bounds[] aabbList, int[] outCulledResult);
    // 0x060001A2  slot 65535  RVA 0x0323F110
    public int GetCustomCullResultNoAlloc(UnityEngine.Bounds[] aabbList, System.Collections.Generic.List<int> outCulledResult);
    // 0x060001A3  slot 65535  RVA 0x0323F27C
    public int GetCustomCullResultWithListNoAlloc(System.Collections.Generic.List<UnityEngine.Bounds> aabbList, System.Collections.Generic.List<int> outCulledResult);
    // 0x060001A4  slot 65535  RVA 0x0323F418
    private int[] GetCustomCullResultWithNativeArray_Internal(System.IntPtr aabbList, int aabbCount);
    // 0x060001A5  slot 65535  RVA 0x0323F470
    public int[] GetCustomCullResultWithNativeArray(Unity.Collections.NativeArray<UnityEngine.Bounds> aabbList);
    // 0x060001A6  slot 65535  RVA 0x0323F50C
    private int GetCustomCullResultWithNativeArrayNoAlloc_Internal(System.IntPtr aabbList, int aabbCount, int[] outCulledResult);
    // 0x060001A7  slot 65535  RVA 0x0323F574
    public int GetCustomCullResultWithNativeArrayNoAlloc(Unity.Collections.NativeArray<UnityEngine.Bounds> aabbList, System.Collections.Generic.List<int> outCulledResult);
    // 0x060001A8  slot 65535  RVA 0x0323F718
    private int GetCustomCullResultWithOBBNoAlloc_Internal(UnityEngine.OrientedBounds[] obbList, int[] outCulledResult);
    // 0x060001A9  slot 65535  RVA 0x0323F770
    public int GetCustomCullResultWithOBBNoAlloc(UnityEngine.OrientedBounds[] obbList, System.Collections.Generic.List<int> outCulledResult);
    // 0x060001AA  slot 65535  RVA 0x0323F8DC
    public int GetCustomCullResultWithOBBListNoAlloc(System.Collections.Generic.List<UnityEngine.OrientedBounds> obbList, System.Collections.Generic.List<int> outCulledResult);
    // 0x060001AB  slot 65535  RVA 0x0323FA78
    private int GetCustomCullResultWithOBBNativeArrayNoAlloc_Internal(System.IntPtr obbList, int aabbCount, int[] outCulledResult);
    // 0x060001AC  slot 65535  RVA 0x0323FAE0
    public int GetCustomCullResultWithOBBNativeArrayNoAlloc(Unity.Collections.NativeArray<UnityEngine.OrientedBounds> obbList, System.Collections.Generic.List<int> outCulledResult);
    // 0x060001AD  slot 65535  RVA 0x0323FC84
    public UnityEngine.Color get_backgroundColor();
    // 0x060001AE  slot 65535  RVA 0x0323FD30
    public void set_backgroundColor(UnityEngine.Color value);
    // 0x060001AF  slot 65535  RVA 0x0323FDD8
    public UnityEngine.CameraClearFlags get_clearFlags();
    // 0x060001B0  slot 65535  RVA 0x0323FE18
    public void set_clearFlags(UnityEngine.CameraClearFlags value);
    // 0x060001B1  slot 65535  RVA 0x0323FE68
    public UnityEngine.DepthTextureMode get_depthTextureMode();
    // 0x060001B2  slot 65535  RVA 0x0323FEA8
    public void set_depthTextureMode(UnityEngine.DepthTextureMode value);
    // 0x060001B3  slot 65535  RVA 0x0323FEF8
    public bool get_clearStencilAfterLightingPass();
    // 0x060001B4  slot 65535  RVA 0x0323FF38
    public void set_clearStencilAfterLightingPass(bool value);
    // 0x060001B5  slot 65535  RVA 0x0323FF88
    public void SetReplacementShader(UnityEngine.Shader shader, string replacementTag);
    // 0x060001B6  slot 65535  RVA 0x0323FFE0
    public void ResetReplacementShader();
    // 0x060001B7  slot 65535  RVA 0x03240020
    internal ProjectionMatrixMode get_projectionMatrixMode();
    // 0x060001B8  slot 65535  RVA 0x03240060
    public bool get_usePhysicalProperties();
    // 0x060001B9  slot 65535  RVA 0x032400A0
    public void set_usePhysicalProperties(bool value);
    // 0x060001BA  slot 65535  RVA 0x032400F0
    public UnityEngine.Vector2 get_sensorSize();
    // 0x060001BB  slot 65535  RVA 0x03240198
    public void set_sensorSize(UnityEngine.Vector2 value);
    // 0x060001BC  slot 65535  RVA 0x0324023C
    public UnityEngine.Vector2 get_lensShift();
    // 0x060001BD  slot 65535  RVA 0x032402E4
    public void set_lensShift(UnityEngine.Vector2 value);
    // 0x060001BE  slot 65535  RVA 0x03240388
    public float get_focalLength();
    // 0x060001BF  slot 65535  RVA 0x032403C8
    public void set_focalLength(float value);
    // 0x060001C0  slot 65535  RVA 0x03240418
    public GateFitMode get_gateFit();
    // 0x060001C1  slot 65535  RVA 0x03240458
    public void set_gateFit(GateFitMode value);
    // 0x060001C2  slot 65535  RVA 0x032404A8
    public float GetGateFittedFieldOfView();
    // 0x060001C3  slot 65535  RVA 0x032404E8
    public UnityEngine.Vector2 GetGateFittedLensShift();
    // 0x060001C4  slot 65535  RVA 0x03240590
    internal UnityEngine.Vector3 GetLocalSpaceAim();
    // 0x060001C5  slot 65535  RVA 0x03240640
    public UnityEngine.Rect get_rect();
    // 0x060001C6  slot 65535  RVA 0x032406EC
    public void set_rect(UnityEngine.Rect value);
    // 0x060001C7  slot 65535  RVA 0x03240794
    public UnityEngine.Rect get_pixelRect();
    // 0x060001C8  slot 65535  RVA 0x03240840
    public void set_pixelRect(UnityEngine.Rect value);
    // 0x060001C9  slot 65535  RVA 0x032408E8
    public int get_pixelWidth();
    // 0x060001CA  slot 65535  RVA 0x03240928
    public int get_pixelHeight();
    // 0x060001CB  slot 65535  RVA 0x03240968
    public int get_scaledPixelWidth();
    // 0x060001CC  slot 65535  RVA 0x032409A8
    public int get_scaledPixelHeight();
    // 0x060001CD  slot 65535  RVA 0x032409E8
    public UnityEngine.RenderTexture get_targetTexture();
    // 0x060001CE  slot 65535  RVA 0x03240A28
    public void set_targetTexture(UnityEngine.RenderTexture value);
    // 0x060001CF  slot 65535  RVA 0x03240A78
    public UnityEngine.RenderTexture get_activeTexture();
    // 0x060001D0  slot 65535  RVA 0x03240AB8
    public int get_targetDisplay();
    // 0x060001D1  slot 65535  RVA 0x03240AF8
    public void set_targetDisplay(int value);
    // 0x060001D2  slot 65535  RVA 0x03240B48
    private void SetTargetBuffersImpl(UnityEngine.RenderBuffer color, UnityEngine.RenderBuffer depth);
    // 0x060001D3  slot 65535  RVA 0x03240BFC
    public void SetTargetBuffers(UnityEngine.RenderBuffer colorBuffer, UnityEngine.RenderBuffer depthBuffer);
    // 0x060001D4  slot 65535  RVA 0x03240C00
    private void SetTargetBuffersMRTImpl(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth);
    // 0x060001D5  slot 65535  RVA 0x03240CBC
    public void SetTargetBuffers(UnityEngine.RenderBuffer[] colorBuffer, UnityEngine.RenderBuffer depthBuffer);
    // 0x060001D6  slot 65535  RVA 0x03240CC0
    internal string[] GetCameraBufferWarnings();
    // 0x060001D7  slot 65535  RVA 0x03240D00
    public UnityEngine.Matrix4x4 get_cameraToWorldMatrix();
    // 0x060001D8  slot 65535  RVA 0x03240DC8
    public UnityEngine.Matrix4x4 get_worldToCameraMatrix();
    // 0x060001D9  slot 65535  RVA 0x03240E90
    public void set_worldToCameraMatrix(UnityEngine.Matrix4x4 value);
    // 0x060001DA  slot 65535  RVA 0x03240F30
    public UnityEngine.Matrix4x4 get_projectionMatrix();
    // 0x060001DB  slot 65535  RVA 0x03240FF8
    public void set_projectionMatrix(UnityEngine.Matrix4x4 value);
    // 0x060001DC  slot 65535  RVA 0x03241098
    public UnityEngine.Matrix4x4 get_nonJitteredProjectionMatrix();
    // 0x060001DD  slot 65535  RVA 0x03241160
    public void set_nonJitteredProjectionMatrix(UnityEngine.Matrix4x4 value);
    // 0x060001DE  slot 65535  RVA 0x03241200
    public bool get_useJitteredProjectionMatrixForTransparentRendering();
    // 0x060001DF  slot 65535  RVA 0x03241240
    public void set_useJitteredProjectionMatrixForTransparentRendering(bool value);
    // 0x060001E0  slot 65535  RVA 0x03241290
    public UnityEngine.Matrix4x4 get_previousViewProjectionMatrix();
    // 0x060001E1  slot 65535  RVA 0x03241358
    public void ResetWorldToCameraMatrix();
    // 0x060001E2  slot 65535  RVA 0x03241398
    public void ResetProjectionMatrix();
    // 0x060001E3  slot 65535  RVA 0x032413D8
    public UnityEngine.Matrix4x4 CalculateObliqueMatrix(UnityEngine.Vector4 clipPlane);
    // 0x060001E4  slot 65535  RVA 0x032414B4
    public UnityEngine.Vector3 WorldToScreenPoint(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye);
    // 0x060001E5  slot 65535  RVA 0x03241598
    public UnityEngine.Vector3 WorldToViewportPoint(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye);
    // 0x060001E6  slot 65535  RVA 0x0324167C
    public UnityEngine.Vector3 ViewportToWorldPoint(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye);
    // 0x060001E7  slot 65535  RVA 0x03241760
    public UnityEngine.Vector3 ScreenToWorldPoint(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye);
    // 0x060001E8  slot 65535  RVA 0x03241844
    public UnityEngine.Vector3 WorldToScreenPoint(UnityEngine.Vector3 position);
    // 0x060001E9  slot 65535  RVA 0x0324184C
    public UnityEngine.Vector3 WorldToViewportPoint(UnityEngine.Vector3 position);
    // 0x060001EA  slot 65535  RVA 0x03241854
    public UnityEngine.Vector3 ViewportToWorldPoint(UnityEngine.Vector3 position);
    // 0x060001EB  slot 65535  RVA 0x0324185C
    public UnityEngine.Vector3 ScreenToWorldPoint(UnityEngine.Vector3 position);
    // 0x060001EC  slot 65535  RVA 0x03241864
    public UnityEngine.Vector3 ScreenToViewportPoint(UnityEngine.Vector3 position);
    // 0x060001ED  slot 65535  RVA 0x03241928
    public UnityEngine.Vector3 ViewportToScreenPoint(UnityEngine.Vector3 position);
    // 0x060001EE  slot 65535  RVA 0x032419EC
    internal UnityEngine.Vector2 GetFrustumPlaneSizeAt(float distance);
    // 0x060001EF  slot 65535  RVA 0x03241AAC
    private UnityEngine.Ray ViewportPointToRay(UnityEngine.Vector2 pos, MonoOrStereoscopicEye eye);
    // 0x060001F0  slot 65535  RVA 0x03241B98
    public UnityEngine.Ray ViewportPointToRay(UnityEngine.Vector3 pos, MonoOrStereoscopicEye eye);
    // 0x060001F1  slot 65535  RVA 0x03241BD8
    public UnityEngine.Ray ViewportPointToRay(UnityEngine.Vector3 pos);
    // 0x060001F2  slot 65535  RVA 0x03241C30
    private UnityEngine.Ray ScreenPointToRay(UnityEngine.Vector2 pos, MonoOrStereoscopicEye eye);
    // 0x060001F3  slot 65535  RVA 0x03241D1C
    public UnityEngine.Ray ScreenPointToRay(UnityEngine.Vector3 pos, MonoOrStereoscopicEye eye);
    // 0x060001F4  slot 65535  RVA 0x03241D5C
    public UnityEngine.Ray ScreenPointToRay(UnityEngine.Vector3 pos);
    // 0x060001F5  slot 65535  RVA 0x03241DB4
    private void CalculateFrustumCornersInternal(UnityEngine.Rect viewport, float z, MonoOrStereoscopicEye eye, UnityEngine.Vector3[] outCorners);
    // 0x060001F6  slot 65535  RVA 0x03241EAC
    public void CalculateFrustumCorners(UnityEngine.Rect viewport, float z, MonoOrStereoscopicEye eye, UnityEngine.Vector3[] outCorners);
    // 0x060001F7  slot 65535  RVA 0x03241F64
    private static void CalculateProjectionMatrixFromPhysicalPropertiesInternal(UnityEngine.Matrix4x4 output, float focalLength, UnityEngine.Vector2 sensorSize, UnityEngine.Vector2 lensShift, float nearClip, float farClip, float gateAspect, GateFitMode gateFitMode);
    // 0x060001F8  slot 65535  RVA 0x03242098
    public static void CalculateProjectionMatrixFromPhysicalProperties(UnityEngine.Matrix4x4 output, float focalLength, UnityEngine.Vector2 sensorSize, UnityEngine.Vector2 lensShift, float nearClip, float farClip, GateFitParameters gateFitParameters);
    // 0x060001F9  slot 65535  RVA 0x032420A4
    public static float FocalLengthToFieldOfView(float focalLength, float sensorSize);
    // 0x060001FA  slot 65535  RVA 0x032420F0
    public static float FieldOfViewToFocalLength(float fieldOfView, float sensorSize);
    // 0x060001FB  slot 65535  RVA 0x0324213C
    public static float HorizontalToVerticalFieldOfView(float horizontalFieldOfView, float aspectRatio);
    // 0x060001FC  slot 65535  RVA 0x03242188
    public static float VerticalToHorizontalFieldOfView(float verticalFieldOfView, float aspectRatio);
    // 0x060001FD  slot 65535  RVA 0x032421D4
    public static UnityEngine.Camera get_main();
    // 0x060001FE  slot 65535  RVA 0x03242208
    public static UnityEngine.Camera get_current();
    // 0x060001FF  slot 65535  RVA 0x0324223C
    public UnityEngine.SceneManagement.Scene get_scene();
    // 0x06000200  slot 65535  RVA 0x032422E4
    public void set_scene(UnityEngine.SceneManagement.Scene value);
    // 0x06000201  slot 65535  RVA 0x03242388
    public bool get_stereoEnabled();
    // 0x06000202  slot 65535  RVA 0x032423C8
    public float get_stereoSeparation();
    // 0x06000203  slot 65535  RVA 0x03242408
    public void set_stereoSeparation(float value);
    // 0x06000204  slot 65535  RVA 0x03242458
    public float get_stereoConvergence();
    // 0x06000205  slot 65535  RVA 0x03242498
    public void set_stereoConvergence(float value);
    // 0x06000206  slot 65535  RVA 0x032424E8
    public bool get_areVRStereoViewMatricesWithinSingleCullTolerance();
    // 0x06000207  slot 65535  RVA 0x03242528
    public UnityEngine.StereoTargetEyeMask get_stereoTargetEye();
    // 0x06000208  slot 65535  RVA 0x03242568
    public void set_stereoTargetEye(UnityEngine.StereoTargetEyeMask value);
    // 0x06000209  slot 65535  RVA 0x032425B8
    public MonoOrStereoscopicEye get_stereoActiveEye();
    // 0x0600020A  slot 65535  RVA 0x032425F8
    public UnityEngine.Matrix4x4 GetStereoNonJitteredProjectionMatrix(StereoscopicEye eye);
    // 0x0600020B  slot 65535  RVA 0x032426D0
    public UnityEngine.Matrix4x4 GetStereoViewMatrix(StereoscopicEye eye);
    // 0x0600020C  slot 65535  RVA 0x032427A8
    public void CopyStereoDeviceProjectionMatrixToNonJittered(StereoscopicEye eye);
    // 0x0600020D  slot 65535  RVA 0x032427F8
    public UnityEngine.Matrix4x4 GetStereoProjectionMatrix(StereoscopicEye eye);
    // 0x0600020E  slot 65535  RVA 0x032428D0
    public void SetStereoProjectionMatrix(StereoscopicEye eye, UnityEngine.Matrix4x4 matrix);
    // 0x0600020F  slot 65535  RVA 0x03242980
    public void ResetStereoProjectionMatrices();
    // 0x06000210  slot 65535  RVA 0x032429C0
    public void SetStereoViewMatrix(StereoscopicEye eye, UnityEngine.Matrix4x4 matrix);
    // 0x06000211  slot 65535  RVA 0x03242A70
    public void ResetStereoViewMatrices();
    // 0x06000212  slot 65535  RVA 0x03242AB0
    private static int GetAllCamerasCount();
    // 0x06000213  slot 65535  RVA 0x03242AE4
    private static int GetAllCamerasImpl(UnityEngine.Camera[] cam);
    // 0x06000214  slot 65535  RVA 0x03242B24
    public static int get_allCamerasCount();
    // 0x06000215  slot 65535  RVA 0x03242B58
    public static UnityEngine.Camera[] get_allCameras();
    // 0x06000216  slot 65535  RVA 0x03242BFC
    public static int GetAllCameras(UnityEngine.Camera[] cameras);
    // 0x06000217  slot 65535  RVA 0x03242CD8
    private bool RenderToCubemapImpl(UnityEngine.Texture tex, int faceMask);
    // 0x06000218  slot 65535  RVA 0x03242D30
    public bool RenderToCubemap(UnityEngine.Cubemap cubemap, int faceMask);
    // 0x06000219  slot 65535  RVA 0x03242D88
    public bool RenderToCubemap(UnityEngine.Cubemap cubemap);
    // 0x0600021A  slot 65535  RVA 0x03242DDC
    public bool RenderToCubemap(UnityEngine.RenderTexture cubemap, int faceMask);
    // 0x0600021B  slot 65535  RVA 0x03242E34
    public bool RenderToCubemap(UnityEngine.RenderTexture cubemap);
    // 0x0600021C  slot 65535  RVA 0x03242E88
    private bool RenderToCubemapEyeImpl(UnityEngine.RenderTexture cubemap, int faceMask, MonoOrStereoscopicEye stereoEye);
    // 0x0600021D  slot 65535  RVA 0x03242EF0
    public bool RenderToCubemap(UnityEngine.RenderTexture cubemap, int faceMask, MonoOrStereoscopicEye stereoEye);
    // 0x0600021E  slot 65535  RVA 0x03242F58
    public void Render();
    // 0x0600021F  slot 65535  RVA 0x03242F98
    public void RenderWithShader(UnityEngine.Shader shader, string replacementTag);
    // 0x06000220  slot 65535  RVA 0x03242FF0
    public void RenderDontRestore();
    // 0x06000221  slot 65535  RVA 0x03243030
    public void SubmitRenderRequests(System.Collections.Generic.List<RenderRequest> renderRequests);
    // 0x06000222  slot 65535  RVA 0x032432C4
    private void SubmitRenderRequestsInternal(object requests);
    // 0x06000223  slot 65535  RVA 0x03243314
    public static void SetupCurrent(UnityEngine.Camera cur);
    // 0x06000224  slot 65535  RVA 0x03243354
    public void CopyFrom(UnityEngine.Camera other);
    // 0x06000225  slot 65535  RVA 0x032433A4
    public int get_commandBufferCount();
    // 0x06000226  slot 65535  RVA 0x032433E4
    public void RemoveCommandBuffers(UnityEngine.Rendering.CameraEvent evt);
    // 0x06000227  slot 65535  RVA 0x03243434
    public void RemoveAllCommandBuffers();
    // 0x06000228  slot 65535  RVA 0x03243474
    private void AddCommandBufferImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer);
    // 0x06000229  slot 65535  RVA 0x032434CC
    private void AddCommandBufferAsyncImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x0600022A  slot 65535  RVA 0x03243534
    private void RemoveCommandBufferImpl(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer);
    // 0x0600022B  slot 65535  RVA 0x0324358C
    public void AddCommandBuffer(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer);
    // 0x0600022C  slot 65535  RVA 0x032436D0
    public void AddCommandBufferAsync(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x0600022D  slot 65535  RVA 0x03243810
    public void RemoveCommandBuffer(UnityEngine.Rendering.CameraEvent evt, UnityEngine.Rendering.CommandBuffer buffer);
    // 0x0600022E  slot 65535  RVA 0x03243948
    public UnityEngine.Rendering.CommandBuffer[] GetCommandBuffers(UnityEngine.Rendering.CameraEvent evt);
    // 0x0600022F  slot 65535  RVA 0x03243998
    private static void FireOnPreCull(UnityEngine.Camera cam);
    // 0x06000230  slot 65535  RVA 0x03243A00
    private static void FireOnPreRender(UnityEngine.Camera cam);
    // 0x06000231  slot 65535  RVA 0x03243A68
    private static void FireOnPostRender(UnityEngine.Camera cam);
    // 0x06000232  slot 65535  RVA 0x03243AD0
    internal void OnlyUsedForTesting1();
    // 0x06000233  slot 65535  RVA 0x03243AD4
    internal void OnlyUsedForTesting2();
    // 0x06000234  slot 65535  RVA 0x03243AD8
    public bool TryGetCullingParameters(UnityEngine.Rendering.ScriptableCullingParameters cullingParameters);
    // 0x06000235  slot 65535  RVA 0x03243B98
    public bool TryGetCullingParameters(bool stereoAware, UnityEngine.Rendering.ScriptableCullingParameters cullingParameters);
    // 0x06000236  slot 65535  RVA 0x03243B30
    private static bool GetCullingParameters_Internal(UnityEngine.Camera camera, bool stereoAware, UnityEngine.Rendering.ScriptableCullingParameters cullingParameters, int managedCullingParametersSize);
    // 0x06000237  slot 65535  RVA 0x0323E598
    private void get_transparencySortAxis_Injected(UnityEngine.Vector3 ret);
    // 0x06000238  slot 65535  RVA 0x0323E640
    private void set_transparencySortAxis_Injected(UnityEngine.Vector3 value);
    // 0x06000239  slot 65535  RVA 0x0323E890
    private void get_velocity_Injected(UnityEngine.Vector3 ret);
    // 0x0600023A  slot 65535  RVA 0x0323EF38
    private void get_cullingMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x0600023B  slot 65535  RVA 0x0323EFD8
    private void set_cullingMatrix_Injected(UnityEngine.Matrix4x4 value);
    // 0x0600023C  slot 65535  RVA 0x0323FCE0
    private void get_backgroundColor_Injected(UnityEngine.Color ret);
    // 0x0600023D  slot 65535  RVA 0x0323FD88
    private void set_backgroundColor_Injected(UnityEngine.Color value);
    // 0x0600023E  slot 65535  RVA 0x03240148
    private void get_sensorSize_Injected(UnityEngine.Vector2 ret);
    // 0x0600023F  slot 65535  RVA 0x032401EC
    private void set_sensorSize_Injected(UnityEngine.Vector2 value);
    // 0x06000240  slot 65535  RVA 0x03240294
    private void get_lensShift_Injected(UnityEngine.Vector2 ret);
    // 0x06000241  slot 65535  RVA 0x03240338
    private void set_lensShift_Injected(UnityEngine.Vector2 value);
    // 0x06000242  slot 65535  RVA 0x03240540
    private void GetGateFittedLensShift_Injected(UnityEngine.Vector2 ret);
    // 0x06000243  slot 65535  RVA 0x032405F0
    private void GetLocalSpaceAim_Injected(UnityEngine.Vector3 ret);
    // 0x06000244  slot 65535  RVA 0x0324069C
    private void get_rect_Injected(UnityEngine.Rect ret);
    // 0x06000245  slot 65535  RVA 0x03240744
    private void set_rect_Injected(UnityEngine.Rect value);
    // 0x06000246  slot 65535  RVA 0x032407F0
    private void get_pixelRect_Injected(UnityEngine.Rect ret);
    // 0x06000247  slot 65535  RVA 0x03240898
    private void set_pixelRect_Injected(UnityEngine.Rect value);
    // 0x06000248  slot 65535  RVA 0x03240BA4
    private void SetTargetBuffersImpl_Injected(UnityEngine.RenderBuffer color, UnityEngine.RenderBuffer depth);
    // 0x06000249  slot 65535  RVA 0x03240C64
    private void SetTargetBuffersMRTImpl_Injected(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth);
    // 0x0600024A  slot 65535  RVA 0x03240D78
    private void get_cameraToWorldMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x0600024B  slot 65535  RVA 0x03240E40
    private void get_worldToCameraMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x0600024C  slot 65535  RVA 0x03240EE0
    private void set_worldToCameraMatrix_Injected(UnityEngine.Matrix4x4 value);
    // 0x0600024D  slot 65535  RVA 0x03240FA8
    private void get_projectionMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x0600024E  slot 65535  RVA 0x03241048
    private void set_projectionMatrix_Injected(UnityEngine.Matrix4x4 value);
    // 0x0600024F  slot 65535  RVA 0x03241110
    private void get_nonJitteredProjectionMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x06000250  slot 65535  RVA 0x032411B0
    private void set_nonJitteredProjectionMatrix_Injected(UnityEngine.Matrix4x4 value);
    // 0x06000251  slot 65535  RVA 0x03241308
    private void get_previousViewProjectionMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x06000252  slot 65535  RVA 0x0324145C
    private void CalculateObliqueMatrix_Injected(UnityEngine.Vector4 clipPlane, UnityEngine.Matrix4x4 ret);
    // 0x06000253  slot 65535  RVA 0x03241530
    private void WorldToScreenPoint_Injected(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye, UnityEngine.Vector3 ret);
    // 0x06000254  slot 65535  RVA 0x03241614
    private void WorldToViewportPoint_Injected(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye, UnityEngine.Vector3 ret);
    // 0x06000255  slot 65535  RVA 0x032416F8
    private void ViewportToWorldPoint_Injected(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye, UnityEngine.Vector3 ret);
    // 0x06000256  slot 65535  RVA 0x032417DC
    private void ScreenToWorldPoint_Injected(UnityEngine.Vector3 position, MonoOrStereoscopicEye eye, UnityEngine.Vector3 ret);
    // 0x06000257  slot 65535  RVA 0x032418D0
    private void ScreenToViewportPoint_Injected(UnityEngine.Vector3 position, UnityEngine.Vector3 ret);
    // 0x06000258  slot 65535  RVA 0x03241994
    private void ViewportToScreenPoint_Injected(UnityEngine.Vector3 position, UnityEngine.Vector3 ret);
    // 0x06000259  slot 65535  RVA 0x03241A4C
    private void GetFrustumPlaneSizeAt_Injected(float distance, UnityEngine.Vector2 ret);
    // 0x0600025A  slot 65535  RVA 0x03241B30
    private void ViewportPointToRay_Injected(UnityEngine.Vector2 pos, MonoOrStereoscopicEye eye, UnityEngine.Ray ret);
    // 0x0600025B  slot 65535  RVA 0x03241CB4
    private void ScreenPointToRay_Injected(UnityEngine.Vector2 pos, MonoOrStereoscopicEye eye, UnityEngine.Ray ret);
    // 0x0600025C  slot 65535  RVA 0x03241E34
    private void CalculateFrustumCornersInternal_Injected(UnityEngine.Rect viewport, float z, MonoOrStereoscopicEye eye, UnityEngine.Vector3[] outCorners);
    // 0x0600025D  slot 65535  RVA 0x03242000
    private static void CalculateProjectionMatrixFromPhysicalPropertiesInternal_Injected(UnityEngine.Matrix4x4 output, float focalLength, UnityEngine.Vector2 sensorSize, UnityEngine.Vector2 lensShift, float nearClip, float farClip, float gateAspect, GateFitMode gateFitMode);
    // 0x0600025E  slot 65535  RVA 0x03242294
    private void get_scene_Injected(UnityEngine.SceneManagement.Scene ret);
    // 0x0600025F  slot 65535  RVA 0x03242338
    private void set_scene_Injected(UnityEngine.SceneManagement.Scene value);
    // 0x06000260  slot 65535  RVA 0x03242678
    private void GetStereoNonJitteredProjectionMatrix_Injected(StereoscopicEye eye, UnityEngine.Matrix4x4 ret);
    // 0x06000261  slot 65535  RVA 0x03242750
    private void GetStereoViewMatrix_Injected(StereoscopicEye eye, UnityEngine.Matrix4x4 ret);
    // 0x06000262  slot 65535  RVA 0x03242878
    private void GetStereoProjectionMatrix_Injected(StereoscopicEye eye, UnityEngine.Matrix4x4 ret);
    // 0x06000263  slot 65535  RVA 0x03242928
    private void SetStereoProjectionMatrix_Injected(StereoscopicEye eye, UnityEngine.Matrix4x4 matrix);
    // 0x06000264  slot 65535  RVA 0x03242A18
    private void SetStereoViewMatrix_Injected(StereoscopicEye eye, UnityEngine.Matrix4x4 matrix);
    // 0x17000049
    public T nearClipPlane { get; set; }
    // 0x1700004A
    public T farClipPlane { get; set; }
    // 0x1700004B
    public T fieldOfView { get; set; }
    // 0x1700004C
    public T renderingPath { get; set; }
    // 0x1700004D
    public T actualRenderingPath { get; set; }
    // 0x1700004E
    public T allowHDR { get; set; }
    // 0x1700004F
    public ArrayType allowMSAA { get; set; }
    // 0x17000050
    public ReturnType allowDynamicResolution { get; set; }
    // 0x17000051
    public FieldType forceIntoRenderTexture { get; set; }
    // 0x17000052
    public FieldType orthographicSize { get; set; }
    // 0x17000053
    public ReturnType orthographic { get; set; }
    // 0x17000054
    public ReturnType opaqueSortMode { get; set; }
    // 0x17000055
    public ReturnType transparencySortMode { get; set; }
    // 0x17000056
    public T transparencySortAxis { get; set; }
    // 0x17000057
    public FieldType depth { get; set; }
    // 0x17000058
    public T aspect { get; set; }
    // 0x17000059
    public T velocity { get; set; }
    // 0x1700005A
    public T cullingMask { get; set; }
    // 0x1700005B
    public T eventMask { get; set; }
    // 0x1700005C
    public T renderCullingMask { get; set; }
    // 0x1700005D
    public T layerCullSpherical { get; set; }
    // 0x1700005E
    public T cameraType { get; set; }
    // 0x1700005F
    public T overrideSceneCullingMask { get; set; }
    // 0x17000060
    public T sceneCullingMask { get; set; }
    // 0x17000061
    public T layerCullDistances { get; set; }
    // 0x17000062
    public T PreviewCullingLayer { get; set; }
    // 0x17000063
    public T useOcclusionCulling { get; set; }
    // 0x17000064
    public T cullingMatrix { get; set; }
    // 0x17000065
    public T backgroundColor { get; set; }
    // 0x17000066
    public T clearFlags { get; set; }
    // 0x17000067
    public T depthTextureMode { get; set; }
    // 0x17000068
    public T clearStencilAfterLightingPass { get; set; }
    // 0x17000069
    public T projectionMatrixMode { get; set; }
    // 0x1700006A
    public T usePhysicalProperties { get; set; }
    // 0x1700006B
    public T sensorSize { get; set; }
    // 0x1700006C
    public T lensShift { get; set; }
    // 0x1700006D
    public T focalLength { get; set; }
    // 0x1700006E
    public T gateFit { get; set; }
    // 0x1700006F
    public T rect { get; set; }
    // 0x17000070
    public T pixelRect { get; set; }
    // 0x17000071
    public T pixelWidth { get; set; }
    // 0x17000072
    public T pixelHeight { get; set; }
    // 0x17000073
    public T scaledPixelWidth { get; set; }
    // 0x17000074
    public T scaledPixelHeight { get; set; }
    // 0x17000075
    public T targetTexture { get; set; }
    // 0x17000076
    public T activeTexture { get; set; }
    // 0x17000077
    public TResult targetDisplay { get; set; }
    // 0x17000078
    public T cameraToWorldMatrix { get; set; }
    // 0x17000079
    public T worldToCameraMatrix { get; set; }
    // 0x1700007A
    public TStateMachine projectionMatrix { get; set; }
    // 0x1700007B
    public T nonJitteredProjectionMatrix { get; set; }
    // 0x1700007C
    public T useJitteredProjectionMatrixForTransparentRendering { get; set; }
    // 0x1700007D
    public T previousViewProjectionMatrix { get; set; }
    // 0x1700007E
    public TEnum main { get; set; }
    // 0x1700007F
    public T1 current { get; set; }
    // 0x17000080
    public TParam scene { get; set; }
    // 0x17000081
    public TEnum stereoEnabled { get; set; }
    // 0x17000082
    public TEnum stereoSeparation { get; set; }
    // 0x17000083
    public T stereoConvergence { get; set; }
    // 0x17000084
    public T areVRStereoViewMatricesWithinSingleCullTolerance { get; set; }
    // 0x17000085
    public T stereoTargetEye { get; set; }
    // 0x17000086
    public T stereoActiveEye { get; set; }
    // 0x17000087
    public T allCamerasCount { get; set; }
    // 0x17000088
    public T allCameras { get; set; }
    // 0x17000089
    public T commandBufferCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200006F
  public sealed struct BoundingSphere
  {
    // 0x0400016D
    UnityEngine.Vector3 position;
    // 0x0400016E
    float radius;
    // 0x0600026B  slot 65535  RVA 0x0323CB4C
    public void .ctor(UnityEngine.Vector3 pos, float rad);
  }
}

namespace UnityEngine
{
  // token 0x02000070
  public sealed struct CullingGroupEvent
  {
    // 0x0400016F
    int m_Index;
    // 0x04000170
    byte m_PrevState;
    // 0x04000171
    byte m_ThisState;
  }
}

  // token 0x02000072
  public sealed class StateChanged : System.MulticastDelegate
  {
    // 0x0600026D  slot 65535  RVA 0x04EBCFF4
    public void .ctor(object object, System.IntPtr method);
    // 0x0600026E  slot 13  RVA 0x04EBD054
    public virtual void Invoke(UnityEngine.CullingGroupEvent sphere);
    // 0x0600026F  slot 14  RVA 0x04EBD2A0
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.CullingGroupEvent sphere, System.AsyncCallback callback, object object);
    // 0x06000270  slot 15  RVA 0x04EBD328
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x02000071
  public class CullingGroup
  {
    // 0x04000172
    System.IntPtr m_Ptr;
    // 0x04000173
    StateChanged m_OnStateChanged;
    // 0x0600026C  slot 65535  RVA 0x0324E960
    private static void SendEvents(UnityEngine.CullingGroup cullingGroup, System.IntPtr eventsPtr, int count);
  }
}

  // token 0x02000074
  public sealed enum ReflectionProbeEvent
  {
    // 0x04000176
    int value__;
    // 0x04000177
    ReflectionProbeEvent ReflectionProbeAdded;
    // 0x04000178
    ReflectionProbeEvent ReflectionProbeRemoved;
  }

namespace UnityEngine
{
  // token 0x02000073
  public sealed class ReflectionProbe : UnityEngine.Behaviour
  {
    // 0x04000174
    System.Action<UnityEngine.ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged;
    // 0x04000175
    System.Action<UnityEngine.Cubemap> defaultReflectionSet;
    // 0x06000271  slot 65535  RVA 0x02AAFC24
    public void set_eulerAngleY(float value);
    // 0x06000272  slot 65535  RVA 0x02AAFC74
    public UnityEngine.Texture get_texture();
    // 0x06000273  slot 65535  RVA 0x02AAFCB4
    public UnityEngine.Rendering.SphericalHarmonicsL2 get_customBakedProbeSH();
    // 0x06000274  slot 65535  RVA 0x02AAFD80
    public UnityEngine.Vector4 get_textureHDRDecodeValues();
    // 0x06000275  slot 65535  RVA 0x02AAFE2C
    private static void CallReflectionProbeEvent(UnityEngine.ReflectionProbe probe, ReflectionProbeEvent probeEvent);
    // 0x06000276  slot 65535  RVA 0x02AAFEBC
    private static void CallSetDefaultReflection(UnityEngine.Cubemap defaultReflectionCubemap);
    // 0x06000277  slot 65535  RVA 0x02AAFD30
    private void get_customBakedProbeSH_Injected(UnityEngine.Rendering.SphericalHarmonicsL2 ret);
    // 0x06000278  slot 65535  RVA 0x02AAFDDC
    private void get_textureHDRDecodeValues_Injected(UnityEngine.Vector4 ret);
    // 0x1700008C
    public void eulerAngleY { get; set; }
    // 0x1700008D
    public T texture { get; set; }
    // 0x1700008E
    public T customBakedProbeSH { get; set; }
    // 0x1700008F
    public T textureHDRDecodeValues { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000075
  internal sealed class DebugLogHandler
  {
    // 0x06000279  slot 65535  RVA 0x03252ED4
    internal static void Internal_Log(UnityEngine.LogType level, UnityEngine.LogOption options, string msg, UnityEngine.Object obj);
    // 0x0600027A  slot 65535  RVA 0x03252F3C
    internal static void Internal_LogException(System.Exception ex, UnityEngine.Object obj);
    // 0x0600027B  slot 4  RVA 0x03252F8C
    public virtual sealed void LogFormat(UnityEngine.LogType logType, UnityEngine.Object context, string format, object[] args);
    // 0x0600027C  slot 65535  RVA 0x03250A04
    public void LogFormat(UnityEngine.LogType logType, UnityEngine.LogOption logOptions, UnityEngine.Object context, string format, object[] args);
    // 0x0600027D  slot 5  RVA 0x03252FF8
    public virtual sealed void LogException(System.Exception exception, UnityEngine.Object context);
    // 0x0600027E  slot 65535  RVA 0x03252ECC
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000076
  public class Debug
  {
    // 0x04000179
    UnityEngine.ILogger s_DefaultLogger;
    // 0x0400017A
    UnityEngine.ILogger s_Logger;
    // 0x0600027F  slot 65535  RVA 0x0324F930
    public static UnityEngine.ILogger get_unityLogger();
    // 0x06000280  slot 65535  RVA 0x0324F994
    public static void DrawLine(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.Color color, float duration);
    // 0x06000281  slot 65535  RVA 0x0324FB60
    public static void DrawLine(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.Color color);
    // 0x06000282  slot 65535  RVA 0x0324FC34
    public static void DrawLine(UnityEngine.Vector3 start, UnityEngine.Vector3 end);
    // 0x06000283  slot 65535  RVA 0x0324FAA0
    public static void DrawLine(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.Color color, float duration, bool depthTest);
    // 0x06000284  slot 65535  RVA 0x0324FD68
    public static void DrawRay(UnityEngine.Vector3 start, UnityEngine.Vector3 dir, UnityEngine.Color color, float duration);
    // 0x06000285  slot 65535  RVA 0x0324FF7C
    public static void DrawRay(UnityEngine.Vector3 start, UnityEngine.Vector3 dir, UnityEngine.Color color);
    // 0x06000286  slot 65535  RVA 0x03250050
    public static void DrawRay(UnityEngine.Vector3 start, UnityEngine.Vector3 dir);
    // 0x06000287  slot 65535  RVA 0x0324FE74
    public static void DrawRay(UnityEngine.Vector3 start, UnityEngine.Vector3 dir, UnityEngine.Color color, float duration, bool depthTest);
    // 0x06000288  slot 65535  RVA 0x0325010C
    public static void Break();
    // 0x06000289  slot 65535  RVA 0x03250140
    public static void DebugBreak();
    // 0x0600028A  slot 65535  RVA 0x03250174
    public static int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder);
    // 0x0600028B  slot 65535  RVA 0x032501CC
    public static void Log(object message);
    // 0x0600028C  slot 65535  RVA 0x032502F8
    public static void Log(object message, UnityEngine.Object context);
    // 0x0600028D  slot 65535  RVA 0x0325042C
    public static void LogFormat(string format, object[] args);
    // 0x0600028E  slot 65535  RVA 0x03250560
    public static void LogFormat(UnityEngine.Object context, string format, object[] args);
    // 0x0600028F  slot 65535  RVA 0x032506A0
    public static void LogFormat(UnityEngine.LogType logType, UnityEngine.LogOption logOptions, UnityEngine.Object context, string format, object[] args);
    // 0x06000290  slot 65535  RVA 0x03250A7C
    public static void LogError(object message);
    // 0x06000291  slot 65535  RVA 0x03250BA8
    public static void LogError(object message, UnityEngine.Object context);
    // 0x06000292  slot 65535  RVA 0x03250CDC
    public static void LogErrorFormat(string format, object[] args);
    // 0x06000293  slot 65535  RVA 0x03250E10
    public static void LogErrorFormat(UnityEngine.Object context, string format, object[] args);
    // 0x06000294  slot 65535  RVA 0x03250F50
    public static void ClearDeveloperConsole();
    // 0x06000295  slot 65535  RVA 0x03250F84
    public static bool get_developerConsoleVisible();
    // 0x06000296  slot 65535  RVA 0x03250FB8
    public static void set_developerConsoleVisible(bool value);
    // 0x06000297  slot 65535  RVA 0x0323A104
    public static void LogException(System.Exception exception);
    // 0x06000298  slot 65535  RVA 0x03250FF8
    public static void LogException(System.Exception exception, UnityEngine.Object context);
    // 0x06000299  slot 65535  RVA 0x03243198
    public static void LogWarning(object message);
    // 0x0600029A  slot 65535  RVA 0x03251128
    public static void LogWarning(object message, UnityEngine.Object context);
    // 0x0600029B  slot 65535  RVA 0x0325125C
    public static void LogWarningFormat(string format, object[] args);
    // 0x0600029C  slot 65535  RVA 0x03251390
    public static void LogWarningFormat(UnityEngine.Object context, string format, object[] args);
    // 0x0600029D  slot 65535  RVA 0x032514D0
    public static void Assert(bool condition);
    // 0x0600029E  slot 65535  RVA 0x0325161C
    public static void Assert(bool condition, UnityEngine.Object context);
    // 0x0600029F  slot 65535  RVA 0x0325177C
    public static void Assert(bool condition, object message);
    // 0x060002A0  slot 65535  RVA 0x032518C0
    public static void Assert(bool condition, string message);
    // 0x060002A1  slot 65535  RVA 0x03251A04
    public static void Assert(bool condition, object message, UnityEngine.Object context);
    // 0x060002A2  slot 65535  RVA 0x03251B50
    public static void Assert(bool condition, string message, UnityEngine.Object context);
    // 0x060002A3  slot 65535  RVA 0x03251C9C
    public static void AssertFormat(bool condition, string format, object[] args);
    // 0x060002A4  slot 65535  RVA 0x03251DE8
    public static void AssertFormat(bool condition, UnityEngine.Object context, string format, object[] args);
    // 0x060002A5  slot 65535  RVA 0x03251F44
    public static void LogAssertion(object message);
    // 0x060002A6  slot 65535  RVA 0x03252070
    public static void LogAssertion(object message, UnityEngine.Object context);
    // 0x060002A7  slot 65535  RVA 0x032521A4
    public static void LogAssertionFormat(string format, object[] args);
    // 0x060002A8  slot 65535  RVA 0x032522D8
    public static void LogAssertionFormat(UnityEngine.Object context, string format, object[] args);
    // 0x060002A9  slot 65535  RVA 0x03252418
    public static bool get_isDebugBuild();
    // 0x060002AA  slot 65535  RVA 0x0325244C
    internal static void OpenConsoleFile();
    // 0x060002AB  slot 65535  RVA 0x03252480
    internal static void GetDiagnosticSwitches(System.Collections.Generic.List<UnityEngine.DiagnosticSwitch> results);
    // 0x060002AC  slot 65535  RVA 0x032524C0
    internal static object GetDiagnosticSwitch(string name);
    // 0x060002AD  slot 65535  RVA 0x03252500
    internal static void SetDiagnosticSwitch(string name, object value, bool setPersistent);
    // 0x060002AE  slot 65535  RVA 0x03252558
    internal static bool CallOverridenDebugHandler(System.Exception exception, UnityEngine.Object obj);
    // 0x060002AF  slot 65535  RVA 0x032529C4
    internal static bool IsLoggingEnabled();
    // 0x060002B0  slot 65535  RVA 0x03252C2C
    public static void Assert(bool condition, string format, object[] args);
    // 0x060002B1  slot 65535  RVA 0x03252D78
    public static UnityEngine.ILogger get_logger();
    // 0x060002B2  slot 65535  RVA 0x03252DDC
    public void .ctor();
    // 0x060002B3  slot 65535  RVA 0x03252DE4
    private static void .cctor();
    // 0x060002B4  slot 65535  RVA 0x0324FCF0
    private static void DrawLine_Injected(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.Color color, float duration, bool depthTest);
    // 0x17000090
    public T unityLogger { get; set; }
    // 0x17000091
    public ReturnType developerConsoleVisible { get; set; }
    // 0x17000092
    public T isDebugBuild { get; set; }
    // 0x17000093
    public T logger { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000077
  internal sealed enum DiagnosticSwitchFlags
  {
    // 0x0400017B
    int value__;
    // 0x0400017C
    UnityEngine.DiagnosticSwitchFlags None;
    // 0x0400017D
    UnityEngine.DiagnosticSwitchFlags CanChangeAfterEngineStart;
  }
}

namespace UnityEngine
{
  // token 0x02000078
  internal sealed struct DiagnosticSwitch
  {
    // 0x0400017E
    string name;
    // 0x0400017F
    string description;
    // 0x04000180
    UnityEngine.DiagnosticSwitchFlags flags;
    // 0x04000181
    object value;
    // 0x04000182
    object minValue;
    // 0x04000183
    object maxValue;
    // 0x04000184
    object persistentValue;
    // 0x04000185
    UnityEngine.EnumInfo enumInfo;
  }
}

namespace UnityEngine
{
  // token 0x02000079
  public sealed struct ExposedReference`1
  {
    // 0x04000186
    UnityEngine.PropertyName exposedName;
    // 0x04000187
    UnityEngine.Object defaultValue;
    // 0x060002B5  slot 65535  no body
    public T Resolve(UnityEngine.IExposedPropertyTable resolver);
  }
}

namespace UnityEngine
{
  // token 0x0200007A
  public interface IExposedPropertyTable
  {
    // 0x060002B6  slot 0  no body
    public virtual UnityEngine.Object GetReferenceValue(UnityEngine.PropertyName id, bool idValid);
  }
}

namespace UnityEngine
{
  // token 0x0200007B
  public sealed class DynamicGI
  {
    // 0x060002B7  slot 65535  RVA 0x03A97CBC
    public static void UpdateEnvironment();
  }
}

namespace UnityEngine
{
  // token 0x0200007C
  public sealed class LightingSettings
  {
    // 0x060002B8  slot 65535  RVA 0x03AA0B3C
    internal void LightingSettingsDontStripMe();
  }
}

namespace UnityEngine
{
  // token 0x0200007D
  public sealed struct Bounds
  {
    // 0x04000188
    UnityEngine.Vector3 m_Center;
    // 0x04000189
    UnityEngine.Vector3 m_Extents;
    // 0x060002B9  slot 65535  RVA 0x0323CB58
    public void .ctor(UnityEngine.Vector3 center, UnityEngine.Vector3 size);
    // 0x060002BA  slot 2  RVA 0x0323CB78
    public virtual int GetHashCode();
    // 0x060002BB  slot 0  RVA 0x0323CBF4
    public virtual bool Equals(object other);
    // 0x060002BC  slot 4  RVA 0x0323CC90
    public virtual sealed bool Equals(UnityEngine.Bounds other);
    // 0x060002BD  slot 65535  RVA 0x0323CBDC
    public UnityEngine.Vector3 get_center();
    // 0x060002BE  slot 65535  RVA 0x0323CD10
    public void set_center(UnityEngine.Vector3 value);
    // 0x060002BF  slot 65535  RVA 0x0323CD1C
    public UnityEngine.Vector3 get_size();
    // 0x060002C0  slot 65535  RVA 0x0323CD34
    public void set_size(UnityEngine.Vector3 value);
    // 0x060002C1  slot 65535  RVA 0x0323CBE8
    public UnityEngine.Vector3 get_extents();
    // 0x060002C2  slot 65535  RVA 0x0323CD50
    public void set_extents(UnityEngine.Vector3 value);
    // 0x060002C3  slot 65535  RVA 0x0323CD5C
    public UnityEngine.Vector3 get_min();
    // 0x060002C4  slot 65535  RVA 0x0323CD7C
    public void set_min(UnityEngine.Vector3 value);
    // 0x060002C5  slot 65535  RVA 0x0323CDCC
    public UnityEngine.Vector3 get_max();
    // 0x060002C6  slot 65535  RVA 0x0323CE24
    public void set_max(UnityEngine.Vector3 value);
    // 0x060002C7  slot 65535  RVA 0x0323CE74
    public static bool op_Equality(UnityEngine.Bounds lhs, UnityEngine.Bounds rhs);
    // 0x060002C8  slot 65535  RVA 0x0323CED4
    public static bool op_Inequality(UnityEngine.Bounds lhs, UnityEngine.Bounds rhs);
    // 0x060002C9  slot 65535  RVA 0x0323CDEC
    public void SetMinMax(UnityEngine.Vector3 min, UnityEngine.Vector3 max);
    // 0x060002CA  slot 65535  RVA 0x0323CF20
    public void Encapsulate(UnityEngine.Vector3 point);
    // 0x060002CB  slot 65535  RVA 0x0323D038
    public void Encapsulate(UnityEngine.Bounds bounds);
    // 0x060002CC  slot 65535  RVA 0x0323D098
    public void Expand(float amount);
    // 0x060002CD  slot 65535  RVA 0x0323D0C0
    public void Expand(UnityEngine.Vector3 amount);
    // 0x060002CE  slot 65535  RVA 0x0323D0F0
    public bool Intersects(UnityEngine.Bounds bounds);
    // 0x060002CF  slot 65535  RVA 0x0323D190
    public bool IntersectRay(UnityEngine.Ray ray);
    // 0x060002D0  slot 65535  RVA 0x0323D260
    public bool IntersectRay(UnityEngine.Ray ray, float distance);
    // 0x060002D1  slot 3  RVA 0x0323D2D8
    public virtual string ToString();
    // 0x060002D2  slot 65535  RVA 0x0323D4B8
    public string ToString(string format);
    // 0x060002D3  slot 5  RVA 0x0323D360
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060002D4  slot 65535  RVA 0x0323D54C
    public bool Contains(UnityEngine.Vector3 point);
    // 0x060002D5  slot 65535  RVA 0x0323D5F8
    public float SqrDistance(UnityEngine.Vector3 point);
    // 0x060002D6  slot 65535  RVA 0x0323D208
    private static bool IntersectRayAABB(UnityEngine.Ray ray, UnityEngine.Bounds bounds, float dist);
    // 0x060002D7  slot 65535  RVA 0x0323D6F8
    public UnityEngine.Vector3 ClosestPoint(UnityEngine.Vector3 point);
    // 0x060002D8  slot 65535  RVA 0x0323D5A8
    private static bool Contains_Injected(UnityEngine.Bounds _unity_self, UnityEngine.Vector3 point);
    // 0x060002D9  slot 65535  RVA 0x0323D650
    private static float SqrDistance_Injected(UnityEngine.Bounds _unity_self, UnityEngine.Vector3 point);
    // 0x060002DA  slot 65535  RVA 0x0323D6A0
    private static bool IntersectRayAABB_Injected(UnityEngine.Ray ray, UnityEngine.Bounds bounds, float dist);
    // 0x060002DB  slot 65535  RVA 0x0323D764
    private static void ClosestPoint_Injected(UnityEngine.Bounds _unity_self, UnityEngine.Vector3 point, UnityEngine.Vector3 ret);
    // 0x17000094
    public T center { get; set; }
    // 0x17000095
    public T size { get; set; }
    // 0x17000096
    public T extents { get; set; }
    // 0x17000097
    public T min { get; set; }
    // 0x17000098
    public TProcessor max { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200007E
  public sealed struct BoundsInt
  {
    // 0x0400018A
    UnityEngine.Vector3Int m_Position;
    // 0x0400018B
    UnityEngine.Vector3Int m_Size;
    // 0x060002DC  slot 65535  RVA 0x0323D7BC
    public UnityEngine.Vector3Int get_position();
    // 0x060002DD  slot 65535  RVA 0x0323D7CC
    public UnityEngine.Vector3Int get_size();
    // 0x060002DE  slot 65535  RVA 0x0323D7DC
    public void .ctor(UnityEngine.Vector3Int position, UnityEngine.Vector3Int size);
    // 0x060002DF  slot 3  RVA 0x0323D7F0
    public virtual string ToString();
    // 0x060002E0  slot 5  RVA 0x0323D878
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060002E1  slot 0  RVA 0x0323D9A0
    public virtual bool Equals(object other);
    // 0x060002E2  slot 4  RVA 0x0323DA3C
    public virtual sealed bool Equals(UnityEngine.BoundsInt other);
    // 0x060002E3  slot 2  RVA 0x0323DB8C
    public virtual int GetHashCode();
    // 0x17000099
    public T position { get; set; }
    // 0x1700009A
    public T size { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200007F
  public sealed class GeometryUtility
  {
    // 0x060002E4  slot 65535  RVA 0x03A99A6C
    public static UnityEngine.Plane[] CalculateFrustumPlanes(UnityEngine.Camera camera);
    // 0x060002E5  slot 65535  RVA 0x03A99AD0
    public static void CalculateFrustumPlanes(UnityEngine.Camera camera, UnityEngine.Plane[] planes);
    // 0x060002E6  slot 65535  RVA 0x03A99C1C
    public static void CalculateFrustumPlanes(UnityEngine.Matrix4x4 worldToProjectionMatrix, UnityEngine.Plane[] planes);
    // 0x060002E7  slot 65535  RVA 0x03A99D6C
    public static bool TestPlanesAABB(UnityEngine.Plane[] planes, UnityEngine.Bounds bounds);
    // 0x060002E8  slot 65535  RVA 0x03A99D1C
    private static void Internal_ExtractPlanes(UnityEngine.Plane[] planes, UnityEngine.Matrix4x4 worldToProjectionMatrix);
    // 0x060002E9  slot 65535  RVA 0x03A99DBC
    private static bool TestPlanesAABB_Injected(UnityEngine.Plane[] planes, UnityEngine.Bounds bounds);
    // 0x060002EA  slot 65535  RVA 0x03A99E0C
    private static void Internal_ExtractPlanes_Injected(UnityEngine.Plane[] planes, UnityEngine.Matrix4x4 worldToProjectionMatrix);
  }
}

namespace UnityEngine
{
  // token 0x02000080
  public sealed struct OrientedBounds
  {
    // 0x0400018C
    UnityEngine.Bounds m_AABB;
    // 0x0400018D
    float m_EulerY;
    // 0x060002EB  slot 65535  RVA 0x02AA1FA0
    public void .ctor(UnityEngine.Bounds bounds, float eulerY);
    // 0x060002EC  slot 2  RVA 0x02AA1FB8
    public virtual int GetHashCode();
    // 0x060002ED  slot 0  RVA 0x02AA1FF0
    public virtual bool Equals(object other);
    // 0x060002EE  slot 4  RVA 0x02AA208C
    public virtual sealed bool Equals(UnityEngine.OrientedBounds other);
    // 0x060002EF  slot 65535  RVA 0x02AA20F0
    public UnityEngine.Bounds get_originBounds();
    // 0x060002F0  slot 65535  RVA 0x02AA2104
    public float get_eulerY();
    // 0x060002F1  slot 65535  RVA 0x02AA210C
    public void set_eulerY(float value);
    // 0x060002F2  slot 65535  RVA 0x02AA2114
    public UnityEngine.Vector3 get_center();
    // 0x060002F3  slot 65535  RVA 0x02AA2148
    public void set_center(UnityEngine.Vector3 value);
    // 0x060002F4  slot 65535  RVA 0x02AA2150
    public UnityEngine.Vector3 get_size();
    // 0x060002F5  slot 65535  RVA 0x02AA2184
    public void set_size(UnityEngine.Vector3 value);
    // 0x060002F6  slot 65535  RVA 0x02AA218C
    public UnityEngine.Vector3 get_extents();
    // 0x060002F7  slot 65535  RVA 0x02AA21C0
    public UnityEngine.Vector3 get_xAxis();
    // 0x060002F8  slot 65535  RVA 0x02AA2214
    public UnityEngine.Vector3 get_zAxis();
    // 0x060002F9  slot 3  RVA 0x02AA2270
    public virtual string ToString();
    // 0x060002FA  slot 5  RVA 0x02AA22F8
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060002FB  slot 65535  RVA 0x02AA24C4
    public bool Contains(UnityEngine.Vector3 point);
    // 0x060002FC  slot 65535  RVA 0x02AA2520
    private static bool Contains_Injected(UnityEngine.OrientedBounds _unity_self, UnityEngine.Vector3 point);
    // 0x1700009B
    public T originBounds { get; set; }
    // 0x1700009C
    public T eulerY { get; set; }
    // 0x1700009D
    public T center { get; set; }
    // 0x1700009E
    public T size { get; set; }
    // 0x1700009F
    public T extents { get; set; }
    // 0x170000A0
    public TProcessor xAxis { get; set; }
    // 0x170000A1
    public ArrayType zAxis { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000081
  public sealed struct Plane
  {
    // 0x0400018E
    int size;
    // 0x0400018F
    UnityEngine.Vector3 m_Normal;
    // 0x04000190
    float m_Distance;
    // 0x060002FD  slot 65535  RVA 0x02AA3190
    public UnityEngine.Vector3 get_normal();
    // 0x060002FE  slot 65535  RVA 0x02AA319C
    public float get_distance();
    // 0x060002FF  slot 65535  RVA 0x02AA31A4
    public void .ctor(UnityEngine.Vector3 inNormal, UnityEngine.Vector3 inPoint);
    // 0x06000300  slot 65535  RVA 0x02AA3204
    public void .ctor(UnityEngine.Vector3 inNormal, float d);
    // 0x06000301  slot 65535  RVA 0x02AA323C
    public UnityEngine.Vector3 ClosestPointOnPlane(UnityEngine.Vector3 point);
    // 0x06000302  slot 65535  RVA 0x02AA3278
    public float GetDistanceToPoint(UnityEngine.Vector3 point);
    // 0x06000303  slot 65535  RVA 0x02AA329C
    public bool Raycast(UnityEngine.Ray ray, float enter);
    // 0x06000304  slot 3  RVA 0x02AA3364
    public virtual string ToString();
    // 0x06000305  slot 4  RVA 0x02AA33EC
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x170000A2
    public T normal { get; set; }
    // 0x170000A3
    public T distance { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000082
  public sealed struct Ray
  {
    // 0x04000191
    UnityEngine.Vector3 m_Origin;
    // 0x04000192
    UnityEngine.Vector3 m_Direction;
    // 0x06000306  slot 65535  RVA 0x02AACD90
    public void .ctor(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction);
    // 0x06000307  slot 65535  RVA 0x02AA3358
    public UnityEngine.Vector3 get_origin();
    // 0x06000308  slot 65535  RVA 0x02AACDD8
    public void set_origin(UnityEngine.Vector3 value);
    // 0x06000309  slot 65535  RVA 0x02AA334C
    public UnityEngine.Vector3 get_direction();
    // 0x0600030A  slot 65535  RVA 0x02AACDE4
    public void set_direction(UnityEngine.Vector3 value);
    // 0x0600030B  slot 65535  RVA 0x02AACE24
    public UnityEngine.Vector3 GetPoint(float distance);
    // 0x0600030C  slot 3  RVA 0x02AACE4C
    public virtual string ToString();
    // 0x0600030D  slot 65535  RVA 0x02AAD02C
    public string ToString(string format);
    // 0x0600030E  slot 4  RVA 0x02AACED4
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x170000A4
    public T origin { get; set; }
    // 0x170000A5
    public T direction { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000083
  public sealed struct Rect
  {
    // 0x04000193
    float m_XMin;
    // 0x04000194
    float m_YMin;
    // 0x04000195
    float m_Width;
    // 0x04000196
    float m_Height;
    // 0x0600030F  slot 65535  RVA 0x02AAD694
    public void .ctor(float x, float y, float width, float height);
    // 0x06000310  slot 65535  RVA 0x02AAD6A0
    public void .ctor(UnityEngine.Vector2 position, UnityEngine.Vector2 size);
    // 0x06000311  slot 65535  RVA 0x02AAD6AC
    public void .ctor(UnityEngine.Rect source);
    // 0x06000312  slot 65535  RVA 0x02AAD6B8
    public static UnityEngine.Rect get_zero();
    // 0x06000313  slot 65535  RVA 0x02AAD6CC
    public static UnityEngine.Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax);
    // 0x06000314  slot 65535  RVA 0x02AAD6D8
    public void Set(float x, float y, float width, float height);
    // 0x06000315  slot 65535  RVA 0x02AAD6E4
    public float get_x();
    // 0x06000316  slot 65535  RVA 0x02AAD6EC
    public void set_x(float value);
    // 0x06000317  slot 65535  RVA 0x02AAD6F4
    public float get_y();
    // 0x06000318  slot 65535  RVA 0x02AAD6FC
    public void set_y(float value);
    // 0x06000319  slot 65535  RVA 0x02AAD704
    public UnityEngine.Vector2 get_position();
    // 0x0600031A  slot 65535  RVA 0x02AAD70C
    public void set_position(UnityEngine.Vector2 value);
    // 0x0600031B  slot 65535  RVA 0x02AAD714
    public UnityEngine.Vector2 get_center();
    // 0x0600031C  slot 65535  RVA 0x02AAD72C
    public void set_center(UnityEngine.Vector2 value);
    // 0x0600031D  slot 65535  RVA 0x02AAD748
    public UnityEngine.Vector2 get_min();
    // 0x0600031E  slot 65535  RVA 0x02AAD760
    public void set_min(UnityEngine.Vector2 value);
    // 0x0600031F  slot 65535  RVA 0x02AAD7B4
    public UnityEngine.Vector2 get_max();
    // 0x06000320  slot 65535  RVA 0x02AAD7E4
    public void set_max(UnityEngine.Vector2 value);
    // 0x06000321  slot 65535  RVA 0x02AAD818
    public float get_width();
    // 0x06000322  slot 65535  RVA 0x02AAD820
    public void set_width(float value);
    // 0x06000323  slot 65535  RVA 0x02AAD828
    public float get_height();
    // 0x06000324  slot 65535  RVA 0x02AAD830
    public void set_height(float value);
    // 0x06000325  slot 65535  RVA 0x02AAD838
    public UnityEngine.Vector2 get_size();
    // 0x06000326  slot 65535  RVA 0x02AAD840
    public void set_size(UnityEngine.Vector2 value);
    // 0x06000327  slot 65535  RVA 0x02AAD750
    public float get_xMin();
    // 0x06000328  slot 65535  RVA 0x02AAD77C
    public void set_xMin(float value);
    // 0x06000329  slot 65535  RVA 0x02AAD758
    public float get_yMin();
    // 0x0600032A  slot 65535  RVA 0x02AAD798
    public void set_yMin(float value);
    // 0x0600032B  slot 65535  RVA 0x02AAD7C4
    public float get_xMax();
    // 0x0600032C  slot 65535  RVA 0x02AAD7F8
    public void set_xMax(float value);
    // 0x0600032D  slot 65535  RVA 0x02AAD7D4
    public float get_yMax();
    // 0x0600032E  slot 65535  RVA 0x02AAD808
    public void set_yMax(float value);
    // 0x0600032F  slot 65535  RVA 0x02AAD848
    public bool Contains(UnityEngine.Vector2 point);
    // 0x06000330  slot 65535  RVA 0x02AAD88C
    public bool Contains(UnityEngine.Vector3 point);
    // 0x06000331  slot 65535  RVA 0x02AAD8D0
    public bool Contains(UnityEngine.Vector3 point, bool allowInverse);
    // 0x06000332  slot 65535  RVA 0x02AAD9C8
    private static UnityEngine.Rect OrderMinMax(UnityEngine.Rect rect);
    // 0x06000333  slot 65535  RVA 0x02AAD9F4
    public bool Overlaps(UnityEngine.Rect other);
    // 0x06000334  slot 65535  RVA 0x02AADA40
    public bool Overlaps(UnityEngine.Rect other, bool allowInverse);
    // 0x06000335  slot 65535  RVA 0x02AADAD4
    public static UnityEngine.Vector2 NormalizedToPoint(UnityEngine.Rect rectangle, UnityEngine.Vector2 normalizedRectCoordinates);
    // 0x06000336  slot 65535  RVA 0x02AADB30
    public static UnityEngine.Vector2 PointToNormalized(UnityEngine.Rect rectangle, UnityEngine.Vector2 point);
    // 0x06000337  slot 65535  RVA 0x02AADB8C
    public static bool op_Inequality(UnityEngine.Rect lhs, UnityEngine.Rect rhs);
    // 0x06000338  slot 65535  RVA 0x02AADBC0
    public static bool op_Equality(UnityEngine.Rect lhs, UnityEngine.Rect rhs);
    // 0x06000339  slot 2  RVA 0x02AADBF4
    public virtual int GetHashCode();
    // 0x0600033A  slot 0  RVA 0x02AADC88
    public virtual bool Equals(object other);
    // 0x0600033B  slot 4  RVA 0x02AADD14
    public virtual sealed bool Equals(UnityEngine.Rect other);
    // 0x0600033C  slot 3  RVA 0x02AADDC8
    public virtual string ToString();
    // 0x0600033D  slot 65535  RVA 0x02AAE04C
    public string ToString(string format);
    // 0x0600033E  slot 5  RVA 0x02AADE50
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x0600033F  slot 65535  RVA 0x02AAE0E0
    public float get_left();
    // 0x06000340  slot 65535  RVA 0x02AAE0E8
    public float get_right();
    // 0x06000341  slot 65535  RVA 0x02AAE0F8
    public float get_top();
    // 0x06000342  slot 65535  RVA 0x02AAE100
    public float get_bottom();
    // 0x170000A6
    public T zero { get; set; }
    // 0x170000A7
    public T x { get; set; }
    // 0x170000A8
    public T y { get; set; }
    // 0x170000A9
    public T position { get; set; }
    // 0x170000AA
    public TProcessor center { get; set; }
    // 0x170000AB
    public FieldType min { get; set; }
    // 0x170000AC
    public ReturnType max { get; set; }
    // 0x170000AD
    public FieldType width { get; set; }
    // 0x170000AE
    public FieldType height { get; set; }
    // 0x170000AF
    public ReturnType size { get; set; }
    // 0x170000B0
    public ReturnType xMin { get; set; }
    // 0x170000B1
    public T yMin { get; set; }
    // 0x170000B2
    public FieldType xMax { get; set; }
    // 0x170000B3
    public FieldType yMax { get; set; }
    // 0x170000B4
    public T left { get; set; }
    // 0x170000B5
    public T right { get; set; }
    // 0x170000B6
    public T top { get; set; }
    // 0x170000B7
    public T bottom { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000084
  public sealed struct RectInt
  {
    // 0x04000197
    int m_XMin;
    // 0x04000198
    int m_YMin;
    // 0x04000199
    int m_Width;
    // 0x0400019A
    int m_Height;
    // 0x06000343  slot 65535  RVA 0x02AAE110
    public int get_x();
    // 0x06000344  slot 65535  RVA 0x02AAE118
    public void set_x(int value);
    // 0x06000345  slot 65535  RVA 0x02AAE120
    public int get_y();
    // 0x06000346  slot 65535  RVA 0x02AAE128
    public void set_y(int value);
    // 0x06000347  slot 65535  RVA 0x02AAE130
    public int get_width();
    // 0x06000348  slot 65535  RVA 0x02AAE138
    public void set_width(int value);
    // 0x06000349  slot 65535  RVA 0x02AAE140
    public int get_height();
    // 0x0600034A  slot 65535  RVA 0x02AAE148
    public void set_height(int value);
    // 0x0600034B  slot 65535  RVA 0x02AAE150
    public void .ctor(int xMin, int yMin, int width, int height);
    // 0x0600034C  slot 3  RVA 0x02AAE15C
    public virtual string ToString();
    // 0x0600034D  slot 5  RVA 0x02AAE1E4
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x0600034E  slot 4  RVA 0x02AAE3B0
    public virtual sealed bool Equals(UnityEngine.RectInt other);
    // 0x170000B8
    public T x { get; set; }
    // 0x170000B9
    public T y { get; set; }
    // 0x170000BA
    public T width { get; set; }
    // 0x170000BB
    public T height { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000085
  public class RectOffset
  {
    // 0x0400019B
    System.IntPtr m_Ptr;
    // 0x0400019C
    object m_SourceStyle;
    // 0x0600034F  slot 65535  RVA 0x02AAE3F4
    public void .ctor();
    // 0x06000350  slot 65535  RVA 0x02AAE474
    internal void .ctor(object sourceStyle, System.IntPtr source);
    // 0x06000351  slot 1  RVA 0x02AAE4AC
    protected virtual void Finalize();
    // 0x06000352  slot 65535  RVA 0x02AAE5A8
    public void .ctor(int left, int right, int top, int bottom);
    // 0x06000353  slot 3  RVA 0x02AAE800
    public virtual string ToString();
    // 0x06000354  slot 4  RVA 0x02AAE888
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000355  slot 65535  RVA 0x02AAE520
    private void Destroy();
    // 0x06000356  slot 65535  RVA 0x02AAE440
    private static System.IntPtr InternalCreate();
    // 0x06000357  slot 65535  RVA 0x02AAEBE8
    private static void InternalDestroy(System.IntPtr ptr);
    // 0x06000358  slot 65535  RVA 0x02AAEAE8
    public int get_left();
    // 0x06000359  slot 65535  RVA 0x02AAE6C0
    public void set_left(int value);
    // 0x0600035A  slot 65535  RVA 0x02AAEB28
    public int get_right();
    // 0x0600035B  slot 65535  RVA 0x02AAE710
    public void set_right(int value);
    // 0x0600035C  slot 65535  RVA 0x02AAEB68
    public int get_top();
    // 0x0600035D  slot 65535  RVA 0x02AAE760
    public void set_top(int value);
    // 0x0600035E  slot 65535  RVA 0x02AAEBA8
    public int get_bottom();
    // 0x0600035F  slot 65535  RVA 0x02AAE7B0
    public void set_bottom(int value);
    // 0x06000360  slot 65535  RVA 0x02AAEC28
    public int get_horizontal();
    // 0x06000361  slot 65535  RVA 0x02AAEC68
    public int get_vertical();
    // 0x06000362  slot 65535  RVA 0x02AAECA8
    public UnityEngine.Rect Remove(UnityEngine.Rect rect);
    // 0x06000363  slot 65535  RVA 0x02AAED10
    private void Remove_Injected(UnityEngine.Rect rect, UnityEngine.Rect ret);
    // 0x170000BC
    public T left { get; set; }
    // 0x170000BD
    public T right { get; set; }
    // 0x170000BE
    public ArrayType top { get; set; }
    // 0x170000BF
    public ReturnType bottom { get; set; }
    // 0x170000C0
    public FieldType horizontal { get; set; }
    // 0x170000C1
    public FieldType vertical { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000086
  public sealed class Gizmos
  {
    // 0x06000364  slot 65535  RVA 0x03A99E5C
    public static void DrawLine(UnityEngine.Vector3 from, UnityEngine.Vector3 to);
    // 0x06000365  slot 65535  RVA 0x03A99F08
    public static void DrawWireSphere(UnityEngine.Vector3 center, float radius);
    // 0x06000366  slot 65535  RVA 0x03A99FB8
    public static void DrawSphere(UnityEngine.Vector3 center, float radius);
    // 0x06000367  slot 65535  RVA 0x03A9A068
    public static void DrawWireCube(UnityEngine.Vector3 center, UnityEngine.Vector3 size);
    // 0x06000368  slot 65535  RVA 0x03A9A114
    public static void DrawWireCubeWithDirection(UnityEngine.Vector3 center, UnityEngine.Vector3 size, UnityEngine.Vector3 forwardDirection);
    // 0x06000369  slot 65535  RVA 0x03A9A1DC
    public static void DrawCube(UnityEngine.Vector3 center, UnityEngine.Vector3 size);
    // 0x0600036A  slot 65535  RVA 0x03A9A288
    public static void DrawMesh(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Vector3 scale);
    // 0x0600036B  slot 65535  RVA 0x03A9A380
    public static void DrawIcon(UnityEngine.Vector3 center, string name, bool allowScaling);
    // 0x0600036C  slot 65535  RVA 0x03A9A3F8
    public static void DrawIcon(UnityEngine.Vector3 center, string name, bool allowScaling, UnityEngine.Color tint);
    // 0x0600036D  slot 65535  RVA 0x03A9A4D4
    public static UnityEngine.Color get_color();
    // 0x0600036E  slot 65535  RVA 0x03A9A568
    public static void set_color(UnityEngine.Color value);
    // 0x0600036F  slot 65535  RVA 0x03A9A5F8
    public static UnityEngine.Matrix4x4 get_matrix();
    // 0x06000370  slot 65535  RVA 0x03A9A6A0
    public static void set_matrix(UnityEngine.Matrix4x4 value);
    // 0x06000371  slot 65535  RVA 0x03A9A720
    public static void DrawFrustum(UnityEngine.Vector3 center, float fov, float maxRange, float minRange, float aspect);
    // 0x06000372  slot 65535  RVA 0x03A9A810
    public static void DrawRay(UnityEngine.Vector3 from, UnityEngine.Vector3 direction);
    // 0x06000373  slot 65535  RVA 0x03A9A820
    public static void DrawMesh(UnityEngine.Mesh mesh);
    // 0x06000374  slot 65535  RVA 0x03A9A8BC
    public static void DrawMesh(UnityEngine.Mesh mesh, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Vector3 scale);
    // 0x06000375  slot 65535  RVA 0x03A99EB8
    private static void DrawLine_Injected(UnityEngine.Vector3 from, UnityEngine.Vector3 to);
    // 0x06000376  slot 65535  RVA 0x03A99F68
    private static void DrawWireSphere_Injected(UnityEngine.Vector3 center, float radius);
    // 0x06000377  slot 65535  RVA 0x03A9A018
    private static void DrawSphere_Injected(UnityEngine.Vector3 center, float radius);
    // 0x06000378  slot 65535  RVA 0x03A9A0C4
    private static void DrawWireCube_Injected(UnityEngine.Vector3 center, UnityEngine.Vector3 size);
    // 0x06000379  slot 65535  RVA 0x03A9A184
    private static void DrawWireCubeWithDirection_Injected(UnityEngine.Vector3 center, UnityEngine.Vector3 size, UnityEngine.Vector3 forwardDirection);
    // 0x0600037A  slot 65535  RVA 0x03A9A238
    private static void DrawCube_Injected(UnityEngine.Vector3 center, UnityEngine.Vector3 size);
    // 0x0600037B  slot 65535  RVA 0x03A9A310
    private static void DrawMesh_Injected(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Vector3 scale);
    // 0x0600037C  slot 65535  RVA 0x03A9A46C
    private static void DrawIcon_Injected(UnityEngine.Vector3 center, string name, bool allowScaling, UnityEngine.Color tint);
    // 0x0600037D  slot 65535  RVA 0x03A9A528
    private static void get_color_Injected(UnityEngine.Color ret);
    // 0x0600037E  slot 65535  RVA 0x03A9A5B8
    private static void set_color_Injected(UnityEngine.Color value);
    // 0x0600037F  slot 65535  RVA 0x03A9A660
    private static void get_matrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x06000380  slot 65535  RVA 0x03A9A6E0
    private static void set_matrix_Injected(UnityEngine.Matrix4x4 value);
    // 0x06000381  slot 65535  RVA 0x03A9A7A0
    private static void DrawFrustum_Injected(UnityEngine.Vector3 center, float fov, float maxRange, float minRange, float aspect);
    // 0x170000C2
    public T color { get; set; }
    // 0x170000C3
    public T matrix { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000087
  public class BeforeRenderOrderAttribute : System.Attribute
  {
    // 0x0400019D
    int <order>k__BackingField;
    // 0x06000382  slot 65535  RVA 0x0323C088
    public int get_order();
    // 0x170000C4
    public T order { get; set; }
  }
}

  // token 0x02000089
  private sealed struct OrderBlock
  {
    // 0x0400019F
    int order;
    // 0x040001A0
    UnityEngine.Events.UnityAction callback;
  }

namespace UnityEngine
{
  // token 0x02000088
  internal sealed interface BeforeRenderHelper
  {
    // 0x0400019E
    System.Collections.Generic.List<OrderBlock> s_OrderBlocks;
    // 0x06000383  slot 65535  RVA 0x0323BED8
    private static int GetUpdateOrder(UnityEngine.Events.UnityAction callback);
    // 0x06000384  slot 65535  RVA 0x03239040
    public static void RegisterCallback(UnityEngine.Events.UnityAction callback);
    // 0x06000385  slot 65535  RVA 0x03239414
    public static void UnregisterCallback(UnityEngine.Events.UnityAction callback);
    // 0x06000386  slot 65535  RVA 0x0323A348
    public static void Invoke();
    // 0x06000387  slot 65535  RVA 0x0323C000
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x0200008A
  public sealed interface CustomRenderTextureManager
  {
    // 0x040001A1
    System.Action<UnityEngine.CustomRenderTexture> textureLoaded;
    // 0x040001A2
    System.Action<UnityEngine.CustomRenderTexture> textureUnloaded;
    // 0x06000388  slot 65535  RVA 0x0324F4E4
    private static void InvokeOnTextureLoaded_Internal(UnityEngine.CustomRenderTexture source);
    // 0x06000389  slot 65535  RVA 0x0324F560
    private static void InvokeOnTextureUnloaded_Internal(UnityEngine.CustomRenderTexture source);
  }
}

  // token 0x0200008C
  public sealed class DisplaysUpdatedDelegate : System.MulticastDelegate
  {
    // 0x0600039C  slot 65535  RVA 0x04EBD334
    public void .ctor(object object, System.IntPtr method);
    // 0x0600039D  slot 13  RVA 0x04EBD394
    public virtual void Invoke();
    // 0x0600039E  slot 14  RVA 0x04EBD5A0
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600039F  slot 15  RVA 0x04EBD5CC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x0200008B
  public class Display
  {
    // 0x040001A3
    System.IntPtr nativeDisplay;
    // 0x040001A4
    UnityEngine.Display[] displays;
    // 0x040001A5
    UnityEngine.Display _mainDisplay;
    // 0x040001A6
    int m_ActiveEditorGameViewTarget;
    // 0x040001A7
    DisplaysUpdatedDelegate onDisplaysUpdated;
    // 0x0600038A  slot 65535  RVA 0x032533B0
    internal void .ctor();
    // 0x0600038B  slot 65535  RVA 0x032533F0
    internal void .ctor(System.IntPtr nativeDisplay);
    // 0x0600038C  slot 65535  RVA 0x0325341C
    public int get_renderingWidth();
    // 0x0600038D  slot 65535  RVA 0x03253514
    public int get_renderingHeight();
    // 0x0600038E  slot 65535  RVA 0x032535B4
    public int get_systemWidth();
    // 0x0600038F  slot 65535  RVA 0x032536AC
    public int get_systemHeight();
    // 0x06000390  slot 65535  RVA 0x0325374C
    public bool get_requiresBlitToBackbuffer();
    // 0x06000391  slot 65535  RVA 0x03253938
    public bool get_requiresSrgbBlitToBackbuffer();
    // 0x06000392  slot 65535  RVA 0x032539FC
    public static UnityEngine.Vector3 RelativeMouseAt(UnityEngine.Vector3 inputMouseCoordinates);
    // 0x06000393  slot 65535  RVA 0x03253B54
    public static UnityEngine.Display get_main();
    // 0x06000394  slot 65535  RVA 0x03253BB8
    private static void RecreateDisplayList(System.IntPtr[] nativeDisplay);
    // 0x06000395  slot 65535  RVA 0x03253D64
    private static void FireDisplaysUpdated();
    // 0x06000396  slot 65535  RVA 0x03253654
    private static void GetSystemExtImpl(System.IntPtr nativeDisplay, int w, int h);
    // 0x06000397  slot 65535  RVA 0x032534BC
    private static void GetRenderingExtImpl(System.IntPtr nativeDisplay, int w, int h);
    // 0x06000398  slot 65535  RVA 0x03253AEC
    private static int RelativeMouseAtImpl(int x, int y, int rx, int ry);
    // 0x06000399  slot 65535  RVA 0x032538F8
    private static bool RequiresBlitToBackbufferImpl(System.IntPtr nativeDisplay);
    // 0x0600039A  slot 65535  RVA 0x032539BC
    private static bool RequiresSrgbBlitToBackbufferImpl(System.IntPtr nativeDisplay);
    // 0x0600039B  slot 65535  RVA 0x03253E08
    private static void .cctor();
    // 0x170000C5
    public T renderingWidth { get; set; }
    // 0x170000C6
    public T renderingHeight { get; set; }
    // 0x170000C7
    public T systemWidth { get; set; }
    // 0x170000C8
    public T systemHeight { get; set; }
    // 0x170000C9
    public T requiresBlitToBackbuffer { get; set; }
    // 0x170000CA
    public T requiresSrgbBlitToBackbuffer { get; set; }
    // 0x170000CB
    public T main { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200008D
  public sealed enum FullScreenMode
  {
    // 0x040001A8
    int value__;
    // 0x040001A9
    UnityEngine.FullScreenMode ExclusiveFullScreen;
    // 0x040001AA
    UnityEngine.FullScreenMode FullScreenWindow;
    // 0x040001AB
    UnityEngine.FullScreenMode MaximizedWindow;
    // 0x040001AC
    UnityEngine.FullScreenMode Windowed;
  }
}

namespace UnityEngine
{
  // token 0x0200008E
  public sealed class Screen
  {
    // 0x060003A0  slot 65535  RVA 0x02ABB0A8
    public static int get_width();
    // 0x060003A1  slot 65535  RVA 0x02ABB0DC
    public static int get_height();
    // 0x060003A2  slot 65535  RVA 0x02ABB110
    public static float get_dpi();
    // 0x060003A3  slot 65535  RVA 0x02ABB144
    public static void set_sleepTimeout(int value);
    // 0x060003A4  slot 65535  RVA 0x02ABB184
    public static UnityEngine.Resolution get_currentResolution();
    // 0x060003A5  slot 65535  RVA 0x02ABB21C
    public static UnityEngine.FullScreenMode get_fullScreenMode();
    // 0x060003A6  slot 65535  RVA 0x02ABB250
    public static UnityEngine.Rect get_safeArea();
    // 0x060003A7  slot 65535  RVA 0x02ABB1DC
    private static void get_currentResolution_Injected(UnityEngine.Resolution ret);
    // 0x060003A8  slot 65535  RVA 0x02ABB2A4
    private static void get_safeArea_Injected(UnityEngine.Rect ret);
    // 0x170000CC
    public T width { get; set; }
    // 0x170000CD
    public T height { get; set; }
    // 0x170000CE
    public T dpi { get; set; }
    // 0x170000CF
    public void sleepTimeout { get; set; }
    // 0x170000D0
    public T currentResolution { get; set; }
    // 0x170000D1
    public T fullScreenMode { get; set; }
    // 0x170000D2
    public T safeArea { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200008F
  public sealed struct RenderBuffer
  {
    // 0x040001AD
    int m_RenderTextureInstanceID;
    // 0x040001AE
    System.IntPtr m_BufferPtr;
    // 0x060003A9  slot 65535  RVA 0x02AAFF38
    internal void SetLoadAction(UnityEngine.Rendering.RenderBufferLoadAction action);
    // 0x060003AA  slot 65535  RVA 0x02AAFFD8
    internal void SetStoreAction(UnityEngine.Rendering.RenderBufferStoreAction action);
    // 0x060003AB  slot 65535  RVA 0x02AB0078
    internal UnityEngine.Rendering.RenderBufferLoadAction GetLoadAction();
    // 0x060003AC  slot 65535  RVA 0x02AB00F8
    internal UnityEngine.Rendering.RenderBufferStoreAction GetStoreAction();
    // 0x060003AD  slot 65535  RVA 0x02AB0178
    internal UnityEngine.Rendering.RenderBufferLoadAction get_loadAction();
    // 0x060003AE  slot 65535  RVA 0x02AB01B8
    internal void set_loadAction(UnityEngine.Rendering.RenderBufferLoadAction value);
    // 0x060003AF  slot 65535  RVA 0x02AB0208
    internal UnityEngine.Rendering.RenderBufferStoreAction get_storeAction();
    // 0x060003B0  slot 65535  RVA 0x02AB0248
    internal void set_storeAction(UnityEngine.Rendering.RenderBufferStoreAction value);
    // 0x060003B1  slot 65535  RVA 0x02AAFF88
    private static void SetLoadAction_Injected(UnityEngine.RenderBuffer _unity_self, UnityEngine.Rendering.RenderBufferLoadAction action);
    // 0x060003B2  slot 65535  RVA 0x02AB0028
    private static void SetStoreAction_Injected(UnityEngine.RenderBuffer _unity_self, UnityEngine.Rendering.RenderBufferStoreAction action);
    // 0x060003B3  slot 65535  RVA 0x02AB00B8
    private static UnityEngine.Rendering.RenderBufferLoadAction GetLoadAction_Injected(UnityEngine.RenderBuffer _unity_self);
    // 0x060003B4  slot 65535  RVA 0x02AB0138
    private static UnityEngine.Rendering.RenderBufferStoreAction GetStoreAction_Injected(UnityEngine.RenderBuffer _unity_self);
    // 0x170000D3
    public T loadAction { get; set; }
    // 0x170000D4
    public T storeAction { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000090
  public sealed enum ComputeBufferMode
  {
    // 0x040001AF
    int value__;
    // 0x040001B0
    UnityEngine.ComputeBufferMode Immutable;
    // 0x040001B1
    UnityEngine.ComputeBufferMode Dynamic;
    // 0x040001B2
    UnityEngine.ComputeBufferMode Circular;
    // 0x040001B3
    UnityEngine.ComputeBufferMode StreamOut;
    // 0x040001B4
    UnityEngine.ComputeBufferMode SubUpdates;
  }
}

namespace UnityEngine
{
  // token 0x02000091
  public class Graphics
  {
    // 0x040001B5
    int kMaxDrawMeshInstanceCount;
    // 0x060003B5  slot 65535  RVA 0x03A9AE9C
    private static int Internal_GetMaxDrawMeshInstanceCount();
    // 0x060003B6  slot 65535  RVA 0x03A9AED0
    public static UnityEngine.Rendering.GraphicsTier get_activeTier();
    // 0x060003B7  slot 65535  RVA 0x03A9AF04
    internal static bool GetPreserveFramebufferAlpha();
    // 0x060003B8  slot 65535  RVA 0x03A9AF38
    public static bool get_preserveFramebufferAlpha();
    // 0x060003B9  slot 65535  RVA 0x03A9AFAC
    private static void Internal_SetNullRT();
    // 0x060003BA  slot 65535  RVA 0x03A9AFE0
    private static void Internal_SetRTSimple(UnityEngine.RenderBuffer color, UnityEngine.RenderBuffer depth, int mip, UnityEngine.CubemapFace face, int depthSlice);
    // 0x060003BB  slot 65535  RVA 0x03A9B104
    private static void Internal_SetMRTFullSetup(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth, int mip, UnityEngine.CubemapFace face, int depthSlice, UnityEngine.Rendering.RenderBufferLoadAction[] colorLA, UnityEngine.Rendering.RenderBufferStoreAction[] colorSA, UnityEngine.Rendering.RenderBufferLoadAction depthLA, UnityEngine.Rendering.RenderBufferStoreAction depthSA);
    // 0x060003BC  slot 65535  RVA 0x03A9B290
    private static void CopyTexture_Slice(UnityEngine.Texture src, int srcElement, int srcMip, UnityEngine.Texture dst, int dstElement, int dstMip);
    // 0x060003BD  slot 65535  RVA 0x03A9B310
    internal static void Internal_DrawTexture(UnityEngine.Internal_DrawTextureArguments args);
    // 0x060003BE  slot 65535  RVA 0x03A9B350
    private static void Internal_BlitMaterial5(UnityEngine.Texture source, UnityEngine.RenderTexture dest, UnityEngine.Material mat, int pass, bool setRT);
    // 0x060003BF  slot 65535  RVA 0x03A9B3C0
    public static void ExecuteCommandBuffer(UnityEngine.Rendering.CommandBuffer buffer);
    // 0x060003C0  slot 65535  RVA 0x03A9B400
    internal static void CheckLoadActionValid(UnityEngine.Rendering.RenderBufferLoadAction load, string bufferType);
    // 0x060003C1  slot 65535  RVA 0x03A9B4AC
    internal static void CheckStoreActionValid(UnityEngine.Rendering.RenderBufferStoreAction store, string bufferType);
    // 0x060003C2  slot 65535  RVA 0x03A9B558
    internal static void SetRenderTargetImpl(UnityEngine.RenderTargetSetup setup);
    // 0x060003C3  slot 65535  RVA 0x03A9B848
    internal static void SetRenderTargetImpl(UnityEngine.RenderBuffer colorBuffer, UnityEngine.RenderBuffer depthBuffer, int mipLevel, UnityEngine.CubemapFace face, int depthSlice);
    // 0x060003C4  slot 65535  RVA 0x03A9B8F0
    internal static void SetRenderTargetImpl(UnityEngine.RenderTexture rt, int mipLevel, UnityEngine.CubemapFace face, int depthSlice);
    // 0x060003C5  slot 65535  RVA 0x03A9BA4C
    public static void SetRenderTarget(UnityEngine.RenderTexture rt, int mipLevel, UnityEngine.CubemapFace face, int depthSlice);
    // 0x060003C6  slot 65535  RVA 0x03A9BAD4
    public static void SetRenderTarget(UnityEngine.RenderTargetSetup setup);
    // 0x060003C7  slot 65535  RVA 0x03A9BB60
    public static void CopyTexture(UnityEngine.Texture src, int srcElement, int srcMip, UnityEngine.Texture dst, int dstElement, int dstMip);
    // 0x060003C8  slot 65535  RVA 0x03A9BC20
    private static void DrawTextureImpl(UnityEngine.Rect screenRect, UnityEngine.Texture texture, UnityEngine.Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, UnityEngine.Color color, UnityEngine.Material mat, int pass);
    // 0x060003C9  slot 65535  RVA 0x03A9BDBC
    public static void DrawTexture(UnityEngine.Rect screenRect, UnityEngine.Texture texture, UnityEngine.Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, UnityEngine.Material mat, int pass);
    // 0x060003CA  slot 65535  RVA 0x03A9BF04
    public static void Blit(UnityEngine.Texture source, UnityEngine.RenderTexture dest, UnityEngine.Material mat, int pass);
    // 0x060003CB  slot 65535  RVA 0x03A9BFB0
    public static void Blit(UnityEngine.Texture source, UnityEngine.RenderTexture dest, UnityEngine.Material mat);
    // 0x060003CC  slot 65535  RVA 0x03A9C02C
    public static void DrawTexture(UnityEngine.Rect screenRect, UnityEngine.Texture texture, UnityEngine.Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, UnityEngine.Material mat);
    // 0x060003CD  slot 65535  RVA 0x03A9C130
    public static void SetRenderTarget(UnityEngine.RenderTexture rt, int mipLevel);
    // 0x060003CE  slot 65535  RVA 0x03A9C1A8
    private static void .cctor();
    // 0x060003CF  slot 65535  RVA 0x03A9B094
    private static void Internal_SetRTSimple_Injected(UnityEngine.RenderBuffer color, UnityEngine.RenderBuffer depth, int mip, UnityEngine.CubemapFace face, int depthSlice);
    // 0x060003D0  slot 65535  RVA 0x03A9B1F0
    private static void Internal_SetMRTFullSetup_Injected(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth, int mip, UnityEngine.CubemapFace face, int depthSlice, UnityEngine.Rendering.RenderBufferLoadAction[] colorLA, UnityEngine.Rendering.RenderBufferStoreAction[] colorSA, UnityEngine.Rendering.RenderBufferLoadAction depthLA, UnityEngine.Rendering.RenderBufferStoreAction depthSA);
    // 0x170000D5
    public T activeTier { get; set; }
    // 0x170000D6
    public T preserveFramebufferAlpha { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000092
  public sealed class GL
  {
    // 0x060003D1  slot 65535  RVA 0x03A9811C
    public static void Vertex3(float x, float y, float z);
    // 0x060003D2  slot 65535  RVA 0x03A98178
    private static void ImmediateColor(float r, float g, float b, float a);
    // 0x060003D3  slot 65535  RVA 0x03A981DC
    public static void Color(UnityEngine.Color c);
    // 0x060003D4  slot 65535  RVA 0x03A98240
    public static UnityEngine.Matrix4x4 GetGPUProjectionMatrix(UnityEngine.Matrix4x4 proj, bool renderIntoTexture);
    // 0x060003D5  slot 65535  RVA 0x03A98318
    public static void Begin(int mode);
    // 0x060003D6  slot 65535  RVA 0x03A98358
    public static void End();
    // 0x060003D7  slot 65535  RVA 0x03A9838C
    private static void GLClear(bool clearDepth, bool clearColor, UnityEngine.Color backgroundColor, float depth);
    // 0x060003D8  slot 65535  RVA 0x03A9846C
    public static void Clear(bool clearDepth, bool clearColor, UnityEngine.Color backgroundColor);
    // 0x060003D9  slot 65535  RVA 0x03A982C0
    private static void GetGPUProjectionMatrix_Injected(UnityEngine.Matrix4x4 proj, bool renderIntoTexture, UnityEngine.Matrix4x4 ret);
    // 0x060003DA  slot 65535  RVA 0x03A98404
    private static void GLClear_Injected(bool clearDepth, bool clearColor, UnityEngine.Color backgroundColor, float depth);
  }
}

namespace UnityEngine
{
  // token 0x02000093
  public sealed interface ScalableBufferManager
  {
    // 0x060003DB  slot 65535  RVA 0x02AB81E0
    public static float get_widthScaleFactor();
    // 0x060003DC  slot 65535  RVA 0x02AB8214
    public static float get_heightScaleFactor();
    // 0x060003DD  slot 65535  RVA 0x02AB8248
    public static void ResizeBuffers(float widthScale, float heightScale);
    // 0x170000D7
    public T widthScaleFactor { get; set; }
    // 0x170000D8
    public T heightScaleFactor { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000094
  public sealed class LightmapData
  {
    // 0x040001B6
    UnityEngine.Texture2D m_Light;
    // 0x040001B7
    UnityEngine.Texture2D m_Dir;
    // 0x040001B8
    UnityEngine.Texture2D m_ShadowMask;
    // 0x060003DE  slot 65535  RVA 0x03AA0B40
    public UnityEngine.Texture2D get_lightmapColor();
    // 0x060003DF  slot 65535  RVA 0x03AA0B48
    public void set_lightmapColor(UnityEngine.Texture2D value);
    // 0x060003E0  slot 65535  RVA 0x03AA0B50
    public UnityEngine.Texture2D get_lightmapDir();
    // 0x060003E1  slot 65535  RVA 0x03AA0B58
    public void set_lightmapDir(UnityEngine.Texture2D value);
    // 0x060003E2  slot 65535  RVA 0x03AA0B60
    public UnityEngine.Texture2D get_shadowMask();
    // 0x060003E3  slot 65535  RVA 0x03AA0B68
    public void set_shadowMask(UnityEngine.Texture2D value);
    // 0x060003E4  slot 65535  RVA 0x03AA0B70
    public void .ctor();
    // 0x170000D9
    public T lightmapColor { get; set; }
    // 0x170000DA
    public T lightmapDir { get; set; }
    // 0x170000DB
    public T shadowMask { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000095
  public sealed class LightmapSettings
  {
    // 0x060003E5  slot 65535  RVA 0x03AA0B78
    public static UnityEngine.LightmapData[] get_lightmaps();
    // 0x060003E6  slot 65535  RVA 0x03AA0BAC
    public static void set_lightmaps(UnityEngine.LightmapData[] value);
    // 0x060003E7  slot 65535  RVA 0x03AA0BEC
    public static void set_lightmapsMode(UnityEngine.LightmapsMode value);
    // 0x170000DC
    public T lightmaps { get; set; }
    // 0x170000DD
    public void lightmapsMode { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000096
  public sealed class LightProbes
  {
    // 0x040001B9
    System.Action tetrahedralizationCompleted;
    // 0x040001BA
    System.Action needsRetetrahedralization;
    // 0x060003E8  slot 65535  RVA 0x03AA0700
    public static void add_tetrahedralizationCompleted(System.Action value);
    // 0x060003E9  slot 65535  RVA 0x03AA07BC
    public static void remove_tetrahedralizationCompleted(System.Action value);
    // 0x060003EA  slot 65535  RVA 0x03AA0878
    private static void Internal_CallTetrahedralizationCompletedFunction();
    // 0x060003EB  slot 65535  RVA 0x03AA08D8
    private static void Internal_CallNeedsRetetrahedralizationFunction();
    // 0x060003EC  slot 65535  RVA 0x03AA0938
    public static void TetrahedralizeAsync();
    // 0x060003ED  slot 65535  RVA 0x03AA096C
    public static void GetInterpolatedProbe(UnityEngine.Vector3 position, UnityEngine.Renderer renderer, UnityEngine.Rendering.SphericalHarmonicsL2 probe);
    // 0x060003EE  slot 65535  RVA 0x03AA0A2C
    public UnityEngine.Vector3[] get_positions();
    // 0x060003EF  slot 65535  RVA 0x03AA0A6C
    public void set_positions(UnityEngine.Vector3[] value);
    // 0x060003F0  slot 65535  RVA 0x03AA0ABC
    public static void Append(UnityEngine.LightProbes lightProbes);
    // 0x060003F1  slot 65535  RVA 0x03AA0AFC
    public static void RemoveProbes(UnityEngine.LightProbes lightProbes);
    // 0x060003F2  slot 65535  RVA 0x03AA09D4
    private static void GetInterpolatedProbe_Injected(UnityEngine.Vector3 position, UnityEngine.Renderer renderer, UnityEngine.Rendering.SphericalHarmonicsL2 probe);
    // 0x170000DE
    public T positions { get; set; }
    // 0x1400000A
    public event System.Action tetrahedralizationCompleted;
  }
}

namespace UnityEngine
{
  // token 0x02000097
  public class HDROutputSettings
  {
    // 0x040001BB
    int m_DisplayIndex;
    // 0x040001BC
    UnityEngine.HDROutputSettings[] displays;
    // 0x040001BD
    UnityEngine.HDROutputSettings _mainDisplay;
    // 0x060003F3  slot 65535  RVA 0x03A9CE50
    internal void .ctor();
    // 0x060003F4  slot 65535  RVA 0x03A9CE78
    public bool get_active();
    // 0x060003F5  slot 65535  RVA 0x03A9CF3C
    public bool get_available();
    // 0x060003F6  slot 65535  RVA 0x03A9CEFC
    private static bool GetActive(int displayIndex);
    // 0x060003F7  slot 65535  RVA 0x03A9CFC0
    private static bool GetAvailable(int displayIndex);
    // 0x060003F8  slot 65535  RVA 0x03A9D000
    private static void .cctor();
    // 0x170000DF
    public T active { get; set; }
    // 0x170000E0
    public T available { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000098
  public sealed struct Resolution
  {
    // 0x040001BE
    int m_Width;
    // 0x040001BF
    int m_Height;
    // 0x040001C0
    int m_RefreshRate;
    // 0x060003F9  slot 65535  RVA 0x02AB76BC
    public int get_width();
    // 0x060003FA  slot 65535  RVA 0x02AB76C4
    public int get_height();
    // 0x060003FB  slot 3  RVA 0x02AB76CC
    public virtual string ToString();
    // 0x170000E1
    public T width { get; set; }
    // 0x170000E2
    public T height { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000099
  public sealed struct RenderTargetSetup
  {
    // 0x040001C1
    UnityEngine.RenderBuffer[] color;
    // 0x040001C2
    UnityEngine.RenderBuffer depth;
    // 0x040001C3
    int mipLevel;
    // 0x040001C4
    UnityEngine.CubemapFace cubemapFace;
    // 0x040001C5
    int depthSlice;
    // 0x040001C6
    UnityEngine.Rendering.RenderBufferLoadAction[] colorLoad;
    // 0x040001C7
    UnityEngine.Rendering.RenderBufferStoreAction[] colorStore;
    // 0x040001C8
    UnityEngine.Rendering.RenderBufferLoadAction depthLoad;
    // 0x040001C9
    UnityEngine.Rendering.RenderBufferStoreAction depthStore;
    // 0x060003FC  slot 65535  RVA 0x02AB2EB8
    public void .ctor(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth, int mip, UnityEngine.CubemapFace face, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoad, UnityEngine.Rendering.RenderBufferStoreAction[] colorStore, UnityEngine.Rendering.RenderBufferLoadAction depthLoad, UnityEngine.Rendering.RenderBufferStoreAction depthStore);
    // 0x060003FD  slot 65535  RVA 0x02AB2EDC
    internal static UnityEngine.Rendering.RenderBufferLoadAction[] LoadActions(UnityEngine.RenderBuffer[] buf);
    // 0x060003FE  slot 65535  RVA 0x02AB301C
    internal static UnityEngine.Rendering.RenderBufferStoreAction[] StoreActions(UnityEngine.RenderBuffer[] buf);
    // 0x060003FF  slot 65535  RVA 0x02AB315C
    public void .ctor(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth);
    // 0x06000400  slot 65535  RVA 0x02AB3168
    public void .ctor(UnityEngine.RenderBuffer[] color, UnityEngine.RenderBuffer depth, int mip, UnityEngine.CubemapFace face);
  }
}

namespace UnityEngine
{
  // token 0x0200009A
  internal sealed struct Internal_DrawTextureArguments
  {
    // 0x040001CA
    UnityEngine.Rect screenRect;
    // 0x040001CB
    UnityEngine.Rect sourceRect;
    // 0x040001CC
    int leftBorder;
    // 0x040001CD
    int rightBorder;
    // 0x040001CE
    int topBorder;
    // 0x040001CF
    int bottomBorder;
    // 0x040001D0
    UnityEngine.Color leftBorderColor;
    // 0x040001D1
    UnityEngine.Color rightBorderColor;
    // 0x040001D2
    UnityEngine.Color topBorderColor;
    // 0x040001D3
    UnityEngine.Color bottomBorderColor;
    // 0x040001D4
    UnityEngine.Color color;
    // 0x040001D5
    UnityEngine.Vector4 borderWidths;
    // 0x040001D6
    UnityEngine.Vector4 cornerRadiuses;
    // 0x040001D7
    bool smoothCorners;
    // 0x040001D8
    int pass;
    // 0x040001D9
    UnityEngine.Texture texture;
    // 0x040001DA
    UnityEngine.Material mat;
  }
}

namespace UnityEngine
{
  // token 0x0200009B
  public sealed class QualitySettings
  {
    // 0x06000401  slot 65535  RVA 0x02AAA7C4
    public static int get_pixelLightCount();
    // 0x06000402  slot 65535  RVA 0x02AAA7F8
    public static void set_pixelLightCount(int value);
    // 0x06000403  slot 65535  RVA 0x02AAA838
    public static float get_lodBias();
    // 0x06000404  slot 65535  RVA 0x02AAA86C
    public static void set_lodBias(float value);
    // 0x06000405  slot 65535  RVA 0x02AAA8B0
    public static void set_vSyncCount(int value);
    // 0x06000406  slot 65535  RVA 0x02AAA8F0
    public static int get_antiAliasing();
    // 0x06000407  slot 65535  RVA 0x02AAA924
    public static void set_antiAliasing(int value);
    // 0x06000408  slot 65535  RVA 0x02AAA964
    public static void SetDistanceCullingEnabled(bool v);
    // 0x06000409  slot 65535  RVA 0x02AAA9A4
    public static void SetCullingDistance(float v);
    // 0x0600040A  slot 65535  RVA 0x02AAA9E8
    public static float GetCullingDistance();
    // 0x0600040B  slot 65535  RVA 0x02AAAA1C
    public static void SetTextureBiasInternal(int i, float v);
    // 0x0600040C  slot 65535  RVA 0x02AAAA6C
    public static void SetTextureBias(int i, float v);
    // 0x0600040D  slot 65535  RVA 0x02AAAABC
    public static void set_streamingMipmapsMemoryBudget(float value);
    // 0x0600040E  slot 65535  RVA 0x02AAAB00
    public static void set_streamingMipmapsMaxLevelReduction(int value);
    // 0x0600040F  slot 65535  RVA 0x02AAAB40
    public static UnityEngine.ColorSpace get_desiredColorSpace();
    // 0x06000410  slot 65535  RVA 0x02AAAB74
    public static UnityEngine.ColorSpace get_activeColorSpace();
    // 0x170000E3
    public T pixelLightCount { get; set; }
    // 0x170000E4
    public T lodBias { get; set; }
    // 0x170000E5
    public void vSyncCount { get; set; }
    // 0x170000E6
    public T antiAliasing { get; set; }
    // 0x170000E7
    public void streamingMipmapsMemoryBudget { get; set; }
    // 0x170000E8
    public void streamingMipmapsMaxLevelReduction { get; set; }
    // 0x170000E9
    public FieldType desiredColorSpace { get; set; }
    // 0x170000EA
    public ReturnType activeColorSpace { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200009C
  public sealed class ImageEffectAllowedInSceneView : System.Attribute
  {
    // 0x06000411  slot 65535  RVA 0x03A9D598
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x0200009D
  public sealed class TrailRenderer : UnityEngine.Renderer
  {
    // 0x06000412  slot 65535  RVA 0x03634BB0
    public float get_time();
    // 0x06000413  slot 65535  RVA 0x03634BF0
    public void set_time(float value);
    // 0x06000414  slot 65535  RVA 0x03634C40
    public float get_startWidth();
    // 0x06000415  slot 65535  RVA 0x03634C80
    public void set_startWidth(float value);
    // 0x06000416  slot 65535  RVA 0x03634CD0
    public float get_endWidth();
    // 0x06000417  slot 65535  RVA 0x03634D10
    public void set_endWidth(float value);
    // 0x170000EB
    public T time { get; set; }
    // 0x170000EC
    public T startWidth { get; set; }
    // 0x170000ED
    public T endWidth { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200009E
  public sealed class LineRenderer : UnityEngine.Renderer
  {
    // 0x06000418  slot 65535  RVA 0x03AA23A8
    public void SetColors(UnityEngine.Color start, UnityEngine.Color end);
    // 0x06000419  slot 65535  RVA 0x03AA24AC
    public bool get_useWorldSpace();
    // 0x0600041A  slot 65535  RVA 0x03AA24EC
    public void set_loop(bool value);
    // 0x0600041B  slot 65535  RVA 0x03AA23FC
    public void set_startColor(UnityEngine.Color value);
    // 0x0600041C  slot 65535  RVA 0x03AA2454
    public void set_endColor(UnityEngine.Color value);
    // 0x0600041D  slot 65535  RVA 0x03AA25DC
    public void set_positionCount(int value);
    // 0x0600041E  slot 65535  RVA 0x03AA262C
    public void SetPosition(int index, UnityEngine.Vector3 position);
    // 0x0600041F  slot 65535  RVA 0x03AA26EC
    public void SetPositions(UnityEngine.Vector3[] positions);
    // 0x06000420  slot 65535  RVA 0x03AA253C
    private void set_startColor_Injected(UnityEngine.Color value);
    // 0x06000421  slot 65535  RVA 0x03AA258C
    private void set_endColor_Injected(UnityEngine.Color value);
    // 0x06000422  slot 65535  RVA 0x03AA2694
    private void SetPosition_Injected(int index, UnityEngine.Vector3 position);
    // 0x170000EE
    public T useWorldSpace { get; set; }
    // 0x170000EF
    public void loop { get; set; }
    // 0x170000F0
    public void startColor { get; set; }
    // 0x170000F1
    public void endColor { get; set; }
    // 0x170000F2
    public void positionCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200009F
  public sealed class MaterialPropertyBlock
  {
    // 0x040001DB
    System.IntPtr m_Ptr;
    // 0x06000423  slot 65535  RVA 0x03AA8004
    private void SetFloatImpl(int name, float value);
    // 0x06000424  slot 65535  RVA 0x03AA8064
    private void SetVectorImpl(int name, UnityEngine.Vector4 value);
    // 0x06000425  slot 65535  RVA 0x03AA8124
    private void SetColorImpl(int name, UnityEngine.Color value);
    // 0x06000426  slot 65535  RVA 0x03AA81E4
    private void SetMatrixImpl(int name, UnityEngine.Matrix4x4 value);
    // 0x06000427  slot 65535  RVA 0x03AA8294
    private void SetTextureImpl(int name, UnityEngine.Texture value);
    // 0x06000428  slot 65535  RVA 0x03AA82EC
    private void SetBufferImpl(int name, UnityEngine.ComputeBuffer value);
    // 0x06000429  slot 65535  RVA 0x03AA8344
    private void SetVectorArrayImpl(int name, UnityEngine.Vector4[] values, int count);
    // 0x0600042A  slot 65535  RVA 0x03AA83AC
    private static System.IntPtr CreateImpl();
    // 0x0600042B  slot 65535  RVA 0x03AA83E0
    private static void DestroyImpl(System.IntPtr mpb);
    // 0x0600042C  slot 65535  RVA 0x03AA8420
    private void Clear(bool keepMemory);
    // 0x0600042D  slot 65535  RVA 0x03AA8470
    public void Clear();
    // 0x0600042E  slot 65535  RVA 0x03AA84B4
    private void SetVectorArray(int name, UnityEngine.Vector4[] values, int count);
    // 0x0600042F  slot 65535  RVA 0x03AA85CC
    public void .ctor();
    // 0x06000430  slot 1  RVA 0x03AA8618
    protected virtual void Finalize();
    // 0x06000431  slot 65535  RVA 0x03AA8680
    private void Dispose();
    // 0x06000432  slot 65535  RVA 0x03AA873C
    public void SetFloat(string name, float value);
    // 0x06000433  slot 65535  RVA 0x03AA87A8
    public void SetFloat(int nameID, float value);
    // 0x06000434  slot 65535  RVA 0x03AA8808
    public void SetInt(int nameID, int value);
    // 0x06000435  slot 65535  RVA 0x03AA8868
    public void SetVector(string name, UnityEngine.Vector4 value);
    // 0x06000436  slot 65535  RVA 0x03AA88C8
    public void SetVector(int nameID, UnityEngine.Vector4 value);
    // 0x06000437  slot 65535  RVA 0x03AA88CC
    public void SetColor(string name, UnityEngine.Color value);
    // 0x06000438  slot 65535  RVA 0x03AA892C
    public void SetMatrix(int nameID, UnityEngine.Matrix4x4 value);
    // 0x06000439  slot 65535  RVA 0x03AA899C
    public void SetBuffer(string name, UnityEngine.ComputeBuffer value);
    // 0x0600043A  slot 65535  RVA 0x03AA8A00
    public void SetBuffer(int nameID, UnityEngine.ComputeBuffer value);
    // 0x0600043B  slot 65535  RVA 0x03AA8A58
    public void SetTexture(string name, UnityEngine.Texture value);
    // 0x0600043C  slot 65535  RVA 0x03AA8ABC
    public void SetTexture(int nameID, UnityEngine.Texture value);
    // 0x0600043D  slot 65535  RVA 0x03AA8B14
    public void SetVectorArray(string name, UnityEngine.Vector4[] values);
    // 0x0600043E  slot 65535  RVA 0x03AA80CC
    private void SetVectorImpl_Injected(int name, UnityEngine.Vector4 value);
    // 0x0600043F  slot 65535  RVA 0x03AA818C
    private void SetColorImpl_Injected(int name, UnityEngine.Color value);
    // 0x06000440  slot 65535  RVA 0x03AA823C
    private void SetMatrixImpl_Injected(int name, UnityEngine.Matrix4x4 value);
  }
}

namespace UnityEngine
{
  // token 0x020000A0
  public class Renderer : UnityEngine.Component
  {
    // 0x06000441  slot 65535  RVA 0x02AB55D8
    public bool get_castShadows();
    // 0x06000442  slot 65535  RVA 0x02AB5664
    public void set_castShadows(bool value);
    // 0x06000443  slot 65535  RVA 0x02AB570C
    public bool get_motionVectors();
    // 0x06000444  slot 65535  RVA 0x02AB5798
    public void set_motionVectors(bool value);
    // 0x06000445  slot 65535  RVA 0x02AB5840
    public bool get_useLightProbes();
    // 0x06000446  slot 65535  RVA 0x02AB58CC
    public void set_useLightProbes(bool value);
    // 0x06000447  slot 65535  RVA 0x02AB5974
    public UnityEngine.Bounds get_bounds();
    // 0x06000448  slot 65535  RVA 0x02AB5A30
    private void SetStaticLightmapST(UnityEngine.Vector4 st);
    // 0x06000449  slot 65535  RVA 0x02AB5AD8
    private UnityEngine.Material GetMaterial();
    // 0x0600044A  slot 65535  RVA 0x02AB5B18
    private UnityEngine.Material GetSharedMaterial();
    // 0x0600044B  slot 65535  RVA 0x02AB5B58
    private void SetMaterial(UnityEngine.Material m);
    // 0x0600044C  slot 65535  RVA 0x02AB5BA8
    private UnityEngine.Material[] GetMaterialArray();
    // 0x0600044D  slot 65535  RVA 0x02AB5BE8
    private void CopyMaterialArray(UnityEngine.Material[] m);
    // 0x0600044E  slot 65535  RVA 0x02AB5C38
    private void CopySharedMaterialArray(UnityEngine.Material[] m);
    // 0x0600044F  slot 65535  RVA 0x02AB5C88
    private void SetMaterialArray(UnityEngine.Material[] m);
    // 0x06000450  slot 65535  RVA 0x02AB5CD8
    internal void Internal_SetPropertyBlock(UnityEngine.MaterialPropertyBlock properties);
    // 0x06000451  slot 65535  RVA 0x02AB5D28
    internal void Internal_GetPropertyBlock(UnityEngine.MaterialPropertyBlock dest);
    // 0x06000452  slot 65535  RVA 0x02AB5D78
    internal void Internal_SetPropertyBlockMaterialIndex(UnityEngine.MaterialPropertyBlock properties, int materialIndex);
    // 0x06000453  slot 65535  RVA 0x02AB5DD0
    internal void Internal_GetPropertyBlockMaterialIndex(UnityEngine.MaterialPropertyBlock dest, int materialIndex);
    // 0x06000454  slot 65535  RVA 0x02AB5E28
    public bool HasPropertyBlock();
    // 0x06000455  slot 65535  RVA 0x02AB5E68
    public void SetPropertyBlock(UnityEngine.MaterialPropertyBlock properties);
    // 0x06000456  slot 65535  RVA 0x02AB5EB8
    public void SetPropertyBlock(UnityEngine.MaterialPropertyBlock properties, int materialIndex);
    // 0x06000457  slot 65535  RVA 0x02AB5F10
    public void GetPropertyBlock(UnityEngine.MaterialPropertyBlock properties);
    // 0x06000458  slot 65535  RVA 0x02AB5F60
    public void GetPropertyBlock(UnityEngine.MaterialPropertyBlock properties, int materialIndex);
    // 0x06000459  slot 65535  RVA 0x02AB5FB8
    private void GetClosestReflectionProbesInternal(object result);
    // 0x0600045A  slot 65535  RVA 0x02AB6008
    public bool get_enabled();
    // 0x0600045B  slot 65535  RVA 0x02AB6048
    public void set_enabled(bool value);
    // 0x0600045C  slot 65535  RVA 0x02AB6098
    public bool get_isVisible();
    // 0x0600045D  slot 65535  RVA 0x02AB5624
    public UnityEngine.Rendering.ShadowCastingMode get_shadowCastingMode();
    // 0x0600045E  slot 65535  RVA 0x02AB56BC
    public void set_shadowCastingMode(UnityEngine.Rendering.ShadowCastingMode value);
    // 0x0600045F  slot 65535  RVA 0x02AB60D8
    public bool get_receiveShadows();
    // 0x06000460  slot 65535  RVA 0x02AB6118
    public void set_receiveShadows(bool value);
    // 0x06000461  slot 65535  RVA 0x02AB6168
    public bool get_forceRenderingOff();
    // 0x06000462  slot 65535  RVA 0x02AB61A8
    public void set_forceRenderingOff(bool value);
    // 0x06000463  slot 65535  RVA 0x02AB61F8
    public float get_lodFadeValue();
    // 0x06000464  slot 65535  RVA 0x02AB6238
    public void set_lodFadeValue(float value);
    // 0x06000465  slot 65535  RVA 0x02AB5758
    public UnityEngine.MotionVectorGenerationMode get_motionVectorGenerationMode();
    // 0x06000466  slot 65535  RVA 0x02AB57F0
    public void set_motionVectorGenerationMode(UnityEngine.MotionVectorGenerationMode value);
    // 0x06000467  slot 65535  RVA 0x02AB588C
    public UnityEngine.Rendering.LightProbeUsage get_lightProbeUsage();
    // 0x06000468  slot 65535  RVA 0x02AB5924
    public void set_lightProbeUsage(UnityEngine.Rendering.LightProbeUsage value);
    // 0x06000469  slot 65535  RVA 0x02AB6288
    public UnityEngine.Rendering.ReflectionProbeUsage get_reflectionProbeUsage();
    // 0x0600046A  slot 65535  RVA 0x02AB62C8
    public void set_reflectionProbeUsage(UnityEngine.Rendering.ReflectionProbeUsage value);
    // 0x0600046B  slot 65535  RVA 0x02AB6318
    public uint get_renderLayer();
    // 0x0600046C  slot 65535  RVA 0x02AB6358
    public void set_renderLayer(uint value);
    // 0x0600046D  slot 65535  RVA 0x02AB63A8
    public uint get_renderingLayerMask();
    // 0x0600046E  slot 65535  RVA 0x02AB63E8
    public void set_renderingLayerMask(uint value);
    // 0x0600046F  slot 65535  RVA 0x02AB6438
    public int get_rendererPriority();
    // 0x06000470  slot 65535  RVA 0x02AB6478
    public void set_rendererPriority(int value);
    // 0x06000471  slot 65535  RVA 0x02AB64C8
    public UnityEngine.Experimental.Rendering.RayTracingMode get_rayTracingMode();
    // 0x06000472  slot 65535  RVA 0x02AB6508
    public void set_rayTracingMode(UnityEngine.Experimental.Rendering.RayTracingMode value);
    // 0x06000473  slot 65535  RVA 0x02AB6558
    public string get_sortingLayerName();
    // 0x06000474  slot 65535  RVA 0x02AB6598
    public void set_sortingLayerName(string value);
    // 0x06000475  slot 65535  RVA 0x02AB65E8
    public int get_sortingLayerID();
    // 0x06000476  slot 65535  RVA 0x02AB6628
    public void set_sortingLayerID(int value);
    // 0x06000477  slot 65535  RVA 0x02AB6678
    public int get_sortingOrder();
    // 0x06000478  slot 65535  RVA 0x02AB66B8
    public void set_sortingOrder(int value);
    // 0x06000479  slot 65535  RVA 0x02AB6708
    internal int get_sortingGroupID();
    // 0x0600047A  slot 65535  RVA 0x02AB6748
    internal void set_sortingGroupID(int value);
    // 0x0600047B  slot 65535  RVA 0x02AB6798
    internal int get_sortingGroupOrder();
    // 0x0600047C  slot 65535  RVA 0x02AB67D8
    internal void set_sortingGroupOrder(int value);
    // 0x0600047D  slot 65535  RVA 0x02AB6828
    public bool get_allowOcclusionWhenDynamic();
    // 0x0600047E  slot 65535  RVA 0x02AB6868
    public void set_allowOcclusionWhenDynamic(bool value);
    // 0x0600047F  slot 65535  RVA 0x02AB68B8
    public bool get_useDynamicReflection();
    // 0x06000480  slot 65535  RVA 0x02AB68F8
    public void set_useDynamicReflection(bool value);
    // 0x06000481  slot 65535  RVA 0x02AB6948
    internal UnityEngine.Transform get_staticBatchRootTransform();
    // 0x06000482  slot 65535  RVA 0x02AB6988
    internal void set_staticBatchRootTransform(UnityEngine.Transform value);
    // 0x06000483  slot 65535  RVA 0x02AB69D8
    internal int get_staticBatchIndex();
    // 0x06000484  slot 65535  RVA 0x02AB6A18
    internal void SetStaticBatchInfo(int firstSubMesh, int subMeshCount);
    // 0x06000485  slot 65535  RVA 0x02AB6A70
    public bool get_isPartOfStaticBatch();
    // 0x06000486  slot 65535  RVA 0x02AB6AB0
    public UnityEngine.Matrix4x4 get_worldToLocalMatrix();
    // 0x06000487  slot 65535  RVA 0x02AB6B78
    public UnityEngine.Matrix4x4 get_localToWorldMatrix();
    // 0x06000488  slot 65535  RVA 0x02AB6C40
    public UnityEngine.GameObject get_lightProbeProxyVolumeOverride();
    // 0x06000489  slot 65535  RVA 0x02AB6C80
    public void set_lightProbeProxyVolumeOverride(UnityEngine.GameObject value);
    // 0x0600048A  slot 65535  RVA 0x02AB6CD0
    public UnityEngine.Transform get_probeAnchor();
    // 0x0600048B  slot 65535  RVA 0x02AB6D10
    public void set_probeAnchor(UnityEngine.Transform value);
    // 0x0600048C  slot 65535  RVA 0x02AB6D60
    private int GetLightmapIndex(UnityEngineInternal.LightmapType lt);
    // 0x0600048D  slot 65535  RVA 0x02AB6DB0
    private void SetLightmapIndex(int index, UnityEngineInternal.LightmapType lt);
    // 0x0600048E  slot 65535  RVA 0x02AB6E08
    private UnityEngine.Vector4 GetLightmapST(UnityEngineInternal.LightmapType lt);
    // 0x0600048F  slot 65535  RVA 0x02AB6ECC
    private void SetLightmapST(UnityEngine.Vector4 st, UnityEngineInternal.LightmapType lt);
    // 0x06000490  slot 65535  RVA 0x02AB6F8C
    public int get_lightmapIndex();
    // 0x06000491  slot 65535  RVA 0x02AB6FD0
    public void set_lightmapIndex(int value);
    // 0x06000492  slot 65535  RVA 0x02AB7024
    public int get_realtimeLightmapIndex();
    // 0x06000493  slot 65535  RVA 0x02AB7068
    public void set_realtimeLightmapIndex(int value);
    // 0x06000494  slot 65535  RVA 0x02AB70BC
    public UnityEngine.Vector4 get_lightmapScaleOffset();
    // 0x06000495  slot 65535  RVA 0x02AB70C4
    public void set_lightmapScaleOffset(UnityEngine.Vector4 value);
    // 0x06000496  slot 65535  RVA 0x02AB70C8
    public UnityEngine.Vector4 get_realtimeLightmapScaleOffset();
    // 0x06000497  slot 65535  RVA 0x02AB70D0
    public void set_realtimeLightmapScaleOffset(UnityEngine.Vector4 value);
    // 0x06000498  slot 65535  RVA 0x02AB70D8
    private int GetMaterialCount();
    // 0x06000499  slot 65535  RVA 0x02AB7118
    private UnityEngine.Material[] GetSharedMaterialArray();
    // 0x0600049A  slot 65535  RVA 0x02AB7158
    public UnityEngine.Material[] get_materials();
    // 0x0600049B  slot 65535  RVA 0x02AB7198
    public void set_materials(UnityEngine.Material[] value);
    // 0x0600049C  slot 65535  RVA 0x02AB71E8
    public UnityEngine.Material get_material();
    // 0x0600049D  slot 65535  RVA 0x02AB7228
    public void set_material(UnityEngine.Material value);
    // 0x0600049E  slot 65535  RVA 0x02AB7278
    public UnityEngine.Material get_sharedMaterial();
    // 0x0600049F  slot 65535  RVA 0x02AB72B8
    public void set_sharedMaterial(UnityEngine.Material value);
    // 0x060004A0  slot 65535  RVA 0x02AB7308
    public UnityEngine.Material[] get_sharedMaterials();
    // 0x060004A1  slot 65535  RVA 0x02AB7348
    public void set_sharedMaterials(UnityEngine.Material[] value);
    // 0x060004A2  slot 65535  RVA 0x02AB7398
    public void GetMaterials(System.Collections.Generic.List<UnityEngine.Material> m);
    // 0x060004A3  slot 65535  RVA 0x02AB74CC
    public void GetSharedMaterials(System.Collections.Generic.List<UnityEngine.Material> m);
    // 0x060004A4  slot 65535  RVA 0x02AB7600
    public void GetClosestReflectionProbes(System.Collections.Generic.List<UnityEngine.Rendering.ReflectionProbeBlendInfo> result);
    // 0x060004A5  slot 65535  RVA 0x02AB7650
    public void .ctor();
    // 0x060004A6  slot 65535  RVA 0x02AB59E0
    private void get_bounds_Injected(UnityEngine.Bounds ret);
    // 0x060004A7  slot 65535  RVA 0x02AB5A88
    private void SetStaticLightmapST_Injected(UnityEngine.Vector4 st);
    // 0x060004A8  slot 65535  RVA 0x02AB6B28
    private void get_worldToLocalMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x060004A9  slot 65535  RVA 0x02AB6BF0
    private void get_localToWorldMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x060004AA  slot 65535  RVA 0x02AB6E74
    private void GetLightmapST_Injected(UnityEngineInternal.LightmapType lt, UnityEngine.Vector4 ret);
    // 0x060004AB  slot 65535  RVA 0x02AB6F34
    private void SetLightmapST_Injected(UnityEngine.Vector4 st, UnityEngineInternal.LightmapType lt);
    // 0x170000F3
    public T castShadows { get; set; }
    // 0x170000F4
    public T motionVectors { get; set; }
    // 0x170000F5
    public T useLightProbes { get; set; }
    // 0x170000F6
    public T bounds { get; set; }
    // 0x170000F7
    public ReturnType enabled { get; set; }
    // 0x170000F8
    public T isVisible { get; set; }
    // 0x170000F9
    public FieldType shadowCastingMode { get; set; }
    // 0x170000FA
    public FieldType receiveShadows { get; set; }
    // 0x170000FB
    public T forceRenderingOff { get; set; }
    // 0x170000FC
    public T lodFadeValue { get; set; }
    // 0x170000FD
    public T motionVectorGenerationMode { get; set; }
    // 0x170000FE
    public T lightProbeUsage { get; set; }
    // 0x170000FF
    public T reflectionProbeUsage { get; set; }
    // 0x17000100
    public T renderLayer { get; set; }
    // 0x17000101
    public T renderingLayerMask { get; set; }
    // 0x17000102
    public T rendererPriority { get; set; }
    // 0x17000103
    public T rayTracingMode { get; set; }
    // 0x17000104
    public T sortingLayerName { get; set; }
    // 0x17000105
    public T sortingLayerID { get; set; }
    // 0x17000106
    public T sortingOrder { get; set; }
    // 0x17000107
    public T sortingGroupID { get; set; }
    // 0x17000108
    public T sortingGroupOrder { get; set; }
    // 0x17000109
    public T allowOcclusionWhenDynamic { get; set; }
    // 0x1700010A
    public T useDynamicReflection { get; set; }
    // 0x1700010B
    public T staticBatchRootTransform { get; set; }
    // 0x1700010C
    public T staticBatchIndex { get; set; }
    // 0x1700010D
    public T isPartOfStaticBatch { get; set; }
    // 0x1700010E
    public T worldToLocalMatrix { get; set; }
    // 0x1700010F
    public T localToWorldMatrix { get; set; }
    // 0x17000110
    public T lightProbeProxyVolumeOverride { get; set; }
    // 0x17000111
    public T probeAnchor { get; set; }
    // 0x17000112
    public T lightmapIndex { get; set; }
    // 0x17000113
    public T realtimeLightmapIndex { get; set; }
    // 0x17000114
    public T lightmapScaleOffset { get; set; }
    // 0x17000115
    public T realtimeLightmapScaleOffset { get; set; }
    // 0x17000116
    public T materials { get; set; }
    // 0x17000117
    public T material { get; set; }
    // 0x17000118
    public T sharedMaterial { get; set; }
    // 0x17000119
    public T sharedMaterials { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000A1
  public sealed class RenderSettings
  {
    // 0x060004AC  slot 65535  RVA 0x02AB1D18
    public static UnityEngine.Rendering.AmbientMode get_ambientMode();
    // 0x060004AD  slot 65535  RVA 0x02AB1D4C
    public static UnityEngine.Color get_ambientSkyColor();
    // 0x060004AE  slot 65535  RVA 0x02AB1DE0
    public static UnityEngine.Color get_ambientEquatorColor();
    // 0x060004AF  slot 65535  RVA 0x02AB1E74
    public static UnityEngine.Color get_ambientGroundColor();
    // 0x060004B0  slot 65535  RVA 0x02AB1F08
    public static UnityEngine.Color get_subtractiveShadowColor();
    // 0x060004B1  slot 65535  RVA 0x02AB1F9C
    public static UnityEngine.Material get_skybox();
    // 0x060004B2  slot 65535  RVA 0x02AB1FD0
    public static void set_skybox(UnityEngine.Material value);
    // 0x060004B3  slot 65535  RVA 0x02AB2010
    public static UnityEngine.Light get_sun();
    // 0x060004B4  slot 65535  RVA 0x02AB2044
    public static UnityEngine.Rendering.SphericalHarmonicsL2 get_ambientProbe();
    // 0x060004B5  slot 65535  RVA 0x02AB20F0
    public static float get_reflectionIntensity();
    // 0x060004B6  slot 65535  RVA 0x02AB1DA0
    private static void get_ambientSkyColor_Injected(UnityEngine.Color ret);
    // 0x060004B7  slot 65535  RVA 0x02AB1E34
    private static void get_ambientEquatorColor_Injected(UnityEngine.Color ret);
    // 0x060004B8  slot 65535  RVA 0x02AB1EC8
    private static void get_ambientGroundColor_Injected(UnityEngine.Color ret);
    // 0x060004B9  slot 65535  RVA 0x02AB1F5C
    private static void get_subtractiveShadowColor_Injected(UnityEngine.Color ret);
    // 0x060004BA  slot 65535  RVA 0x02AB20B0
    private static void get_ambientProbe_Injected(UnityEngine.Rendering.SphericalHarmonicsL2 ret);
    // 0x1700011A
    public T ambientMode { get; set; }
    // 0x1700011B
    public T ambientSkyColor { get; set; }
    // 0x1700011C
    public T ambientEquatorColor { get; set; }
    // 0x1700011D
    public T ambientGroundColor { get; set; }
    // 0x1700011E
    public T subtractiveShadowColor { get; set; }
    // 0x1700011F
    public T skybox { get; set; }
    // 0x17000120
    public T sun { get; set; }
    // 0x17000121
    public T ambientProbe { get; set; }
    // 0x17000122
    public T reflectionIntensity { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000A2
  public sealed class Shader
  {
    // 0x060004BB  slot 65535  RVA 0x03625CB8
    public static UnityEngine.Shader Find(string name);
    // 0x060004BC  slot 65535  RVA 0x03625D30
    public bool get_isSupported();
    // 0x060004BD  slot 65535  RVA 0x03625D70
    public static void set_globalRenderPipeline(string value);
    // 0x060004BE  slot 65535  RVA 0x03625DB0
    public static void EnableKeyword(string keyword);
    // 0x060004BF  slot 65535  RVA 0x03625DF0
    public static void DisableKeyword(string keyword);
    // 0x060004C0  slot 65535  RVA 0x03625E30
    public int get_renderQueue();
    // 0x060004C1  slot 65535  RVA 0x03625E70
    internal static int TagToID(string name);
    // 0x060004C2  slot 65535  RVA 0x03625EB0
    internal static string IDToTag(int name);
    // 0x060004C3  slot 65535  RVA 0x03625EF0
    public static int PropertyToID(string name);
    // 0x060004C4  slot 65535  RVA 0x03625F30
    private static void SetGlobalFloatImpl(int name, float value);
    // 0x060004C5  slot 65535  RVA 0x03625F80
    private static void SetGlobalVectorImpl(int name, UnityEngine.Vector4 value);
    // 0x060004C6  slot 65535  RVA 0x03626028
    private static void SetGlobalMatrixImpl(int name, UnityEngine.Matrix4x4 value);
    // 0x060004C7  slot 65535  RVA 0x036260C8
    private static void SetGlobalTextureImpl(int name, UnityEngine.Texture value);
    // 0x060004C8  slot 65535  RVA 0x03626118
    private static void SetGlobalBufferImpl(int name, UnityEngine.ComputeBuffer value);
    // 0x060004C9  slot 65535  RVA 0x03626168
    private static void SetGlobalConstantBufferImpl(int name, UnityEngine.ComputeBuffer value, int offset, int size);
    // 0x060004CA  slot 65535  RVA 0x036261D0
    private static float GetGlobalFloatImpl(int name);
    // 0x060004CB  slot 65535  RVA 0x03626210
    private static UnityEngine.Vector4 GetGlobalVectorImpl(int name);
    // 0x060004CC  slot 65535  RVA 0x036262BC
    private static UnityEngine.Texture GetGlobalTextureImpl(int name);
    // 0x060004CD  slot 65535  RVA 0x036262FC
    public static void SetGlobalFloat(string name, float value);
    // 0x060004CE  slot 65535  RVA 0x03626378
    public static void SetGlobalFloat(int nameID, float value);
    // 0x060004CF  slot 65535  RVA 0x036263C8
    public static void SetGlobalInt(string name, int value);
    // 0x060004D0  slot 65535  RVA 0x03626450
    public static void SetGlobalInt(int nameID, int value);
    // 0x060004D1  slot 65535  RVA 0x036264A0
    public static void SetGlobalVector(string name, UnityEngine.Vector4 value);
    // 0x060004D2  slot 65535  RVA 0x03626514
    public static void SetGlobalVector(int nameID, UnityEngine.Vector4 value);
    // 0x060004D3  slot 65535  RVA 0x03626518
    public static void SetGlobalMatrix(string name, UnityEngine.Matrix4x4 value);
    // 0x060004D4  slot 65535  RVA 0x036265B0
    public static void SetGlobalTexture(string name, UnityEngine.Texture value);
    // 0x060004D5  slot 65535  RVA 0x0362662C
    public static void SetGlobalBuffer(int nameID, UnityEngine.ComputeBuffer value);
    // 0x060004D6  slot 65535  RVA 0x0362667C
    public static void SetGlobalConstantBuffer(int nameID, UnityEngine.ComputeBuffer value, int offset, int size);
    // 0x060004D7  slot 65535  RVA 0x036266E4
    public static float GetGlobalFloat(string name);
    // 0x060004D8  slot 65535  RVA 0x03626750
    public static float GetGlobalFloat(int nameID);
    // 0x060004D9  slot 65535  RVA 0x03626790
    public static UnityEngine.Vector4 GetGlobalVector(int nameID);
    // 0x060004DA  slot 65535  RVA 0x03626794
    public static UnityEngine.Texture GetGlobalTexture(string name);
    // 0x060004DB  slot 65535  RVA 0x03626800
    private void .ctor();
    // 0x060004DC  slot 65535  RVA 0x03626864
    private static string GetPropertyName(UnityEngine.Shader shader, int propertyIndex);
    // 0x060004DD  slot 65535  RVA 0x036268B4
    private static UnityEngine.Rendering.ShaderPropertyType GetPropertyType(UnityEngine.Shader shader, int propertyIndex);
    // 0x060004DE  slot 65535  RVA 0x03626904
    private static void CheckPropertyIndex(UnityEngine.Shader s, int propertyIndex);
    // 0x060004DF  slot 65535  RVA 0x036269B0
    public int GetPropertyCount();
    // 0x060004E0  slot 65535  RVA 0x036269F0
    public string GetPropertyName(int propertyIndex);
    // 0x060004E1  slot 65535  RVA 0x03626A44
    public UnityEngine.Rendering.ShaderPropertyType GetPropertyType(int propertyIndex);
    // 0x060004E2  slot 65535  RVA 0x03625FD8
    private static void SetGlobalVectorImpl_Injected(int name, UnityEngine.Vector4 value);
    // 0x060004E3  slot 65535  RVA 0x03626078
    private static void SetGlobalMatrixImpl_Injected(int name, UnityEngine.Matrix4x4 value);
    // 0x060004E4  slot 65535  RVA 0x0362626C
    private static void GetGlobalVectorImpl_Injected(int name, UnityEngine.Vector4 ret);
    // 0x17000123
    public T isSupported { get; set; }
    // 0x17000124
    public void globalRenderPipeline { get; set; }
    // 0x17000125
    public T renderQueue { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000A3
  public class Material
  {
    // 0x060004E5  slot 65535  RVA 0x03AA3974
    public static UnityEngine.Material Create(string scriptContents);
    // 0x060004E6  slot 65535  RVA 0x03AA3A54
    private static void CreateWithShader(UnityEngine.Material self, UnityEngine.Shader shader);
    // 0x060004E7  slot 65535  RVA 0x03AA3AA4
    private static void CreateWithMaterial(UnityEngine.Material self, UnityEngine.Material source);
    // 0x060004E8  slot 65535  RVA 0x03AA3AF4
    private static void CreateWithString(UnityEngine.Material self);
    // 0x060004E9  slot 65535  RVA 0x03AA3B34
    public void .ctor(UnityEngine.Shader shader);
    // 0x060004EA  slot 65535  RVA 0x03AA3BD0
    public void .ctor(UnityEngine.Material source);
    // 0x060004EB  slot 65535  RVA 0x03AA39C8
    public void .ctor(string contents);
    // 0x060004EC  slot 65535  RVA 0x03AA3C6C
    internal static UnityEngine.Material GetDefaultMaterial();
    // 0x060004ED  slot 65535  RVA 0x03AA3CA0
    internal static UnityEngine.Material GetDefaultParticleMaterial();
    // 0x060004EE  slot 65535  RVA 0x03AA3CD4
    internal static UnityEngine.Material GetDefaultLineMaterial();
    // 0x060004EF  slot 65535  RVA 0x03AA3D08
    public UnityEngine.Shader get_shader();
    // 0x060004F0  slot 65535  RVA 0x03AA3D48
    public void set_shader(UnityEngine.Shader value);
    // 0x060004F1  slot 65535  RVA 0x03AA3D98
    public UnityEngine.Color get_color();
    // 0x060004F2  slot 65535  RVA 0x03AA3EA8
    public void set_color(UnityEngine.Color value);
    // 0x060004F3  slot 65535  RVA 0x03AA3FC4
    public UnityEngine.Texture get_mainTexture();
    // 0x060004F4  slot 65535  RVA 0x03AA4130
    public void set_mainTexture(UnityEngine.Texture value);
    // 0x060004F5  slot 65535  RVA 0x03AA42B8
    public UnityEngine.Vector2 get_mainTextureOffset();
    // 0x060004F6  slot 65535  RVA 0x03AA43A8
    public void set_mainTextureOffset(UnityEngine.Vector2 value);
    // 0x060004F7  slot 65535  RVA 0x03AA4494
    public UnityEngine.Vector2 get_mainTextureScale();
    // 0x060004F8  slot 65535  RVA 0x03AA4554
    public void set_mainTextureScale(UnityEngine.Vector2 value);
    // 0x060004F9  slot 65535  RVA 0x03AA3E24
    private int GetFirstPropertyNameIdByAttribute(UnityEngine.Rendering.ShaderPropertyFlags attributeFlag);
    // 0x060004FA  slot 65535  RVA 0x03AA4640
    public bool HasProperty(int nameID);
    // 0x060004FB  slot 65535  RVA 0x03AA4690
    public bool HasProperty(string name);
    // 0x060004FC  slot 65535  RVA 0x03AA46EC
    public int get_renderQueue();
    // 0x060004FD  slot 65535  RVA 0x03AA472C
    public void set_renderQueue(int value);
    // 0x060004FE  slot 65535  RVA 0x03AA477C
    internal int get_rawRenderQueue();
    // 0x060004FF  slot 65535  RVA 0x03AA47BC
    public void EnableKeyword(string keyword);
    // 0x06000500  slot 65535  RVA 0x03AA480C
    public void DisableKeyword(string keyword);
    // 0x06000501  slot 65535  RVA 0x03AA485C
    public bool IsKeywordEnabled(string keyword);
    // 0x06000502  slot 65535  RVA 0x03AA48AC
    public UnityEngine.MaterialGlobalIlluminationFlags get_globalIlluminationFlags();
    // 0x06000503  slot 65535  RVA 0x03AA48EC
    public void set_globalIlluminationFlags(UnityEngine.MaterialGlobalIlluminationFlags value);
    // 0x06000504  slot 65535  RVA 0x03AA493C
    public bool get_doubleSidedGI();
    // 0x06000505  slot 65535  RVA 0x03AA497C
    public void set_doubleSidedGI(bool value);
    // 0x06000506  slot 65535  RVA 0x03AA49CC
    public bool get_enableInstancing();
    // 0x06000507  slot 65535  RVA 0x03AA4A0C
    public void set_enableInstancing(bool value);
    // 0x06000508  slot 65535  RVA 0x03AA4A5C
    public int get_passCount();
    // 0x06000509  slot 65535  RVA 0x03AA4A9C
    public void SetShaderPassEnabled(string passName, bool enabled);
    // 0x0600050A  slot 65535  RVA 0x03AA4AF4
    public bool GetShaderPassEnabled(string passName);
    // 0x0600050B  slot 65535  RVA 0x03AA4B44
    public string GetPassName(int pass);
    // 0x0600050C  slot 65535  RVA 0x03AA4B94
    public int FindPass(string passName);
    // 0x0600050D  slot 65535  RVA 0x03AA4BE4
    public void SetOverrideTag(string tag, string val);
    // 0x0600050E  slot 65535  RVA 0x03AA4C3C
    private string GetTagImpl(string tag, bool currentSubShaderOnly, string defaultValue);
    // 0x0600050F  slot 65535  RVA 0x03AA4CA4
    public string GetTag(string tag, bool searchFallbacks, string defaultValue);
    // 0x06000510  slot 65535  RVA 0x03AA4D0C
    public string GetTag(string tag, bool searchFallbacks);
    // 0x06000511  slot 65535  RVA 0x03AA4DA0
    public void Lerp(UnityEngine.Material start, UnityEngine.Material end, float t);
    // 0x06000512  slot 65535  RVA 0x03AA4E08
    public bool SetPass(int pass);
    // 0x06000513  slot 65535  RVA 0x03AA4E58
    public void CopyPropertiesFromMaterial(UnityEngine.Material mat);
    // 0x06000514  slot 65535  RVA 0x03AA4EA8
    private string[] GetShaderKeywords();
    // 0x06000515  slot 65535  RVA 0x03AA4EE8
    private void SetShaderKeywords(string[] names);
    // 0x06000516  slot 65535  RVA 0x03AA4F38
    public string[] get_shaderKeywords();
    // 0x06000517  slot 65535  RVA 0x03AA4F78
    public void set_shaderKeywords(string[] value);
    // 0x06000518  slot 65535  RVA 0x03AA4FC8
    public int ComputeCRC();
    // 0x06000519  slot 65535  RVA 0x03AA5008
    public string[] GetTexturePropertyNames();
    // 0x0600051A  slot 65535  RVA 0x03AA5048
    public int[] GetTexturePropertyNameIDs();
    // 0x0600051B  slot 65535  RVA 0x03AA5088
    private void GetTexturePropertyNamesInternal(object outNames);
    // 0x0600051C  slot 65535  RVA 0x03AA50D8
    private void GetTexturePropertyNameIDsInternal(object outNames);
    // 0x0600051D  slot 65535  RVA 0x03AA5128
    public void GetTexturePropertyNames(System.Collections.Generic.List<string> outNames);
    // 0x0600051E  slot 65535  RVA 0x03AA51C4
    public void GetTexturePropertyNameIDs(System.Collections.Generic.List<int> outNames);
    // 0x0600051F  slot 65535  RVA 0x03AA5260
    private void SetFloatImpl(int name, float value);
    // 0x06000520  slot 65535  RVA 0x03AA52C0
    private void SetColorImpl(int name, UnityEngine.Color value);
    // 0x06000521  slot 65535  RVA 0x03AA5380
    private void SetMatrixImpl(int name, UnityEngine.Matrix4x4 value);
    // 0x06000522  slot 65535  RVA 0x03AA5430
    private void SetTextureImpl(int name, UnityEngine.Texture value);
    // 0x06000523  slot 65535  RVA 0x03AA5488
    private void SetRenderTextureImpl(int name, UnityEngine.RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element);
    // 0x06000524  slot 65535  RVA 0x03AA54F0
    private void SetBufferImpl(int name, UnityEngine.ComputeBuffer value);
    // 0x06000525  slot 65535  RVA 0x03AA5548
    private void SetGraphicsBufferImpl(int name, UnityEngine.GraphicsBuffer value);
    // 0x06000526  slot 65535  RVA 0x03AA55A0
    private void SetConstantBufferImpl(int name, UnityEngine.ComputeBuffer value, int offset, int size);
    // 0x06000527  slot 65535  RVA 0x03AA5610
    private void SetConstantGraphicsBufferImpl(int name, UnityEngine.GraphicsBuffer value, int offset, int size);
    // 0x06000528  slot 65535  RVA 0x03AA5680
    private float GetFloatImpl(int name);
    // 0x06000529  slot 65535  RVA 0x03AA56D0
    private UnityEngine.Color GetColorImpl(int name);
    // 0x0600052A  slot 65535  RVA 0x03AA5794
    private UnityEngine.Matrix4x4 GetMatrixImpl(int name);
    // 0x0600052B  slot 65535  RVA 0x03AA586C
    private UnityEngine.Texture GetTextureImpl(int name);
    // 0x0600052C  slot 65535  RVA 0x03AA58BC
    private void SetFloatArrayImpl(int name, float[] values, int count);
    // 0x0600052D  slot 65535  RVA 0x03AA5924
    private void SetVectorArrayImpl(int name, UnityEngine.Vector4[] values, int count);
    // 0x0600052E  slot 65535  RVA 0x03AA598C
    private void SetColorArrayImpl(int name, UnityEngine.Color[] values, int count);
    // 0x0600052F  slot 65535  RVA 0x03AA59F4
    private void SetMatrixArrayImpl(int name, UnityEngine.Matrix4x4[] values, int count);
    // 0x06000530  slot 65535  RVA 0x03AA5A5C
    private float[] GetFloatArrayImpl(int name);
    // 0x06000531  slot 65535  RVA 0x03AA5AAC
    private UnityEngine.Vector4[] GetVectorArrayImpl(int name);
    // 0x06000532  slot 65535  RVA 0x03AA5AFC
    private UnityEngine.Color[] GetColorArrayImpl(int name);
    // 0x06000533  slot 65535  RVA 0x03AA5B4C
    private UnityEngine.Matrix4x4[] GetMatrixArrayImpl(int name);
    // 0x06000534  slot 65535  RVA 0x03AA5B9C
    private int GetFloatArrayCountImpl(int name);
    // 0x06000535  slot 65535  RVA 0x03AA5BEC
    private int GetVectorArrayCountImpl(int name);
    // 0x06000536  slot 65535  RVA 0x03AA5C3C
    private int GetColorArrayCountImpl(int name);
    // 0x06000537  slot 65535  RVA 0x03AA5C8C
    private int GetMatrixArrayCountImpl(int name);
    // 0x06000538  slot 65535  RVA 0x03AA5CDC
    private void ExtractFloatArrayImpl(int name, float[] val);
    // 0x06000539  slot 65535  RVA 0x03AA5D34
    private void ExtractVectorArrayImpl(int name, UnityEngine.Vector4[] val);
    // 0x0600053A  slot 65535  RVA 0x03AA5D8C
    private void ExtractColorArrayImpl(int name, UnityEngine.Color[] val);
    // 0x0600053B  slot 65535  RVA 0x03AA5DE4
    private void ExtractMatrixArrayImpl(int name, UnityEngine.Matrix4x4[] val);
    // 0x0600053C  slot 65535  RVA 0x03AA5E3C
    private UnityEngine.Vector4 GetTextureScaleAndOffsetImpl(int name);
    // 0x0600053D  slot 65535  RVA 0x03AA5F00
    private void SetTextureOffsetImpl(int name, UnityEngine.Vector2 offset);
    // 0x0600053E  slot 65535  RVA 0x03AA5FB4
    private void SetTextureScaleImpl(int name, UnityEngine.Vector2 scale);
    // 0x0600053F  slot 65535  RVA 0x03AA6068
    private void SetFloatArray(int name, float[] values, int count);
    // 0x06000540  slot 65535  RVA 0x03AA6180
    private void SetVectorArray(int name, UnityEngine.Vector4[] values, int count);
    // 0x06000541  slot 65535  RVA 0x03AA6298
    private void SetColorArray(int name, UnityEngine.Color[] values, int count);
    // 0x06000542  slot 65535  RVA 0x03AA63B0
    private void SetMatrixArray(int name, UnityEngine.Matrix4x4[] values, int count);
    // 0x06000543  slot 65535  RVA 0x03AA64C8
    private void ExtractFloatArray(int name, System.Collections.Generic.List<float> values);
    // 0x06000544  slot 65535  RVA 0x03AA6660
    private void ExtractVectorArray(int name, System.Collections.Generic.List<UnityEngine.Vector4> values);
    // 0x06000545  slot 65535  RVA 0x03AA67F8
    private void ExtractColorArray(int name, System.Collections.Generic.List<UnityEngine.Color> values);
    // 0x06000546  slot 65535  RVA 0x03AA6990
    private void ExtractMatrixArray(int name, System.Collections.Generic.List<UnityEngine.Matrix4x4> values);
    // 0x06000547  slot 65535  RVA 0x03AA6B28
    public void SetFloat(string name, float value);
    // 0x06000548  slot 65535  RVA 0x03AA6B94
    public void SetFloat(int nameID, float value);
    // 0x06000549  slot 65535  RVA 0x03AA6BF4
    public void SetInt(string name, int value);
    // 0x0600054A  slot 65535  RVA 0x03AA6C64
    public void SetInt(int nameID, int value);
    // 0x0600054B  slot 65535  RVA 0x03AA3F64
    public void SetColor(string name, UnityEngine.Color value);
    // 0x0600054C  slot 65535  RVA 0x03AA3F60
    public void SetColor(int nameID, UnityEngine.Color value);
    // 0x0600054D  slot 65535  RVA 0x03AA6CC4
    public void SetVector(string name, UnityEngine.Vector4 value);
    // 0x0600054E  slot 65535  RVA 0x03AA6D30
    public void SetVector(int nameID, UnityEngine.Vector4 value);
    // 0x0600054F  slot 65535  RVA 0x03AA6D60
    public void SetMatrix(string name, UnityEngine.Matrix4x4 value);
    // 0x06000550  slot 65535  RVA 0x03AA6DE0
    public void SetMatrix(int nameID, UnityEngine.Matrix4x4 value);
    // 0x06000551  slot 65535  RVA 0x03AA4254
    public void SetTexture(string name, UnityEngine.Texture value);
    // 0x06000552  slot 65535  RVA 0x03AA41FC
    public void SetTexture(int nameID, UnityEngine.Texture value);
    // 0x06000553  slot 65535  RVA 0x03AA6E50
    public void SetTexture(string name, UnityEngine.RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element);
    // 0x06000554  slot 65535  RVA 0x03AA6EC4
    public void SetTexture(int nameID, UnityEngine.RenderTexture value, UnityEngine.Rendering.RenderTextureSubElement element);
    // 0x06000555  slot 65535  RVA 0x03AA6F2C
    public void SetBuffer(string name, UnityEngine.ComputeBuffer value);
    // 0x06000556  slot 65535  RVA 0x03AA6F90
    public void SetBuffer(int nameID, UnityEngine.ComputeBuffer value);
    // 0x06000557  slot 65535  RVA 0x03AA6FE8
    public void SetBuffer(string name, UnityEngine.GraphicsBuffer value);
    // 0x06000558  slot 65535  RVA 0x03AA704C
    public void SetBuffer(int nameID, UnityEngine.GraphicsBuffer value);
    // 0x06000559  slot 65535  RVA 0x03AA70A4
    public void SetConstantBuffer(string name, UnityEngine.ComputeBuffer value, int offset, int size);
    // 0x0600055A  slot 65535  RVA 0x03AA7120
    public void SetConstantBuffer(int nameID, UnityEngine.ComputeBuffer value, int offset, int size);
    // 0x0600055B  slot 65535  RVA 0x03AA7190
    public void SetConstantBuffer(string name, UnityEngine.GraphicsBuffer value, int offset, int size);
    // 0x0600055C  slot 65535  RVA 0x03AA720C
    public void SetConstantBuffer(int nameID, UnityEngine.GraphicsBuffer value, int offset, int size);
    // 0x0600055D  slot 65535  RVA 0x03AA727C
    public void SetFloatArray(string name, System.Collections.Generic.List<float> values);
    // 0x0600055E  slot 65535  RVA 0x03AA7310
    public void SetFloatArray(int nameID, System.Collections.Generic.List<float> values);
    // 0x0600055F  slot 65535  RVA 0x03AA7394
    public void SetFloatArray(string name, float[] values);
    // 0x06000560  slot 65535  RVA 0x03AA73D8
    public void SetFloatArray(int nameID, float[] values);
    // 0x06000561  slot 65535  RVA 0x03AA73F0
    public void SetColorArray(string name, System.Collections.Generic.List<UnityEngine.Color> values);
    // 0x06000562  slot 65535  RVA 0x03AA7484
    public void SetColorArray(int nameID, System.Collections.Generic.List<UnityEngine.Color> values);
    // 0x06000563  slot 65535  RVA 0x03AA7508
    public void SetColorArray(string name, UnityEngine.Color[] values);
    // 0x06000564  slot 65535  RVA 0x03AA754C
    public void SetColorArray(int nameID, UnityEngine.Color[] values);
    // 0x06000565  slot 65535  RVA 0x03AA7564
    public void SetVectorArray(string name, System.Collections.Generic.List<UnityEngine.Vector4> values);
    // 0x06000566  slot 65535  RVA 0x03AA75F8
    public void SetVectorArray(int nameID, System.Collections.Generic.List<UnityEngine.Vector4> values);
    // 0x06000567  slot 65535  RVA 0x03AA767C
    public void SetVectorArray(string name, UnityEngine.Vector4[] values);
    // 0x06000568  slot 65535  RVA 0x03AA76C0
    public void SetVectorArray(int nameID, UnityEngine.Vector4[] values);
    // 0x06000569  slot 65535  RVA 0x03AA76D8
    public void SetMatrixArray(string name, System.Collections.Generic.List<UnityEngine.Matrix4x4> values);
    // 0x0600056A  slot 65535  RVA 0x03AA776C
    public void SetMatrixArray(int nameID, System.Collections.Generic.List<UnityEngine.Matrix4x4> values);
    // 0x0600056B  slot 65535  RVA 0x03AA77F0
    public void SetMatrixArray(string name, UnityEngine.Matrix4x4[] values);
    // 0x0600056C  slot 65535  RVA 0x03AA7834
    public void SetMatrixArray(int nameID, UnityEngine.Matrix4x4[] values);
    // 0x0600056D  slot 65535  RVA 0x03AA784C
    public float GetFloat(string name);
    // 0x0600056E  slot 65535  RVA 0x03AA78A8
    public float GetFloat(int nameID);
    // 0x0600056F  slot 65535  RVA 0x03AA78F8
    public int GetInt(string name);
    // 0x06000570  slot 65535  RVA 0x03AA7974
    public int GetInt(int nameID);
    // 0x06000571  slot 65535  RVA 0x03AA3E78
    public UnityEngine.Color GetColor(string name);
    // 0x06000572  slot 65535  RVA 0x03AA3E74
    public UnityEngine.Color GetColor(int nameID);
    // 0x06000573  slot 65535  RVA 0x03AA79E4
    public UnityEngine.Vector4 GetVector(string name);
    // 0x06000574  slot 65535  RVA 0x03AA7A1C
    public UnityEngine.Vector4 GetVector(int nameID);
    // 0x06000575  slot 65535  RVA 0x03AA7A34
    public UnityEngine.Matrix4x4 GetMatrix(string name);
    // 0x06000576  slot 65535  RVA 0x03AA7ADC
    public UnityEngine.Matrix4x4 GetMatrix(int nameID);
    // 0x06000577  slot 65535  RVA 0x03AA40D4
    public UnityEngine.Texture GetTexture(string name);
    // 0x06000578  slot 65535  RVA 0x03AA4084
    public UnityEngine.Texture GetTexture(int nameID);
    // 0x06000579  slot 65535  RVA 0x03AA7B74
    public float[] GetFloatArray(string name);
    // 0x0600057A  slot 65535  RVA 0x03AA7BA4
    public float[] GetFloatArray(int nameID);
    // 0x0600057B  slot 65535  RVA 0x03AA7C38
    public UnityEngine.Color[] GetColorArray(string name);
    // 0x0600057C  slot 65535  RVA 0x03AA7C68
    public UnityEngine.Color[] GetColorArray(int nameID);
    // 0x0600057D  slot 65535  RVA 0x03AA7CFC
    public UnityEngine.Vector4[] GetVectorArray(string name);
    // 0x0600057E  slot 65535  RVA 0x03AA7D2C
    public UnityEngine.Vector4[] GetVectorArray(int nameID);
    // 0x0600057F  slot 65535  RVA 0x03AA7DC0
    public UnityEngine.Matrix4x4[] GetMatrixArray(string name);
    // 0x06000580  slot 65535  RVA 0x03AA7DF0
    public UnityEngine.Matrix4x4[] GetMatrixArray(int nameID);
    // 0x06000581  slot 65535  RVA 0x03AA7E84
    public void GetFloatArray(string name, System.Collections.Generic.List<float> values);
    // 0x06000582  slot 65535  RVA 0x03AA7EBC
    public void GetFloatArray(int nameID, System.Collections.Generic.List<float> values);
    // 0x06000583  slot 65535  RVA 0x03AA7EC0
    public void GetColorArray(string name, System.Collections.Generic.List<UnityEngine.Color> values);
    // 0x06000584  slot 65535  RVA 0x03AA7EF8
    public void GetColorArray(int nameID, System.Collections.Generic.List<UnityEngine.Color> values);
    // 0x06000585  slot 65535  RVA 0x03AA7EFC
    public void GetVectorArray(string name, System.Collections.Generic.List<UnityEngine.Vector4> values);
    // 0x06000586  slot 65535  RVA 0x03AA7F34
    public void GetVectorArray(int nameID, System.Collections.Generic.List<UnityEngine.Vector4> values);
    // 0x06000587  slot 65535  RVA 0x03AA7F38
    public void GetMatrixArray(string name, System.Collections.Generic.List<UnityEngine.Matrix4x4> values);
    // 0x06000588  slot 65535  RVA 0x03AA7F70
    public void GetMatrixArray(int nameID, System.Collections.Generic.List<UnityEngine.Matrix4x4> values);
    // 0x06000589  slot 65535  RVA 0x03AA444C
    public void SetTextureOffset(string name, UnityEngine.Vector2 value);
    // 0x0600058A  slot 65535  RVA 0x03AA4448
    public void SetTextureOffset(int nameID, UnityEngine.Vector2 value);
    // 0x0600058B  slot 65535  RVA 0x03AA45F8
    public void SetTextureScale(string name, UnityEngine.Vector2 value);
    // 0x0600058C  slot 65535  RVA 0x03AA45F4
    public void SetTextureScale(int nameID, UnityEngine.Vector2 value);
    // 0x0600058D  slot 65535  RVA 0x03AA436C
    public UnityEngine.Vector2 GetTextureOffset(string name);
    // 0x0600058E  slot 65535  RVA 0x03AA4350
    public UnityEngine.Vector2 GetTextureOffset(int nameID);
    // 0x0600058F  slot 65535  RVA 0x03AA4524
    public UnityEngine.Vector2 GetTextureScale(string name);
    // 0x06000590  slot 65535  RVA 0x03AA4520
    public UnityEngine.Vector2 GetTextureScale(int nameID);
    // 0x06000591  slot 65535  RVA 0x03AA5328
    private void SetColorImpl_Injected(int name, UnityEngine.Color value);
    // 0x06000592  slot 65535  RVA 0x03AA53D8
    private void SetMatrixImpl_Injected(int name, UnityEngine.Matrix4x4 value);
    // 0x06000593  slot 65535  RVA 0x03AA573C
    private void GetColorImpl_Injected(int name, UnityEngine.Color ret);
    // 0x06000594  slot 65535  RVA 0x03AA5814
    private void GetMatrixImpl_Injected(int name, UnityEngine.Matrix4x4 ret);
    // 0x06000595  slot 65535  RVA 0x03AA5EA8
    private void GetTextureScaleAndOffsetImpl_Injected(int name, UnityEngine.Vector4 ret);
    // 0x06000596  slot 65535  RVA 0x03AA5F5C
    private void SetTextureOffsetImpl_Injected(int name, UnityEngine.Vector2 offset);
    // 0x06000597  slot 65535  RVA 0x03AA6010
    private void SetTextureScaleImpl_Injected(int name, UnityEngine.Vector2 scale);
    // 0x17000126
    public T shader { get; set; }
    // 0x17000127
    public TProcessor color { get; set; }
    // 0x17000128
    public FieldType mainTexture { get; set; }
    // 0x17000129
    public ReturnType mainTextureOffset { get; set; }
    // 0x1700012A
    public FieldType mainTextureScale { get; set; }
    // 0x1700012B
    public ReturnType renderQueue { get; set; }
    // 0x1700012C
    public ReturnType rawRenderQueue { get; set; }
    // 0x1700012D
    public FieldType globalIlluminationFlags { get; set; }
    // 0x1700012E
    public FieldType doubleSidedGI { get; set; }
    // 0x1700012F
    public U enableInstancing { get; set; }
    // 0x17000130
    public T passCount { get; set; }
    // 0x17000131
    public T shaderKeywords { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000A4
  public sealed class GraphicsBuffer
  {
    // 0x040001DC
    System.IntPtr m_Ptr;
    // 0x06000598  slot 4  RVA 0x03A9C218
    public virtual sealed void Dispose();
    // 0x06000599  slot 65535  RVA 0x03A9C288
    private void Dispose(bool disposing);
    // 0x0600059A  slot 65535  RVA 0x03A9C368
    private static void DestroyBuffer(UnityEngine.GraphicsBuffer buf);
  }
}

namespace UnityEngine
{
  // token 0x020000A5
  public sealed class Flare
  {
    // 0x0600059B  slot 65535  RVA 0x03A97F94
    public void .ctor();
    // 0x0600059C  slot 65535  RVA 0x03A98020
    private static void Internal_Create(UnityEngine.Flare self);
  }
}

namespace UnityEngine
{
  // token 0x020000A6
  public sealed struct LightBakingOutput
  {
    // 0x040001DD
    int probeOcclusionLightIndex;
    // 0x040001DE
    int occlusionMaskChannel;
    // 0x040001DF
    UnityEngine.LightmapBakeType lightmapBakeType;
    // 0x040001E0
    UnityEngine.MixedLightingMode mixedLightingMode;
    // 0x040001E1
    bool isBaked;
  }
}

namespace UnityEngine
{
  // token 0x020000A7
  public sealed enum LightShadowCasterMode
  {
    // 0x040001E2
    int value__;
    // 0x040001E3
    UnityEngine.LightShadowCasterMode Default;
    // 0x040001E4
    UnityEngine.LightShadowCasterMode NonLightmappedOnly;
    // 0x040001E5
    UnityEngine.LightShadowCasterMode Everything;
  }
}

namespace UnityEngine
{
  // token 0x020000A8
  public sealed class Light : UnityEngine.Behaviour
  {
    // 0x040001E6
    int m_BakedIndex;
    // 0x0600059D  slot 65535  RVA 0x03A9EBC4
    public UnityEngine.LightType get_type();
    // 0x0600059E  slot 65535  RVA 0x03A9EC04
    public void set_type(UnityEngine.LightType value);
    // 0x0600059F  slot 65535  RVA 0x03A9EC54
    public UnityEngine.LightShape get_shape();
    // 0x060005A0  slot 65535  RVA 0x03A9EC94
    public void set_shape(UnityEngine.LightShape value);
    // 0x060005A1  slot 65535  RVA 0x03A9ECE4
    public float get_spotAngle();
    // 0x060005A2  slot 65535  RVA 0x03A9ED24
    public void set_spotAngle(float value);
    // 0x060005A3  slot 65535  RVA 0x03A9ED74
    public float get_innerSpotAngle();
    // 0x060005A4  slot 65535  RVA 0x03A9EDB4
    public void set_innerSpotAngle(float value);
    // 0x060005A5  slot 65535  RVA 0x03A9EE04
    public UnityEngine.Color get_color();
    // 0x060005A6  slot 65535  RVA 0x03A9EEB0
    public void set_color(UnityEngine.Color value);
    // 0x060005A7  slot 65535  RVA 0x03A9EF58
    public float get_colorTemperature();
    // 0x060005A8  slot 65535  RVA 0x03A9EF98
    public void set_colorTemperature(float value);
    // 0x060005A9  slot 65535  RVA 0x03A9EFE8
    public bool get_useColorTemperature();
    // 0x060005AA  slot 65535  RVA 0x03A9F028
    public void set_useColorTemperature(bool value);
    // 0x060005AB  slot 65535  RVA 0x03A9F078
    public float get_intensity();
    // 0x060005AC  slot 65535  RVA 0x03A9F0B8
    public void set_intensity(float value);
    // 0x060005AD  slot 65535  RVA 0x03A9F108
    public float get_bounceIntensity();
    // 0x060005AE  slot 65535  RVA 0x03A9F148
    public void set_bounceIntensity(float value);
    // 0x060005AF  slot 65535  RVA 0x03A9F198
    public bool get_useBoundingSphereOverride();
    // 0x060005B0  slot 65535  RVA 0x03A9F1D8
    public void set_useBoundingSphereOverride(bool value);
    // 0x060005B1  slot 65535  RVA 0x03A9F228
    public UnityEngine.Vector4 get_boundingSphereOverride();
    // 0x060005B2  slot 65535  RVA 0x03A9F2D4
    public void set_boundingSphereOverride(UnityEngine.Vector4 value);
    // 0x060005B3  slot 65535  RVA 0x03A9F37C
    public bool get_useViewFrustumForShadowCasterCull();
    // 0x060005B4  slot 65535  RVA 0x03A9F3BC
    public void set_useViewFrustumForShadowCasterCull(bool value);
    // 0x060005B5  slot 65535  RVA 0x03A9F40C
    public int get_shadowCustomResolution();
    // 0x060005B6  slot 65535  RVA 0x03A9F44C
    public void set_shadowCustomResolution(int value);
    // 0x060005B7  slot 65535  RVA 0x03A9F49C
    public float get_shadowBias();
    // 0x060005B8  slot 65535  RVA 0x03A9F4DC
    public void set_shadowBias(float value);
    // 0x060005B9  slot 65535  RVA 0x03A9F52C
    public float get_shadowNormalBias();
    // 0x060005BA  slot 65535  RVA 0x03A9F56C
    public void set_shadowNormalBias(float value);
    // 0x060005BB  slot 65535  RVA 0x03A9F5BC
    public float get_shadowNearPlane();
    // 0x060005BC  slot 65535  RVA 0x03A9F5FC
    public void set_shadowNearPlane(float value);
    // 0x060005BD  slot 65535  RVA 0x03A9F64C
    public bool get_useShadowMatrixOverride();
    // 0x060005BE  slot 65535  RVA 0x03A9F68C
    public void set_useShadowMatrixOverride(bool value);
    // 0x060005BF  slot 65535  RVA 0x03A9F6DC
    public UnityEngine.Matrix4x4 get_shadowMatrixOverride();
    // 0x060005C0  slot 65535  RVA 0x03A9F7A4
    public void set_shadowMatrixOverride(UnityEngine.Matrix4x4 value);
    // 0x060005C1  slot 65535  RVA 0x03A9F844
    public float get_range();
    // 0x060005C2  slot 65535  RVA 0x03A9F884
    public void set_range(float value);
    // 0x060005C3  slot 65535  RVA 0x03A9F8D4
    public UnityEngine.Flare get_flare();
    // 0x060005C4  slot 65535  RVA 0x03A9F914
    public void set_flare(UnityEngine.Flare value);
    // 0x060005C5  slot 65535  RVA 0x03A9F964
    public UnityEngine.LightBakingOutput get_bakingOutput();
    // 0x060005C6  slot 65535  RVA 0x03A9FA28
    public void set_bakingOutput(UnityEngine.LightBakingOutput value);
    // 0x060005C7  slot 65535  RVA 0x03A9FAC8
    public int get_cullingMask();
    // 0x060005C8  slot 65535  RVA 0x03A9FB08
    public void set_cullingMask(int value);
    // 0x060005C9  slot 65535  RVA 0x03A9FB58
    public int get_renderingLayerMask();
    // 0x060005CA  slot 65535  RVA 0x03A9FB98
    public void set_renderingLayerMask(int value);
    // 0x060005CB  slot 65535  RVA 0x03A9FBE8
    public UnityEngine.LightShadowCasterMode get_lightShadowCasterMode();
    // 0x060005CC  slot 65535  RVA 0x03A9FC28
    public void set_lightShadowCasterMode(UnityEngine.LightShadowCasterMode value);
    // 0x060005CD  slot 65535  RVA 0x03A9FC78
    public void Reset();
    // 0x060005CE  slot 65535  RVA 0x03A9FCB8
    public UnityEngine.LightShadows get_shadows();
    // 0x060005CF  slot 65535  RVA 0x03A9FCF8
    public void set_shadows(UnityEngine.LightShadows value);
    // 0x060005D0  slot 65535  RVA 0x03A9FD48
    public float get_shadowStrength();
    // 0x060005D1  slot 65535  RVA 0x03A9FD88
    public void set_shadowStrength(float value);
    // 0x060005D2  slot 65535  RVA 0x03A9FDD8
    public UnityEngine.Rendering.LightShadowResolution get_shadowResolution();
    // 0x060005D3  slot 65535  RVA 0x03A9FE18
    public void set_shadowResolution(UnityEngine.Rendering.LightShadowResolution value);
    // 0x060005D4  slot 65535  RVA 0x03A9FE68
    public float get_shadowSoftness();
    // 0x060005D5  slot 65535  RVA 0x03A9FE70
    public void set_shadowSoftness(float value);
    // 0x060005D6  slot 65535  RVA 0x03A9FE74
    public float get_shadowSoftnessFade();
    // 0x060005D7  slot 65535  RVA 0x03A9FE7C
    public void set_shadowSoftnessFade(float value);
    // 0x060005D8  slot 65535  RVA 0x03A9FE80
    public float[] get_layerShadowCullDistances();
    // 0x060005D9  slot 65535  RVA 0x03A9FEC0
    public void set_layerShadowCullDistances(float[] value);
    // 0x060005DA  slot 65535  RVA 0x03A9FF10
    public float get_cookieSize();
    // 0x060005DB  slot 65535  RVA 0x03A9FF50
    public void set_cookieSize(float value);
    // 0x060005DC  slot 65535  RVA 0x03A9FFA0
    public UnityEngine.Texture get_cookie();
    // 0x060005DD  slot 65535  RVA 0x03A9FFE0
    public void set_cookie(UnityEngine.Texture value);
    // 0x060005DE  slot 65535  RVA 0x03AA0030
    public UnityEngine.LightRenderMode get_renderMode();
    // 0x060005DF  slot 65535  RVA 0x03AA0070
    public void set_renderMode(UnityEngine.LightRenderMode value);
    // 0x060005E0  slot 65535  RVA 0x03AA00C0
    public int get_bakedIndex();
    // 0x060005E1  slot 65535  RVA 0x03AA00C8
    public void set_bakedIndex(int value);
    // 0x060005E2  slot 65535  RVA 0x03AA00D0
    public void AddCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer);
    // 0x060005E3  slot 65535  RVA 0x03AA012C
    public void AddCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask);
    // 0x060005E4  slot 65535  RVA 0x03AA0194
    public void AddCommandBufferAsync(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x060005E5  slot 65535  RVA 0x03AA0200
    public void AddCommandBufferAsync(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x060005E6  slot 65535  RVA 0x03AA0270
    public void RemoveCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer);
    // 0x060005E7  slot 65535  RVA 0x03AA02C8
    public void RemoveCommandBuffers(UnityEngine.Rendering.LightEvent evt);
    // 0x060005E8  slot 65535  RVA 0x03AA0318
    public void RemoveAllCommandBuffers();
    // 0x060005E9  slot 65535  RVA 0x03AA0358
    public UnityEngine.Rendering.CommandBuffer[] GetCommandBuffers(UnityEngine.Rendering.LightEvent evt);
    // 0x060005EA  slot 65535  RVA 0x03AA03A8
    public int get_commandBufferCount();
    // 0x060005EB  slot 65535  RVA 0x03AA03E8
    public static int get_pixelLightCount();
    // 0x060005EC  slot 65535  RVA 0x03AA03F0
    public static void set_pixelLightCount(int value);
    // 0x060005ED  slot 65535  RVA 0x03AA03F8
    public static UnityEngine.Light[] GetLights(UnityEngine.LightType type, int layer);
    // 0x060005EE  slot 65535  RVA 0x03AA0448
    public float get_shadowConstantBias();
    // 0x060005EF  slot 65535  RVA 0x03AA0450
    public void set_shadowConstantBias(float value);
    // 0x060005F0  slot 65535  RVA 0x03AA0454
    public float get_shadowObjectSizeBias();
    // 0x060005F1  slot 65535  RVA 0x03AA045C
    public void set_shadowObjectSizeBias(float value);
    // 0x060005F2  slot 65535  RVA 0x03AA0460
    public bool get_attenuate();
    // 0x060005F3  slot 65535  RVA 0x03AA0468
    public void set_attenuate(bool value);
    // 0x060005F4  slot 65535  RVA 0x03AA046C
    public void .ctor();
    // 0x060005F5  slot 65535  RVA 0x03A9EE60
    private void get_color_Injected(UnityEngine.Color ret);
    // 0x060005F6  slot 65535  RVA 0x03A9EF08
    private void set_color_Injected(UnityEngine.Color value);
    // 0x060005F7  slot 65535  RVA 0x03A9F284
    private void get_boundingSphereOverride_Injected(UnityEngine.Vector4 ret);
    // 0x060005F8  slot 65535  RVA 0x03A9F32C
    private void set_boundingSphereOverride_Injected(UnityEngine.Vector4 value);
    // 0x060005F9  slot 65535  RVA 0x03A9F754
    private void get_shadowMatrixOverride_Injected(UnityEngine.Matrix4x4 ret);
    // 0x060005FA  slot 65535  RVA 0x03A9F7F4
    private void set_shadowMatrixOverride_Injected(UnityEngine.Matrix4x4 value);
    // 0x060005FB  slot 65535  RVA 0x03A9F9D8
    private void get_bakingOutput_Injected(UnityEngine.LightBakingOutput ret);
    // 0x060005FC  slot 65535  RVA 0x03A9FA78
    private void set_bakingOutput_Injected(UnityEngine.LightBakingOutput value);
    // 0x17000132
    public T type { get; set; }
    // 0x17000133
    public T shape { get; set; }
    // 0x17000134
    public T spotAngle { get; set; }
    // 0x17000135
    public T innerSpotAngle { get; set; }
    // 0x17000136
    public T color { get; set; }
    // 0x17000137
    public T colorTemperature { get; set; }
    // 0x17000138
    public TProcessor useColorTemperature { get; set; }
    // 0x17000139
    public FieldType intensity { get; set; }
    // 0x1700013A
    public ReturnType bounceIntensity { get; set; }
    // 0x1700013B
    public FieldType useBoundingSphereOverride { get; set; }
    // 0x1700013C
    public FieldType boundingSphereOverride { get; set; }
    // 0x1700013D
    public ReturnType useViewFrustumForShadowCasterCull { get; set; }
    // 0x1700013E
    public ReturnType shadowCustomResolution { get; set; }
    // 0x1700013F
    public T shadowBias { get; set; }
    // 0x17000140
    public FieldType shadowNormalBias { get; set; }
    // 0x17000141
    public FieldType shadowNearPlane { get; set; }
    // 0x17000142
    public T useShadowMatrixOverride { get; set; }
    // 0x17000143
    public T shadowMatrixOverride { get; set; }
    // 0x17000144
    public T range { get; set; }
    // 0x17000145
    public T flare { get; set; }
    // 0x17000146
    public T bakingOutput { get; set; }
    // 0x17000147
    public T cullingMask { get; set; }
    // 0x17000148
    public T renderingLayerMask { get; set; }
    // 0x17000149
    public T lightShadowCasterMode { get; set; }
    // 0x1700014A
    public T shadows { get; set; }
    // 0x1700014B
    public T shadowStrength { get; set; }
    // 0x1700014C
    public T shadowResolution { get; set; }
    // 0x1700014D
    public T shadowSoftness { get; set; }
    // 0x1700014E
    public T shadowSoftnessFade { get; set; }
    // 0x1700014F
    public T layerShadowCullDistances { get; set; }
    // 0x17000150
    public T cookieSize { get; set; }
    // 0x17000151
    public T cookie { get; set; }
    // 0x17000152
    public T renderMode { get; set; }
    // 0x17000153
    public T bakedIndex { get; set; }
    // 0x17000154
    public T commandBufferCount { get; set; }
    // 0x17000155
    public T pixelLightCount { get; set; }
    // 0x17000156
    public T shadowConstantBias { get; set; }
    // 0x17000157
    public T shadowObjectSizeBias { get; set; }
    // 0x17000158
    public T attenuate { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000A9
  public sealed class Skybox : UnityEngine.Behaviour
  {
    // 0x060005FD  slot 65535  RVA 0x03627A4C
    public UnityEngine.Material get_material();
    // 0x060005FE  slot 65535  RVA 0x03627A8C
    public void set_material(UnityEngine.Material value);
    // 0x17000159
    public T material { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000AA
  public sealed class MeshFilter : UnityEngine.Component
  {
    // 0x060005FF  slot 65535  RVA 0x02A9F158
    private void DontStripMeshFilter();
    // 0x06000600  slot 65535  RVA 0x02A9F15C
    public UnityEngine.Mesh get_sharedMesh();
    // 0x06000601  slot 65535  RVA 0x02A9F19C
    public void set_sharedMesh(UnityEngine.Mesh value);
    // 0x06000602  slot 65535  RVA 0x02A9F1EC
    public UnityEngine.Mesh get_mesh();
    // 0x06000603  slot 65535  RVA 0x02A9F22C
    public void set_mesh(UnityEngine.Mesh value);
    // 0x1700015A
    public T sharedMesh { get; set; }
    // 0x1700015B
    public T mesh { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000AB
  public sealed enum RenderingPath
  {
    // 0x040001E7
    int value__;
    // 0x040001E8
    UnityEngine.RenderingPath UsePlayerSettings;
    // 0x040001E9
    UnityEngine.RenderingPath VertexLit;
    // 0x040001EA
    UnityEngine.RenderingPath Forward;
    // 0x040001EB
    UnityEngine.RenderingPath DeferredLighting;
    // 0x040001EC
    UnityEngine.RenderingPath DeferredShading;
  }
}

namespace UnityEngine
{
  // token 0x020000AC
  public sealed enum TransparencySortMode
  {
    // 0x040001ED
    int value__;
    // 0x040001EE
    UnityEngine.TransparencySortMode Default;
    // 0x040001EF
    UnityEngine.TransparencySortMode Perspective;
    // 0x040001F0
    UnityEngine.TransparencySortMode Orthographic;
    // 0x040001F1
    UnityEngine.TransparencySortMode CustomAxis;
  }
}

namespace UnityEngine
{
  // token 0x020000AD
  public sealed enum StereoTargetEyeMask
  {
    // 0x040001F2
    int value__;
    // 0x040001F3
    UnityEngine.StereoTargetEyeMask None;
    // 0x040001F4
    UnityEngine.StereoTargetEyeMask Left;
    // 0x040001F5
    UnityEngine.StereoTargetEyeMask Right;
    // 0x040001F6
    UnityEngine.StereoTargetEyeMask Both;
  }
}

namespace UnityEngine
{
  // token 0x020000AE
  public sealed enum CameraType
  {
    // 0x040001F7
    int value__;
    // 0x040001F8
    UnityEngine.CameraType Game;
    // 0x040001F9
    UnityEngine.CameraType SceneView;
    // 0x040001FA
    UnityEngine.CameraType Preview;
    // 0x040001FB
    UnityEngine.CameraType VR;
    // 0x040001FC
    UnityEngine.CameraType Reflection;
  }
}

namespace UnityEngine
{
  // token 0x020000AF
  public sealed enum ComputeBufferType
  {
    // 0x040001FD
    int value__;
    // 0x040001FE
    UnityEngine.ComputeBufferType Default;
    // 0x040001FF
    UnityEngine.ComputeBufferType Raw;
    // 0x04000200
    UnityEngine.ComputeBufferType Append;
    // 0x04000201
    UnityEngine.ComputeBufferType Counter;
    // 0x04000202
    UnityEngine.ComputeBufferType Constant;
    // 0x04000203
    UnityEngine.ComputeBufferType Structured;
    // 0x04000204
    UnityEngine.ComputeBufferType DrawIndirect;
    // 0x04000205
    UnityEngine.ComputeBufferType IndirectArguments;
    // 0x04000206
    UnityEngine.ComputeBufferType GPUMemory;
  }
}

namespace UnityEngine
{
  // token 0x020000B0
  public sealed enum LightType
  {
    // 0x04000207
    int value__;
    // 0x04000208
    UnityEngine.LightType Spot;
    // 0x04000209
    UnityEngine.LightType Directional;
    // 0x0400020A
    UnityEngine.LightType Point;
    // 0x0400020B
    UnityEngine.LightType Area;
    // 0x0400020C
    UnityEngine.LightType Rectangle;
    // 0x0400020D
    UnityEngine.LightType Disc;
  }
}

namespace UnityEngine
{
  // token 0x020000B1
  public sealed enum LightShape
  {
    // 0x0400020E
    int value__;
    // 0x0400020F
    UnityEngine.LightShape Cone;
    // 0x04000210
    UnityEngine.LightShape Pyramid;
    // 0x04000211
    UnityEngine.LightShape Box;
  }
}

namespace UnityEngine
{
  // token 0x020000B2
  public sealed enum LightRenderMode
  {
    // 0x04000212
    int value__;
    // 0x04000213
    UnityEngine.LightRenderMode Auto;
    // 0x04000214
    UnityEngine.LightRenderMode ForcePixel;
    // 0x04000215
    UnityEngine.LightRenderMode ForceVertex;
  }
}

namespace UnityEngine
{
  // token 0x020000B3
  public sealed enum LightShadows
  {
    // 0x04000216
    int value__;
    // 0x04000217
    UnityEngine.LightShadows None;
    // 0x04000218
    UnityEngine.LightShadows Hard;
    // 0x04000219
    UnityEngine.LightShadows Soft;
  }
}

namespace UnityEngine
{
  // token 0x020000B4
  public sealed enum LightmapBakeType
  {
    // 0x0400021A
    int value__;
    // 0x0400021B
    UnityEngine.LightmapBakeType Realtime;
    // 0x0400021C
    UnityEngine.LightmapBakeType Baked;
    // 0x0400021D
    UnityEngine.LightmapBakeType Mixed;
  }
}

namespace UnityEngine
{
  // token 0x020000B5
  public sealed enum MixedLightingMode
  {
    // 0x0400021E
    int value__;
    // 0x0400021F
    UnityEngine.MixedLightingMode IndirectOnly;
    // 0x04000220
    UnityEngine.MixedLightingMode Shadowmask;
    // 0x04000221
    UnityEngine.MixedLightingMode Subtractive;
  }
}

namespace UnityEngine
{
  // token 0x020000B6
  public sealed enum CameraClearFlags
  {
    // 0x04000222
    int value__;
    // 0x04000223
    UnityEngine.CameraClearFlags Skybox;
    // 0x04000224
    UnityEngine.CameraClearFlags Color;
    // 0x04000225
    UnityEngine.CameraClearFlags SolidColor;
    // 0x04000226
    UnityEngine.CameraClearFlags Depth;
    // 0x04000227
    UnityEngine.CameraClearFlags Nothing;
  }
}

namespace UnityEngine
{
  // token 0x020000B7
  public sealed enum DepthTextureMode
  {
    // 0x04000228
    int value__;
    // 0x04000229
    UnityEngine.DepthTextureMode None;
    // 0x0400022A
    UnityEngine.DepthTextureMode Depth;
    // 0x0400022B
    UnityEngine.DepthTextureMode DepthNormals;
    // 0x0400022C
    UnityEngine.DepthTextureMode MotionVectors;
  }
}

namespace UnityEngine
{
  // token 0x020000B8
  public sealed enum MeshTopology
  {
    // 0x0400022D
    int value__;
    // 0x0400022E
    UnityEngine.MeshTopology Triangles;
    // 0x0400022F
    UnityEngine.MeshTopology Quads;
    // 0x04000230
    UnityEngine.MeshTopology Lines;
    // 0x04000231
    UnityEngine.MeshTopology LineStrip;
    // 0x04000232
    UnityEngine.MeshTopology Points;
  }
}

namespace UnityEngine
{
  // token 0x020000B9
  public sealed enum ColorSpace
  {
    // 0x04000233
    int value__;
    // 0x04000234
    UnityEngine.ColorSpace Uninitialized;
    // 0x04000235
    UnityEngine.ColorSpace Gamma;
    // 0x04000236
    UnityEngine.ColorSpace Linear;
  }
}

namespace UnityEngine
{
  // token 0x020000BA
  public sealed enum FilterMode
  {
    // 0x04000237
    int value__;
    // 0x04000238
    UnityEngine.FilterMode Point;
    // 0x04000239
    UnityEngine.FilterMode Bilinear;
    // 0x0400023A
    UnityEngine.FilterMode Trilinear;
  }
}

namespace UnityEngine
{
  // token 0x020000BB
  public sealed enum TextureWrapMode
  {
    // 0x0400023B
    int value__;
    // 0x0400023C
    UnityEngine.TextureWrapMode Repeat;
    // 0x0400023D
    UnityEngine.TextureWrapMode Clamp;
    // 0x0400023E
    UnityEngine.TextureWrapMode Mirror;
    // 0x0400023F
    UnityEngine.TextureWrapMode MirrorOnce;
  }
}

namespace UnityEngine
{
  // token 0x020000BC
  public sealed enum TextureFormat
  {
    // 0x04000240
    int value__;
    // 0x04000241
    UnityEngine.TextureFormat Alpha8;
    // 0x04000242
    UnityEngine.TextureFormat ARGB4444;
    // 0x04000243
    UnityEngine.TextureFormat RGB24;
    // 0x04000244
    UnityEngine.TextureFormat RGBA32;
    // 0x04000245
    UnityEngine.TextureFormat ARGB32;
    // 0x04000246
    UnityEngine.TextureFormat RGB565;
    // 0x04000247
    UnityEngine.TextureFormat R16;
    // 0x04000248
    UnityEngine.TextureFormat DXT1;
    // 0x04000249
    UnityEngine.TextureFormat DXT5;
    // 0x0400024A
    UnityEngine.TextureFormat RGBA4444;
    // 0x0400024B
    UnityEngine.TextureFormat BGRA32;
    // 0x0400024C
    UnityEngine.TextureFormat RHalf;
    // 0x0400024D
    UnityEngine.TextureFormat RGHalf;
    // 0x0400024E
    UnityEngine.TextureFormat RGBAHalf;
    // 0x0400024F
    UnityEngine.TextureFormat RFloat;
    // 0x04000250
    UnityEngine.TextureFormat RGFloat;
    // 0x04000251
    UnityEngine.TextureFormat RGBAFloat;
    // 0x04000252
    UnityEngine.TextureFormat YUY2;
    // 0x04000253
    UnityEngine.TextureFormat RGB9e5Float;
    // 0x04000254
    UnityEngine.TextureFormat BC4;
    // 0x04000255
    UnityEngine.TextureFormat BC5;
    // 0x04000256
    UnityEngine.TextureFormat BC6H;
    // 0x04000257
    UnityEngine.TextureFormat BC7;
    // 0x04000258
    UnityEngine.TextureFormat DXT1Crunched;
    // 0x04000259
    UnityEngine.TextureFormat DXT5Crunched;
    // 0x0400025A
    UnityEngine.TextureFormat PVRTC_RGB2;
    // 0x0400025B
    UnityEngine.TextureFormat PVRTC_RGBA2;
    // 0x0400025C
    UnityEngine.TextureFormat PVRTC_RGB4;
    // 0x0400025D
    UnityEngine.TextureFormat PVRTC_RGBA4;
    // 0x0400025E
    UnityEngine.TextureFormat ETC_RGB4;
    // 0x0400025F
    UnityEngine.TextureFormat EAC_R;
    // 0x04000260
    UnityEngine.TextureFormat EAC_R_SIGNED;
    // 0x04000261
    UnityEngine.TextureFormat EAC_RG;
    // 0x04000262
    UnityEngine.TextureFormat EAC_RG_SIGNED;
    // 0x04000263
    UnityEngine.TextureFormat ETC2_RGB;
    // 0x04000264
    UnityEngine.TextureFormat ETC2_RGBA1;
    // 0x04000265
    UnityEngine.TextureFormat ETC2_RGBA8;
    // 0x04000266
    UnityEngine.TextureFormat ASTC_4x4;
    // 0x04000267
    UnityEngine.TextureFormat ASTC_5x5;
    // 0x04000268
    UnityEngine.TextureFormat ASTC_6x6;
    // 0x04000269
    UnityEngine.TextureFormat ASTC_8x8;
    // 0x0400026A
    UnityEngine.TextureFormat ASTC_10x10;
    // 0x0400026B
    UnityEngine.TextureFormat ASTC_12x12;
    // 0x0400026C
    UnityEngine.TextureFormat ETC_RGB4_3DS;
    // 0x0400026D
    UnityEngine.TextureFormat ETC_RGBA8_3DS;
    // 0x0400026E
    UnityEngine.TextureFormat RG16;
    // 0x0400026F
    UnityEngine.TextureFormat R8;
    // 0x04000270
    UnityEngine.TextureFormat ETC_RGB4Crunched;
    // 0x04000271
    UnityEngine.TextureFormat ETC2_RGBA8Crunched;
    // 0x04000272
    UnityEngine.TextureFormat ASTC_HDR_4x4;
    // 0x04000273
    UnityEngine.TextureFormat ASTC_HDR_5x5;
    // 0x04000274
    UnityEngine.TextureFormat ASTC_HDR_6x6;
    // 0x04000275
    UnityEngine.TextureFormat ASTC_HDR_8x8;
    // 0x04000276
    UnityEngine.TextureFormat ASTC_HDR_10x10;
    // 0x04000277
    UnityEngine.TextureFormat ASTC_HDR_12x12;
    // 0x04000278
    UnityEngine.TextureFormat RG32;
    // 0x04000279
    UnityEngine.TextureFormat RGB48;
    // 0x0400027A
    UnityEngine.TextureFormat RGBA64;
    // 0x0400027B
    UnityEngine.TextureFormat ASTC_RGB_4x4;
    // 0x0400027C
    UnityEngine.TextureFormat ASTC_RGB_5x5;
    // 0x0400027D
    UnityEngine.TextureFormat ASTC_RGB_6x6;
    // 0x0400027E
    UnityEngine.TextureFormat ASTC_RGB_8x8;
    // 0x0400027F
    UnityEngine.TextureFormat ASTC_RGB_10x10;
    // 0x04000280
    UnityEngine.TextureFormat ASTC_RGB_12x12;
    // 0x04000281
    UnityEngine.TextureFormat ASTC_RGBA_4x4;
    // 0x04000282
    UnityEngine.TextureFormat ASTC_RGBA_5x5;
    // 0x04000283
    UnityEngine.TextureFormat ASTC_RGBA_6x6;
    // 0x04000284
    UnityEngine.TextureFormat ASTC_RGBA_8x8;
    // 0x04000285
    UnityEngine.TextureFormat ASTC_RGBA_10x10;
    // 0x04000286
    UnityEngine.TextureFormat ASTC_RGBA_12x12;
  }
}

namespace UnityEngine
{
  // token 0x020000BD
  public sealed enum CubemapFace
  {
    // 0x04000287
    int value__;
    // 0x04000288
    UnityEngine.CubemapFace Unknown;
    // 0x04000289
    UnityEngine.CubemapFace PositiveX;
    // 0x0400028A
    UnityEngine.CubemapFace NegativeX;
    // 0x0400028B
    UnityEngine.CubemapFace PositiveY;
    // 0x0400028C
    UnityEngine.CubemapFace NegativeY;
    // 0x0400028D
    UnityEngine.CubemapFace PositiveZ;
    // 0x0400028E
    UnityEngine.CubemapFace NegativeZ;
  }
}

namespace UnityEngine
{
  // token 0x020000BE
  public sealed enum RenderTextureFormat
  {
    // 0x0400028F
    int value__;
    // 0x04000290
    UnityEngine.RenderTextureFormat ARGB32;
    // 0x04000291
    UnityEngine.RenderTextureFormat Depth;
    // 0x04000292
    UnityEngine.RenderTextureFormat ARGBHalf;
    // 0x04000293
    UnityEngine.RenderTextureFormat Shadowmap;
    // 0x04000294
    UnityEngine.RenderTextureFormat RGB565;
    // 0x04000295
    UnityEngine.RenderTextureFormat ARGB4444;
    // 0x04000296
    UnityEngine.RenderTextureFormat ARGB1555;
    // 0x04000297
    UnityEngine.RenderTextureFormat Default;
    // 0x04000298
    UnityEngine.RenderTextureFormat ARGB2101010;
    // 0x04000299
    UnityEngine.RenderTextureFormat DefaultHDR;
    // 0x0400029A
    UnityEngine.RenderTextureFormat ARGB64;
    // 0x0400029B
    UnityEngine.RenderTextureFormat ARGBFloat;
    // 0x0400029C
    UnityEngine.RenderTextureFormat RGFloat;
    // 0x0400029D
    UnityEngine.RenderTextureFormat RGHalf;
    // 0x0400029E
    UnityEngine.RenderTextureFormat RFloat;
    // 0x0400029F
    UnityEngine.RenderTextureFormat RHalf;
    // 0x040002A0
    UnityEngine.RenderTextureFormat R8;
    // 0x040002A1
    UnityEngine.RenderTextureFormat ARGBInt;
    // 0x040002A2
    UnityEngine.RenderTextureFormat RGInt;
    // 0x040002A3
    UnityEngine.RenderTextureFormat RInt;
    // 0x040002A4
    UnityEngine.RenderTextureFormat BGRA32;
    // 0x040002A5
    UnityEngine.RenderTextureFormat RGB111110Float;
    // 0x040002A6
    UnityEngine.RenderTextureFormat RG32;
    // 0x040002A7
    UnityEngine.RenderTextureFormat RGBAUShort;
    // 0x040002A8
    UnityEngine.RenderTextureFormat RG16;
    // 0x040002A9
    UnityEngine.RenderTextureFormat BGRA10101010_XR;
    // 0x040002AA
    UnityEngine.RenderTextureFormat BGR101010_XR;
    // 0x040002AB
    UnityEngine.RenderTextureFormat R16;
  }
}

namespace UnityEngine
{
  // token 0x020000BF
  public sealed enum VRTextureUsage
  {
    // 0x040002AC
    int value__;
    // 0x040002AD
    UnityEngine.VRTextureUsage None;
    // 0x040002AE
    UnityEngine.VRTextureUsage OneEye;
    // 0x040002AF
    UnityEngine.VRTextureUsage TwoEyes;
    // 0x040002B0
    UnityEngine.VRTextureUsage DeviceSpecific;
  }
}

namespace UnityEngine
{
  // token 0x020000C0
  public sealed enum RenderTextureCreationFlags
  {
    // 0x040002B1
    int value__;
    // 0x040002B2
    UnityEngine.RenderTextureCreationFlags MipMap;
    // 0x040002B3
    UnityEngine.RenderTextureCreationFlags AutoGenerateMips;
    // 0x040002B4
    UnityEngine.RenderTextureCreationFlags SRGB;
    // 0x040002B5
    UnityEngine.RenderTextureCreationFlags EyeTexture;
    // 0x040002B6
    UnityEngine.RenderTextureCreationFlags EnableRandomWrite;
    // 0x040002B7
    UnityEngine.RenderTextureCreationFlags CreatedFromScript;
    // 0x040002B8
    UnityEngine.RenderTextureCreationFlags AllowVerticalFlip;
    // 0x040002B9
    UnityEngine.RenderTextureCreationFlags NoResolvedColorSurface;
    // 0x040002BA
    UnityEngine.RenderTextureCreationFlags DynamicallyScalable;
    // 0x040002BB
    UnityEngine.RenderTextureCreationFlags BindMS;
  }
}

namespace UnityEngine
{
  // token 0x020000C1
  public sealed enum RenderTextureReadWrite
  {
    // 0x040002BC
    int value__;
    // 0x040002BD
    UnityEngine.RenderTextureReadWrite Default;
    // 0x040002BE
    UnityEngine.RenderTextureReadWrite Linear;
    // 0x040002BF
    UnityEngine.RenderTextureReadWrite sRGB;
  }
}

namespace UnityEngine
{
  // token 0x020000C2
  public sealed enum RenderTextureMemoryless
  {
    // 0x040002C0
    int value__;
    // 0x040002C1
    UnityEngine.RenderTextureMemoryless None;
    // 0x040002C2
    UnityEngine.RenderTextureMemoryless Color;
    // 0x040002C3
    UnityEngine.RenderTextureMemoryless Depth;
    // 0x040002C4
    UnityEngine.RenderTextureMemoryless MSAA;
  }
}

namespace UnityEngine
{
  // token 0x020000C3
  public sealed enum LightmapsMode
  {
    // 0x040002C5
    int value__;
    // 0x040002C6
    UnityEngine.LightmapsMode NonDirectional;
    // 0x040002C7
    UnityEngine.LightmapsMode CombinedDirectional;
  }
}

namespace UnityEngine
{
  // token 0x020000C4
  public sealed enum MaterialGlobalIlluminationFlags
  {
    // 0x040002C8
    int value__;
    // 0x040002C9
    UnityEngine.MaterialGlobalIlluminationFlags None;
    // 0x040002CA
    UnityEngine.MaterialGlobalIlluminationFlags RealtimeEmissive;
    // 0x040002CB
    UnityEngine.MaterialGlobalIlluminationFlags BakedEmissive;
    // 0x040002CC
    UnityEngine.MaterialGlobalIlluminationFlags EmissiveIsBlack;
    // 0x040002CD
    UnityEngine.MaterialGlobalIlluminationFlags AnyEmissive;
  }
}

namespace UnityEngine
{
  // token 0x020000C5
  public sealed enum MotionVectorGenerationMode
  {
    // 0x040002CE
    int value__;
    // 0x040002CF
    UnityEngine.MotionVectorGenerationMode Camera;
    // 0x040002D0
    UnityEngine.MotionVectorGenerationMode Object;
    // 0x040002D1
    UnityEngine.MotionVectorGenerationMode ForceNoMotion;
  }
}

namespace UnityEngine
{
  // token 0x020000C6
  public class SkinnedMeshRenderer : UnityEngine.Renderer
  {
    // 0x06000604  slot 65535  RVA 0x036275C8
    public bool get_updateWhenOffscreen();
    // 0x06000605  slot 65535  RVA 0x03627608
    public void set_updateWhenOffscreen(bool value);
    // 0x06000606  slot 65535  RVA 0x03627658
    public UnityEngine.Transform get_rootBone();
    // 0x06000607  slot 65535  RVA 0x03627698
    public void set_rootBone(UnityEngine.Transform value);
    // 0x06000608  slot 65535  RVA 0x036276E8
    public UnityEngine.Transform[] get_bones();
    // 0x06000609  slot 65535  RVA 0x03627728
    public void set_bones(UnityEngine.Transform[] value);
    // 0x0600060A  slot 65535  RVA 0x03627778
    public UnityEngine.Mesh get_sharedMesh();
    // 0x0600060B  slot 65535  RVA 0x036277B8
    public void set_sharedMesh(UnityEngine.Mesh value);
    // 0x0600060C  slot 65535  RVA 0x03627808
    private UnityEngine.Bounds GetLocalAABB();
    // 0x0600060D  slot 65535  RVA 0x036278C4
    private void SetLocalAABB(UnityEngine.Bounds b);
    // 0x0600060E  slot 65535  RVA 0x03627964
    public UnityEngine.Bounds get_localBounds();
    // 0x0600060F  slot 65535  RVA 0x036279E4
    public void set_localBounds(UnityEngine.Bounds value);
    // 0x06000610  slot 65535  RVA 0x03627A44
    public void .ctor();
    // 0x06000611  slot 65535  RVA 0x03627874
    private void GetLocalAABB_Injected(UnityEngine.Bounds ret);
    // 0x06000612  slot 65535  RVA 0x03627914
    private void SetLocalAABB_Injected(UnityEngine.Bounds b);
    // 0x1700015C
    public T updateWhenOffscreen { get; set; }
    // 0x1700015D
    public T rootBone { get; set; }
    // 0x1700015E
    public T bones { get; set; }
    // 0x1700015F
    public T sharedMesh { get; set; }
    // 0x17000160
    public T localBounds { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000C7
  public class MeshRenderer : UnityEngine.Renderer
  {
    // 0x06000613  slot 65535  RVA 0x02A9F27C
    private void DontStripMeshRenderer();
    // 0x06000614  slot 65535  RVA 0x02A9F280
    public void set_additionalVertexStreams(UnityEngine.Mesh value);
    // 0x17000161
    public void additionalVertexStreams { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000C8
  public sealed class OccluderMeshRenderer : UnityEngine.Component
  {
  }
}

namespace UnityEngine
{
  // token 0x020000C9
  public sealed struct LOD
  {
    // 0x040002D2
    float screenRelativeTransitionHeight;
    // 0x040002D3
    float screenDistance;
    // 0x040002D4
    float fadeTransitionWidth;
    // 0x040002D5
    UnityEngine.Renderer[] renderers;
  }
}

namespace UnityEngine
{
  // token 0x020000CA
  public class LODGroup : UnityEngine.Component
  {
    // 0x06000615  slot 65535  RVA 0x03A9E7F4
    public void set_enabled(bool value);
    // 0x06000616  slot 65535  RVA 0x03A9E844
    public UnityEngine.LOD[] GetLODs();
    // 0x17000162
    public void enabled { get; set; }
  }
}

  // token 0x020000CC
  public sealed struct MeshData
  {
    // 0x040002D6
    System.IntPtr m_Ptr;
  }

namespace UnityEngine
{
  // token 0x020000CB
  public sealed class Mesh
  {
    // 0x06000617  slot 65535  RVA 0x03AAC4C8
    private static void Internal_Create(UnityEngine.Mesh mono);
    // 0x06000618  slot 65535  RVA 0x03AAC508
    public void .ctor();
    // 0x06000619  slot 65535  RVA 0x03AAC594
    public UnityEngine.Rendering.IndexFormat get_indexFormat();
    // 0x0600061A  slot 65535  RVA 0x03AAC5D4
    public void set_indexFormat(UnityEngine.Rendering.IndexFormat value);
    // 0x0600061B  slot 65535  RVA 0x03AAC624
    private uint GetIndexStartImpl(int submesh);
    // 0x0600061C  slot 65535  RVA 0x03AAC674
    private uint GetIndexCountImpl(int submesh);
    // 0x0600061D  slot 65535  RVA 0x03AAC6C4
    private uint GetTrianglesCountImpl(int submesh);
    // 0x0600061E  slot 65535  RVA 0x03AAC714
    private uint GetBaseVertexImpl(int submesh);
    // 0x0600061F  slot 65535  RVA 0x03AAC764
    private int[] GetTrianglesImpl(int submesh, bool applyBaseVertex);
    // 0x06000620  slot 65535  RVA 0x03AAC7BC
    private int[] GetIndicesImpl(int submesh, bool applyBaseVertex);
    // 0x06000621  slot 65535  RVA 0x03AAC814
    private void SetIndicesImpl(int submesh, UnityEngine.MeshTopology topology, UnityEngine.Rendering.IndexFormat indicesFormat, System.Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex);
    // 0x06000622  slot 65535  RVA 0x03AAC8B4
    private void GetTrianglesNonAllocImpl(int[] values, int submesh, bool applyBaseVertex);
    // 0x06000623  slot 65535  RVA 0x03AAC91C
    private void PrintErrorCantAccessChannel(UnityEngine.Rendering.VertexAttribute ch);
    // 0x06000624  slot 65535  RVA 0x03AAC96C
    public bool HasVertexAttribute(UnityEngine.Rendering.VertexAttribute attr);
    // 0x06000625  slot 65535  RVA 0x03AAC9BC
    private void SetArrayForChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, System.Array values, int arraySize, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000626  slot 65535  RVA 0x03AACA5C
    private void SetNativeArrayForChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, System.IntPtr values, int arraySize, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000627  slot 65535  RVA 0x03AACAFC
    private System.Array GetAllocArrayFromChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim);
    // 0x06000628  slot 65535  RVA 0x03AACB64
    private void GetArrayFromChannelImpl(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, System.Array values);
    // 0x06000629  slot 65535  RVA 0x03AACBD4
    public int get_blendShapeCount();
    // 0x0600062A  slot 65535  RVA 0x03AACC14
    public void ClearBlendShapes();
    // 0x0600062B  slot 65535  RVA 0x03AACC54
    public string GetBlendShapeName(int shapeIndex);
    // 0x0600062C  slot 65535  RVA 0x03AACCA4
    public int GetBlendShapeFrameCount(int shapeIndex);
    // 0x0600062D  slot 65535  RVA 0x03AACCF4
    public float GetBlendShapeFrameWeight(int shapeIndex, int frameIndex);
    // 0x0600062E  slot 65535  RVA 0x03AACD4C
    public void GetBlendShapeFrameVertices(int shapeIndex, int frameIndex, UnityEngine.Vector3[] deltaVertices, UnityEngine.Vector3[] deltaNormals, UnityEngine.Vector3[] deltaTangents);
    // 0x0600062F  slot 65535  RVA 0x03AACDCC
    public void AddBlendShapeFrame(string shapeName, float frameWeight, UnityEngine.Vector3[] deltaVertices, UnityEngine.Vector3[] deltaNormals, UnityEngine.Vector3[] deltaTangents);
    // 0x06000630  slot 65535  RVA 0x03AACE4C
    private bool HasBoneWeights();
    // 0x06000631  slot 65535  RVA 0x03AACE8C
    private UnityEngine.BoneWeight[] GetBoneWeightsImpl();
    // 0x06000632  slot 65535  RVA 0x03AACECC
    private void SetBoneWeightsImpl(UnityEngine.BoneWeight[] weights);
    // 0x06000633  slot 65535  RVA 0x03AACF1C
    public void SetBoneWeights(Unity.Collections.NativeArray<byte> bonesPerVertex, Unity.Collections.NativeArray<UnityEngine.BoneWeight1> weights);
    // 0x06000634  slot 65535  RVA 0x03AAD000
    private void InternalSetBoneWeights(System.IntPtr bonesPerVertex, int bonesPerVertexSize, System.IntPtr weights, int weightsSize);
    // 0x06000635  slot 65535  RVA 0x03AAD070
    public Unity.Collections.NativeArray<UnityEngine.BoneWeight1> GetAllBoneWeights();
    // 0x06000636  slot 65535  RVA 0x03AAD1A8
    public Unity.Collections.NativeArray<byte> GetBonesPerVertex();
    // 0x06000637  slot 65535  RVA 0x03AAD168
    private int GetAllBoneWeightsArraySize();
    // 0x06000638  slot 65535  RVA 0x03AAD128
    private System.IntPtr GetAllBoneWeightsArray();
    // 0x06000639  slot 65535  RVA 0x03AAD2D0
    private System.IntPtr GetBonesPerVertexArray();
    // 0x0600063A  slot 65535  RVA 0x03AAD310
    public UnityEngine.Matrix4x4[] get_bindposes();
    // 0x0600063B  slot 65535  RVA 0x03AAD350
    public void set_bindposes(UnityEngine.Matrix4x4[] value);
    // 0x0600063C  slot 65535  RVA 0x03AAD3A0
    public bool get_isReadable();
    // 0x0600063D  slot 65535  RVA 0x03AAD3E0
    internal bool get_canAccess();
    // 0x0600063E  slot 65535  RVA 0x03AAD290
    public int get_vertexCount();
    // 0x0600063F  slot 65535  RVA 0x03AAD420
    public int get_subMeshCount();
    // 0x06000640  slot 65535  RVA 0x03AAD460
    public void set_subMeshCount(int value);
    // 0x06000641  slot 65535  RVA 0x03AAD4B0
    public UnityEngine.Bounds get_bounds();
    // 0x06000642  slot 65535  RVA 0x03AAD56C
    public void set_bounds(UnityEngine.Bounds value);
    // 0x06000643  slot 65535  RVA 0x03AAD60C
    private void ClearImpl(bool keepVertexLayout);
    // 0x06000644  slot 65535  RVA 0x03AAD65C
    private void RecalculateBoundsImpl(UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000645  slot 65535  RVA 0x03AAD6AC
    private void RecalculateNormalsImpl(UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000646  slot 65535  RVA 0x03AAD6FC
    private void RecalculateTangentsImpl(UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000647  slot 65535  RVA 0x03AAD74C
    private void MarkDynamicImpl();
    // 0x06000648  slot 65535  RVA 0x03AAD78C
    private void UploadMeshDataImpl(bool markNoLongerReadable);
    // 0x06000649  slot 65535  RVA 0x03AAD7DC
    private void CombineMeshesImpl(UnityEngine.CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData);
    // 0x0600064A  slot 65535  RVA 0x03AAD84C
    internal static UnityEngine.Rendering.VertexAttribute GetUVChannel(int uvIndex);
    // 0x0600064B  slot 65535  RVA 0x03AAD8C4
    internal static int DefaultDimensionForChannel(UnityEngine.Rendering.VertexAttribute channel);
    // 0x0600064C  slot 65535  no body
    private T[] GetAllocArrayFromChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim);
    // 0x0600064D  slot 65535  no body
    private T[] GetAllocArrayFromChannel(UnityEngine.Rendering.VertexAttribute channel);
    // 0x0600064E  slot 65535  RVA 0x03AAD964
    private void SetSizedArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, System.Array values, int valuesArrayLength, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x0600064F  slot 65535  RVA 0x03AADC08
    private void SetSizedNativeArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, System.IntPtr values, int valuesArrayLength, int valuesStart, int valuesCount, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000650  slot 65535  no body
    private void SetArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, T[] values, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000651  slot 65535  no body
    private void SetArrayForChannel(UnityEngine.Rendering.VertexAttribute channel, T[] values, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000652  slot 65535  no body
    private void SetListForChannel(UnityEngine.Rendering.VertexAttribute channel, UnityEngine.Rendering.VertexAttributeFormat format, int dim, System.Collections.Generic.List<T> values, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000653  slot 65535  no body
    private void SetListForChannel(UnityEngine.Rendering.VertexAttribute channel, System.Collections.Generic.List<T> values, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000654  slot 65535  no body
    private void GetListForChannel(System.Collections.Generic.List<T> buffer, int capacity, UnityEngine.Rendering.VertexAttribute channel, int dim);
    // 0x06000655  slot 65535  no body
    private void GetListForChannel(System.Collections.Generic.List<T> buffer, int capacity, UnityEngine.Rendering.VertexAttribute channel, int dim, UnityEngine.Rendering.VertexAttributeFormat channelType);
    // 0x06000656  slot 65535  RVA 0x03AADEA4
    public UnityEngine.Vector3[] get_vertices();
    // 0x06000657  slot 65535  RVA 0x03AADEF4
    public void set_vertices(UnityEngine.Vector3[] value);
    // 0x06000658  slot 65535  RVA 0x03AADF58
    public UnityEngine.Vector3[] get_normals();
    // 0x06000659  slot 65535  RVA 0x03AADFA8
    public void set_normals(UnityEngine.Vector3[] value);
    // 0x0600065A  slot 65535  RVA 0x03AAE00C
    public UnityEngine.Vector4[] get_tangents();
    // 0x0600065B  slot 65535  RVA 0x03AAE05C
    public void set_tangents(UnityEngine.Vector4[] value);
    // 0x0600065C  slot 65535  RVA 0x03AAE0C0
    public UnityEngine.Vector2[] get_uv();
    // 0x0600065D  slot 65535  RVA 0x03AAE110
    public void set_uv(UnityEngine.Vector2[] value);
    // 0x0600065E  slot 65535  RVA 0x03AAE174
    public UnityEngine.Vector2[] get_uv2();
    // 0x0600065F  slot 65535  RVA 0x03AAE1C4
    public void set_uv2(UnityEngine.Vector2[] value);
    // 0x06000660  slot 65535  RVA 0x03AAE228
    public UnityEngine.Vector2[] get_uv3();
    // 0x06000661  slot 65535  RVA 0x03AAE278
    public void set_uv3(UnityEngine.Vector2[] value);
    // 0x06000662  slot 65535  RVA 0x03AAE2DC
    public UnityEngine.Vector2[] get_uv4();
    // 0x06000663  slot 65535  RVA 0x03AAE32C
    public void set_uv4(UnityEngine.Vector2[] value);
    // 0x06000664  slot 65535  RVA 0x03AAE390
    public UnityEngine.Vector2[] get_uv5();
    // 0x06000665  slot 65535  RVA 0x03AAE3E0
    public void set_uv5(UnityEngine.Vector2[] value);
    // 0x06000666  slot 65535  RVA 0x03AAE444
    public UnityEngine.Vector2[] get_uv6();
    // 0x06000667  slot 65535  RVA 0x03AAE494
    public void set_uv6(UnityEngine.Vector2[] value);
    // 0x06000668  slot 65535  RVA 0x03AAE4F8
    public UnityEngine.Vector2[] get_uv7();
    // 0x06000669  slot 65535  RVA 0x03AAE548
    public void set_uv7(UnityEngine.Vector2[] value);
    // 0x0600066A  slot 65535  RVA 0x03AAE5AC
    public UnityEngine.Vector2[] get_uv8();
    // 0x0600066B  slot 65535  RVA 0x03AAE5FC
    public void set_uv8(UnityEngine.Vector2[] value);
    // 0x0600066C  slot 65535  RVA 0x03AAE660
    public UnityEngine.Color[] get_colors();
    // 0x0600066D  slot 65535  RVA 0x03AAE6B0
    public void set_colors(UnityEngine.Color[] value);
    // 0x0600066E  slot 65535  RVA 0x03AAE714
    public UnityEngine.Color32[] get_colors32();
    // 0x0600066F  slot 65535  RVA 0x03AAE76C
    public void set_colors32(UnityEngine.Color32[] value);
    // 0x06000670  slot 65535  RVA 0x03AAE7D8
    public void GetVertices(System.Collections.Generic.List<UnityEngine.Vector3> vertices);
    // 0x06000671  slot 65535  RVA 0x03AAE8C8
    public void SetVertices(System.Collections.Generic.List<UnityEngine.Vector3> inVertices);
    // 0x06000672  slot 65535  RVA 0x03AAE938
    public void SetVertices(System.Collections.Generic.List<UnityEngine.Vector3> inVertices, int start, int length);
    // 0x06000673  slot 65535  RVA 0x03AAE940
    public void SetVertices(System.Collections.Generic.List<UnityEngine.Vector3> inVertices, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000674  slot 65535  no body
    public void SetVertices(Unity.Collections.NativeArray<T> inVertices, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000675  slot 65535  RVA 0x03AAE9C0
    public void SetNormals(System.Collections.Generic.List<UnityEngine.Vector3> inNormals);
    // 0x06000676  slot 65535  RVA 0x03AAEA30
    public void SetNormals(System.Collections.Generic.List<UnityEngine.Vector3> inNormals, int start, int length);
    // 0x06000677  slot 65535  RVA 0x03AAEA38
    public void SetNormals(System.Collections.Generic.List<UnityEngine.Vector3> inNormals, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000678  slot 65535  no body
    public void SetNormals(Unity.Collections.NativeArray<T> inNormals, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000679  slot 65535  RVA 0x03AAEAB8
    public void SetTangents(System.Collections.Generic.List<UnityEngine.Vector4> inTangents);
    // 0x0600067A  slot 65535  RVA 0x03AAEB28
    public void SetTangents(System.Collections.Generic.List<UnityEngine.Vector4> inTangents, int start, int length);
    // 0x0600067B  slot 65535  RVA 0x03AAEB30
    public void SetTangents(System.Collections.Generic.List<UnityEngine.Vector4> inTangents, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x0600067C  slot 65535  no body
    public void SetTangents(Unity.Collections.NativeArray<T> inTangents, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x0600067D  slot 65535  RVA 0x03AAEBB0
    public void SetColors(System.Collections.Generic.List<UnityEngine.Color> inColors);
    // 0x0600067E  slot 65535  RVA 0x03AAEC20
    public void SetColors(System.Collections.Generic.List<UnityEngine.Color> inColors, int start, int length);
    // 0x0600067F  slot 65535  RVA 0x03AAEC28
    public void SetColors(System.Collections.Generic.List<UnityEngine.Color> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000680  slot 65535  RVA 0x03AAECA8
    public void SetColors(UnityEngine.Color[] inColors);
    // 0x06000681  slot 65535  RVA 0x03AAED1C
    public void SetColors(UnityEngine.Color[] inColors, int start, int length);
    // 0x06000682  slot 65535  RVA 0x03AAED88
    public void SetColors(UnityEngine.Color[] inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000683  slot 65535  RVA 0x03AAEE00
    public void SetColors(System.Collections.Generic.List<UnityEngine.Color32> inColors);
    // 0x06000684  slot 65535  RVA 0x03AAEE70
    public void SetColors(System.Collections.Generic.List<UnityEngine.Color32> inColors, int start, int length);
    // 0x06000685  slot 65535  RVA 0x03AAEE78
    public void SetColors(System.Collections.Generic.List<UnityEngine.Color32> inColors, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000686  slot 65535  no body
    private void SetUvsImpl(int uvIndex, int dim, System.Collections.Generic.List<T> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000687  slot 65535  RVA 0x03AAEF10
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector2> uvs);
    // 0x06000688  slot 65535  RVA 0x03AAEF90
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector3> uvs);
    // 0x06000689  slot 65535  RVA 0x03AAF010
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector4> uvs);
    // 0x0600068A  slot 65535  RVA 0x03AAEF88
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector2> uvs, int start, int length);
    // 0x0600068B  slot 65535  RVA 0x03AAF090
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector2> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x0600068C  slot 65535  RVA 0x03AAF008
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector3> uvs, int start, int length);
    // 0x0600068D  slot 65535  RVA 0x03AAF120
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector3> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x0600068E  slot 65535  RVA 0x03AAF088
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector4> uvs, int start, int length);
    // 0x0600068F  slot 65535  RVA 0x03AAF1B0
    public void SetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector4> uvs, int start, int length, UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x06000690  slot 65535  no body
    private void GetUVsImpl(int uvIndex, System.Collections.Generic.List<T> uvs, int dim);
    // 0x06000691  slot 65535  RVA 0x03AAF240
    public void GetUVs(int channel, System.Collections.Generic.List<UnityEngine.Vector4> uvs);
    // 0x06000692  slot 65535  RVA 0x03AAF2A8
    private void PrintErrorCantAccessIndices();
    // 0x06000693  slot 65535  RVA 0x03AAF348
    private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles);
    // 0x06000694  slot 65535  RVA 0x03AAF498
    private bool CheckCanAccessSubmeshTriangles(int submesh);
    // 0x06000695  slot 65535  RVA 0x03AAF4A0
    private bool CheckCanAccessSubmeshIndices(int submesh);
    // 0x06000696  slot 65535  RVA 0x03AAF4A8
    public int[] get_triangles();
    // 0x06000697  slot 65535  RVA 0x03AAF560
    public void set_triangles(int[] value);
    // 0x06000698  slot 65535  RVA 0x03AAF6C4
    public int[] GetTriangles(int submesh);
    // 0x06000699  slot 65535  RVA 0x03AAF6CC
    public int[] GetTriangles(int submesh, bool applyBaseVertex);
    // 0x0600069A  slot 65535  RVA 0x03AAF778
    public void GetTriangles(System.Collections.Generic.List<int> triangles, int submesh, bool applyBaseVertex);
    // 0x0600069B  slot 65535  RVA 0x03AAF930
    public int[] GetIndices(int submesh);
    // 0x0600069C  slot 65535  RVA 0x03AAF938
    public int[] GetIndices(int submesh, bool applyBaseVertex);
    // 0x0600069D  slot 65535  RVA 0x03AAF9E4
    public uint GetIndexStart(int submesh);
    // 0x0600069E  slot 65535  RVA 0x03AAFAB0
    public uint GetIndexCount(int submesh);
    // 0x0600069F  slot 65535  RVA 0x03AAFB7C
    public uint GetBaseVertex(int submesh);
    // 0x060006A0  slot 65535  RVA 0x03AAFC48
    private void CheckIndicesArrayRange(int valuesLength, int start, int length);
    // 0x060006A1  slot 65535  RVA 0x03AAF618
    private void SetTrianglesImpl(int submesh, UnityEngine.Rendering.IndexFormat indicesFormat, System.Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex);
    // 0x060006A2  slot 65535  RVA 0x03AAFDE8
    public void SetTriangles(int[] triangles, int submesh);
    // 0x060006A3  slot 65535  RVA 0x03AAFE3C
    public void SetTriangles(int[] triangles, int submesh, bool calculateBounds, int baseVertex);
    // 0x060006A4  slot 65535  RVA 0x03AAFEA0
    public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds, int baseVertex);
    // 0x060006A5  slot 65535  RVA 0x03AAFF38
    public void SetTriangles(System.Collections.Generic.List<int> triangles, int submesh);
    // 0x060006A6  slot 65535  RVA 0x03AAFF44
    public void SetTriangles(System.Collections.Generic.List<int> triangles, int submesh, bool calculateBounds, int baseVertex);
    // 0x060006A7  slot 65535  RVA 0x03AAFFD0
    public void SetTriangles(System.Collections.Generic.List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds, int baseVertex);
    // 0x060006A8  slot 65535  RVA 0x03AB00A4
    public void SetIndices(int[] indices, UnityEngine.MeshTopology topology, int submesh);
    // 0x060006A9  slot 65535  RVA 0x03AB0184
    public void SetIndices(int[] indices, UnityEngine.MeshTopology topology, int submesh, bool calculateBounds);
    // 0x060006AA  slot 65535  RVA 0x03AB010C
    public void SetIndices(int[] indices, UnityEngine.MeshTopology topology, int submesh, bool calculateBounds, int baseVertex);
    // 0x060006AB  slot 65535  RVA 0x03AB01F8
    public void SetIndices(int[] indices, int indicesStart, int indicesLength, UnityEngine.MeshTopology topology, int submesh, bool calculateBounds, int baseVertex);
    // 0x060006AC  slot 65535  RVA 0x03AB02DC
    public UnityEngine.BoneWeight[] get_boneWeights();
    // 0x060006AD  slot 65535  RVA 0x03AB031C
    public void set_boneWeights(UnityEngine.BoneWeight[] value);
    // 0x060006AE  slot 65535  RVA 0x03AB036C
    public void Clear(bool keepVertexLayout);
    // 0x060006AF  slot 65535  RVA 0x03AB03BC
    public void Clear();
    // 0x060006B0  slot 65535  RVA 0x03AB0400
    public void RecalculateBounds();
    // 0x060006B1  slot 65535  RVA 0x03AB0518
    public void RecalculateNormals();
    // 0x060006B2  slot 65535  RVA 0x03AB0630
    public void RecalculateTangents();
    // 0x060006B3  slot 65535  RVA 0x03AB0408
    public void RecalculateBounds(UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x060006B4  slot 65535  RVA 0x03AB0520
    public void RecalculateNormals(UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x060006B5  slot 65535  RVA 0x03AB0638
    public void RecalculateTangents(UnityEngine.Rendering.MeshUpdateFlags flags);
    // 0x060006B6  slot 65535  RVA 0x03AB0748
    public void MarkDynamic();
    // 0x060006B7  slot 65535  RVA 0x03AB07C0
    public void UploadMeshData(bool markNoLongerReadable);
    // 0x060006B8  slot 65535  RVA 0x03AB084C
    public void CombineMeshes(UnityEngine.CombineInstance[] combine);
    // 0x060006B9  slot 65535  RVA 0x03AAD51C
    private void get_bounds_Injected(UnityEngine.Bounds ret);
    // 0x060006BA  slot 65535  RVA 0x03AAD5BC
    private void set_bounds_Injected(UnityEngine.Bounds value);
    // 0x17000163
    public T indexFormat { get; set; }
    // 0x17000164
    public FieldType blendShapeCount { get; set; }
    // 0x17000165
    public T bindposes { get; set; }
    // 0x17000166
    public T isReadable { get; set; }
    // 0x17000167
    public T canAccess { get; set; }
    // 0x17000168
    public T vertexCount { get; set; }
    // 0x17000169
    public T subMeshCount { get; set; }
    // 0x1700016A
    public T bounds { get; set; }
    // 0x1700016B
    public T vertices { get; set; }
    // 0x1700016C
    public T normals { get; set; }
    // 0x1700016D
    public T tangents { get; set; }
    // 0x1700016E
    public T uv { get; set; }
    // 0x1700016F
    public T uv2 { get; set; }
    // 0x17000170
    public T uv3 { get; set; }
    // 0x17000171
    public T uv4 { get; set; }
    // 0x17000172
    public T uv5 { get; set; }
    // 0x17000173
    public T uv6 { get; set; }
    // 0x17000174
    public T uv7 { get; set; }
    // 0x17000175
    public T uv8 { get; set; }
    // 0x17000176
    public T colors { get; set; }
    // 0x17000177
    public T colors32 { get; set; }
    // 0x17000178
    public K triangles { get; set; }
    // 0x17000179
    public ObjectT boneWeights { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000CD
  public sealed struct BoneWeight
  {
    // 0x040002D7
    float m_Weight0;
    // 0x040002D8
    float m_Weight1;
    // 0x040002D9
    float m_Weight2;
    // 0x040002DA
    float m_Weight3;
    // 0x040002DB
    int m_BoneIndex0;
    // 0x040002DC
    int m_BoneIndex1;
    // 0x040002DD
    int m_BoneIndex2;
    // 0x040002DE
    int m_BoneIndex3;
    // 0x060006BB  slot 65535  RVA 0x0323C594
    public float get_weight0();
    // 0x060006BC  slot 65535  RVA 0x0323C59C
    public void set_weight0(float value);
    // 0x060006BD  slot 65535  RVA 0x0323C5A4
    public float get_weight1();
    // 0x060006BE  slot 65535  RVA 0x0323C5AC
    public void set_weight1(float value);
    // 0x060006BF  slot 65535  RVA 0x0323C5B4
    public float get_weight2();
    // 0x060006C0  slot 65535  RVA 0x0323C5BC
    public void set_weight2(float value);
    // 0x060006C1  slot 65535  RVA 0x0323C5C4
    public float get_weight3();
    // 0x060006C2  slot 65535  RVA 0x0323C5CC
    public void set_weight3(float value);
    // 0x060006C3  slot 65535  RVA 0x0323C5D4
    public int get_boneIndex0();
    // 0x060006C4  slot 65535  RVA 0x0323C5DC
    public void set_boneIndex0(int value);
    // 0x060006C5  slot 65535  RVA 0x0323C5E4
    public int get_boneIndex1();
    // 0x060006C6  slot 65535  RVA 0x0323C5EC
    public void set_boneIndex1(int value);
    // 0x060006C7  slot 65535  RVA 0x0323C5F4
    public int get_boneIndex2();
    // 0x060006C8  slot 65535  RVA 0x0323C5FC
    public void set_boneIndex2(int value);
    // 0x060006C9  slot 65535  RVA 0x0323C604
    public int get_boneIndex3();
    // 0x060006CA  slot 65535  RVA 0x0323C60C
    public void set_boneIndex3(int value);
    // 0x060006CB  slot 2  RVA 0x0323C614
    public virtual int GetHashCode();
    // 0x060006CC  slot 0  RVA 0x0323C728
    public virtual bool Equals(object other);
    // 0x060006CD  slot 4  RVA 0x0323C7BC
    public virtual sealed bool Equals(UnityEngine.BoneWeight other);
    // 0x1700017A
    public T weight0 { get; set; }
    // 0x1700017B
    public T weight1 { get; set; }
    // 0x1700017C
    public T weight2 { get; set; }
    // 0x1700017D
    public T weight3 { get; set; }
    // 0x1700017E
    public T boneIndex0 { get; set; }
    // 0x1700017F
    public T boneIndex1 { get; set; }
    // 0x17000180
    public TProcessor boneIndex2 { get; set; }
    // 0x17000181
    public FieldType boneIndex3 { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000CE
  public sealed struct BoneWeight1
  {
    // 0x040002DF
    float m_Weight;
    // 0x040002E0
    int m_BoneIndex;
    // 0x060006CE  slot 65535  RVA 0x0323C8D8
    public float get_weight();
    // 0x060006CF  slot 65535  RVA 0x0323C8E0
    public void set_weight(float value);
    // 0x060006D0  slot 65535  RVA 0x0323C8E8
    public int get_boneIndex();
    // 0x060006D1  slot 65535  RVA 0x0323C8F0
    public void set_boneIndex(int value);
    // 0x060006D2  slot 0  RVA 0x0323C8F8
    public virtual bool Equals(object other);
    // 0x060006D3  slot 4  RVA 0x0323C980
    public virtual sealed bool Equals(UnityEngine.BoneWeight1 other);
    // 0x060006D4  slot 2  RVA 0x0323C9E8
    public virtual int GetHashCode();
    // 0x17000182
    public T weight { get; set; }
    // 0x17000183
    public T boneIndex { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000CF
  public sealed struct CombineInstance
  {
    // 0x040002E1
    int m_MeshInstanceID;
    // 0x040002E2
    int m_SubMeshIndex;
    // 0x040002E3
    UnityEngine.Matrix4x4 m_Transform;
    // 0x040002E4
    UnityEngine.Vector4 m_LightmapScaleOffset;
    // 0x040002E5
    UnityEngine.Vector4 m_RealtimeLightmapScaleOffset;
    // 0x060006D5  slot 65535  RVA 0x03245EE0
    public void set_mesh(UnityEngine.Mesh value);
    // 0x060006D6  slot 65535  RVA 0x03245F7C
    public void set_transform(UnityEngine.Matrix4x4 value);
    // 0x17000184
    public void mesh { get; set; }
    // 0x17000185
    public void transform { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D0
  public class Texture
  {
    // 0x040002E6
    int GenerateAllMips;
    // 0x060006D7  slot 65535  RVA 0x0362ED9C
    protected void .ctor();
    // 0x060006D8  slot 65535  RVA 0x0362EE00
    public int get_mipmapCount();
    // 0x060006D9  slot 4  RVA 0x0362EE40
    public virtual UnityEngine.Experimental.Rendering.GraphicsFormat get_graphicsFormat();
    // 0x060006DA  slot 65535  RVA 0x0362EE48
    private int GetDataWidth();
    // 0x060006DB  slot 65535  RVA 0x0362EE88
    private int GetDataHeight();
    // 0x060006DC  slot 65535  RVA 0x0362EEC8
    private UnityEngine.Rendering.TextureDimension GetDimension();
    // 0x060006DD  slot 5  RVA 0x0362EF08
    public virtual int get_width();
    // 0x060006DE  slot 6  RVA 0x0362EF48
    public virtual void set_width(int value);
    // 0x060006DF  slot 7  RVA 0x0362EF88
    public virtual int get_height();
    // 0x060006E0  slot 8  RVA 0x0362EFC8
    public virtual void set_height(int value);
    // 0x060006E1  slot 9  RVA 0x0362F008
    public virtual UnityEngine.Rendering.TextureDimension get_dimension();
    // 0x060006E2  slot 10  RVA 0x0362F048
    public virtual void set_dimension(UnityEngine.Rendering.TextureDimension value);
    // 0x060006E3  slot 11  RVA 0x0362F088
    public virtual bool get_isReadable();
    // 0x060006E4  slot 65535  RVA 0x0362F0C8
    public UnityEngine.TextureWrapMode get_wrapMode();
    // 0x060006E5  slot 65535  RVA 0x0362F108
    public void set_wrapMode(UnityEngine.TextureWrapMode value);
    // 0x060006E6  slot 65535  RVA 0x0362F158
    public UnityEngine.FilterMode get_filterMode();
    // 0x060006E7  slot 65535  RVA 0x0362F198
    public void set_filterMode(UnityEngine.FilterMode value);
    // 0x060006E8  slot 65535  RVA 0x0362F1E8
    public int get_anisoLevel();
    // 0x060006E9  slot 65535  RVA 0x0362F228
    public void set_anisoLevel(int value);
    // 0x060006EA  slot 65535  RVA 0x0362F278
    public void set_mipMapBias(float value);
    // 0x060006EB  slot 65535  RVA 0x0362F2C8
    public UnityEngine.Vector2 get_texelSize();
    // 0x060006EC  slot 65535  RVA 0x0362F370
    private int Internal_GetActiveTextureColorSpace();
    // 0x060006ED  slot 65535  RVA 0x0362F3B0
    internal UnityEngine.ColorSpace get_activeTextureColorSpace();
    // 0x060006EE  slot 65535  RVA 0x0362F3FC
    internal ulong GetPixelDataSize(int mipLevel, int element);
    // 0x060006EF  slot 65535  RVA 0x0362F454
    internal ulong GetPixelDataOffset(int mipLevel, int element);
    // 0x060006F0  slot 65535  RVA 0x0362F4AC
    internal bool ValidateFormat(UnityEngine.TextureFormat format);
    // 0x060006F1  slot 65535  RVA 0x0362F660
    internal bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage);
    // 0x060006F2  slot 65535  RVA 0x0362F7E8
    internal UnityEngine.UnityException CreateNonReadableException(UnityEngine.Texture t);
    // 0x060006F3  slot 65535  RVA 0x0362F90C
    internal UnityEngine.UnityException CreateNativeArrayLengthOverflowException();
    // 0x060006F4  slot 65535  RVA 0x0362F978
    private static void .cctor();
    // 0x060006F5  slot 65535  RVA 0x0362F320
    private void get_texelSize_Injected(UnityEngine.Vector2 ret);
    // 0x17000186
    public T mipmapCount { get; set; }
    // 0x17000187
    public T graphicsFormat { get; set; }
    // 0x17000188
    public T width { get; set; }
    // 0x17000189
    public T height { get; set; }
    // 0x1700018A
    public T dimension { get; set; }
    // 0x1700018B
    public TProcessor isReadable { get; set; }
    // 0x1700018C
    public ArrayType wrapMode { get; set; }
    // 0x1700018D
    public ReturnType filterMode { get; set; }
    // 0x1700018E
    public FieldType anisoLevel { get; set; }
    // 0x1700018F
    public void mipMapBias { get; set; }
    // 0x17000190
    public FieldType texelSize { get; set; }
    // 0x17000191
    public ReturnType activeTextureColorSpace { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D1
  public sealed class Texture2D : UnityEngine.Texture
  {
    // 0x040002E7
    int streamingMipmapsPriorityMin;
    // 0x040002E8
    int streamingMipmapsPriorityMax;
    // 0x060006F6  slot 65535  RVA 0x0362F9C8
    public UnityEngine.TextureFormat get_format();
    // 0x060006F7  slot 65535  RVA 0x0362FA08
    public bool get_ignoreMipmapLimit();
    // 0x060006F8  slot 65535  RVA 0x0362FA48
    public void set_ignoreMipmapLimit(bool value);
    // 0x060006F9  slot 65535  RVA 0x0362FA98
    public static UnityEngine.Texture2D get_whiteTexture();
    // 0x060006FA  slot 65535  RVA 0x0362FACC
    public static UnityEngine.Texture2D get_blackTexture();
    // 0x060006FB  slot 65535  RVA 0x0362FB00
    public static UnityEngine.Texture2D get_redTexture();
    // 0x060006FC  slot 65535  RVA 0x0362FB34
    public static UnityEngine.Texture2D get_grayTexture();
    // 0x060006FD  slot 65535  RVA 0x0362FB68
    public static UnityEngine.Texture2D get_linearGrayTexture();
    // 0x060006FE  slot 65535  RVA 0x0362FB9C
    public static UnityEngine.Texture2D get_normalTexture();
    // 0x060006FF  slot 65535  RVA 0x0362FBD0
    public void Compress(bool highQuality);
    // 0x06000700  slot 65535  RVA 0x0362FC20
    private static bool Internal_CreateImpl(UnityEngine.Texture2D mono, int w, int h, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, System.IntPtr nativeTex);
    // 0x06000701  slot 65535  RVA 0x0362FCA8
    private static void Internal_Create(UnityEngine.Texture2D mono, int w, int h, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, System.IntPtr nativeTex);
    // 0x06000702  slot 11  RVA 0x0362FD7C
    public virtual bool get_isReadable();
    // 0x06000703  slot 65535  RVA 0x0362FDBC
    public bool get_vtOnly();
    // 0x06000704  slot 65535  RVA 0x0362FDFC
    private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x06000705  slot 65535  RVA 0x0362FE54
    private bool ResizeImpl(int width, int height);
    // 0x06000706  slot 65535  RVA 0x0362FEAC
    private void SetPixelImpl(int image, int mip, int x, int y, UnityEngine.Color color);
    // 0x06000707  slot 65535  RVA 0x0362FFB4
    private UnityEngine.Color GetPixelImpl(int image, int mip, int x, int y);
    // 0x06000708  slot 65535  RVA 0x036300C0
    private UnityEngine.Color GetPixelBilinearImpl(int image, int mip, float u, float v);
    // 0x06000709  slot 65535  RVA 0x036301CC
    private bool ResizeWithFormatImpl(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, bool hasMipMap);
    // 0x0600070A  slot 65535  RVA 0x0363023C
    private void ReadPixelsImpl(UnityEngine.Rect source, int destX, int destY, bool recalculateMipMaps);
    // 0x0600070B  slot 65535  RVA 0x0363032C
    private void SetPixelsImpl(int x, int y, int w, int h, UnityEngine.Color[] pixel, int miplevel, int frame);
    // 0x0600070C  slot 65535  RVA 0x036303C4
    private bool LoadRawTextureDataImpl(System.IntPtr data, ulong size);
    // 0x0600070D  slot 65535  RVA 0x0363041C
    private bool LoadRawTextureDataImplArray(byte[] data);
    // 0x0600070E  slot 65535  RVA 0x0363046C
    private bool SetPixelDataImplArray(System.Array data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex);
    // 0x0600070F  slot 65535  RVA 0x036304EC
    private bool SetPixelDataImpl(System.IntPtr data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex);
    // 0x06000710  slot 65535  RVA 0x0363056C
    private System.IntPtr GetWritableImageData(int frame);
    // 0x06000711  slot 65535  RVA 0x036305BC
    private ulong GetRawImageDataSize();
    // 0x06000712  slot 65535  RVA 0x036305FC
    private static void GenerateAtlasImpl(UnityEngine.Vector2[] sizes, int padding, int atlasSize, UnityEngine.Rect[] rect);
    // 0x06000713  slot 65535  RVA 0x03630664
    internal bool get_isPreProcessed();
    // 0x06000714  slot 65535  RVA 0x036306A4
    public bool get_streamingMipmaps();
    // 0x06000715  slot 65535  RVA 0x036306E4
    public int get_streamingMipmapsPriority();
    // 0x06000716  slot 65535  RVA 0x03630724
    public int get_requestedMipmapLevel();
    // 0x06000717  slot 65535  RVA 0x03630764
    public void set_requestedMipmapLevel(int value);
    // 0x06000718  slot 65535  RVA 0x036307B4
    public int get_minimumMipmapLevel();
    // 0x06000719  slot 65535  RVA 0x036307F4
    public void set_minimumMipmapLevel(int value);
    // 0x0600071A  slot 65535  RVA 0x03630844
    internal bool get_loadAllMips();
    // 0x0600071B  slot 65535  RVA 0x03630884
    internal void set_loadAllMips(bool value);
    // 0x0600071C  slot 65535  RVA 0x036308D4
    public int get_calculatedMipmapLevel();
    // 0x0600071D  slot 65535  RVA 0x03630914
    public int get_desiredMipmapLevel();
    // 0x0600071E  slot 65535  RVA 0x03630954
    public int get_loadingMipmapLevel();
    // 0x0600071F  slot 65535  RVA 0x03630994
    public int get_loadedMipmapLevel();
    // 0x06000720  slot 65535  RVA 0x036309D4
    public void ClearRequestedMipmapLevel();
    // 0x06000721  slot 65535  RVA 0x03630A14
    public bool IsRequestedMipmapLevelLoaded();
    // 0x06000722  slot 65535  RVA 0x03630A54
    public void ClearMinimumMipmapLevel();
    // 0x06000723  slot 65535  RVA 0x03630A94
    public void UpdateExternalTexture(System.IntPtr nativeTex);
    // 0x06000724  slot 65535  RVA 0x03630AE4
    private void SetAllPixels32(UnityEngine.Color32[] colors, int miplevel);
    // 0x06000725  slot 65535  RVA 0x03630B3C
    private void SetBlockOfPixels32(int x, int y, int blockWidth, int blockHeight, UnityEngine.Color32[] colors, int miplevel);
    // 0x06000726  slot 65535  RVA 0x03630BC4
    public byte[] GetRawTextureData();
    // 0x06000727  slot 65535  RVA 0x03630C04
    public UnityEngine.Color[] GetPixels(int x, int y, int blockWidth, int blockHeight, int miplevel);
    // 0x06000728  slot 65535  RVA 0x03630C84
    public UnityEngine.Color[] GetPixels(int x, int y, int blockWidth, int blockHeight);
    // 0x06000729  slot 65535  RVA 0x03630CF8
    public UnityEngine.Color32[] GetPixels32(int miplevel);
    // 0x0600072A  slot 65535  RVA 0x03630D48
    public UnityEngine.Color32[] GetPixels32();
    // 0x0600072B  slot 65535  RVA 0x03630D8C
    public UnityEngine.Rect[] PackTextures(UnityEngine.Texture2D[] textures, int padding, int maximumAtlasSize, bool makeNoLongerReadable);
    // 0x0600072C  slot 65535  RVA 0x03630DFC
    public UnityEngine.Rect[] PackTextures(UnityEngine.Texture2D[] textures, int padding, int maximumAtlasSize);
    // 0x0600072D  slot 65535  RVA 0x03630E68
    public UnityEngine.Rect[] PackTextures(UnityEngine.Texture2D[] textures, int padding);
    // 0x0600072E  slot 65535  RVA 0x03630EC8
    internal bool ValidateFormat(UnityEngine.TextureFormat format, int width, int height);
    // 0x0600072F  slot 65535  RVA 0x03630FC4
    internal bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, int width, int height);
    // 0x06000730  slot 65535  RVA 0x036310C8
    internal void .ctor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount, System.IntPtr nativeTex);
    // 0x06000731  slot 65535  RVA 0x036311A8
    public void .ctor(int width, int height, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000732  slot 65535  RVA 0x03631220
    public void .ctor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000733  slot 65535  RVA 0x036312CC
    public void .ctor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, int mipCount, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000734  slot 65535  RVA 0x03631350
    internal void .ctor(int width, int height, UnityEngine.TextureFormat textureFormat, int mipCount, bool linear, System.IntPtr nativeTex);
    // 0x06000735  slot 65535  RVA 0x03631464
    public void .ctor(int width, int height, UnityEngine.TextureFormat textureFormat, int mipCount, bool linear);
    // 0x06000736  slot 65535  RVA 0x036314E8
    public void .ctor(int width, int height, UnityEngine.TextureFormat textureFormat, bool mipChain, bool linear);
    // 0x06000737  slot 65535  RVA 0x0363157C
    public void .ctor(int width, int height, UnityEngine.TextureFormat textureFormat, bool mipChain);
    // 0x06000738  slot 65535  RVA 0x03631604
    public void .ctor(int width, int height);
    // 0x06000739  slot 65535  RVA 0x036316A0
    public static UnityEngine.Texture2D CreateExternalTexture(int width, int height, UnityEngine.TextureFormat format, bool mipChain, bool linear, System.IntPtr nativeTex);
    // 0x0600073A  slot 65535  RVA 0x036317B0
    public void SetPixel(int x, int y, UnityEngine.Color color);
    // 0x0600073B  slot 65535  RVA 0x03631858
    public void SetPixel(int x, int y, UnityEngine.Color color, int mipLevel);
    // 0x0600073C  slot 65535  RVA 0x03631904
    public void SetPixels(int x, int y, int blockWidth, int blockHeight, UnityEngine.Color[] colors, int miplevel);
    // 0x0600073D  slot 65535  RVA 0x036319C8
    public void SetPixels(int x, int y, int blockWidth, int blockHeight, UnityEngine.Color[] colors);
    // 0x0600073E  slot 65535  RVA 0x036319D0
    public void SetPixels(UnityEngine.Color[] colors, int miplevel);
    // 0x0600073F  slot 65535  RVA 0x03631A4C
    public void SetPixels(UnityEngine.Color[] colors);
    // 0x06000740  slot 65535  RVA 0x03631AB4
    public UnityEngine.Color GetPixel(int x, int y);
    // 0x06000741  slot 65535  RVA 0x03631B2C
    public UnityEngine.Color GetPixel(int x, int y, int mipLevel);
    // 0x06000742  slot 65535  RVA 0x03631BA8
    public UnityEngine.Color GetPixelBilinear(float u, float v);
    // 0x06000743  slot 65535  RVA 0x03631C1C
    public UnityEngine.Color GetPixelBilinear(float u, float v, int mipLevel);
    // 0x06000744  slot 65535  RVA 0x03631C94
    public void LoadRawTextureData(System.IntPtr data, int size);
    // 0x06000745  slot 65535  RVA 0x03631DF4
    public void LoadRawTextureData(byte[] data);
    // 0x06000746  slot 65535  no body
    public void LoadRawTextureData(Unity.Collections.NativeArray<T> data);
    // 0x06000747  slot 65535  no body
    public void SetPixelData(T[] data, int mipLevel, int sourceDataStartIndex);
    // 0x06000748  slot 65535  no body
    public void SetPixelData(Unity.Collections.NativeArray<T> data, int mipLevel, int sourceDataStartIndex);
    // 0x06000749  slot 65535  no body
    public Unity.Collections.NativeArray<T> GetPixelData(int mipLevel);
    // 0x0600074A  slot 65535  no body
    public Unity.Collections.NativeArray<T> GetRawTextureData();
    // 0x0600074B  slot 65535  RVA 0x03631F30
    public void Apply(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x0600074C  slot 65535  RVA 0x03631FC0
    public void Apply(bool updateMipmaps);
    // 0x0600074D  slot 65535  RVA 0x03631FCC
    public void Apply();
    // 0x0600074E  slot 65535  RVA 0x03631FD8
    public bool Resize(int width, int height);
    // 0x0600074F  slot 65535  RVA 0x03632068
    public bool Resize(int width, int height, UnityEngine.TextureFormat format, bool hasMipMap);
    // 0x06000750  slot 65535  RVA 0x03632118
    public bool Resize(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, bool hasMipMap);
    // 0x06000751  slot 65535  RVA 0x036321C0
    public void ReadPixels(UnityEngine.Rect source, int destX, int destY, bool recalculateMipMaps);
    // 0x06000752  slot 65535  RVA 0x03632264
    public void ReadPixels(UnityEngine.Rect source, int destX, int destY);
    // 0x06000753  slot 65535  RVA 0x0363226C
    public static bool GenerateAtlas(UnityEngine.Vector2[] sizes, int padding, int atlasSize, System.Collections.Generic.List<UnityEngine.Rect> results);
    // 0x06000754  slot 65535  RVA 0x03632434
    public void SetPixels32(UnityEngine.Color32[] colors, int miplevel);
    // 0x06000755  slot 65535  RVA 0x0363248C
    public void SetPixels32(UnityEngine.Color32[] colors);
    // 0x06000756  slot 65535  RVA 0x036324E0
    public void SetPixels32(int x, int y, int blockWidth, int blockHeight, UnityEngine.Color32[] colors, int miplevel);
    // 0x06000757  slot 65535  RVA 0x03632568
    public void SetPixels32(int x, int y, int blockWidth, int blockHeight, UnityEngine.Color32[] colors);
    // 0x06000758  slot 65535  RVA 0x036325EC
    public UnityEngine.Color[] GetPixels(int miplevel);
    // 0x06000759  slot 65535  RVA 0x0363268C
    public UnityEngine.Color[] GetPixels();
    // 0x0600075A  slot 65535  RVA 0x0362FF34
    private void SetPixelImpl_Injected(int image, int mip, int x, int y, UnityEngine.Color color);
    // 0x0600075B  slot 65535  RVA 0x03630040
    private void GetPixelImpl_Injected(int image, int mip, int x, int y, UnityEngine.Color ret);
    // 0x0600075C  slot 65535  RVA 0x0363014C
    private void GetPixelBilinearImpl_Injected(int image, int mip, float u, float v, UnityEngine.Color ret);
    // 0x0600075D  slot 65535  RVA 0x036302BC
    private void ReadPixelsImpl_Injected(UnityEngine.Rect source, int destX, int destY, bool recalculateMipMaps);
    // 0x17000192
    public T format { get; set; }
    // 0x17000193
    public T ignoreMipmapLimit { get; set; }
    // 0x17000194
    public T whiteTexture { get; set; }
    // 0x17000195
    public T blackTexture { get; set; }
    // 0x17000196
    public T redTexture { get; set; }
    // 0x17000197
    public T grayTexture { get; set; }
    // 0x17000198
    public T linearGrayTexture { get; set; }
    // 0x17000199
    public T normalTexture { get; set; }
    // 0x1700019A
    public TProcessor isReadable { get; set; }
    // 0x1700019B
    public ArrayType vtOnly { get; set; }
    // 0x1700019C
    public FieldType isPreProcessed { get; set; }
    // 0x1700019D
    public FieldType streamingMipmaps { get; set; }
    // 0x1700019E
    public FieldType streamingMipmapsPriority { get; set; }
    // 0x1700019F
    public T requestedMipmapLevel { get; set; }
    // 0x170001A0
    public T minimumMipmapLevel { get; set; }
    // 0x170001A1
    public T loadAllMips { get; set; }
    // 0x170001A2
    public T calculatedMipmapLevel { get; set; }
    // 0x170001A3
    public T desiredMipmapLevel { get; set; }
    // 0x170001A4
    public T loadingMipmapLevel { get; set; }
    // 0x170001A5
    public T loadedMipmapLevel { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D2
  public sealed class Cubemap : UnityEngine.Texture
  {
    // 0x0600075E  slot 65535  RVA 0x0324D7A0
    private static bool Internal_CreateImpl(UnityEngine.Cubemap mono, int ext, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, System.IntPtr nativeTex);
    // 0x0600075F  slot 65535  RVA 0x0324D820
    private static void Internal_Create(UnityEngine.Cubemap mono, int ext, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, System.IntPtr nativeTex);
    // 0x06000760  slot 65535  RVA 0x0324D8F0
    private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x06000761  slot 11  RVA 0x0324D948
    public virtual bool get_isReadable();
    // 0x06000762  slot 65535  RVA 0x0324D988
    private void SetPixelImpl(int image, int mip, int x, int y, UnityEngine.Color color);
    // 0x06000763  slot 65535  RVA 0x0324DA90
    internal bool ValidateFormat(UnityEngine.TextureFormat format, int width);
    // 0x06000764  slot 65535  RVA 0x0324DB80
    internal bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, int width);
    // 0x06000765  slot 65535  RVA 0x0324DC78
    public void .ctor(int width, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000766  slot 65535  RVA 0x0324DCC0
    public void .ctor(int width, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000767  slot 65535  RVA 0x0324DDB0
    public void .ctor(int width, UnityEngine.TextureFormat format, int mipCount);
    // 0x06000768  slot 65535  RVA 0x0324DF2C
    public void .ctor(int width, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount);
    // 0x06000769  slot 65535  RVA 0x0324DE1C
    internal void .ctor(int width, UnityEngine.TextureFormat textureFormat, int mipCount, System.IntPtr nativeTex);
    // 0x0600076A  slot 65535  RVA 0x0324E064
    internal void .ctor(int width, UnityEngine.TextureFormat textureFormat, bool mipChain, System.IntPtr nativeTex);
    // 0x0600076B  slot 65535  RVA 0x0324E084
    public void .ctor(int width, UnityEngine.TextureFormat textureFormat, bool mipChain);
    // 0x0600076C  slot 65535  RVA 0x0324E100
    public void SetPixel(UnityEngine.CubemapFace face, int x, int y, UnityEngine.Color color);
    // 0x0600076D  slot 65535  RVA 0x0324E108
    public void SetPixel(UnityEngine.CubemapFace face, int x, int y, UnityEngine.Color color, int mip);
    // 0x0600076E  slot 65535  RVA 0x0324E1C8
    public void Apply(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x0600076F  slot 65535  RVA 0x0324E260
    public void Apply();
    // 0x06000770  slot 65535  RVA 0x0324E008
    private static void ValidateIsNotCrunched(UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000771  slot 65535  RVA 0x0324DA10
    private void SetPixelImpl_Injected(int image, int mip, int x, int y, UnityEngine.Color color);
    // 0x170001A6
    public T isReadable { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D3
  public sealed class Texture3D : UnityEngine.Texture
  {
    // 0x06000772  slot 65535  RVA 0x03632E44
    public int get_depth();
    // 0x06000773  slot 11  RVA 0x03632E84
    public virtual bool get_isReadable();
    // 0x06000774  slot 65535  RVA 0x03632EC4
    private void SetPixelImpl(int mip, int x, int y, int z, UnityEngine.Color color);
    // 0x06000775  slot 65535  RVA 0x03632FCC
    private static bool Internal_CreateImpl(UnityEngine.Texture3D mono, int w, int h, int d, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, System.IntPtr nativeTex);
    // 0x06000776  slot 65535  RVA 0x03633064
    private static void Internal_Create(UnityEngine.Texture3D mono, int w, int h, int d, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, System.IntPtr nativeTex);
    // 0x06000777  slot 65535  RVA 0x03633148
    private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x06000778  slot 65535  RVA 0x036331A0
    public void SetPixels(UnityEngine.Color[] colors, int miplevel);
    // 0x06000779  slot 65535  RVA 0x036331F8
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600077A  slot 65535  RVA 0x03633280
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600077B  slot 65535  RVA 0x0363332C
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount);
    // 0x0600077C  slot 65535  RVA 0x03633470
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, int mipCount);
    // 0x0600077D  slot 65535  RVA 0x03633584
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, int mipCount, System.IntPtr nativeTex);
    // 0x0600077E  slot 65535  RVA 0x03633698
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, bool mipChain);
    // 0x0600077F  slot 65535  RVA 0x036336B8
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, bool mipChain, System.IntPtr nativeTex);
    // 0x06000780  slot 65535  RVA 0x036336D8
    public void Apply(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x06000781  slot 65535  RVA 0x03633768
    public void Apply(bool updateMipmaps);
    // 0x06000782  slot 65535  RVA 0x03633774
    public void Apply();
    // 0x06000783  slot 65535  RVA 0x03633780
    public void SetPixel(int x, int y, int z, UnityEngine.Color color, int mipLevel);
    // 0x06000784  slot 65535  RVA 0x03633414
    private static void ValidateIsNotCrunched(UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000785  slot 65535  RVA 0x03632F4C
    private void SetPixelImpl_Injected(int mip, int x, int y, int z, UnityEngine.Color color);
    // 0x170001A7
    public T depth { get; set; }
    // 0x170001A8
    public T isReadable { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D4
  public sealed class Texture2DArray : UnityEngine.Texture
  {
    // 0x06000786  slot 65535  RVA 0x03632694
    public static int get_allSlices();
    // 0x06000787  slot 11  RVA 0x036326C8
    public virtual bool get_isReadable();
    // 0x06000788  slot 65535  RVA 0x03632708
    private static bool Internal_CreateImpl(UnityEngine.Texture2DArray mono, int w, int h, int d, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000789  slot 65535  RVA 0x03632790
    private static void Internal_Create(UnityEngine.Texture2DArray mono, int w, int h, int d, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600078A  slot 65535  RVA 0x03632864
    internal bool ValidateFormat(UnityEngine.TextureFormat format, int width, int height);
    // 0x0600078B  slot 65535  RVA 0x03632960
    internal bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, int width, int height);
    // 0x0600078C  slot 65535  RVA 0x03632A64
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600078D  slot 65535  RVA 0x03632AEC
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600078E  slot 65535  RVA 0x03632B98
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount);
    // 0x0600078F  slot 65535  RVA 0x03632CDC
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, int mipCount, bool linear);
    // 0x06000790  slot 65535  RVA 0x03632DFC
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, bool mipChain, bool linear);
    // 0x06000791  slot 65535  RVA 0x03632E20
    public void .ctor(int width, int height, int depth, UnityEngine.TextureFormat textureFormat, bool mipChain);
    // 0x06000792  slot 65535  RVA 0x03632C80
    private static void ValidateIsNotCrunched(UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x170001A9
    public T allSlices { get; set; }
    // 0x170001AA
    public T isReadable { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D5
  public sealed class CubemapArray : UnityEngine.Texture
  {
    // 0x06000793  slot 11  RVA 0x0324E26C
    public virtual bool get_isReadable();
    // 0x06000794  slot 65535  RVA 0x0324E2AC
    private static bool Internal_CreateImpl(UnityEngine.CubemapArray mono, int ext, int count, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000795  slot 65535  RVA 0x0324E32C
    private static void Internal_Create(UnityEngine.CubemapArray mono, int ext, int count, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x06000796  slot 65535  RVA 0x0324E3FC
    private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x06000797  slot 65535  RVA 0x0324E454
    public void SetPixels(UnityEngine.Color[] colors, UnityEngine.CubemapFace face, int arrayElement, int miplevel);
    // 0x06000798  slot 65535  RVA 0x0324E4C4
    public void SetPixels(UnityEngine.Color[] colors, UnityEngine.CubemapFace face, int arrayElement);
    // 0x06000799  slot 65535  RVA 0x0324E530
    public void .ctor(int width, int cubemapCount, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600079A  slot 65535  RVA 0x0324E580
    public void .ctor(int width, int cubemapCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x0600079B  slot 65535  RVA 0x0324E61C
    public void .ctor(int width, int cubemapCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount);
    // 0x0600079C  slot 65535  RVA 0x0324E75C
    public void .ctor(int width, int cubemapCount, UnityEngine.TextureFormat textureFormat, int mipCount, bool linear);
    // 0x0600079D  slot 65535  RVA 0x0324E874
    public void .ctor(int width, int cubemapCount, UnityEngine.TextureFormat textureFormat, bool mipChain, bool linear);
    // 0x0600079E  slot 65535  RVA 0x0324E898
    public void .ctor(int width, int cubemapCount, UnityEngine.TextureFormat textureFormat, bool mipChain);
    // 0x0600079F  slot 65535  RVA 0x0324E8BC
    public void Apply(bool updateMipmaps, bool makeNoLongerReadable);
    // 0x060007A0  slot 65535  RVA 0x0324E954
    public void Apply();
    // 0x060007A1  slot 65535  RVA 0x0324E700
    private static void ValidateIsNotCrunched(UnityEngine.Experimental.Rendering.TextureCreationFlags flags);
    // 0x170001AB
    public T isReadable { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D6
  public class RenderTexture : UnityEngine.Texture
  {
    // 0x060007A2  slot 5  RVA 0x02AB3248
    public virtual int get_width();
    // 0x060007A3  slot 6  RVA 0x02AB3288
    public virtual void set_width(int value);
    // 0x060007A4  slot 7  RVA 0x02AB32D8
    public virtual int get_height();
    // 0x060007A5  slot 8  RVA 0x02AB3318
    public virtual void set_height(int value);
    // 0x060007A6  slot 9  RVA 0x02AB3368
    public virtual UnityEngine.Rendering.TextureDimension get_dimension();
    // 0x060007A7  slot 10  RVA 0x02AB33A8
    public virtual void set_dimension(UnityEngine.Rendering.TextureDimension value);
    // 0x060007A8  slot 65535  RVA 0x02AB33F8
    public UnityEngine.Experimental.Rendering.GraphicsFormat get_graphicsFormat();
    // 0x060007A9  slot 65535  RVA 0x02AB3438
    public void set_graphicsFormat(UnityEngine.Experimental.Rendering.GraphicsFormat value);
    // 0x060007AA  slot 65535  RVA 0x02AB3488
    public bool get_useMipMap();
    // 0x060007AB  slot 65535  RVA 0x02AB34C8
    public void set_useMipMap(bool value);
    // 0x060007AC  slot 65535  RVA 0x02AB3518
    public bool get_sRGB();
    // 0x060007AD  slot 65535  RVA 0x02AB3558
    public void set_memorylessMode(UnityEngine.RenderTextureMemoryless value);
    // 0x060007AE  slot 65535  RVA 0x02AB35A8
    public UnityEngine.RenderTextureFormat get_format();
    // 0x060007AF  slot 65535  RVA 0x02AB35F0
    public void set_stencilFormat(UnityEngine.Experimental.Rendering.GraphicsFormat value);
    // 0x060007B0  slot 65535  RVA 0x02AB3640
    public void set_autoGenerateMips(bool value);
    // 0x060007B1  slot 65535  RVA 0x02AB3690
    public int get_volumeDepth();
    // 0x060007B2  slot 65535  RVA 0x02AB36D0
    public void set_volumeDepth(int value);
    // 0x060007B3  slot 65535  RVA 0x02AB3720
    public int get_antiAliasing();
    // 0x060007B4  slot 65535  RVA 0x02AB3760
    public void set_antiAliasing(int value);
    // 0x060007B5  slot 65535  RVA 0x02AB37B0
    public void set_bindTextureMS(bool value);
    // 0x060007B6  slot 65535  RVA 0x02AB3800
    public void set_enableRandomWrite(bool value);
    // 0x060007B7  slot 65535  RVA 0x02AB3850
    public bool get_useDynamicScale();
    // 0x060007B8  slot 65535  RVA 0x02AB3890
    public void set_useDynamicScale(bool value);
    // 0x060007B9  slot 65535  RVA 0x02AB38E0
    public void set_isPowerOfTwo(bool value);
    // 0x060007BA  slot 65535  RVA 0x02AB38E4
    private static UnityEngine.RenderTexture GetActive();
    // 0x060007BB  slot 65535  RVA 0x02AB3918
    private static void SetActive(UnityEngine.RenderTexture rt);
    // 0x060007BC  slot 65535  RVA 0x02AB3958
    public static UnityEngine.RenderTexture get_active();
    // 0x060007BD  slot 65535  RVA 0x02AB398C
    public static void set_active(UnityEngine.RenderTexture value);
    // 0x060007BE  slot 65535  RVA 0x02AB39CC
    private UnityEngine.RenderBuffer GetColorBuffer();
    // 0x060007BF  slot 65535  RVA 0x02AB3A74
    private UnityEngine.RenderBuffer GetDepthBuffer();
    // 0x060007C0  slot 65535  RVA 0x02AB3B1C
    public UnityEngine.RenderBuffer get_colorBuffer();
    // 0x060007C1  slot 65535  RVA 0x02AB3B20
    public UnityEngine.RenderBuffer get_depthBuffer();
    // 0x060007C2  slot 65535  RVA 0x02AB3B24
    public void DiscardContents(bool discardColor, bool discardDepth);
    // 0x060007C3  slot 65535  RVA 0x02AB3B7C
    public void DiscardContents();
    // 0x060007C4  slot 65535  RVA 0x02AB3BC4
    public void SetGlobalShaderProperty(string propertyName);
    // 0x060007C5  slot 65535  RVA 0x02AB3C14
    public bool Create();
    // 0x060007C6  slot 65535  RVA 0x02AB3C54
    public void Release();
    // 0x060007C7  slot 65535  RVA 0x02AB3C94
    internal void SetSRGBReadWrite(bool srgb);
    // 0x060007C8  slot 65535  RVA 0x02AB3CE4
    private static void Internal_Create(UnityEngine.RenderTexture rt);
    // 0x060007C9  slot 65535  RVA 0x02AB3D24
    private void SetRenderTextureDescriptor(UnityEngine.RenderTextureDescriptor desc);
    // 0x060007CA  slot 65535  RVA 0x02AB3DC4
    private UnityEngine.RenderTextureDescriptor GetDescriptor();
    // 0x060007CB  slot 65535  RVA 0x02AB3EA0
    private static UnityEngine.RenderTexture GetTemporary_Internal(UnityEngine.RenderTextureDescriptor desc);
    // 0x060007CC  slot 65535  RVA 0x02AB3F20
    public static void ReleaseTemporary(UnityEngine.RenderTexture temp);
    // 0x060007CD  slot 65535  RVA 0x02AB3F60
    public void set_depth(int value);
    // 0x060007CE  slot 65535  RVA 0x02AB3FB0
    protected internal void .ctor();
    // 0x060007CF  slot 65535  RVA 0x02AB4014
    public void .ctor(UnityEngine.RenderTextureDescriptor desc);
    // 0x060007D0  slot 65535  RVA 0x02AB43AC
    public void .ctor(UnityEngine.RenderTexture textureToCopy);
    // 0x060007D1  slot 65535  RVA 0x02AB45D8
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.DefaultFormat format);
    // 0x060007D2  slot 65535  RVA 0x02AB4628
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x060007D3  slot 65535  RVA 0x02AB47E0
    public void .ctor(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, int mipCount);
    // 0x060007D4  slot 65535  RVA 0x02AB4B40
    public void .ctor(int width, int height, int depth, UnityEngine.RenderTextureFormat format, UnityEngine.RenderTextureReadWrite readWrite);
    // 0x060007D5  slot 65535  RVA 0x02AB4CEC
    public void .ctor(int width, int height, int depth, UnityEngine.RenderTextureFormat format);
    // 0x060007D6  slot 65535  RVA 0x02AB4D3C
    public void .ctor(int width, int height, int depth);
    // 0x060007D7  slot 65535  RVA 0x02AB4D8C
    public void .ctor(int width, int height, int depth, UnityEngine.RenderTextureFormat format, int mipCount);
    // 0x060007D8  slot 65535  RVA 0x02AB4528
    public UnityEngine.RenderTextureDescriptor get_descriptor();
    // 0x060007D9  slot 65535  RVA 0x02AB4AB4
    public void set_descriptor(UnityEngine.RenderTextureDescriptor value);
    // 0x060007DA  slot 65535  RVA 0x02AB411C
    private static void ValidateRenderTextureDesc(UnityEngine.RenderTextureDescriptor desc);
    // 0x060007DB  slot 65535  RVA 0x02AB4B90
    internal static UnityEngine.Experimental.Rendering.GraphicsFormat GetCompatibleFormat(UnityEngine.RenderTextureFormat renderTextureFormat, UnityEngine.RenderTextureReadWrite readWrite);
    // 0x060007DC  slot 65535  RVA 0x02AB4E88
    public static UnityEngine.RenderTexture GetTemporary(UnityEngine.RenderTextureDescriptor desc);
    // 0x060007DD  slot 65535  RVA 0x02AB4F30
    private static UnityEngine.RenderTexture GetTemporaryImpl(int width, int height, int depthBuffer, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, UnityEngine.RenderTextureMemoryless memorylessMode, UnityEngine.VRTextureUsage vrUsage, bool useDynamicScale);
    // 0x060007DE  slot 65535  RVA 0x02AB5088
    public static UnityEngine.RenderTexture GetTemporary(int width, int height, int depthBuffer, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing);
    // 0x060007DF  slot 65535  RVA 0x02AB50B0
    public static UnityEngine.RenderTexture GetTemporary(int width, int height, int depthBuffer, UnityEngine.RenderTextureFormat format, UnityEngine.RenderTextureReadWrite readWrite, int antiAliasing, UnityEngine.RenderTextureMemoryless memorylessMode);
    // 0x060007E0  slot 65535  RVA 0x02AB5124
    public static UnityEngine.RenderTexture GetTemporary(int width, int height, int depthBuffer, UnityEngine.RenderTextureFormat format);
    // 0x060007E1  slot 65535  RVA 0x02AB3A24
    private void GetColorBuffer_Injected(UnityEngine.RenderBuffer ret);
    // 0x060007E2  slot 65535  RVA 0x02AB3ACC
    private void GetDepthBuffer_Injected(UnityEngine.RenderBuffer ret);
    // 0x060007E3  slot 65535  RVA 0x02AB3D74
    private void SetRenderTextureDescriptor_Injected(UnityEngine.RenderTextureDescriptor desc);
    // 0x060007E4  slot 65535  RVA 0x02AB3E50
    private void GetDescriptor_Injected(UnityEngine.RenderTextureDescriptor ret);
    // 0x060007E5  slot 65535  RVA 0x02AB3EE0
    private static UnityEngine.RenderTexture GetTemporary_Internal_Injected(UnityEngine.RenderTextureDescriptor desc);
    // 0x170001AC
    public T width { get; set; }
    // 0x170001AD
    public T height { get; set; }
    // 0x170001AE
    public T dimension { get; set; }
    // 0x170001AF
    public T graphicsFormat { get; set; }
    // 0x170001B0
    public T useMipMap { get; set; }
    // 0x170001B1
    public T sRGB { get; set; }
    // 0x170001B2
    public void memorylessMode { get; set; }
    // 0x170001B3
    public TProcessor format { get; set; }
    // 0x170001B4
    public void stencilFormat { get; set; }
    // 0x170001B5
    public void autoGenerateMips { get; set; }
    // 0x170001B6
    public ReturnType volumeDepth { get; set; }
    // 0x170001B7
    public FieldType antiAliasing { get; set; }
    // 0x170001B8
    public void bindTextureMS { get; set; }
    // 0x170001B9
    public void enableRandomWrite { get; set; }
    // 0x170001BA
    public ReturnType useDynamicScale { get; set; }
    // 0x170001BB
    public void isPowerOfTwo { get; set; }
    // 0x170001BC
    public T active { get; set; }
    // 0x170001BD
    public FieldType colorBuffer { get; set; }
    // 0x170001BE
    public FieldType depthBuffer { get; set; }
    // 0x170001BF
    public void depth { get; set; }
    // 0x170001C0
    public T descriptor { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D7
  public sealed class CustomRenderTexture : UnityEngine.RenderTexture
  {
  }
}

namespace UnityEngine
{
  // token 0x020000D8
  public sealed struct RenderTextureDescriptor
  {
    // 0x040002E9
    int <width>k__BackingField;
    // 0x040002EA
    int <height>k__BackingField;
    // 0x040002EB
    int <msaaSamples>k__BackingField;
    // 0x040002EC
    int <volumeDepth>k__BackingField;
    // 0x040002ED
    int <mipCount>k__BackingField;
    // 0x040002EE
    UnityEngine.Experimental.Rendering.GraphicsFormat _graphicsFormat;
    // 0x040002EF
    UnityEngine.Experimental.Rendering.GraphicsFormat <stencilFormat>k__BackingField;
    // 0x040002F0
    int _depthBufferBits;
    // 0x040002F1
    int[] depthFormatBits;
    // 0x040002F2
    UnityEngine.Rendering.TextureDimension <dimension>k__BackingField;
    // 0x040002F3
    UnityEngine.Rendering.ShadowSamplingMode <shadowSamplingMode>k__BackingField;
    // 0x040002F4
    UnityEngine.VRTextureUsage <vrUsage>k__BackingField;
    // 0x040002F5
    UnityEngine.RenderTextureCreationFlags _flags;
    // 0x040002F6
    UnityEngine.RenderTextureMemoryless <memoryless>k__BackingField;
    // 0x060007E6  slot 65535  RVA 0x02AB5188
    public int get_width();
    // 0x060007E7  slot 65535  RVA 0x02AB5190
    public void set_width(int value);
    // 0x060007E8  slot 65535  RVA 0x02AB5198
    public int get_height();
    // 0x060007E9  slot 65535  RVA 0x02AB51A0
    public void set_height(int value);
    // 0x060007EA  slot 65535  RVA 0x02AB51A8
    public int get_msaaSamples();
    // 0x060007EB  slot 65535  RVA 0x02AB51B0
    public void set_msaaSamples(int value);
    // 0x060007EC  slot 65535  RVA 0x02AB51B8
    public int get_volumeDepth();
    // 0x060007ED  slot 65535  RVA 0x02AB51C0
    public void set_volumeDepth(int value);
    // 0x060007EE  slot 65535  RVA 0x02AB51C8
    public void set_mipCount(int value);
    // 0x060007EF  slot 65535  RVA 0x02AB4DEC
    public UnityEngine.Experimental.Rendering.GraphicsFormat get_graphicsFormat();
    // 0x060007F0  slot 65535  RVA 0x02AB51D0
    public void set_graphicsFormat(UnityEngine.Experimental.Rendering.GraphicsFormat value);
    // 0x060007F1  slot 65535  RVA 0x02AB5230
    public void set_stencilFormat(UnityEngine.Experimental.Rendering.GraphicsFormat value);
    // 0x060007F2  slot 65535  RVA 0x02AB5238
    public UnityEngine.RenderTextureFormat get_colorFormat();
    // 0x060007F3  slot 65535  RVA 0x02AB5244
    public void set_colorFormat(UnityEngine.RenderTextureFormat value);
    // 0x060007F4  slot 65535  RVA 0x02AB52B0
    public bool get_sRGB();
    // 0x060007F5  slot 65535  RVA 0x02AB52BC
    public void set_sRGB(bool value);
    // 0x060007F6  slot 65535  RVA 0x02AB4DF4
    public int get_depthBufferBits();
    // 0x060007F7  slot 65535  RVA 0x02AB5318
    public void set_depthBufferBits(int value);
    // 0x060007F8  slot 65535  RVA 0x02AB5344
    public UnityEngine.Rendering.TextureDimension get_dimension();
    // 0x060007F9  slot 65535  RVA 0x02AB534C
    public void set_dimension(UnityEngine.Rendering.TextureDimension value);
    // 0x060007FA  slot 65535  RVA 0x02AB5354
    public void set_shadowSamplingMode(UnityEngine.Rendering.ShadowSamplingMode value);
    // 0x060007FB  slot 65535  RVA 0x02AB535C
    public void set_vrUsage(UnityEngine.VRTextureUsage value);
    // 0x060007FC  slot 65535  RVA 0x02AB5364
    public void set_memoryless(UnityEngine.RenderTextureMemoryless value);
    // 0x060007FD  slot 65535  RVA 0x02AB536C
    public void .ctor(int width, int height);
    // 0x060007FE  slot 65535  RVA 0x02AB4FD0
    public void .ctor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, int depthBufferBits);
    // 0x060007FF  slot 65535  RVA 0x02AB5454
    public void .ctor(int width, int height, UnityEngine.RenderTextureFormat colorFormat, int depthBufferBits, int mipCount);
    // 0x06000800  slot 65535  RVA 0x02AB4A08
    public void .ctor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, int depthBufferBits, int mipCount);
    // 0x06000801  slot 65535  RVA 0x02AB5214
    private void SetOrClearRenderTextureCreationFlag(bool value, UnityEngine.RenderTextureCreationFlags flag);
    // 0x06000802  slot 65535  RVA 0x02AB54C4
    public void set_useMipMap(bool value);
    // 0x06000803  slot 65535  RVA 0x02AB54E0
    public void set_autoGenerateMips(bool value);
    // 0x06000804  slot 65535  RVA 0x02AB54FC
    public void set_enableRandomWrite(bool value);
    // 0x06000805  slot 65535  RVA 0x02AB5518
    public void set_bindMS(bool value);
    // 0x06000806  slot 65535  RVA 0x02AB4F14
    internal void set_createdFromScript(bool value);
    // 0x06000807  slot 65535  RVA 0x02AB506C
    public void set_useDynamicScale(bool value);
    // 0x06000808  slot 65535  RVA 0x02AB5534
    private static void .cctor();
    // 0x170001C1
    public T width { get; set; }
    // 0x170001C2
    public T height { get; set; }
    // 0x170001C3
    public T msaaSamples { get; set; }
    // 0x170001C4
    public T volumeDepth { get; set; }
    // 0x170001C5
    public void mipCount { get; set; }
    // 0x170001C6
    public T graphicsFormat { get; set; }
    // 0x170001C7
    public void stencilFormat { get; set; }
    // 0x170001C8
    public TProcessor colorFormat { get; set; }
    // 0x170001C9
    public FieldType sRGB { get; set; }
    // 0x170001CA
    public ReturnType depthBufferBits { get; set; }
    // 0x170001CB
    public FieldType dimension { get; set; }
    // 0x170001CC
    public void shadowSamplingMode { get; set; }
    // 0x170001CD
    public void vrUsage { get; set; }
    // 0x170001CE
    public void memoryless { get; set; }
    // 0x170001CF
    public void useMipMap { get; set; }
    // 0x170001D0
    public void autoGenerateMips { get; set; }
    // 0x170001D1
    public void enableRandomWrite { get; set; }
    // 0x170001D2
    public void bindMS { get; set; }
    // 0x170001D3
    public void createdFromScript { get; set; }
    // 0x170001D4
    public void useDynamicScale { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000D9
  public sealed struct Hash128
  {
    // 0x040002F7
    ulong u64_0;
    // 0x040002F8
    ulong u64_1;
    // 0x040002F9
    ulong kConst;
    // 0x06000809  slot 65535  RVA 0x03A9D0F8
    public void .ctor(uint u32_0, uint u32_1, uint u32_2, uint u32_3);
    // 0x0600080A  slot 65535  RVA 0x03A9D110
    public void .ctor(ulong u64_0, ulong u64_1);
    // 0x0600080B  slot 65535  RVA 0x03A9D118
    public bool get_isValid();
    // 0x0600080C  slot 5  RVA 0x03A9D138
    public virtual sealed int CompareTo(UnityEngine.Hash128 rhs);
    // 0x0600080D  slot 3  RVA 0x03A9D1BC
    public virtual string ToString();
    // 0x0600080E  slot 65535  RVA 0x03A9D1C8
    private static string Hash128ToStringImpl(UnityEngine.Hash128 hash);
    // 0x0600080F  slot 0  RVA 0x03A9D254
    public virtual bool Equals(object obj);
    // 0x06000810  slot 6  RVA 0x03A9D2FC
    public virtual sealed bool Equals(UnityEngine.Hash128 obj);
    // 0x06000811  slot 2  RVA 0x03A9D318
    public virtual int GetHashCode();
    // 0x06000812  slot 4  RVA 0x03A9D350
    public virtual sealed int CompareTo(object obj);
    // 0x06000813  slot 65535  RVA 0x03A9D2E4
    public static bool op_Equality(UnityEngine.Hash128 hash1, UnityEngine.Hash128 hash2);
    // 0x06000814  slot 65535  RVA 0x03A9D170
    public static bool op_LessThan(UnityEngine.Hash128 x, UnityEngine.Hash128 y);
    // 0x06000815  slot 65535  RVA 0x03A9D188
    public static bool op_GreaterThan(UnityEngine.Hash128 x, UnityEngine.Hash128 y);
    // 0x06000816  slot 65535  RVA 0x03A9D214
    private static string Hash128ToStringImpl_Injected(UnityEngine.Hash128 hash);
    // 0x170001D5
    public T isValid { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000DA
  public sealed interface HashUtilities
  {
    // 0x06000817  slot 65535  RVA 0x03A9D4E4
    public static void AppendHash(UnityEngine.Hash128 inHash, UnityEngine.Hash128 outHash);
  }
}

namespace UnityEngine
{
  // token 0x020000DB
  public sealed interface HashUnsafeUtilities
  {
    // 0x06000818  slot 65535  RVA 0x03A9D400
    public static void ComputeHash128(void* data, ulong dataSize, ulong* hash1, ulong* hash2);
    // 0x06000819  slot 65535  RVA 0x03A9D48C
    public static void ComputeHash128(void* data, ulong dataSize, UnityEngine.Hash128* hash);
  }
}

  // token 0x020000DD
  private sealed struct U
  {
    // 0x040002FB
    byte* p8;
    // 0x040002FC
    uint* p32;
    // 0x040002FD
    ulong* p64;
    // 0x040002FE
    ulong i;
    // 0x06000825  slot 65535  RVA 0x04EBF094
    public void .ctor(ushort* p8);
  }

namespace UnityEngine
{
  // token 0x020000DC
  internal sealed interface SpookyHash
  {
    // 0x040002FA
    bool AllowUnalignedRead;
    // 0x0600081A  slot 65535  RVA 0x03628604
    private static bool AttemptDetectAllowUnalignedRead();
    // 0x0600081B  slot 65535  RVA 0x036286E8
    public static void Hash(void* message, ulong length, ulong* hash1, ulong* hash2);
    // 0x0600081C  slot 65535  RVA 0x036293F8
    private static void End(ulong* data, ulong h0, ulong h1, ulong h2, ulong h3, ulong h4, ulong h5, ulong h6, ulong h7, ulong h8, ulong h9, ulong h10, ulong h11);
    // 0x0600081D  slot 65535  RVA 0x03629688
    private static void EndPartial(ulong h0, ulong h1, ulong h2, ulong h3, ulong h4, ulong h5, ulong h6, ulong h7, ulong h8, ulong h9, ulong h10, ulong h11);
    // 0x0600081E  slot 65535  RVA 0x03629920
    private static void Rot64(ulong x, int k);
    // 0x0600081F  slot 65535  RVA 0x03628A84
    private static void Short(void* message, ulong length, ulong* hash1, ulong* hash2);
    // 0x06000820  slot 65535  RVA 0x03629934
    private static void ShortMix(ulong h0, ulong h1, ulong h2, ulong h3);
    // 0x06000821  slot 65535  RVA 0x03629B5C
    private static void ShortEnd(ulong h0, ulong h1, ulong h2, ulong h3);
    // 0x06000822  slot 65535  RVA 0x03628EAC
    private static void Mix(ulong* data, ulong s0, ulong s1, ulong s2, ulong s3, ulong s4, ulong s5, ulong s6, ulong s7, ulong s8, ulong s9, ulong s10, ulong s11);
    // 0x06000823  slot 65535  RVA 0x03629360
    private static void memset(void* dst, int value, ulong numberOfBytes);
    // 0x06000824  slot 65535  RVA 0x03629D64
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x020000DE
  public sealed enum CursorLockMode
  {
    // 0x040002FF
    int value__;
    // 0x04000300
    UnityEngine.CursorLockMode None;
    // 0x04000301
    UnityEngine.CursorLockMode Locked;
    // 0x04000302
    UnityEngine.CursorLockMode Confined;
  }
}

namespace UnityEngine
{
  // token 0x020000DF
  public class Cursor
  {
    // 0x06000826  slot 65535  RVA 0x0324F4B0
    public static UnityEngine.CursorLockMode get_lockState();
    // 0x170001D6
    public T lockState { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000E0
  public sealed enum KeyCode
  {
    // 0x04000303
    int value__;
    // 0x04000304
    UnityEngine.KeyCode None;
    // 0x04000305
    UnityEngine.KeyCode Backspace;
    // 0x04000306
    UnityEngine.KeyCode Delete;
    // 0x04000307
    UnityEngine.KeyCode Tab;
    // 0x04000308
    UnityEngine.KeyCode Clear;
    // 0x04000309
    UnityEngine.KeyCode Return;
    // 0x0400030A
    UnityEngine.KeyCode Pause;
    // 0x0400030B
    UnityEngine.KeyCode Escape;
    // 0x0400030C
    UnityEngine.KeyCode Space;
    // 0x0400030D
    UnityEngine.KeyCode Keypad0;
    // 0x0400030E
    UnityEngine.KeyCode Keypad1;
    // 0x0400030F
    UnityEngine.KeyCode Keypad2;
    // 0x04000310
    UnityEngine.KeyCode Keypad3;
    // 0x04000311
    UnityEngine.KeyCode Keypad4;
    // 0x04000312
    UnityEngine.KeyCode Keypad5;
    // 0x04000313
    UnityEngine.KeyCode Keypad6;
    // 0x04000314
    UnityEngine.KeyCode Keypad7;
    // 0x04000315
    UnityEngine.KeyCode Keypad8;
    // 0x04000316
    UnityEngine.KeyCode Keypad9;
    // 0x04000317
    UnityEngine.KeyCode KeypadPeriod;
    // 0x04000318
    UnityEngine.KeyCode KeypadDivide;
    // 0x04000319
    UnityEngine.KeyCode KeypadMultiply;
    // 0x0400031A
    UnityEngine.KeyCode KeypadMinus;
    // 0x0400031B
    UnityEngine.KeyCode KeypadPlus;
    // 0x0400031C
    UnityEngine.KeyCode KeypadEnter;
    // 0x0400031D
    UnityEngine.KeyCode KeypadEquals;
    // 0x0400031E
    UnityEngine.KeyCode UpArrow;
    // 0x0400031F
    UnityEngine.KeyCode DownArrow;
    // 0x04000320
    UnityEngine.KeyCode RightArrow;
    // 0x04000321
    UnityEngine.KeyCode LeftArrow;
    // 0x04000322
    UnityEngine.KeyCode Insert;
    // 0x04000323
    UnityEngine.KeyCode Home;
    // 0x04000324
    UnityEngine.KeyCode End;
    // 0x04000325
    UnityEngine.KeyCode PageUp;
    // 0x04000326
    UnityEngine.KeyCode PageDown;
    // 0x04000327
    UnityEngine.KeyCode F1;
    // 0x04000328
    UnityEngine.KeyCode F2;
    // 0x04000329
    UnityEngine.KeyCode F3;
    // 0x0400032A
    UnityEngine.KeyCode F4;
    // 0x0400032B
    UnityEngine.KeyCode F5;
    // 0x0400032C
    UnityEngine.KeyCode F6;
    // 0x0400032D
    UnityEngine.KeyCode F7;
    // 0x0400032E
    UnityEngine.KeyCode F8;
    // 0x0400032F
    UnityEngine.KeyCode F9;
    // 0x04000330
    UnityEngine.KeyCode F10;
    // 0x04000331
    UnityEngine.KeyCode F11;
    // 0x04000332
    UnityEngine.KeyCode F12;
    // 0x04000333
    UnityEngine.KeyCode F13;
    // 0x04000334
    UnityEngine.KeyCode F14;
    // 0x04000335
    UnityEngine.KeyCode F15;
    // 0x04000336
    UnityEngine.KeyCode Alpha0;
    // 0x04000337
    UnityEngine.KeyCode Alpha1;
    // 0x04000338
    UnityEngine.KeyCode Alpha2;
    // 0x04000339
    UnityEngine.KeyCode Alpha3;
    // 0x0400033A
    UnityEngine.KeyCode Alpha4;
    // 0x0400033B
    UnityEngine.KeyCode Alpha5;
    // 0x0400033C
    UnityEngine.KeyCode Alpha6;
    // 0x0400033D
    UnityEngine.KeyCode Alpha7;
    // 0x0400033E
    UnityEngine.KeyCode Alpha8;
    // 0x0400033F
    UnityEngine.KeyCode Alpha9;
    // 0x04000340
    UnityEngine.KeyCode Exclaim;
    // 0x04000341
    UnityEngine.KeyCode DoubleQuote;
    // 0x04000342
    UnityEngine.KeyCode Hash;
    // 0x04000343
    UnityEngine.KeyCode Dollar;
    // 0x04000344
    UnityEngine.KeyCode Percent;
    // 0x04000345
    UnityEngine.KeyCode Ampersand;
    // 0x04000346
    UnityEngine.KeyCode Quote;
    // 0x04000347
    UnityEngine.KeyCode LeftParen;
    // 0x04000348
    UnityEngine.KeyCode RightParen;
    // 0x04000349
    UnityEngine.KeyCode Asterisk;
    // 0x0400034A
    UnityEngine.KeyCode Plus;
    // 0x0400034B
    UnityEngine.KeyCode Comma;
    // 0x0400034C
    UnityEngine.KeyCode Minus;
    // 0x0400034D
    UnityEngine.KeyCode Period;
    // 0x0400034E
    UnityEngine.KeyCode Slash;
    // 0x0400034F
    UnityEngine.KeyCode Colon;
    // 0x04000350
    UnityEngine.KeyCode Semicolon;
    // 0x04000351
    UnityEngine.KeyCode Less;
    // 0x04000352
    UnityEngine.KeyCode Equals;
    // 0x04000353
    UnityEngine.KeyCode Greater;
    // 0x04000354
    UnityEngine.KeyCode Question;
    // 0x04000355
    UnityEngine.KeyCode At;
    // 0x04000356
    UnityEngine.KeyCode LeftBracket;
    // 0x04000357
    UnityEngine.KeyCode Backslash;
    // 0x04000358
    UnityEngine.KeyCode RightBracket;
    // 0x04000359
    UnityEngine.KeyCode Caret;
    // 0x0400035A
    UnityEngine.KeyCode Underscore;
    // 0x0400035B
    UnityEngine.KeyCode BackQuote;
    // 0x0400035C
    UnityEngine.KeyCode A;
    // 0x0400035D
    UnityEngine.KeyCode B;
    // 0x0400035E
    UnityEngine.KeyCode C;
    // 0x0400035F
    UnityEngine.KeyCode D;
    // 0x04000360
    UnityEngine.KeyCode E;
    // 0x04000361
    UnityEngine.KeyCode F;
    // 0x04000362
    UnityEngine.KeyCode G;
    // 0x04000363
    UnityEngine.KeyCode H;
    // 0x04000364
    UnityEngine.KeyCode I;
    // 0x04000365
    UnityEngine.KeyCode J;
    // 0x04000366
    UnityEngine.KeyCode K;
    // 0x04000367
    UnityEngine.KeyCode L;
    // 0x04000368
    UnityEngine.KeyCode M;
    // 0x04000369
    UnityEngine.KeyCode N;
    // 0x0400036A
    UnityEngine.KeyCode O;
    // 0x0400036B
    UnityEngine.KeyCode P;
    // 0x0400036C
    UnityEngine.KeyCode Q;
    // 0x0400036D
    UnityEngine.KeyCode R;
    // 0x0400036E
    UnityEngine.KeyCode S;
    // 0x0400036F
    UnityEngine.KeyCode T;
    // 0x04000370
    UnityEngine.KeyCode U;
    // 0x04000371
    UnityEngine.KeyCode V;
    // 0x04000372
    UnityEngine.KeyCode W;
    // 0x04000373
    UnityEngine.KeyCode X;
    // 0x04000374
    UnityEngine.KeyCode Y;
    // 0x04000375
    UnityEngine.KeyCode Z;
    // 0x04000376
    UnityEngine.KeyCode LeftCurlyBracket;
    // 0x04000377
    UnityEngine.KeyCode Pipe;
    // 0x04000378
    UnityEngine.KeyCode RightCurlyBracket;
    // 0x04000379
    UnityEngine.KeyCode Tilde;
    // 0x0400037A
    UnityEngine.KeyCode Numlock;
    // 0x0400037B
    UnityEngine.KeyCode CapsLock;
    // 0x0400037C
    UnityEngine.KeyCode ScrollLock;
    // 0x0400037D
    UnityEngine.KeyCode RightShift;
    // 0x0400037E
    UnityEngine.KeyCode LeftShift;
    // 0x0400037F
    UnityEngine.KeyCode RightControl;
    // 0x04000380
    UnityEngine.KeyCode LeftControl;
    // 0x04000381
    UnityEngine.KeyCode RightAlt;
    // 0x04000382
    UnityEngine.KeyCode LeftAlt;
    // 0x04000383
    UnityEngine.KeyCode LeftCommand;
    // 0x04000384
    UnityEngine.KeyCode LeftApple;
    // 0x04000385
    UnityEngine.KeyCode LeftWindows;
    // 0x04000386
    UnityEngine.KeyCode RightCommand;
    // 0x04000387
    UnityEngine.KeyCode RightApple;
    // 0x04000388
    UnityEngine.KeyCode RightWindows;
    // 0x04000389
    UnityEngine.KeyCode AltGr;
    // 0x0400038A
    UnityEngine.KeyCode Help;
    // 0x0400038B
    UnityEngine.KeyCode Print;
    // 0x0400038C
    UnityEngine.KeyCode SysReq;
    // 0x0400038D
    UnityEngine.KeyCode Break;
    // 0x0400038E
    UnityEngine.KeyCode Menu;
    // 0x0400038F
    UnityEngine.KeyCode Mouse0;
    // 0x04000390
    UnityEngine.KeyCode Mouse1;
    // 0x04000391
    UnityEngine.KeyCode Mouse2;
    // 0x04000392
    UnityEngine.KeyCode Mouse3;
    // 0x04000393
    UnityEngine.KeyCode Mouse4;
    // 0x04000394
    UnityEngine.KeyCode Mouse5;
    // 0x04000395
    UnityEngine.KeyCode Mouse6;
    // 0x04000396
    UnityEngine.KeyCode JoystickButton0;
    // 0x04000397
    UnityEngine.KeyCode JoystickButton1;
    // 0x04000398
    UnityEngine.KeyCode JoystickButton2;
    // 0x04000399
    UnityEngine.KeyCode JoystickButton3;
    // 0x0400039A
    UnityEngine.KeyCode JoystickButton4;
    // 0x0400039B
    UnityEngine.KeyCode JoystickButton5;
    // 0x0400039C
    UnityEngine.KeyCode JoystickButton6;
    // 0x0400039D
    UnityEngine.KeyCode JoystickButton7;
    // 0x0400039E
    UnityEngine.KeyCode JoystickButton8;
    // 0x0400039F
    UnityEngine.KeyCode JoystickButton9;
    // 0x040003A0
    UnityEngine.KeyCode JoystickButton10;
    // 0x040003A1
    UnityEngine.KeyCode JoystickButton11;
    // 0x040003A2
    UnityEngine.KeyCode JoystickButton12;
    // 0x040003A3
    UnityEngine.KeyCode JoystickButton13;
    // 0x040003A4
    UnityEngine.KeyCode JoystickButton14;
    // 0x040003A5
    UnityEngine.KeyCode JoystickButton15;
    // 0x040003A6
    UnityEngine.KeyCode JoystickButton16;
    // 0x040003A7
    UnityEngine.KeyCode JoystickButton17;
    // 0x040003A8
    UnityEngine.KeyCode JoystickButton18;
    // 0x040003A9
    UnityEngine.KeyCode JoystickButton19;
    // 0x040003AA
    UnityEngine.KeyCode Joystick1Button0;
    // 0x040003AB
    UnityEngine.KeyCode Joystick1Button1;
    // 0x040003AC
    UnityEngine.KeyCode Joystick1Button2;
    // 0x040003AD
    UnityEngine.KeyCode Joystick1Button3;
    // 0x040003AE
    UnityEngine.KeyCode Joystick1Button4;
    // 0x040003AF
    UnityEngine.KeyCode Joystick1Button5;
    // 0x040003B0
    UnityEngine.KeyCode Joystick1Button6;
    // 0x040003B1
    UnityEngine.KeyCode Joystick1Button7;
    // 0x040003B2
    UnityEngine.KeyCode Joystick1Button8;
    // 0x040003B3
    UnityEngine.KeyCode Joystick1Button9;
    // 0x040003B4
    UnityEngine.KeyCode Joystick1Button10;
    // 0x040003B5
    UnityEngine.KeyCode Joystick1Button11;
    // 0x040003B6
    UnityEngine.KeyCode Joystick1Button12;
    // 0x040003B7
    UnityEngine.KeyCode Joystick1Button13;
    // 0x040003B8
    UnityEngine.KeyCode Joystick1Button14;
    // 0x040003B9
    UnityEngine.KeyCode Joystick1Button15;
    // 0x040003BA
    UnityEngine.KeyCode Joystick1Button16;
    // 0x040003BB
    UnityEngine.KeyCode Joystick1Button17;
    // 0x040003BC
    UnityEngine.KeyCode Joystick1Button18;
    // 0x040003BD
    UnityEngine.KeyCode Joystick1Button19;
    // 0x040003BE
    UnityEngine.KeyCode Joystick2Button0;
    // 0x040003BF
    UnityEngine.KeyCode Joystick2Button1;
    // 0x040003C0
    UnityEngine.KeyCode Joystick2Button2;
    // 0x040003C1
    UnityEngine.KeyCode Joystick2Button3;
    // 0x040003C2
    UnityEngine.KeyCode Joystick2Button4;
    // 0x040003C3
    UnityEngine.KeyCode Joystick2Button5;
    // 0x040003C4
    UnityEngine.KeyCode Joystick2Button6;
    // 0x040003C5
    UnityEngine.KeyCode Joystick2Button7;
    // 0x040003C6
    UnityEngine.KeyCode Joystick2Button8;
    // 0x040003C7
    UnityEngine.KeyCode Joystick2Button9;
    // 0x040003C8
    UnityEngine.KeyCode Joystick2Button10;
    // 0x040003C9
    UnityEngine.KeyCode Joystick2Button11;
    // 0x040003CA
    UnityEngine.KeyCode Joystick2Button12;
    // 0x040003CB
    UnityEngine.KeyCode Joystick2Button13;
    // 0x040003CC
    UnityEngine.KeyCode Joystick2Button14;
    // 0x040003CD
    UnityEngine.KeyCode Joystick2Button15;
    // 0x040003CE
    UnityEngine.KeyCode Joystick2Button16;
    // 0x040003CF
    UnityEngine.KeyCode Joystick2Button17;
    // 0x040003D0
    UnityEngine.KeyCode Joystick2Button18;
    // 0x040003D1
    UnityEngine.KeyCode Joystick2Button19;
    // 0x040003D2
    UnityEngine.KeyCode Joystick3Button0;
    // 0x040003D3
    UnityEngine.KeyCode Joystick3Button1;
    // 0x040003D4
    UnityEngine.KeyCode Joystick3Button2;
    // 0x040003D5
    UnityEngine.KeyCode Joystick3Button3;
    // 0x040003D6
    UnityEngine.KeyCode Joystick3Button4;
    // 0x040003D7
    UnityEngine.KeyCode Joystick3Button5;
    // 0x040003D8
    UnityEngine.KeyCode Joystick3Button6;
    // 0x040003D9
    UnityEngine.KeyCode Joystick3Button7;
    // 0x040003DA
    UnityEngine.KeyCode Joystick3Button8;
    // 0x040003DB
    UnityEngine.KeyCode Joystick3Button9;
    // 0x040003DC
    UnityEngine.KeyCode Joystick3Button10;
    // 0x040003DD
    UnityEngine.KeyCode Joystick3Button11;
    // 0x040003DE
    UnityEngine.KeyCode Joystick3Button12;
    // 0x040003DF
    UnityEngine.KeyCode Joystick3Button13;
    // 0x040003E0
    UnityEngine.KeyCode Joystick3Button14;
    // 0x040003E1
    UnityEngine.KeyCode Joystick3Button15;
    // 0x040003E2
    UnityEngine.KeyCode Joystick3Button16;
    // 0x040003E3
    UnityEngine.KeyCode Joystick3Button17;
    // 0x040003E4
    UnityEngine.KeyCode Joystick3Button18;
    // 0x040003E5
    UnityEngine.KeyCode Joystick3Button19;
    // 0x040003E6
    UnityEngine.KeyCode Joystick4Button0;
    // 0x040003E7
    UnityEngine.KeyCode Joystick4Button1;
    // 0x040003E8
    UnityEngine.KeyCode Joystick4Button2;
    // 0x040003E9
    UnityEngine.KeyCode Joystick4Button3;
    // 0x040003EA
    UnityEngine.KeyCode Joystick4Button4;
    // 0x040003EB
    UnityEngine.KeyCode Joystick4Button5;
    // 0x040003EC
    UnityEngine.KeyCode Joystick4Button6;
    // 0x040003ED
    UnityEngine.KeyCode Joystick4Button7;
    // 0x040003EE
    UnityEngine.KeyCode Joystick4Button8;
    // 0x040003EF
    UnityEngine.KeyCode Joystick4Button9;
    // 0x040003F0
    UnityEngine.KeyCode Joystick4Button10;
    // 0x040003F1
    UnityEngine.KeyCode Joystick4Button11;
    // 0x040003F2
    UnityEngine.KeyCode Joystick4Button12;
    // 0x040003F3
    UnityEngine.KeyCode Joystick4Button13;
    // 0x040003F4
    UnityEngine.KeyCode Joystick4Button14;
    // 0x040003F5
    UnityEngine.KeyCode Joystick4Button15;
    // 0x040003F6
    UnityEngine.KeyCode Joystick4Button16;
    // 0x040003F7
    UnityEngine.KeyCode Joystick4Button17;
    // 0x040003F8
    UnityEngine.KeyCode Joystick4Button18;
    // 0x040003F9
    UnityEngine.KeyCode Joystick4Button19;
    // 0x040003FA
    UnityEngine.KeyCode Joystick5Button0;
    // 0x040003FB
    UnityEngine.KeyCode Joystick5Button1;
    // 0x040003FC
    UnityEngine.KeyCode Joystick5Button2;
    // 0x040003FD
    UnityEngine.KeyCode Joystick5Button3;
    // 0x040003FE
    UnityEngine.KeyCode Joystick5Button4;
    // 0x040003FF
    UnityEngine.KeyCode Joystick5Button5;
    // 0x04000400
    UnityEngine.KeyCode Joystick5Button6;
    // 0x04000401
    UnityEngine.KeyCode Joystick5Button7;
    // 0x04000402
    UnityEngine.KeyCode Joystick5Button8;
    // 0x04000403
    UnityEngine.KeyCode Joystick5Button9;
    // 0x04000404
    UnityEngine.KeyCode Joystick5Button10;
    // 0x04000405
    UnityEngine.KeyCode Joystick5Button11;
    // 0x04000406
    UnityEngine.KeyCode Joystick5Button12;
    // 0x04000407
    UnityEngine.KeyCode Joystick5Button13;
    // 0x04000408
    UnityEngine.KeyCode Joystick5Button14;
    // 0x04000409
    UnityEngine.KeyCode Joystick5Button15;
    // 0x0400040A
    UnityEngine.KeyCode Joystick5Button16;
    // 0x0400040B
    UnityEngine.KeyCode Joystick5Button17;
    // 0x0400040C
    UnityEngine.KeyCode Joystick5Button18;
    // 0x0400040D
    UnityEngine.KeyCode Joystick5Button19;
    // 0x0400040E
    UnityEngine.KeyCode Joystick6Button0;
    // 0x0400040F
    UnityEngine.KeyCode Joystick6Button1;
    // 0x04000410
    UnityEngine.KeyCode Joystick6Button2;
    // 0x04000411
    UnityEngine.KeyCode Joystick6Button3;
    // 0x04000412
    UnityEngine.KeyCode Joystick6Button4;
    // 0x04000413
    UnityEngine.KeyCode Joystick6Button5;
    // 0x04000414
    UnityEngine.KeyCode Joystick6Button6;
    // 0x04000415
    UnityEngine.KeyCode Joystick6Button7;
    // 0x04000416
    UnityEngine.KeyCode Joystick6Button8;
    // 0x04000417
    UnityEngine.KeyCode Joystick6Button9;
    // 0x04000418
    UnityEngine.KeyCode Joystick6Button10;
    // 0x04000419
    UnityEngine.KeyCode Joystick6Button11;
    // 0x0400041A
    UnityEngine.KeyCode Joystick6Button12;
    // 0x0400041B
    UnityEngine.KeyCode Joystick6Button13;
    // 0x0400041C
    UnityEngine.KeyCode Joystick6Button14;
    // 0x0400041D
    UnityEngine.KeyCode Joystick6Button15;
    // 0x0400041E
    UnityEngine.KeyCode Joystick6Button16;
    // 0x0400041F
    UnityEngine.KeyCode Joystick6Button17;
    // 0x04000420
    UnityEngine.KeyCode Joystick6Button18;
    // 0x04000421
    UnityEngine.KeyCode Joystick6Button19;
    // 0x04000422
    UnityEngine.KeyCode Joystick7Button0;
    // 0x04000423
    UnityEngine.KeyCode Joystick7Button1;
    // 0x04000424
    UnityEngine.KeyCode Joystick7Button2;
    // 0x04000425
    UnityEngine.KeyCode Joystick7Button3;
    // 0x04000426
    UnityEngine.KeyCode Joystick7Button4;
    // 0x04000427
    UnityEngine.KeyCode Joystick7Button5;
    // 0x04000428
    UnityEngine.KeyCode Joystick7Button6;
    // 0x04000429
    UnityEngine.KeyCode Joystick7Button7;
    // 0x0400042A
    UnityEngine.KeyCode Joystick7Button8;
    // 0x0400042B
    UnityEngine.KeyCode Joystick7Button9;
    // 0x0400042C
    UnityEngine.KeyCode Joystick7Button10;
    // 0x0400042D
    UnityEngine.KeyCode Joystick7Button11;
    // 0x0400042E
    UnityEngine.KeyCode Joystick7Button12;
    // 0x0400042F
    UnityEngine.KeyCode Joystick7Button13;
    // 0x04000430
    UnityEngine.KeyCode Joystick7Button14;
    // 0x04000431
    UnityEngine.KeyCode Joystick7Button15;
    // 0x04000432
    UnityEngine.KeyCode Joystick7Button16;
    // 0x04000433
    UnityEngine.KeyCode Joystick7Button17;
    // 0x04000434
    UnityEngine.KeyCode Joystick7Button18;
    // 0x04000435
    UnityEngine.KeyCode Joystick7Button19;
    // 0x04000436
    UnityEngine.KeyCode Joystick8Button0;
    // 0x04000437
    UnityEngine.KeyCode Joystick8Button1;
    // 0x04000438
    UnityEngine.KeyCode Joystick8Button2;
    // 0x04000439
    UnityEngine.KeyCode Joystick8Button3;
    // 0x0400043A
    UnityEngine.KeyCode Joystick8Button4;
    // 0x0400043B
    UnityEngine.KeyCode Joystick8Button5;
    // 0x0400043C
    UnityEngine.KeyCode Joystick8Button6;
    // 0x0400043D
    UnityEngine.KeyCode Joystick8Button7;
    // 0x0400043E
    UnityEngine.KeyCode Joystick8Button8;
    // 0x0400043F
    UnityEngine.KeyCode Joystick8Button9;
    // 0x04000440
    UnityEngine.KeyCode Joystick8Button10;
    // 0x04000441
    UnityEngine.KeyCode Joystick8Button11;
    // 0x04000442
    UnityEngine.KeyCode Joystick8Button12;
    // 0x04000443
    UnityEngine.KeyCode Joystick8Button13;
    // 0x04000444
    UnityEngine.KeyCode Joystick8Button14;
    // 0x04000445
    UnityEngine.KeyCode Joystick8Button15;
    // 0x04000446
    UnityEngine.KeyCode Joystick8Button16;
    // 0x04000447
    UnityEngine.KeyCode Joystick8Button17;
    // 0x04000448
    UnityEngine.KeyCode Joystick8Button18;
    // 0x04000449
    UnityEngine.KeyCode Joystick8Button19;
  }
}

namespace UnityEngine
{
  // token 0x020000E1
  public interface ILogHandler
  {
    // 0x06000827  slot 0  no body
    public virtual void LogFormat(UnityEngine.LogType logType, UnityEngine.Object context, string format, object[] args);
    // 0x06000828  slot 1  no body
    public virtual void LogException(System.Exception exception, UnityEngine.Object context);
  }
}

namespace UnityEngine
{
  // token 0x020000E2
  public interface ILogger
  {
    // 0x06000829  slot 0  no body
    public virtual UnityEngine.ILogHandler get_logHandler();
    // 0x0600082A  slot 1  no body
    public virtual bool get_logEnabled();
    // 0x0600082B  slot 2  no body
    public virtual void set_logEnabled(bool value);
    // 0x0600082C  slot 3  no body
    public virtual bool IsLogTypeAllowed(UnityEngine.LogType logType);
    // 0x0600082D  slot 4  no body
    public virtual void Log(UnityEngine.LogType logType, object message);
    // 0x0600082E  slot 5  no body
    public virtual void Log(UnityEngine.LogType logType, object message, UnityEngine.Object context);
    // 0x0600082F  slot 6  no body
    public virtual void Log(UnityEngine.LogType logType, string tag, object message, UnityEngine.Object context);
    // 0x06000830  slot 7  no body
    public virtual void LogError(string tag, object message);
    // 0x06000831  slot 8  no body
    public virtual void LogError(string tag, object message, UnityEngine.Object context);
    // 0x06000832  slot 9  no body
    public virtual void LogFormat(UnityEngine.LogType logType, string format, object[] args);
    // 0x06000833  slot 10  no body
    public virtual void LogException(System.Exception exception);
    // 0x170001D7
    public T logHandler { get; set; }
    // 0x170001D8
    public T logEnabled { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000E3
  public class Logger
  {
    // 0x0400044A
    UnityEngine.ILogHandler <logHandler>k__BackingField;
    // 0x0400044B
    bool <logEnabled>k__BackingField;
    // 0x0400044C
    UnityEngine.LogType <filterLogType>k__BackingField;
    // 0x06000834  slot 65535  RVA 0x03AA2758
    public void .ctor(UnityEngine.ILogHandler logHandler);
    // 0x06000835  slot 4  RVA 0x03AA2794
    public virtual sealed UnityEngine.ILogHandler get_logHandler();
    // 0x06000836  slot 17  RVA 0x03AA279C
    public virtual sealed void set_logHandler(UnityEngine.ILogHandler value);
    // 0x06000837  slot 5  RVA 0x03AA27A4
    public virtual sealed bool get_logEnabled();
    // 0x06000838  slot 6  RVA 0x03AA27AC
    public virtual sealed void set_logEnabled(bool value);
    // 0x06000839  slot 18  RVA 0x03AA27B8
    public virtual sealed UnityEngine.LogType get_filterLogType();
    // 0x0600083A  slot 19  RVA 0x03AA27C0
    public virtual sealed void set_filterLogType(UnityEngine.LogType value);
    // 0x0600083B  slot 7  RVA 0x03AA27C8
    public virtual sealed bool IsLogTypeAllowed(UnityEngine.LogType logType);
    // 0x0600083C  slot 65535  RVA 0x03AA2804
    private static string GetString(object message);
    // 0x0600083D  slot 8  RVA 0x03AA2948
    public virtual sealed void Log(UnityEngine.LogType logType, object message);
    // 0x0600083E  slot 9  RVA 0x03AA2AD0
    public virtual sealed void Log(UnityEngine.LogType logType, object message, UnityEngine.Object context);
    // 0x0600083F  slot 10  RVA 0x03AA2C68
    public virtual sealed void Log(UnityEngine.LogType logType, string tag, object message, UnityEngine.Object context);
    // 0x06000840  slot 11  RVA 0x03AA2E2C
    public virtual sealed void LogError(string tag, object message);
    // 0x06000841  slot 12  RVA 0x03AA2FD0
    public virtual sealed void LogError(string tag, object message, UnityEngine.Object context);
    // 0x06000842  slot 14  RVA 0x03AA3184
    public virtual sealed void LogException(System.Exception exception);
    // 0x06000843  slot 16  RVA 0x03AA3260
    public virtual sealed void LogException(System.Exception exception, UnityEngine.Object context);
    // 0x06000844  slot 13  RVA 0x03AA3340
    public virtual sealed void LogFormat(UnityEngine.LogType logType, string format, object[] args);
    // 0x06000845  slot 15  RVA 0x03AA3450
    public virtual sealed void LogFormat(UnityEngine.LogType logType, UnityEngine.Object context, string format, object[] args);
    // 0x170001D9
    public T logHandler { get; set; }
    // 0x170001DA
    public T logEnabled { get; set; }
    // 0x170001DB
    public T filterLogType { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000E4
  internal class UnityLogWriter : System.IO.TextWriter
  {
    // 0x06000846  slot 65535  RVA 0x03639808
    public static void WriteStringToUnityLog(string s);
    // 0x06000847  slot 65535  RVA 0x03639850
    private static void WriteStringToUnityLogImpl(string s);
    // 0x06000848  slot 65535  RVA 0x03639890
    public static void Init();
    // 0x06000849  slot 11  RVA 0x03639978
    public virtual System.Text.Encoding get_Encoding();
    // 0x0600084A  slot 13  RVA 0x03639980
    public virtual void Write(char value);
    // 0x0600084B  slot 19  RVA 0x036399E0
    public virtual void Write(string s);
    // 0x0600084C  slot 15  RVA 0x03639A28
    public virtual void Write(char[] buffer, int index, int count);
    // 0x0600084D  slot 65535  RVA 0x03639914
    public void .ctor();
    // 0x170001DC
    public T Encoding { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000E5
  public sealed struct Color
  {
    // 0x0400044D
    float r;
    // 0x0400044E
    float g;
    // 0x0400044F
    float b;
    // 0x04000450
    float a;
    // 0x0600084E  slot 65535  RVA 0x03244838
    public void .ctor(float r, float g, float b, float a);
    // 0x0600084F  slot 65535  RVA 0x03244844
    public void .ctor(float r, float g, float b);
    // 0x06000850  slot 3  RVA 0x03244858
    public virtual string ToString();
    // 0x06000851  slot 65535  RVA 0x03244AB8
    public string ToString(string format);
    // 0x06000852  slot 5  RVA 0x032448E0
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000853  slot 2  RVA 0x03244B4C
    public virtual int GetHashCode();
    // 0x06000854  slot 0  RVA 0x03244BB4
    public virtual bool Equals(object other);
    // 0x06000855  slot 4  RVA 0x03244C40
    public virtual sealed bool Equals(UnityEngine.Color other);
    // 0x06000856  slot 65535  RVA 0x03244CD0
    public static UnityEngine.Color op_Addition(UnityEngine.Color a, UnityEngine.Color b);
    // 0x06000857  slot 65535  RVA 0x03244CE4
    public static UnityEngine.Color op_Subtraction(UnityEngine.Color a, UnityEngine.Color b);
    // 0x06000858  slot 65535  RVA 0x03244CF8
    public static UnityEngine.Color op_Multiply(UnityEngine.Color a, UnityEngine.Color b);
    // 0x06000859  slot 65535  RVA 0x03244D0C
    public static UnityEngine.Color op_Multiply(UnityEngine.Color a, float b);
    // 0x0600085A  slot 65535  RVA 0x03244D20
    public static UnityEngine.Color op_Multiply(float b, UnityEngine.Color a);
    // 0x0600085B  slot 65535  RVA 0x03244D38
    public static UnityEngine.Color op_Division(UnityEngine.Color a, float b);
    // 0x0600085C  slot 65535  RVA 0x03244D4C
    public static bool op_Equality(UnityEngine.Color lhs, UnityEngine.Color rhs);
    // 0x0600085D  slot 65535  RVA 0x03244DF0
    public static bool op_Inequality(UnityEngine.Color lhs, UnityEngine.Color rhs);
    // 0x0600085E  slot 65535  RVA 0x03244E0C
    public static UnityEngine.Color Lerp(UnityEngine.Color a, UnityEngine.Color b, float t);
    // 0x0600085F  slot 65535  RVA 0x03244E9C
    public static UnityEngine.Color LerpUnclamped(UnityEngine.Color a, UnityEngine.Color b, float t);
    // 0x06000860  slot 65535  RVA 0x03244ED4
    internal UnityEngine.Color RGBMultiplied(float multiplier);
    // 0x06000861  slot 65535  RVA 0x03244EF0
    internal UnityEngine.Color AlphaMultiplied(float multiplier);
    // 0x06000862  slot 65535  RVA 0x03244F04
    internal UnityEngine.Color RGBMultiplied(UnityEngine.Color multiplier);
    // 0x06000863  slot 65535  RVA 0x03244F1C
    public static UnityEngine.Color get_red();
    // 0x06000864  slot 65535  RVA 0x03244F30
    public static UnityEngine.Color get_green();
    // 0x06000865  slot 65535  RVA 0x03244F44
    public static UnityEngine.Color get_blue();
    // 0x06000866  slot 65535  RVA 0x03244F58
    public static UnityEngine.Color get_white();
    // 0x06000867  slot 65535  RVA 0x03244F6C
    public static UnityEngine.Color get_black();
    // 0x06000868  slot 65535  RVA 0x03244F80
    public static UnityEngine.Color get_yellow();
    // 0x06000869  slot 65535  RVA 0x03244F9C
    public static UnityEngine.Color get_cyan();
    // 0x0600086A  slot 65535  RVA 0x03244FB0
    public static UnityEngine.Color get_magenta();
    // 0x0600086B  slot 65535  RVA 0x03244FC4
    public static UnityEngine.Color get_gray();
    // 0x0600086C  slot 65535  RVA 0x03244FD8
    public static UnityEngine.Color get_grey();
    // 0x0600086D  slot 65535  RVA 0x03244FEC
    public static UnityEngine.Color get_clear();
    // 0x0600086E  slot 65535  RVA 0x03245000
    public float get_grayscale();
    // 0x0600086F  slot 65535  RVA 0x03245038
    public UnityEngine.Color get_linear();
    // 0x06000870  slot 65535  RVA 0x032450A0
    public UnityEngine.Color get_gamma();
    // 0x06000871  slot 65535  RVA 0x03245108
    public float get_maxColorComponent();
    // 0x06000872  slot 65535  RVA 0x03244B84
    public static UnityEngine.Vector4 op_Implicit(UnityEngine.Color c);
    // 0x06000873  slot 65535  RVA 0x03245138
    public static UnityEngine.Color op_Implicit(UnityEngine.Vector4 v);
    // 0x06000874  slot 65535  RVA 0x0324513C
    public float get_Item(int index);
    // 0x06000875  slot 65535  RVA 0x03245214
    public void set_Item(int index, float value);
    // 0x06000876  slot 65535  RVA 0x032452EC
    public static void RGBToHSV(UnityEngine.Color rgbColor, float H, float S, float V);
    // 0x06000877  slot 65535  RVA 0x03245404
    private static void RGBToHSVHelper(float offset, float dominantcolor, float colorone, float colortwo, float H, float S, float V);
    // 0x06000878  slot 65535  RVA 0x03245474
    public static UnityEngine.Color HSVToRGB(float H, float S, float V);
    // 0x06000879  slot 65535  RVA 0x0324547C
    public static UnityEngine.Color HSVToRGB(float H, float S, float V, bool hdr);
    // 0x170001DD
    public ReturnType red { get; set; }
    // 0x170001DE
    public ReturnType green { get; set; }
    // 0x170001DF
    public ReturnType blue { get; set; }
    // 0x170001E0
    public ReturnType white { get; set; }
    // 0x170001E1
    public ReturnType black { get; set; }
    // 0x170001E2
    public T yellow { get; set; }
    // 0x170001E3
    public T cyan { get; set; }
    // 0x170001E4
    public FieldType magenta { get; set; }
    // 0x170001E5
    public FieldType gray { get; set; }
    // 0x170001E6
    public FieldType grey { get; set; }
    // 0x170001E7
    public FieldType clear { get; set; }
    // 0x170001E8
    public T grayscale { get; set; }
    // 0x170001E9
    public U linear { get; set; }
    // 0x170001EA
    public T gamma { get; set; }
    // 0x170001EB
    public T maxColorComponent { get; set; }
    // 0x170001EC
    public T Item { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000E6
  public sealed struct Color32
  {
    // 0x04000451
    int rgba;
    // 0x04000452
    byte r;
    // 0x04000453
    byte g;
    // 0x04000454
    byte b;
    // 0x04000455
    byte a;
    // 0x0600087A  slot 65535  RVA 0x0324560C
    public void .ctor(byte r, byte g, byte b, byte a);
    // 0x0600087B  slot 65535  RVA 0x03245620
    public static UnityEngine.Color32 op_Implicit(UnityEngine.Color c);
    // 0x0600087C  slot 65535  RVA 0x032458B4
    public static UnityEngine.Color op_Implicit(UnityEngine.Color32 c);
    // 0x0600087D  slot 3  RVA 0x032458F0
    public virtual string ToString();
    // 0x0600087E  slot 4  RVA 0x03245978
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

namespace UnityEngine
{
  // token 0x020000E7
  public class ColorUtility
  {
    // 0x0600087F  slot 65535  RVA 0x03245B78
    internal static bool DoTryParseHtmlColor(string htmlString, UnityEngine.Color32 color);
    // 0x06000880  slot 65535  RVA 0x03245BC8
    public static bool TryParseHtmlString(string htmlString, UnityEngine.Color color);
    // 0x06000881  slot 65535  RVA 0x03245C80
    public static string ToHtmlStringRGBA(UnityEngine.Color color);
  }
}

namespace UnityEngine
{
  // token 0x020000E8
  public sealed struct GradientColorKey
  {
    // 0x04000456
    UnityEngine.Color color;
    // 0x04000457
    float time;
  }
}

namespace UnityEngine
{
  // token 0x020000E9
  public sealed struct GradientAlphaKey
  {
    // 0x04000458
    float alpha;
    // 0x04000459
    float time;
  }
}

namespace UnityEngine
{
  // token 0x020000EA
  public sealed enum GradientMode
  {
    // 0x0400045A
    int value__;
    // 0x0400045B
    UnityEngine.GradientMode Blend;
    // 0x0400045C
    UnityEngine.GradientMode Fixed;
  }
}

namespace UnityEngine
{
  // token 0x020000EB
  public class Gradient
  {
    // 0x0400045D
    System.IntPtr m_Ptr;
    // 0x06000882  slot 65535  RVA 0x03A9A8D4
    private static System.IntPtr Init();
    // 0x06000883  slot 65535  RVA 0x03A9A908
    private void Cleanup();
    // 0x06000884  slot 65535  RVA 0x03A9A948
    private bool Internal_Equals(System.IntPtr other);
    // 0x06000885  slot 65535  RVA 0x03A9A998
    public void .ctor();
    // 0x06000886  slot 1  RVA 0x03A9A9E4
    protected virtual void Finalize();
    // 0x06000887  slot 65535  RVA 0x03A9AA70
    public UnityEngine.Color Evaluate(float time);
    // 0x06000888  slot 65535  RVA 0x03A9AB3C
    public UnityEngine.GradientColorKey[] get_colorKeys();
    // 0x06000889  slot 65535  RVA 0x03A9AB7C
    public void set_colorKeys(UnityEngine.GradientColorKey[] value);
    // 0x0600088A  slot 65535  RVA 0x03A9ABCC
    public UnityEngine.GradientAlphaKey[] get_alphaKeys();
    // 0x0600088B  slot 65535  RVA 0x03A9AC0C
    public void set_alphaKeys(UnityEngine.GradientAlphaKey[] value);
    // 0x0600088C  slot 65535  RVA 0x03A9AC5C
    public UnityEngine.GradientMode get_mode();
    // 0x0600088D  slot 65535  RVA 0x03A9AC9C
    public void set_mode(UnityEngine.GradientMode value);
    // 0x0600088E  slot 0  RVA 0x03A9ACEC
    public virtual bool Equals(object o);
    // 0x0600088F  slot 4  RVA 0x03A9ADC4
    public virtual sealed bool Equals(UnityEngine.Gradient other);
    // 0x06000890  slot 2  RVA 0x03A9AE90
    public virtual int GetHashCode();
    // 0x06000891  slot 65535  RVA 0x03A9AADC
    private void Evaluate_Injected(float time, UnityEngine.Color ret);
    // 0x170001ED
    public T colorKeys { get; set; }
    // 0x170001EE
    public T alphaKeys { get; set; }
    // 0x170001EF
    public T mode { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000EC
  public sealed struct Matrix4x4
  {
    // 0x0400045E
    float m00;
    // 0x0400045F
    float m10;
    // 0x04000460
    float m20;
    // 0x04000461
    float m30;
    // 0x04000462
    float m01;
    // 0x04000463
    float m11;
    // 0x04000464
    float m21;
    // 0x04000465
    float m31;
    // 0x04000466
    float m02;
    // 0x04000467
    float m12;
    // 0x04000468
    float m22;
    // 0x04000469
    float m32;
    // 0x0400046A
    float m03;
    // 0x0400046B
    float m13;
    // 0x0400046C
    float m23;
    // 0x0400046D
    float m33;
    // 0x0400046E
    UnityEngine.Matrix4x4 zeroMatrix;
    // 0x0400046F
    UnityEngine.Matrix4x4 identityMatrix;
    // 0x06000892  slot 65535  RVA 0x03AAA3C0
    private UnityEngine.Quaternion GetRotation();
    // 0x06000893  slot 65535  RVA 0x03AAA46C
    private UnityEngine.Vector3 GetLossyScale();
    // 0x06000894  slot 65535  RVA 0x03AAA51C
    private bool IsIdentity();
    // 0x06000895  slot 65535  RVA 0x03AAA59C
    public UnityEngine.Quaternion get_rotation();
    // 0x06000896  slot 65535  RVA 0x03AAA5A0
    public UnityEngine.Vector3 get_lossyScale();
    // 0x06000897  slot 65535  RVA 0x03AAA5A4
    public bool get_isIdentity();
    // 0x06000898  slot 65535  RVA 0x03AAA5E4
    public static UnityEngine.Matrix4x4 TRS(UnityEngine.Vector3 pos, UnityEngine.Quaternion q, UnityEngine.Vector3 s);
    // 0x06000899  slot 65535  RVA 0x03AAA6E0
    public void SetTRS(UnityEngine.Vector3 pos, UnityEngine.Quaternion q, UnityEngine.Vector3 s);
    // 0x0600089A  slot 65535  RVA 0x03AAA72C
    public static UnityEngine.Matrix4x4 Inverse(UnityEngine.Matrix4x4 m);
    // 0x0600089B  slot 65535  RVA 0x03AAA7F4
    public UnityEngine.Matrix4x4 get_inverse();
    // 0x0600089C  slot 65535  RVA 0x03AAA888
    public static UnityEngine.Matrix4x4 Transpose(UnityEngine.Matrix4x4 m);
    // 0x0600089D  slot 65535  RVA 0x03AAA950
    public UnityEngine.Matrix4x4 get_transpose();
    // 0x0600089E  slot 65535  RVA 0x03AAA9E4
    public static UnityEngine.Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar);
    // 0x0600089F  slot 65535  RVA 0x03AAAB1C
    public static UnityEngine.Matrix4x4 Perspective(float fov, float aspect, float zNear, float zFar);
    // 0x060008A0  slot 65535  RVA 0x03AAAC24
    public static UnityEngine.Matrix4x4 LookAt(UnityEngine.Vector3 from, UnityEngine.Vector3 to, UnityEngine.Vector3 up);
    // 0x060008A1  slot 65535  RVA 0x03AAAD20
    public void .ctor(UnityEngine.Vector4 column0, UnityEngine.Vector4 column1, UnityEngine.Vector4 column2, UnityEngine.Vector4 column3);
    // 0x060008A2  slot 65535  RVA 0x03AAAD3C
    public float get_Item(int row, int column);
    // 0x060008A3  slot 65535  RVA 0x03AAAE34
    public void set_Item(int row, int column, float value);
    // 0x060008A4  slot 65535  RVA 0x03AAAD44
    public float get_Item(int index);
    // 0x060008A5  slot 65535  RVA 0x03AAAE3C
    public void set_Item(int index, float value);
    // 0x060008A6  slot 2  RVA 0x03AAAF2C
    public virtual int GetHashCode();
    // 0x060008A7  slot 0  RVA 0x03AAB0BC
    public virtual bool Equals(object other);
    // 0x060008A8  slot 4  RVA 0x03AAB158
    public virtual sealed bool Equals(UnityEngine.Matrix4x4 other);
    // 0x060008A9  slot 65535  RVA 0x03A99B70
    public static UnityEngine.Matrix4x4 op_Multiply(UnityEngine.Matrix4x4 lhs, UnityEngine.Matrix4x4 rhs);
    // 0x060008AA  slot 65535  RVA 0x03AAB2B4
    public static UnityEngine.Vector4 op_Multiply(UnityEngine.Matrix4x4 lhs, UnityEngine.Vector4 vector);
    // 0x060008AB  slot 65535  RVA 0x03AAB2E8
    public static bool op_Equality(UnityEngine.Matrix4x4 lhs, UnityEngine.Matrix4x4 rhs);
    // 0x060008AC  slot 65535  RVA 0x03AAB4A0
    public static bool op_Inequality(UnityEngine.Matrix4x4 lhs, UnityEngine.Matrix4x4 rhs);
    // 0x060008AD  slot 65535  RVA 0x03AAAFEC
    public UnityEngine.Vector4 GetColumn(int index);
    // 0x060008AE  slot 65535  RVA 0x03AAB4EC
    public UnityEngine.Vector4 GetRow(int index);
    // 0x060008AF  slot 65535  RVA 0x03AAB5DC
    public void SetColumn(int index, UnityEngine.Vector4 column);
    // 0x060008B0  slot 65535  RVA 0x03AAB658
    public UnityEngine.Vector3 MultiplyPoint(UnityEngine.Vector3 point);
    // 0x060008B1  slot 65535  RVA 0x03AAB6D8
    public UnityEngine.Vector3 MultiplyPoint3x4(UnityEngine.Vector3 point);
    // 0x060008B2  slot 65535  RVA 0x03AAB730
    public UnityEngine.Vector3 MultiplyVector(UnityEngine.Vector3 vector);
    // 0x060008B3  slot 65535  RVA 0x03AAB778
    public static UnityEngine.Matrix4x4 Translate(UnityEngine.Vector3 vector);
    // 0x060008B4  slot 65535  RVA 0x03AAB7AC
    public static UnityEngine.Matrix4x4 Rotate(UnityEngine.Quaternion q);
    // 0x060008B5  slot 65535  RVA 0x03AAB844
    public static UnityEngine.Matrix4x4 get_zero();
    // 0x060008B6  slot 65535  RVA 0x03AAB8A0
    public static UnityEngine.Matrix4x4 get_identity();
    // 0x060008B7  slot 3  RVA 0x03AAB8FC
    public virtual string ToString();
    // 0x060008B8  slot 5  RVA 0x03AAB984
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060008B9  slot 65535  RVA 0x03AABE5C
    private static void .cctor();
    // 0x060008BA  slot 65535  RVA 0x03AAA41C
    private static void GetRotation_Injected(UnityEngine.Matrix4x4 _unity_self, UnityEngine.Quaternion ret);
    // 0x060008BB  slot 65535  RVA 0x03AAA4CC
    private static void GetLossyScale_Injected(UnityEngine.Matrix4x4 _unity_self, UnityEngine.Vector3 ret);
    // 0x060008BC  slot 65535  RVA 0x03AAA55C
    private static bool IsIdentity_Injected(UnityEngine.Matrix4x4 _unity_self);
    // 0x060008BD  slot 65535  RVA 0x03AAA678
    private static void TRS_Injected(UnityEngine.Vector3 pos, UnityEngine.Quaternion q, UnityEngine.Vector3 s, UnityEngine.Matrix4x4 ret);
    // 0x060008BE  slot 65535  RVA 0x03AAA7A4
    private static void Inverse_Injected(UnityEngine.Matrix4x4 m, UnityEngine.Matrix4x4 ret);
    // 0x060008BF  slot 65535  RVA 0x03AAA900
    private static void Transpose_Injected(UnityEngine.Matrix4x4 m, UnityEngine.Matrix4x4 ret);
    // 0x060008C0  slot 65535  RVA 0x03AAAA94
    private static void Ortho_Injected(float left, float right, float bottom, float top, float zNear, float zFar, UnityEngine.Matrix4x4 ret);
    // 0x060008C1  slot 65535  RVA 0x03AAABB4
    private static void Perspective_Injected(float fov, float aspect, float zNear, float zFar, UnityEngine.Matrix4x4 ret);
    // 0x060008C2  slot 65535  RVA 0x03AAACB8
    private static void LookAt_Injected(UnityEngine.Vector3 from, UnityEngine.Vector3 to, UnityEngine.Vector3 up, UnityEngine.Matrix4x4 ret);
    // 0x170001F0
    public T rotation { get; set; }
    // 0x170001F1
    public T lossyScale { get; set; }
    // 0x170001F2
    public T isIdentity { get; set; }
    // 0x170001F3
    public T inverse { get; set; }
    // 0x170001F4
    public T transpose { get; set; }
    // 0x170001F5
    public ReturnType Item { get; set; }
    // 0x170001F6
    public FieldType Item { get; set; }
    // 0x170001F7
    public T zero { get; set; }
    // 0x170001F8
    public T identity { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000ED
  public sealed struct Vector3
  {
    // 0x04000470
    float kEpsilon;
    // 0x04000471
    float kEpsilonNormalSqrt;
    // 0x04000472
    float x;
    // 0x04000473
    float y;
    // 0x04000474
    float z;
    // 0x04000475
    UnityEngine.Vector3 zeroVector;
    // 0x04000476
    UnityEngine.Vector3 oneVector;
    // 0x04000477
    UnityEngine.Vector3 upVector;
    // 0x04000478
    UnityEngine.Vector3 downVector;
    // 0x04000479
    UnityEngine.Vector3 leftVector;
    // 0x0400047A
    UnityEngine.Vector3 rightVector;
    // 0x0400047B
    UnityEngine.Vector3 forwardVector;
    // 0x0400047C
    UnityEngine.Vector3 backVector;
    // 0x0400047D
    UnityEngine.Vector3 positiveInfinityVector;
    // 0x0400047E
    UnityEngine.Vector3 negativeInfinityVector;
    // 0x060008C3  slot 65535  RVA 0x0363BFE0
    public static UnityEngine.Vector3 Slerp(UnityEngine.Vector3 a, UnityEngine.Vector3 b, float t);
    // 0x060008C4  slot 65535  RVA 0x0363C0C8
    public static UnityEngine.Vector3 SlerpUnclamped(UnityEngine.Vector3 a, UnityEngine.Vector3 b, float t);
    // 0x060008C5  slot 65535  RVA 0x0363C1B0
    private static void OrthoNormalize2(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x060008C6  slot 65535  RVA 0x0363C200
    public static void OrthoNormalize(UnityEngine.Vector3 normal, UnityEngine.Vector3 tangent);
    // 0x060008C7  slot 65535  RVA 0x0363C250
    private static void OrthoNormalize3(UnityEngine.Vector3 a, UnityEngine.Vector3 b, UnityEngine.Vector3 c);
    // 0x060008C8  slot 65535  RVA 0x0363C2A8
    public static void OrthoNormalize(UnityEngine.Vector3 normal, UnityEngine.Vector3 tangent, UnityEngine.Vector3 binormal);
    // 0x060008C9  slot 65535  RVA 0x0363C300
    public static UnityEngine.Vector3 RotateTowards(UnityEngine.Vector3 current, UnityEngine.Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta);
    // 0x060008CA  slot 65535  RVA 0x0363C3F8
    public static UnityEngine.Vector3 Lerp(UnityEngine.Vector3 a, UnityEngine.Vector3 b, float t);
    // 0x060008CB  slot 65535  RVA 0x0363C468
    public static UnityEngine.Vector3 LerpUnclamped(UnityEngine.Vector3 a, UnityEngine.Vector3 b, float t);
    // 0x060008CC  slot 65535  RVA 0x0363C490
    public static UnityEngine.Vector3 MoveTowards(UnityEngine.Vector3 current, UnityEngine.Vector3 target, float maxDistanceDelta);
    // 0x060008CD  slot 65535  RVA 0x0363C5CC
    public static UnityEngine.Vector3 SmoothDamp(UnityEngine.Vector3 current, UnityEngine.Vector3 target, UnityEngine.Vector3 currentVelocity, float smoothTime, float maxSpeed);
    // 0x060008CE  slot 65535  RVA 0x0363C8FC
    public static UnityEngine.Vector3 SmoothDamp(UnityEngine.Vector3 current, UnityEngine.Vector3 target, UnityEngine.Vector3 currentVelocity, float smoothTime);
    // 0x060008CF  slot 65535  RVA 0x0363C67C
    public static UnityEngine.Vector3 SmoothDamp(UnityEngine.Vector3 current, UnityEngine.Vector3 target, UnityEngine.Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime);
    // 0x060008D0  slot 65535  RVA 0x0363C9AC
    public float get_Item(int index);
    // 0x060008D1  slot 65535  RVA 0x0363CA28
    public void set_Item(int index, float value);
    // 0x060008D2  slot 65535  RVA 0x0363CAA4
    public void .ctor(float x, float y, float z);
    // 0x060008D3  slot 65535  RVA 0x0363CAB0
    public void .ctor(float x, float y);
    // 0x060008D4  slot 65535  RVA 0x0363CABC
    public void Set(float newX, float newY, float newZ);
    // 0x060008D5  slot 65535  RVA 0x0363CAC8
    public static UnityEngine.Vector3 Scale(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x060008D6  slot 65535  RVA 0x0363CAD8
    public void Scale(UnityEngine.Vector3 scale);
    // 0x060008D7  slot 65535  RVA 0x0363CAF8
    public static UnityEngine.Vector3 Cross(UnityEngine.Vector3 lhs, UnityEngine.Vector3 rhs);
    // 0x060008D8  slot 2  RVA 0x03627F24
    public virtual int GetHashCode();
    // 0x060008D9  slot 0  RVA 0x0363CB20
    public virtual bool Equals(object other);
    // 0x060008DA  slot 4  RVA 0x03627DC8
    public virtual sealed bool Equals(UnityEngine.Vector3 other);
    // 0x060008DB  slot 65535  RVA 0x0363CBC4
    public static UnityEngine.Vector3 Reflect(UnityEngine.Vector3 inDirection, UnityEngine.Vector3 inNormal);
    // 0x060008DC  slot 65535  RVA 0x0363CBFC
    public static UnityEngine.Vector3 Normalize(UnityEngine.Vector3 value);
    // 0x060008DD  slot 65535  RVA 0x0363CD0C
    public void Normalize();
    // 0x060008DE  slot 65535  RVA 0x0363CDE0
    public UnityEngine.Vector3 get_normalized();
    // 0x060008DF  slot 65535  RVA 0x0363CDEC
    public static float Dot(UnityEngine.Vector3 lhs, UnityEngine.Vector3 rhs);
    // 0x060008E0  slot 65535  RVA 0x0363CE04
    public static UnityEngine.Vector3 Project(UnityEngine.Vector3 vector, UnityEngine.Vector3 onNormal);
    // 0x060008E1  slot 65535  RVA 0x0363CED0
    public static UnityEngine.Vector3 ProjectOnPlane(UnityEngine.Vector3 vector, UnityEngine.Vector3 planeNormal);
    // 0x060008E2  slot 65535  RVA 0x0363CFAC
    public static float Angle(UnityEngine.Vector3 from, UnityEngine.Vector3 to);
    // 0x060008E3  slot 65535  RVA 0x0363D110
    public static float SignedAngle(UnityEngine.Vector3 from, UnityEngine.Vector3 to, UnityEngine.Vector3 axis);
    // 0x060008E4  slot 65535  RVA 0x0363D1CC
    public static float Distance(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x060008E5  slot 65535  RVA 0x0363D29C
    public static UnityEngine.Vector3 ClampMagnitude(UnityEngine.Vector3 vector, float maxLength);
    // 0x060008E6  slot 65535  RVA 0x0363D374
    public static float Magnitude(UnityEngine.Vector3 vector);
    // 0x060008E7  slot 65535  RVA 0x0363D420
    public float get_magnitude();
    // 0x060008E8  slot 65535  RVA 0x0363D4CC
    public static float SqrMagnitude(UnityEngine.Vector3 vector);
    // 0x060008E9  slot 65535  RVA 0x0363D0F0
    public float get_sqrMagnitude();
    // 0x060008EA  slot 65535  RVA 0x0363D4E4
    public static UnityEngine.Vector3 Min(UnityEngine.Vector3 lhs, UnityEngine.Vector3 rhs);
    // 0x060008EB  slot 65535  RVA 0x0363D55C
    public static UnityEngine.Vector3 Max(UnityEngine.Vector3 lhs, UnityEngine.Vector3 rhs);
    // 0x060008EC  slot 65535  RVA 0x0363CCBC
    public static UnityEngine.Vector3 get_zero();
    // 0x060008ED  slot 65535  RVA 0x0363D5D4
    public static UnityEngine.Vector3 get_one();
    // 0x060008EE  slot 65535  RVA 0x036356B0
    public static UnityEngine.Vector3 get_forward();
    // 0x060008EF  slot 65535  RVA 0x0363D624
    public static UnityEngine.Vector3 get_back();
    // 0x060008F0  slot 65535  RVA 0x036355B4
    public static UnityEngine.Vector3 get_up();
    // 0x060008F1  slot 65535  RVA 0x0363D674
    public static UnityEngine.Vector3 get_down();
    // 0x060008F2  slot 65535  RVA 0x0363D6C4
    public static UnityEngine.Vector3 get_left();
    // 0x060008F3  slot 65535  RVA 0x036354B8
    public static UnityEngine.Vector3 get_right();
    // 0x060008F4  slot 65535  RVA 0x0363D714
    public static UnityEngine.Vector3 get_positiveInfinity();
    // 0x060008F5  slot 65535  RVA 0x0363D764
    public static UnityEngine.Vector3 get_negativeInfinity();
    // 0x060008F6  slot 65535  RVA 0x0363D7B4
    public static UnityEngine.Vector3 op_Addition(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x060008F7  slot 65535  RVA 0x0363D7C4
    public static UnityEngine.Vector3 op_Subtraction(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x060008F8  slot 65535  RVA 0x0363D7D4
    public static UnityEngine.Vector3 op_UnaryNegation(UnityEngine.Vector3 a);
    // 0x060008F9  slot 65535  RVA 0x0363D7E4
    public static UnityEngine.Vector3 op_Multiply(UnityEngine.Vector3 a, float d);
    // 0x060008FA  slot 65535  RVA 0x0363D7F4
    public static UnityEngine.Vector3 op_Multiply(float d, UnityEngine.Vector3 a);
    // 0x060008FB  slot 65535  RVA 0x0363D808
    public static UnityEngine.Vector3 op_Division(UnityEngine.Vector3 a, float d);
    // 0x060008FC  slot 65535  RVA 0x0363D818
    public static bool op_Equality(UnityEngine.Vector3 lhs, UnityEngine.Vector3 rhs);
    // 0x060008FD  slot 65535  RVA 0x0363D84C
    public static bool op_Inequality(UnityEngine.Vector3 lhs, UnityEngine.Vector3 rhs);
    // 0x060008FE  slot 3  RVA 0x0363D880
    public virtual string ToString();
    // 0x060008FF  slot 65535  RVA 0x0363DAA0
    public string ToString(string format);
    // 0x06000900  slot 5  RVA 0x0363D908
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000901  slot 65535  RVA 0x0363DB34
    public static UnityEngine.Vector3 get_fwd();
    // 0x06000902  slot 65535  RVA 0x0363DB44
    public static float AngleBetween(UnityEngine.Vector3 from, UnityEngine.Vector3 to);
    // 0x06000903  slot 65535  RVA 0x0363DC2C
    public static UnityEngine.Vector3 Exclude(UnityEngine.Vector3 excludeThis, UnityEngine.Vector3 fromThat);
    // 0x06000904  slot 65535  RVA 0x0363DC54
    private static void .cctor();
    // 0x06000905  slot 65535  RVA 0x0363C060
    private static void Slerp_Injected(UnityEngine.Vector3 a, UnityEngine.Vector3 b, float t, UnityEngine.Vector3 ret);
    // 0x06000906  slot 65535  RVA 0x0363C148
    private static void SlerpUnclamped_Injected(UnityEngine.Vector3 a, UnityEngine.Vector3 b, float t, UnityEngine.Vector3 ret);
    // 0x06000907  slot 65535  RVA 0x0363C388
    private static void RotateTowards_Injected(UnityEngine.Vector3 current, UnityEngine.Vector3 target, float maxRadiansDelta, float maxMagnitudeDelta, UnityEngine.Vector3 ret);
    // 0x170001F9
    public ArrayType Item { get; set; }
    // 0x170001FA
    public T normalized { get; set; }
    // 0x170001FB
    public T magnitude { get; set; }
    // 0x170001FC
    public T sqrMagnitude { get; set; }
    // 0x170001FD
    public T zero { get; set; }
    // 0x170001FE
    public T one { get; set; }
    // 0x170001FF
    public T forward { get; set; }
    // 0x17000200
    public T back { get; set; }
    // 0x17000201
    public T up { get; set; }
    // 0x17000202
    public T down { get; set; }
    // 0x17000203
    public T left { get; set; }
    // 0x17000204
    public T right { get; set; }
    // 0x17000205
    public T positiveInfinity { get; set; }
    // 0x17000206
    public T negativeInfinity { get; set; }
    // 0x17000207
    public T fwd { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000EE
  public sealed struct Quaternion
  {
    // 0x0400047F
    float x;
    // 0x04000480
    float y;
    // 0x04000481
    float z;
    // 0x04000482
    float w;
    // 0x04000483
    UnityEngine.Quaternion identityQuaternion;
    // 0x04000484
    float kEpsilon;
    // 0x06000908  slot 65535  RVA 0x02AAABA8
    public static UnityEngine.Quaternion FromToRotation(UnityEngine.Vector3 fromDirection, UnityEngine.Vector3 toDirection);
    // 0x06000909  slot 65535  RVA 0x02AAAC6C
    public static UnityEngine.Quaternion Inverse(UnityEngine.Quaternion rotation);
    // 0x0600090A  slot 65535  RVA 0x02AAAD1C
    public static UnityEngine.Quaternion Slerp(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t);
    // 0x0600090B  slot 65535  RVA 0x02AAAE00
    public static UnityEngine.Quaternion SlerpUnclamped(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t);
    // 0x0600090C  slot 65535  RVA 0x02AAAEE4
    public static UnityEngine.Quaternion Lerp(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t);
    // 0x0600090D  slot 65535  RVA 0x02AAAFC8
    public static UnityEngine.Quaternion LerpUnclamped(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t);
    // 0x0600090E  slot 65535  RVA 0x02AAB0AC
    private static UnityEngine.Quaternion Internal_FromEulerRad(UnityEngine.Vector3 euler);
    // 0x0600090F  slot 65535  RVA 0x02AAB15C
    private static UnityEngine.Vector3 Internal_ToEulerRad(UnityEngine.Quaternion rotation);
    // 0x06000910  slot 65535  RVA 0x02AAB210
    private static void Internal_ToAxisAngleRad(UnityEngine.Quaternion q, UnityEngine.Vector3 axis, float angle);
    // 0x06000911  slot 65535  RVA 0x02AAB2D0
    public static UnityEngine.Quaternion AngleAxis(float angle, UnityEngine.Vector3 axis);
    // 0x06000912  slot 65535  RVA 0x02AAB3A0
    public static UnityEngine.Quaternion LookRotation(UnityEngine.Vector3 forward, UnityEngine.Vector3 upwards);
    // 0x06000913  slot 65535  RVA 0x02AAB464
    public static UnityEngine.Quaternion LookRotation(UnityEngine.Vector3 forward);
    // 0x06000914  slot 65535  RVA 0x02AAB4B0
    public float get_Item(int index);
    // 0x06000915  slot 65535  RVA 0x02AAB540
    public void set_Item(int index, float value);
    // 0x06000916  slot 65535  RVA 0x02AAB5D0
    public void .ctor(float x, float y, float z, float w);
    // 0x06000917  slot 65535  RVA 0x02AAB5DC
    public void Set(float newX, float newY, float newZ, float newW);
    // 0x06000918  slot 65535  RVA 0x02AAB5E8
    public static UnityEngine.Quaternion get_identity();
    // 0x06000919  slot 65535  RVA 0x02AAB638
    public static UnityEngine.Quaternion op_Multiply(UnityEngine.Quaternion lhs, UnityEngine.Quaternion rhs);
    // 0x0600091A  slot 65535  RVA 0x02AAB6AC
    public static UnityEngine.Vector3 op_Multiply(UnityEngine.Quaternion rotation, UnityEngine.Vector3 point);
    // 0x0600091B  slot 65535  RVA 0x02AAB750
    private static bool IsEqualUsingDot(float dot);
    // 0x0600091C  slot 65535  RVA 0x02AAB764
    public static bool op_Equality(UnityEngine.Quaternion lhs, UnityEngine.Quaternion rhs);
    // 0x0600091D  slot 65535  RVA 0x02AAB7B4
    public static bool op_Inequality(UnityEngine.Quaternion lhs, UnityEngine.Quaternion rhs);
    // 0x0600091E  slot 65535  RVA 0x02AAB794
    public static float Dot(UnityEngine.Quaternion a, UnityEngine.Quaternion b);
    // 0x0600091F  slot 65535  RVA 0x02AAB7E4
    public void SetLookRotation(UnityEngine.Vector3 view);
    // 0x06000920  slot 65535  RVA 0x02AAB848
    public void SetLookRotation(UnityEngine.Vector3 view, UnityEngine.Vector3 up);
    // 0x06000921  slot 65535  RVA 0x02AAB870
    public static float Angle(UnityEngine.Quaternion a, UnityEngine.Quaternion b);
    // 0x06000922  slot 65535  RVA 0x02AAB8D4
    private static UnityEngine.Vector3 Internal_MakePositive(UnityEngine.Vector3 euler);
    // 0x06000923  slot 65535  RVA 0x02AAB970
    public UnityEngine.Vector3 get_eulerAngles();
    // 0x06000924  slot 65535  RVA 0x02AAB9A0
    public void set_eulerAngles(UnityEngine.Vector3 value);
    // 0x06000925  slot 65535  RVA 0x02AAB9DC
    public static UnityEngine.Quaternion Euler(float x, float y, float z);
    // 0x06000926  slot 65535  RVA 0x02AAB9F4
    public static UnityEngine.Quaternion Euler(UnityEngine.Vector3 euler);
    // 0x06000927  slot 65535  RVA 0x02AABA0C
    public void ToAngleAxis(float angle, UnityEngine.Vector3 axis);
    // 0x06000928  slot 65535  RVA 0x02AABA4C
    public void SetFromToRotation(UnityEngine.Vector3 fromDirection, UnityEngine.Vector3 toDirection);
    // 0x06000929  slot 65535  RVA 0x02AABA74
    public static UnityEngine.Quaternion RotateTowards(UnityEngine.Quaternion from, UnityEngine.Quaternion to, float maxDegreesDelta);
    // 0x0600092A  slot 65535  RVA 0x02AABB80
    public static UnityEngine.Quaternion Normalize(UnityEngine.Quaternion q);
    // 0x0600092B  slot 65535  RVA 0x02AABC3C
    public void Normalize();
    // 0x0600092C  slot 65535  RVA 0x02AABC6C
    public UnityEngine.Quaternion get_normalized();
    // 0x0600092D  slot 2  RVA 0x02AABC78
    public virtual int GetHashCode();
    // 0x0600092E  slot 0  RVA 0x02AABCE0
    public virtual bool Equals(object other);
    // 0x0600092F  slot 4  RVA 0x02AABD6C
    public virtual sealed bool Equals(UnityEngine.Quaternion other);
    // 0x06000930  slot 3  RVA 0x02AABDFC
    public virtual string ToString();
    // 0x06000931  slot 65535  RVA 0x02AAC05C
    public string ToString(string format);
    // 0x06000932  slot 5  RVA 0x02AABE84
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000933  slot 65535  RVA 0x02AAC0F0
    public static UnityEngine.Quaternion EulerRotation(float x, float y, float z);
    // 0x06000934  slot 65535  RVA 0x02AAC0F4
    public static UnityEngine.Quaternion EulerRotation(UnityEngine.Vector3 euler);
    // 0x06000935  slot 65535  RVA 0x02AAC0F8
    public void SetEulerRotation(float x, float y, float z);
    // 0x06000936  slot 65535  RVA 0x02AAC120
    public void SetEulerRotation(UnityEngine.Vector3 euler);
    // 0x06000937  slot 65535  RVA 0x02AAC148
    public UnityEngine.Vector3 ToEuler();
    // 0x06000938  slot 65535  RVA 0x02AAC154
    public static UnityEngine.Quaternion EulerAngles(float x, float y, float z);
    // 0x06000939  slot 65535  RVA 0x02AAC158
    public static UnityEngine.Quaternion EulerAngles(UnityEngine.Vector3 euler);
    // 0x0600093A  slot 65535  RVA 0x02AAC15C
    public void ToAxisAngle(UnityEngine.Vector3 axis, float angle);
    // 0x0600093B  slot 65535  RVA 0x02AAC170
    public void SetEulerAngles(float x, float y, float z);
    // 0x0600093C  slot 65535  RVA 0x02AAC198
    public void SetEulerAngles(UnityEngine.Vector3 euler);
    // 0x0600093D  slot 65535  RVA 0x02AAC1C0
    public static UnityEngine.Vector3 ToEulerAngles(UnityEngine.Quaternion rotation);
    // 0x0600093E  slot 65535  RVA 0x02AAC1C4
    public UnityEngine.Vector3 ToEulerAngles();
    // 0x0600093F  slot 65535  RVA 0x02AAC1D0
    public void SetAxisAngle(UnityEngine.Vector3 axis, float angle);
    // 0x06000940  slot 65535  RVA 0x02AAC214
    public static UnityEngine.Quaternion AxisAngle(UnityEngine.Vector3 axis, float angle);
    // 0x06000941  slot 65535  RVA 0x02AAC23C
    private static void .cctor();
    // 0x06000942  slot 65535  RVA 0x02AAAC14
    private static void FromToRotation_Injected(UnityEngine.Vector3 fromDirection, UnityEngine.Vector3 toDirection, UnityEngine.Quaternion ret);
    // 0x06000943  slot 65535  RVA 0x02AAACCC
    private static void Inverse_Injected(UnityEngine.Quaternion rotation, UnityEngine.Quaternion ret);
    // 0x06000944  slot 65535  RVA 0x02AAAD98
    private static void Slerp_Injected(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t, UnityEngine.Quaternion ret);
    // 0x06000945  slot 65535  RVA 0x02AAAE7C
    private static void SlerpUnclamped_Injected(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t, UnityEngine.Quaternion ret);
    // 0x06000946  slot 65535  RVA 0x02AAAF60
    private static void Lerp_Injected(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t, UnityEngine.Quaternion ret);
    // 0x06000947  slot 65535  RVA 0x02AAB044
    private static void LerpUnclamped_Injected(UnityEngine.Quaternion a, UnityEngine.Quaternion b, float t, UnityEngine.Quaternion ret);
    // 0x06000948  slot 65535  RVA 0x02AAB10C
    private static void Internal_FromEulerRad_Injected(UnityEngine.Vector3 euler, UnityEngine.Quaternion ret);
    // 0x06000949  slot 65535  RVA 0x02AAB1C0
    private static void Internal_ToEulerRad_Injected(UnityEngine.Quaternion rotation, UnityEngine.Vector3 ret);
    // 0x0600094A  slot 65535  RVA 0x02AAB278
    private static void Internal_ToAxisAngleRad_Injected(UnityEngine.Quaternion q, UnityEngine.Vector3 axis, float angle);
    // 0x0600094B  slot 65535  RVA 0x02AAB340
    private static void AngleAxis_Injected(float angle, UnityEngine.Vector3 axis, UnityEngine.Quaternion ret);
    // 0x0600094C  slot 65535  RVA 0x02AAB40C
    private static void LookRotation_Injected(UnityEngine.Vector3 forward, UnityEngine.Vector3 upwards, UnityEngine.Quaternion ret);
    // 0x17000208
    public TProcessor Item { get; set; }
    // 0x17000209
    public ReturnType identity { get; set; }
    // 0x1700020A
    public T eulerAngles { get; set; }
    // 0x1700020B
    public T normalized { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000EF
  public sealed struct Mathf
  {
    // 0x04000485
    float PI;
    // 0x04000486
    float Infinity;
    // 0x04000487
    float NegativeInfinity;
    // 0x04000488
    float Deg2Rad;
    // 0x04000489
    float Rad2Deg;
    // 0x0400048A
    float Epsilon;
    // 0x0600094D  slot 65535  RVA 0x03AA8B58
    public static int ClosestPowerOfTwo(int value);
    // 0x0600094E  slot 65535  RVA 0x03AA8B98
    public static bool IsPowerOfTwo(int value);
    // 0x0600094F  slot 65535  RVA 0x03AA8BD8
    public static int NextPowerOfTwo(int value);
    // 0x06000950  slot 65535  RVA 0x03AA8C18
    public static float GammaToLinearSpace(float value);
    // 0x06000951  slot 65535  RVA 0x03AA8C5C
    public static float LinearToGammaSpace(float value);
    // 0x06000952  slot 65535  RVA 0x03AA8CA0
    public static UnityEngine.Color CorrelatedColorTemperatureToRGB(float kelvin);
    // 0x06000953  slot 65535  RVA 0x03AA8D54
    public static ushort FloatToHalf(float val);
    // 0x06000954  slot 65535  RVA 0x03AA8D98
    public static float HalfToFloat(ushort val);
    // 0x06000955  slot 65535  RVA 0x03AA8DD8
    public static float PerlinNoise(float x, float y);
    // 0x06000956  slot 65535  RVA 0x03AA8E24
    public static float Sin(float f);
    // 0x06000957  slot 65535  RVA 0x03AA8E94
    public static float Cos(float f);
    // 0x06000958  slot 65535  RVA 0x03AA8F04
    public static float Tan(float f);
    // 0x06000959  slot 65535  RVA 0x03AA8F74
    public static float Asin(float f);
    // 0x0600095A  slot 65535  RVA 0x03AA8FE4
    public static float Acos(float f);
    // 0x0600095B  slot 65535  RVA 0x03AA9054
    public static float Atan(float f);
    // 0x0600095C  slot 65535  RVA 0x03AA90C4
    public static float Atan2(float y, float x);
    // 0x0600095D  slot 65535  RVA 0x03AA913C
    public static float Sqrt(float f);
    // 0x0600095E  slot 65535  RVA 0x03AA91C0
    public static float Abs(float f);
    // 0x0600095F  slot 65535  RVA 0x03AA9228
    public static int Abs(int value);
    // 0x06000960  slot 65535  RVA 0x03AA928C
    public static float Min(float a, float b);
    // 0x06000961  slot 65535  RVA 0x03AA9298
    public static float Min(float[] values);
    // 0x06000962  slot 65535  RVA 0x03AA92EC
    public static int Min(int a, int b);
    // 0x06000963  slot 65535  RVA 0x03AA92F8
    public static int Min(int[] values);
    // 0x06000964  slot 65535  RVA 0x03AA9350
    public static float Max(float a, float b);
    // 0x06000965  slot 65535  RVA 0x03AA935C
    public static float Max(float[] values);
    // 0x06000966  slot 65535  RVA 0x03AA93B0
    public static int Max(int a, int b);
    // 0x06000967  slot 65535  RVA 0x03AA93BC
    public static int Max(int[] values);
    // 0x06000968  slot 65535  RVA 0x03AA9414
    public static float Pow(float f, float p);
    // 0x06000969  slot 65535  RVA 0x03AA9490
    public static float Exp(float power);
    // 0x0600096A  slot 65535  RVA 0x03AA9500
    public static float Log(float f, float p);
    // 0x0600096B  slot 65535  RVA 0x03AA957C
    public static float Log(float f);
    // 0x0600096C  slot 65535  RVA 0x03AA95EC
    public static float Log10(float f);
    // 0x0600096D  slot 65535  RVA 0x03AA965C
    public static float Ceil(float f);
    // 0x0600096E  slot 65535  RVA 0x03AA96C4
    public static float Floor(float f);
    // 0x0600096F  slot 65535  RVA 0x03AA972C
    public static float Round(float f);
    // 0x06000970  slot 65535  RVA 0x03AA9800
    public static int CeilToInt(float f);
    // 0x06000971  slot 65535  RVA 0x03AA9884
    public static int FloorToInt(float f);
    // 0x06000972  slot 65535  RVA 0x03AA9908
    public static int RoundToInt(float f);
    // 0x06000973  slot 65535  RVA 0x03AA99F0
    public static float Sign(float f);
    // 0x06000974  slot 65535  RVA 0x03AA9A04
    public static float Clamp(float value, float min, float max);
    // 0x06000975  slot 65535  RVA 0x03AA9A20
    public static int Clamp(int value, int min, int max);
    // 0x06000976  slot 65535  RVA 0x03AA9A3C
    public static float Clamp01(float value);
    // 0x06000977  slot 65535  RVA 0x03AA9A58
    public static float Lerp(float a, float b, float t);
    // 0x06000978  slot 65535  RVA 0x03AA9A7C
    public static float LerpUnclamped(float a, float b, float t);
    // 0x06000979  slot 65535  RVA 0x03AA9A8C
    public static float LerpAngle(float a, float b, float t);
    // 0x0600097A  slot 65535  RVA 0x03AA9B18
    public static float MoveTowards(float current, float target, float maxDelta);
    // 0x0600097B  slot 65535  RVA 0x03AA9B48
    public static float MoveTowardsAngle(float current, float target, float maxDelta);
    // 0x0600097C  slot 65535  RVA 0x03AA9C24
    public static float SmoothStep(float from, float to, float t);
    // 0x0600097D  slot 65535  RVA 0x03AA9C6C
    public static float Gamma(float value, float absmax, float gamma);
    // 0x0600097E  slot 65535  RVA 0x03AA9CC4
    public static bool Approximately(float a, float b);
    // 0x0600097F  slot 65535  RVA 0x03AA9D58
    public static float SmoothDamp(float current, float target, float currentVelocity, float smoothTime, float maxSpeed);
    // 0x06000980  slot 65535  RVA 0x03AA9E80
    public static float SmoothDamp(float current, float target, float currentVelocity, float smoothTime);
    // 0x06000981  slot 65535  RVA 0x03AA9DB4
    public static float SmoothDamp(float current, float target, float currentVelocity, float smoothTime, float maxSpeed, float deltaTime);
    // 0x06000982  slot 65535  RVA 0x03AA9EDC
    public static float SmoothDampAngle(float current, float target, float currentVelocity, float smoothTime, float maxSpeed);
    // 0x06000983  slot 65535  RVA 0x03AA9FD0
    public static float SmoothDampAngle(float current, float target, float currentVelocity, float smoothTime);
    // 0x06000984  slot 65535  RVA 0x03AA9F80
    public static float SmoothDampAngle(float current, float target, float currentVelocity, float smoothTime, float maxSpeed, float deltaTime);
    // 0x06000985  slot 65535  RVA 0x03AA9AF0
    public static float Repeat(float t, float length);
    // 0x06000986  slot 65535  RVA 0x03AAA074
    public static float PingPong(float t, float length);
    // 0x06000987  slot 65535  RVA 0x03AAA0A8
    public static float InverseLerp(float a, float b, float value);
    // 0x06000988  slot 65535  RVA 0x03AA9BD8
    public static float DeltaAngle(float current, float target);
    // 0x06000989  slot 65535  RVA 0x03AAA0D8
    internal static bool LineIntersection(UnityEngine.Vector2 p1, UnityEngine.Vector2 p2, UnityEngine.Vector2 p3, UnityEngine.Vector2 p4, UnityEngine.Vector2 result);
    // 0x0600098A  slot 65535  RVA 0x03AAA138
    internal static bool LineSegmentIntersection(UnityEngine.Vector2 p1, UnityEngine.Vector2 p2, UnityEngine.Vector2 p3, UnityEngine.Vector2 p4, UnityEngine.Vector2 result);
    // 0x0600098B  slot 65535  RVA 0x03AAA1D8
    internal static long RandomToLong(System.Random r);
    // 0x0600098C  slot 65535  RVA 0x03AAA288
    private static void .cctor();
    // 0x0600098D  slot 65535  RVA 0x03AA8D04
    private static void CorrelatedColorTemperatureToRGB_Injected(float kelvin, UnityEngine.Color ret);
  }
}

namespace UnityEngine
{
  // token 0x020000F0
  public sealed struct Vector2
  {
    // 0x0400048B
    float x;
    // 0x0400048C
    float y;
    // 0x0400048D
    UnityEngine.Vector2 zeroVector;
    // 0x0400048E
    UnityEngine.Vector2 oneVector;
    // 0x0400048F
    UnityEngine.Vector2 upVector;
    // 0x04000490
    UnityEngine.Vector2 downVector;
    // 0x04000491
    UnityEngine.Vector2 leftVector;
    // 0x04000492
    UnityEngine.Vector2 rightVector;
    // 0x04000493
    UnityEngine.Vector2 positiveInfinityVector;
    // 0x04000494
    UnityEngine.Vector2 negativeInfinityVector;
    // 0x04000495
    float kEpsilon;
    // 0x04000496
    float kEpsilonNormalSqrt;
    // 0x0600098E  slot 65535  RVA 0x0363A8A4
    public float get_Item(int index);
    // 0x0600098F  slot 65535  RVA 0x0363A910
    public void set_Item(int index, float value);
    // 0x06000990  slot 65535  RVA 0x0363A97C
    public void .ctor(float x, float y);
    // 0x06000991  slot 65535  RVA 0x0363A984
    public void Set(float newX, float newY);
    // 0x06000992  slot 65535  RVA 0x0363A98C
    public static UnityEngine.Vector2 Lerp(UnityEngine.Vector2 a, UnityEngine.Vector2 b, float t);
    // 0x06000993  slot 65535  RVA 0x0363A9E0
    public static UnityEngine.Vector2 LerpUnclamped(UnityEngine.Vector2 a, UnityEngine.Vector2 b, float t);
    // 0x06000994  slot 65535  RVA 0x0363A9FC
    public static UnityEngine.Vector2 MoveTowards(UnityEngine.Vector2 current, UnityEngine.Vector2 target, float maxDistanceDelta);
    // 0x06000995  slot 65535  RVA 0x0363AAEC
    public static UnityEngine.Vector2 Scale(UnityEngine.Vector2 a, UnityEngine.Vector2 b);
    // 0x06000996  slot 65535  RVA 0x0363AAF8
    public void Scale(UnityEngine.Vector2 scale);
    // 0x06000997  slot 65535  RVA 0x0363AB0C
    public void Normalize();
    // 0x06000998  slot 65535  RVA 0x0363AC1C
    public UnityEngine.Vector2 get_normalized();
    // 0x06000999  slot 3  RVA 0x0363AC48
    public virtual string ToString();
    // 0x0600099A  slot 65535  RVA 0x0363AE28
    public string ToString(string format);
    // 0x0600099B  slot 5  RVA 0x0363ACD0
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x0600099C  slot 2  RVA 0x0363AEBC
    public virtual int GetHashCode();
    // 0x0600099D  slot 0  RVA 0x0363AEF4
    public virtual bool Equals(object other);
    // 0x0600099E  slot 4  RVA 0x0363AF88
    public virtual sealed bool Equals(UnityEngine.Vector2 other);
    // 0x0600099F  slot 65535  RVA 0x0363AFAC
    public static UnityEngine.Vector2 Reflect(UnityEngine.Vector2 inDirection, UnityEngine.Vector2 inNormal);
    // 0x060009A0  slot 65535  RVA 0x0363AFD4
    public static UnityEngine.Vector2 Perpendicular(UnityEngine.Vector2 inDirection);
    // 0x060009A1  slot 65535  RVA 0x0363AFE8
    public static float Dot(UnityEngine.Vector2 lhs, UnityEngine.Vector2 rhs);
    // 0x060009A2  slot 65535  RVA 0x0363AB88
    public float get_magnitude();
    // 0x060009A3  slot 65535  RVA 0x0363AFF8
    public float get_sqrMagnitude();
    // 0x060009A4  slot 65535  RVA 0x0363B00C
    public static float Angle(UnityEngine.Vector2 from, UnityEngine.Vector2 to);
    // 0x060009A5  slot 65535  RVA 0x0363B128
    public static float SignedAngle(UnityEngine.Vector2 from, UnityEngine.Vector2 to);
    // 0x060009A6  slot 65535  RVA 0x0363B258
    public static float Distance(UnityEngine.Vector2 a, UnityEngine.Vector2 b);
    // 0x060009A7  slot 65535  RVA 0x0363B308
    public static UnityEngine.Vector2 ClampMagnitude(UnityEngine.Vector2 vector, float maxLength);
    // 0x060009A8  slot 65535  RVA 0x0363B3C0
    public static float SqrMagnitude(UnityEngine.Vector2 a);
    // 0x060009A9  slot 65535  RVA 0x0363B3D0
    public float SqrMagnitude();
    // 0x060009AA  slot 65535  RVA 0x0363B3E4
    public static UnityEngine.Vector2 Min(UnityEngine.Vector2 lhs, UnityEngine.Vector2 rhs);
    // 0x060009AB  slot 65535  RVA 0x0363B434
    public static UnityEngine.Vector2 Max(UnityEngine.Vector2 lhs, UnityEngine.Vector2 rhs);
    // 0x060009AC  slot 65535  RVA 0x0363B484
    public static UnityEngine.Vector2 SmoothDamp(UnityEngine.Vector2 current, UnityEngine.Vector2 target, UnityEngine.Vector2 currentVelocity, float smoothTime, float maxSpeed);
    // 0x060009AD  slot 65535  RVA 0x0363B6FC
    public static UnityEngine.Vector2 SmoothDamp(UnityEngine.Vector2 current, UnityEngine.Vector2 target, UnityEngine.Vector2 currentVelocity, float smoothTime);
    // 0x060009AE  slot 65535  RVA 0x0363B510
    public static UnityEngine.Vector2 SmoothDamp(UnityEngine.Vector2 current, UnityEngine.Vector2 target, UnityEngine.Vector2 currentVelocity, float smoothTime, float maxSpeed, float deltaTime);
    // 0x060009AF  slot 65535  RVA 0x0363B788
    public static UnityEngine.Vector2 op_Addition(UnityEngine.Vector2 a, UnityEngine.Vector2 b);
    // 0x060009B0  slot 65535  RVA 0x0363B794
    public static UnityEngine.Vector2 op_Subtraction(UnityEngine.Vector2 a, UnityEngine.Vector2 b);
    // 0x060009B1  slot 65535  RVA 0x0363B7A0
    public static UnityEngine.Vector2 op_Multiply(UnityEngine.Vector2 a, UnityEngine.Vector2 b);
    // 0x060009B2  slot 65535  RVA 0x0363B7AC
    public static UnityEngine.Vector2 op_Division(UnityEngine.Vector2 a, UnityEngine.Vector2 b);
    // 0x060009B3  slot 65535  RVA 0x0363B7B8
    public static UnityEngine.Vector2 op_UnaryNegation(UnityEngine.Vector2 a);
    // 0x060009B4  slot 65535  RVA 0x0363B7C4
    public static UnityEngine.Vector2 op_Multiply(UnityEngine.Vector2 a, float d);
    // 0x060009B5  slot 65535  RVA 0x0363B7D0
    public static UnityEngine.Vector2 op_Multiply(float d, UnityEngine.Vector2 a);
    // 0x060009B6  slot 65535  RVA 0x0363B7E0
    public static UnityEngine.Vector2 op_Division(UnityEngine.Vector2 a, float d);
    // 0x060009B7  slot 65535  RVA 0x0363B7EC
    public static bool op_Equality(UnityEngine.Vector2 lhs, UnityEngine.Vector2 rhs);
    // 0x060009B8  slot 65535  RVA 0x0363B814
    public static bool op_Inequality(UnityEngine.Vector2 lhs, UnityEngine.Vector2 rhs);
    // 0x060009B9  slot 65535  RVA 0x0363B83C
    public static UnityEngine.Vector2 op_Implicit(UnityEngine.Vector3 v);
    // 0x060009BA  slot 65535  RVA 0x0363B840
    public static UnityEngine.Vector3 op_Implicit(UnityEngine.Vector2 v);
    // 0x060009BB  slot 65535  RVA 0x0362AA6C
    public static UnityEngine.Vector2 get_zero();
    // 0x060009BC  slot 65535  RVA 0x0363B848
    public static UnityEngine.Vector2 get_one();
    // 0x060009BD  slot 65535  RVA 0x0363B894
    public static UnityEngine.Vector2 get_up();
    // 0x060009BE  slot 65535  RVA 0x0363B8E0
    public static UnityEngine.Vector2 get_down();
    // 0x060009BF  slot 65535  RVA 0x0363B92C
    public static UnityEngine.Vector2 get_left();
    // 0x060009C0  slot 65535  RVA 0x0363B978
    public static UnityEngine.Vector2 get_right();
    // 0x060009C1  slot 65535  RVA 0x0363B9C4
    public static UnityEngine.Vector2 get_positiveInfinity();
    // 0x060009C2  slot 65535  RVA 0x0363BA10
    public static UnityEngine.Vector2 get_negativeInfinity();
    // 0x060009C3  slot 65535  RVA 0x0363BA5C
    private static void .cctor();
    // 0x1700020C
    public T Item { get; set; }
    // 0x1700020D
    public T normalized { get; set; }
    // 0x1700020E
    public FieldType magnitude { get; set; }
    // 0x1700020F
    public ReturnType sqrMagnitude { get; set; }
    // 0x17000210
    public T zero { get; set; }
    // 0x17000211
    public T one { get; set; }
    // 0x17000212
    public T up { get; set; }
    // 0x17000213
    public T down { get; set; }
    // 0x17000214
    public T left { get; set; }
    // 0x17000215
    public T right { get; set; }
    // 0x17000216
    public T positiveInfinity { get; set; }
    // 0x17000217
    public T negativeInfinity { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000F1
  public sealed struct Vector2Int
  {
    // 0x04000497
    int m_X;
    // 0x04000498
    int m_Y;
    // 0x04000499
    UnityEngine.Vector2Int s_Zero;
    // 0x0400049A
    UnityEngine.Vector2Int s_One;
    // 0x0400049B
    UnityEngine.Vector2Int s_Up;
    // 0x0400049C
    UnityEngine.Vector2Int s_Down;
    // 0x0400049D
    UnityEngine.Vector2Int s_Left;
    // 0x0400049E
    UnityEngine.Vector2Int s_Right;
    // 0x060009C4  slot 65535  RVA 0x0363BB14
    public int get_x();
    // 0x060009C5  slot 65535  RVA 0x0363BB1C
    public void set_x(int value);
    // 0x060009C6  slot 65535  RVA 0x0363BB24
    public int get_y();
    // 0x060009C7  slot 65535  RVA 0x0363BB2C
    public void set_y(int value);
    // 0x060009C8  slot 65535  RVA 0x0363BB34
    public void .ctor(int x, int y);
    // 0x060009C9  slot 65535  RVA 0x0363BB3C
    public static UnityEngine.Vector2Int Max(UnityEngine.Vector2Int lhs, UnityEngine.Vector2Int rhs);
    // 0x060009CA  slot 65535  RVA 0x0363BB8C
    public static UnityEngine.Vector2 op_Implicit(UnityEngine.Vector2Int v);
    // 0x060009CB  slot 65535  RVA 0x0363BB9C
    public static UnityEngine.Vector2Int op_UnaryNegation(UnityEngine.Vector2Int v);
    // 0x060009CC  slot 65535  RVA 0x0363BBB0
    public static UnityEngine.Vector2Int op_Addition(UnityEngine.Vector2Int a, UnityEngine.Vector2Int b);
    // 0x060009CD  slot 65535  RVA 0x0363BBC8
    public static bool op_Equality(UnityEngine.Vector2Int lhs, UnityEngine.Vector2Int rhs);
    // 0x060009CE  slot 0  RVA 0x0363BBE8
    public virtual bool Equals(object other);
    // 0x060009CF  slot 4  RVA 0x0363BC7C
    public virtual sealed bool Equals(UnityEngine.Vector2Int other);
    // 0x060009D0  slot 2  RVA 0x0363BCA4
    public virtual int GetHashCode();
    // 0x060009D1  slot 3  RVA 0x0363BCF8
    public virtual string ToString();
    // 0x060009D2  slot 5  RVA 0x0363BD80
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060009D3  slot 65535  RVA 0x0363BEBC
    public static UnityEngine.Vector2Int get_zero();
    // 0x060009D4  slot 65535  RVA 0x0363BF08
    public static UnityEngine.Vector2Int get_one();
    // 0x060009D5  slot 65535  RVA 0x0363BF54
    private static void .cctor();
    // 0x17000218
    public T x { get; set; }
    // 0x17000219
    public T y { get; set; }
    // 0x1700021A
    public ReturnType zero { get; set; }
    // 0x1700021B
    public ReturnType one { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000F2
  public sealed struct Vector3Int
  {
    // 0x0400049F
    int m_X;
    // 0x040004A0
    int m_Y;
    // 0x040004A1
    int m_Z;
    // 0x040004A2
    UnityEngine.Vector3Int s_Zero;
    // 0x040004A3
    UnityEngine.Vector3Int s_One;
    // 0x040004A4
    UnityEngine.Vector3Int s_Up;
    // 0x040004A5
    UnityEngine.Vector3Int s_Down;
    // 0x040004A6
    UnityEngine.Vector3Int s_Left;
    // 0x040004A7
    UnityEngine.Vector3Int s_Right;
    // 0x040004A8
    UnityEngine.Vector3Int s_Forward;
    // 0x040004A9
    UnityEngine.Vector3Int s_Back;
    // 0x060009D6  slot 65535  RVA 0x04EB9A14
    public int get_x();
    // 0x060009D7  slot 65535  RVA 0x04EB9A1C
    public void set_x(int value);
    // 0x060009D8  slot 65535  RVA 0x04EB9A24
    public int get_y();
    // 0x060009D9  slot 65535  RVA 0x04EB9A2C
    public void set_y(int value);
    // 0x060009DA  slot 65535  RVA 0x04EB9A34
    public int get_z();
    // 0x060009DB  slot 65535  RVA 0x04EB9A3C
    public void set_z(int value);
    // 0x060009DC  slot 65535  RVA 0x04EB9A44
    public void .ctor(int x, int y, int z);
    // 0x060009DD  slot 65535  RVA 0x04EB9A50
    public int get_Item(int index);
    // 0x060009DE  slot 65535  RVA 0x04EB9B38
    public void set_Item(int index, int value);
    // 0x060009DF  slot 65535  RVA 0x04EB9C20
    public static UnityEngine.Vector3Int op_Addition(UnityEngine.Vector3Int a, UnityEngine.Vector3Int b);
    // 0x060009E0  slot 65535  RVA 0x04EB9C3C
    public static UnityEngine.Vector3Int op_Subtraction(UnityEngine.Vector3Int a, UnityEngine.Vector3Int b);
    // 0x060009E1  slot 65535  RVA 0x04EB9C58
    public static bool op_Equality(UnityEngine.Vector3Int lhs, UnityEngine.Vector3Int rhs);
    // 0x060009E2  slot 0  RVA 0x04EB9C88
    public virtual bool Equals(object other);
    // 0x060009E3  slot 4  RVA 0x04EB9D30
    public virtual sealed bool Equals(UnityEngine.Vector3Int other);
    // 0x060009E4  slot 2  RVA 0x04EB9D68
    public virtual int GetHashCode();
    // 0x060009E5  slot 3  RVA 0x04EB9DE4
    public virtual string ToString();
    // 0x060009E6  slot 5  RVA 0x04EB9E6C
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060009E7  slot 65535  RVA 0x04EB9FF0
    public static UnityEngine.Vector3Int get_zero();
    // 0x060009E8  slot 65535  RVA 0x04EBA040
    private static void .cctor();
    // 0x1700021C
    public T x { get; set; }
    // 0x1700021D
    public T y { get; set; }
    // 0x1700021E
    public T z { get; set; }
    // 0x1700021F
    public T Item { get; set; }
    // 0x17000220
    public FieldType zero { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000F3
  public sealed struct Vector4
  {
    // 0x040004AA
    float kEpsilon;
    // 0x040004AB
    float x;
    // 0x040004AC
    float y;
    // 0x040004AD
    float z;
    // 0x040004AE
    float w;
    // 0x040004AF
    UnityEngine.Vector4 zeroVector;
    // 0x040004B0
    UnityEngine.Vector4 oneVector;
    // 0x040004B1
    UnityEngine.Vector4 positiveInfinityVector;
    // 0x040004B2
    UnityEngine.Vector4 negativeInfinityVector;
    // 0x060009E9  slot 65535  RVA 0x04EBA0FC
    public float get_Item(int index);
    // 0x060009EA  slot 65535  RVA 0x04EBA18C
    public void set_Item(int index, float value);
    // 0x060009EB  slot 65535  RVA 0x04EBA21C
    public void .ctor(float x, float y, float z, float w);
    // 0x060009EC  slot 65535  RVA 0x04EBA228
    public void .ctor(float x, float y, float z);
    // 0x060009ED  slot 65535  RVA 0x04EBA238
    public void .ctor(float x, float y);
    // 0x060009EE  slot 65535  RVA 0x04EBA244
    public void Set(float newX, float newY, float newZ, float newW);
    // 0x060009EF  slot 65535  RVA 0x04EBA250
    public static UnityEngine.Vector4 Lerp(UnityEngine.Vector4 a, UnityEngine.Vector4 b, float t);
    // 0x060009F0  slot 65535  RVA 0x04EBA2E0
    public static UnityEngine.Vector4 LerpUnclamped(UnityEngine.Vector4 a, UnityEngine.Vector4 b, float t);
    // 0x060009F1  slot 65535  RVA 0x04EBA318
    public static UnityEngine.Vector4 MoveTowards(UnityEngine.Vector4 current, UnityEngine.Vector4 target, float maxDistanceDelta);
    // 0x060009F2  slot 65535  RVA 0x04EBA4A0
    public static UnityEngine.Vector4 Scale(UnityEngine.Vector4 a, UnityEngine.Vector4 b);
    // 0x060009F3  slot 65535  RVA 0x04EBA4B4
    public void Scale(UnityEngine.Vector4 scale);
    // 0x060009F4  slot 2  RVA 0x04EBA4D0
    public virtual int GetHashCode();
    // 0x060009F5  slot 0  RVA 0x04EBA538
    public virtual bool Equals(object other);
    // 0x060009F6  slot 4  RVA 0x04EBA5EC
    public virtual sealed bool Equals(UnityEngine.Vector4 other);
    // 0x060009F7  slot 65535  RVA 0x04EBA628
    public static UnityEngine.Vector4 Normalize(UnityEngine.Vector4 a);
    // 0x060009F8  slot 65535  RVA 0x04EBA790
    public void Normalize();
    // 0x060009F9  slot 65535  RVA 0x04EBA7EC
    public UnityEngine.Vector4 get_normalized();
    // 0x060009FA  slot 65535  RVA 0x04EBA7F8
    public static float Dot(UnityEngine.Vector4 a, UnityEngine.Vector4 b);
    // 0x060009FB  slot 65535  RVA 0x04EBA818
    public static UnityEngine.Vector4 Project(UnityEngine.Vector4 a, UnityEngine.Vector4 b);
    // 0x060009FC  slot 65535  RVA 0x04EBA868
    public static float Distance(UnityEngine.Vector4 a, UnityEngine.Vector4 b);
    // 0x060009FD  slot 65535  RVA 0x04EBA688
    public static float Magnitude(UnityEngine.Vector4 a);
    // 0x060009FE  slot 65535  RVA 0x04EBA87C
    public float get_magnitude();
    // 0x060009FF  slot 65535  RVA 0x04EBA924
    public float get_sqrMagnitude();
    // 0x06000A00  slot 65535  RVA 0x04EBA94C
    public static UnityEngine.Vector4 Min(UnityEngine.Vector4 lhs, UnityEngine.Vector4 rhs);
    // 0x06000A01  slot 65535  RVA 0x04EBA9EC
    public static UnityEngine.Vector4 Max(UnityEngine.Vector4 lhs, UnityEngine.Vector4 rhs);
    // 0x06000A02  slot 65535  RVA 0x04EBA740
    public static UnityEngine.Vector4 get_zero();
    // 0x06000A03  slot 65535  RVA 0x04EBAA8C
    public static UnityEngine.Vector4 get_one();
    // 0x06000A04  slot 65535  RVA 0x04EBAADC
    public static UnityEngine.Vector4 get_positiveInfinity();
    // 0x06000A05  slot 65535  RVA 0x04EBAB2C
    public static UnityEngine.Vector4 get_negativeInfinity();
    // 0x06000A06  slot 65535  RVA 0x04EBAB7C
    public static UnityEngine.Vector4 op_Addition(UnityEngine.Vector4 a, UnityEngine.Vector4 b);
    // 0x06000A07  slot 65535  RVA 0x04EBAB90
    public static UnityEngine.Vector4 op_Subtraction(UnityEngine.Vector4 a, UnityEngine.Vector4 b);
    // 0x06000A08  slot 65535  RVA 0x04EBABA4
    public static UnityEngine.Vector4 op_UnaryNegation(UnityEngine.Vector4 a);
    // 0x06000A09  slot 65535  RVA 0x04EBABB8
    public static UnityEngine.Vector4 op_Multiply(UnityEngine.Vector4 a, float d);
    // 0x06000A0A  slot 65535  RVA 0x04EBABCC
    public static UnityEngine.Vector4 op_Multiply(float d, UnityEngine.Vector4 a);
    // 0x06000A0B  slot 65535  RVA 0x04EBABE4
    public static UnityEngine.Vector4 op_Division(UnityEngine.Vector4 a, float d);
    // 0x06000A0C  slot 65535  RVA 0x04EBABF8
    public static bool op_Equality(UnityEngine.Vector4 lhs, UnityEngine.Vector4 rhs);
    // 0x06000A0D  slot 65535  RVA 0x04EBAC38
    public static bool op_Inequality(UnityEngine.Vector4 lhs, UnityEngine.Vector4 rhs);
    // 0x06000A0E  slot 65535  RVA 0x04EBAC78
    public static UnityEngine.Vector4 op_Implicit(UnityEngine.Vector3 v);
    // 0x06000A0F  slot 65535  RVA 0x04EBAC80
    public static UnityEngine.Vector3 op_Implicit(UnityEngine.Vector4 v);
    // 0x06000A10  slot 65535  RVA 0x04EBAC84
    public static UnityEngine.Vector4 op_Implicit(UnityEngine.Vector2 v);
    // 0x06000A11  slot 65535  RVA 0x04EBAC90
    public static UnityEngine.Vector2 op_Implicit(UnityEngine.Vector4 v);
    // 0x06000A12  slot 3  RVA 0x04EBAC94
    public virtual string ToString();
    // 0x06000A13  slot 65535  RVA 0x04EBAEF4
    public string ToString(string format);
    // 0x06000A14  slot 5  RVA 0x04EBAD1C
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000A15  slot 65535  RVA 0x04EBAF88
    public static float SqrMagnitude(UnityEngine.Vector4 a);
    // 0x06000A16  slot 65535  RVA 0x04EBAFA8
    public float SqrMagnitude();
    // 0x06000A17  slot 65535  RVA 0x04EBAFD0
    private static void .cctor();
    // 0x17000221
    public T Item { get; set; }
    // 0x17000222
    public ReturnType normalized { get; set; }
    // 0x17000223
    public ReturnType magnitude { get; set; }
    // 0x17000224
    public ReturnType sqrMagnitude { get; set; }
    // 0x17000225
    public ReturnType zero { get; set; }
    // 0x17000226
    public T one { get; set; }
    // 0x17000227
    public T positiveInfinity { get; set; }
    // 0x17000228
    public FieldType negativeInfinity { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x020000F4
  internal interface IPlayerEditorConnectionNative
  {
    // 0x06000A18  slot 0  no body
    public virtual void Initialize();
    // 0x06000A19  slot 1  no body
    public virtual void DisconnectAll();
    // 0x06000A1A  slot 2  no body
    public virtual void SendMessage(System.Guid messageId, byte[] data, int playerId);
    // 0x06000A1B  slot 3  no body
    public virtual bool TrySendMessage(System.Guid messageId, byte[] data, int playerId);
    // 0x06000A1C  slot 4  no body
    public virtual void Poll();
    // 0x06000A1D  slot 5  no body
    public virtual void RegisterInternal(System.Guid messageId);
    // 0x06000A1E  slot 6  no body
    public virtual void UnregisterInternal(System.Guid messageId);
    // 0x06000A1F  slot 7  no body
    public virtual bool IsConnected();
  }
}

namespace UnityEngine
{
  // token 0x020000F5
  internal class PlayerConnectionInternal
  {
    // 0x06000A20  slot 6  RVA 0x02AA8AA8
    private virtual sealed void UnityEngine.IPlayerEditorConnectionNative.SendMessage(System.Guid messageId, byte[] data, int playerId);
    // 0x06000A21  slot 7  RVA 0x02AA8C44
    private virtual sealed bool UnityEngine.IPlayerEditorConnectionNative.TrySendMessage(System.Guid messageId, byte[] data, int playerId);
    // 0x06000A22  slot 8  RVA 0x02AA8DE4
    private virtual sealed void UnityEngine.IPlayerEditorConnectionNative.Poll();
    // 0x06000A23  slot 9  RVA 0x02AA8E4C
    private virtual sealed void UnityEngine.IPlayerEditorConnectionNative.RegisterInternal(System.Guid messageId);
    // 0x06000A24  slot 10  RVA 0x02AA8F14
    private virtual sealed void UnityEngine.IPlayerEditorConnectionNative.UnregisterInternal(System.Guid messageId);
    // 0x06000A25  slot 4  RVA 0x02AA8FDC
    private virtual sealed void UnityEngine.IPlayerEditorConnectionNative.Initialize();
    // 0x06000A26  slot 11  RVA 0x02AA9044
    private virtual sealed bool UnityEngine.IPlayerEditorConnectionNative.IsConnected();
    // 0x06000A27  slot 5  RVA 0x02AA90AC
    private virtual sealed void UnityEngine.IPlayerEditorConnectionNative.DisconnectAll();
    // 0x06000A28  slot 65535  RVA 0x02AA9078
    private static bool IsConnected();
    // 0x06000A29  slot 65535  RVA 0x02AA9010
    private static void Initialize();
    // 0x06000A2A  slot 65535  RVA 0x02AA8ED4
    private static void RegisterInternal(string messageId);
    // 0x06000A2B  slot 65535  RVA 0x02AA8F9C
    private static void UnregisterInternal(string messageId);
    // 0x06000A2C  slot 65535  RVA 0x02AA8BEC
    private static void SendMessage(string messageId, byte[] data, int playerId);
    // 0x06000A2D  slot 65535  RVA 0x02AA8D8C
    private static bool TrySendMessage(string messageId, byte[] data, int playerId);
    // 0x06000A2E  slot 65535  RVA 0x02AA8E18
    private static void PollInternal();
    // 0x06000A2F  slot 65535  RVA 0x02AA90E0
    private static void DisconnectAll();
    // 0x06000A30  slot 65535  RVA 0x02AA7260
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x020000F6
  public class PlayerPrefsException : System.Exception
  {
    // 0x06000A31  slot 65535  RVA 0x02AA97A4
    public void .ctor(string error);
  }
}

namespace UnityEngine
{
  // token 0x020000F7
  public class PlayerPrefs
  {
    // 0x06000A32  slot 65535  RVA 0x02AA9618
    private static bool TrySetInt(string key, int value);
    // 0x06000A33  slot 65535  RVA 0x02AA9668
    private static bool TrySetFloat(string key, float value);
    // 0x06000A34  slot 65535  RVA 0x02AA96B8
    private static bool TrySetSetString(string key, string value);
    // 0x06000A35  slot 65535  RVA 0x02AA9708
    public static void SetInt(string key, int value);
    // 0x06000A36  slot 65535  RVA 0x02AA9818
    public static int GetInt(string key, int defaultValue);
    // 0x06000A37  slot 65535  RVA 0x02AA9868
    public static int GetInt(string key);
    // 0x06000A38  slot 65535  RVA 0x02AA98AC
    public static void SetFloat(string key, float value);
    // 0x06000A39  slot 65535  RVA 0x02AA9948
    public static float GetFloat(string key, float defaultValue);
    // 0x06000A3A  slot 65535  RVA 0x02AA9998
    public static float GetFloat(string key);
    // 0x06000A3B  slot 65535  RVA 0x02AA99DC
    public static void SetString(string key, string value);
    // 0x06000A3C  slot 65535  RVA 0x02AA9A78
    public static string GetString(string key, string defaultValue);
    // 0x06000A3D  slot 65535  RVA 0x02AA9AC8
    public static string GetString(string key);
    // 0x06000A3E  slot 65535  RVA 0x02AA9B40
    public static bool HasKey(string key);
    // 0x06000A3F  slot 65535  RVA 0x02AA9B80
    public static void DeleteKey(string key);
    // 0x06000A40  slot 65535  RVA 0x02AA9BC0
    public static void DeleteAll();
    // 0x06000A41  slot 65535  RVA 0x02AA9BF4
    public static void Save();
    // 0x06000A42  slot 65535  RVA 0x02AA9C28
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x020000F8
  public interface PropertyAttribute : System.Attribute
  {
    // 0x06000A43  slot 65535  RVA 0x02A9F314
    protected void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x020000F9
  public class InspectorNameAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004B3
    string displayName;
    // 0x06000A44  slot 65535  RVA 0x03A9D5A0
    public void .ctor(string displayName);
  }
}

namespace UnityEngine
{
  // token 0x020000FA
  public class TooltipAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004B4
    string tooltip;
    // 0x06000A45  slot 65535  RVA 0x03634074
    public void .ctor(string tooltip);
  }
}

namespace UnityEngine
{
  // token 0x020000FB
  public class SpaceAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004B5
    float height;
    // 0x06000A46  slot 65535  RVA 0x03627F78
    public void .ctor();
    // 0x06000A47  slot 65535  RVA 0x03627FA4
    public void .ctor(float height);
  }
}

namespace UnityEngine
{
  // token 0x020000FC
  public class HeaderAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004B6
    string header;
    // 0x06000A48  slot 65535  RVA 0x03A9D4F0
    public void .ctor(string header);
  }
}

namespace UnityEngine
{
  // token 0x020000FD
  public sealed class RangeAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004B7
    float min;
    // 0x040004B8
    float max;
    // 0x06000A49  slot 65535  RVA 0x02AACAB4
    public void .ctor(float min, float max);
  }
}

namespace UnityEngine
{
  // token 0x020000FE
  public sealed class MinAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004B9
    float min;
    // 0x06000A4A  slot 65535  RVA 0x02A9F2E0
    public void .ctor(float min);
  }
}

namespace UnityEngine
{
  // token 0x020000FF
  public sealed class MultilineAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004BA
    int lines;
    // 0x06000A4B  slot 65535  RVA 0x02A9FF54
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000100
  public sealed class TextAreaAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004BB
    int minLines;
    // 0x040004BC
    int maxLines;
    // 0x06000A4C  slot 65535  RVA 0x0362E7F4
    public void .ctor();
    // 0x06000A4D  slot 65535  RVA 0x0362E820
    public void .ctor(int minLines, int maxLines);
  }
}

namespace UnityEngine
{
  // token 0x02000101
  public sealed class ColorUsageAttribute : UnityEngine.PropertyAttribute
  {
    // 0x040004BD
    bool showAlpha;
    // 0x040004BE
    bool hdr;
    // 0x040004BF
    float minBrightness;
    // 0x040004C0
    float maxBrightness;
    // 0x040004C1
    float minExposureValue;
    // 0x040004C2
    float maxExposureValue;
    // 0x06000A4E  slot 65535  RVA 0x03245B20
    public void .ctor(bool showAlpha, bool hdr);
  }
}

namespace UnityEngine
{
  // token 0x02000102
  public sealed class NonReorderableAttribute : UnityEngine.PropertyAttribute
  {
    // 0x06000A4F  slot 65535  RVA 0x02AA00A8
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000103
  public sealed struct PropertyName
  {
    // 0x040004C3
    int id;
    // 0x06000A50  slot 65535  RVA 0x02AAA68C
    public static bool op_Equality(UnityEngine.PropertyName lhs, UnityEngine.PropertyName rhs);
    // 0x06000A51  slot 2  RVA 0x02AAA698
    public virtual int GetHashCode();
    // 0x06000A52  slot 0  RVA 0x02AAA6A0
    public virtual bool Equals(object other);
    // 0x06000A53  slot 4  RVA 0x02AAA724
    public virtual sealed bool Equals(UnityEngine.PropertyName other);
    // 0x06000A54  slot 3  RVA 0x02AAA734
    public virtual string ToString();
  }
}

  // token 0x02000105
  public sealed struct State
  {
    // 0x040004C4
    int s0;
    // 0x040004C5
    int s1;
    // 0x040004C6
    int s2;
    // 0x040004C7
    int s3;
  }

namespace UnityEngine
{
  // token 0x02000104
  public sealed interface Random
  {
    // 0x06000A55  slot 65535  RVA 0x02AAC290
    public static void InitState(int seed);
    // 0x06000A56  slot 65535  RVA 0x02AAC2D0
    public static State get_state();
    // 0x06000A57  slot 65535  RVA 0x02AAC360
    public static void set_state(State value);
    // 0x06000A58  slot 65535  RVA 0x02AAC3EC
    public static float Range(float minInclusive, float maxInclusive);
    // 0x06000A59  slot 65535  RVA 0x02AAC438
    public static int Range(int minInclusive, int maxExclusive);
    // 0x06000A5A  slot 65535  RVA 0x02AAC488
    private static int RandomRangeInt(int minInclusive, int maxExclusive);
    // 0x06000A5B  slot 65535  RVA 0x02AAC4D8
    public static float get_value();
    // 0x06000A5C  slot 65535  RVA 0x02AAC50C
    public static UnityEngine.Vector3 get_insideUnitSphere();
    // 0x06000A5D  slot 65535  RVA 0x02AAC5A4
    private static void GetRandomUnitCircle(UnityEngine.Vector2 output);
    // 0x06000A5E  slot 65535  RVA 0x02AAC5E4
    public static UnityEngine.Vector2 get_insideUnitCircle();
    // 0x06000A5F  slot 65535  RVA 0x02AAC62C
    public static UnityEngine.Vector3 get_onUnitSphere();
    // 0x06000A60  slot 65535  RVA 0x02AAC6C4
    public static UnityEngine.Quaternion get_rotation();
    // 0x06000A61  slot 65535  RVA 0x02AAC758
    public static UnityEngine.Quaternion get_rotationUniform();
    // 0x06000A62  slot 65535  RVA 0x02AAC7EC
    public static int get_seed();
    // 0x06000A63  slot 65535  RVA 0x02AAC820
    public static void set_seed(int value);
    // 0x06000A64  slot 65535  RVA 0x02AAC860
    public static float RandomRange(float min, float max);
    // 0x06000A65  slot 65535  RVA 0x02AAC8AC
    public static int RandomRange(int min, int max);
    // 0x06000A66  slot 65535  RVA 0x02AAC8FC
    public static UnityEngine.Color ColorHSV();
    // 0x06000A67  slot 65535  RVA 0x02AACA78
    public static UnityEngine.Color ColorHSV(float hueMin, float hueMax);
    // 0x06000A68  slot 65535  RVA 0x02AACA94
    public static UnityEngine.Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax);
    // 0x06000A69  slot 65535  RVA 0x02AACAA8
    public static UnityEngine.Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax);
    // 0x06000A6A  slot 65535  RVA 0x02AAC920
    public static UnityEngine.Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax, float alphaMin, float alphaMax);
    // 0x06000A6B  slot 65535  RVA 0x02AAC320
    private static void get_state_Injected(State ret);
    // 0x06000A6C  slot 65535  RVA 0x02AAC3AC
    private static void set_state_Injected(State value);
    // 0x06000A6D  slot 65535  RVA 0x02AAC564
    private static void get_insideUnitSphere_Injected(UnityEngine.Vector3 ret);
    // 0x06000A6E  slot 65535  RVA 0x02AAC684
    private static void get_onUnitSphere_Injected(UnityEngine.Vector3 ret);
    // 0x06000A6F  slot 65535  RVA 0x02AAC718
    private static void get_rotation_Injected(UnityEngine.Quaternion ret);
    // 0x06000A70  slot 65535  RVA 0x02AAC7AC
    private static void get_rotationUniform_Injected(UnityEngine.Quaternion ret);
    // 0x17000229
    public T state { get; set; }
    // 0x1700022A
    public T value { get; set; }
    // 0x1700022B
    public T insideUnitSphere { get; set; }
    // 0x1700022C
    public T insideUnitCircle { get; set; }
    // 0x1700022D
    public T onUnitSphere { get; set; }
    // 0x1700022E
    public T rotation { get; set; }
    // 0x1700022F
    public TProcessor rotationUniform { get; set; }
    // 0x17000230
    public ArrayType seed { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000106
  public class ResourceRequest : UnityEngine.AsyncOperation
  {
    // 0x040004C8
    string m_Path;
    // 0x040004C9
    System.Type m_Type;
    // 0x06000A71  slot 4  RVA 0x02AB7844
    protected virtual UnityEngine.Object GetResult();
    // 0x06000A72  slot 65535  RVA 0x02AB78D4
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000107
  internal sealed interface ResourcesAPIInternal
  {
    // 0x06000A73  slot 65535  RVA 0x02AB7BCC
    public static UnityEngine.Object[] FindObjectsOfTypeAll(System.Type type);
    // 0x06000A74  slot 65535  RVA 0x02AB7C4C
    public static UnityEngine.Shader FindShaderByName(string name);
    // 0x06000A75  slot 65535  RVA 0x02AB7CDC
    public static UnityEngine.Object Load(string path, System.Type systemTypeInstance);
    // 0x06000A76  slot 65535  RVA 0x02AB7D6C
    public static void UnloadAsset(UnityEngine.Object assetToUnload);
  }
}

namespace UnityEngine
{
  // token 0x02000108
  public class ResourcesAPI
  {
    // 0x040004CA
    UnityEngine.ResourcesAPI s_DefaultAPI;
    // 0x040004CB
    UnityEngine.ResourcesAPI <overrideAPI>k__BackingField;
    // 0x06000A77  slot 65535  RVA 0x02AB78DC
    internal static UnityEngine.ResourcesAPI get_ActiveAPI();
    // 0x06000A78  slot 65535  RVA 0x02AB7B20
    public static UnityEngine.ResourcesAPI get_overrideAPI();
    // 0x06000A79  slot 65535  RVA 0x02AB7B84
    protected internal void .ctor();
    // 0x06000A7A  slot 4  RVA 0x02AB7B8C
    protected internal virtual UnityEngine.Object[] FindObjectsOfTypeAll(System.Type systemTypeInstance);
    // 0x06000A7B  slot 5  RVA 0x02AB7C0C
    protected internal virtual UnityEngine.Shader FindShaderByName(string name);
    // 0x06000A7C  slot 6  RVA 0x02AB7C8C
    protected internal virtual UnityEngine.Object Load(string path, System.Type systemTypeInstance);
    // 0x06000A7D  slot 7  RVA 0x02AB7D2C
    protected internal virtual void UnloadAsset(UnityEngine.Object assetToUnload);
    // 0x06000A7E  slot 65535  RVA 0x02AB7DAC
    private static void .cctor();
    // 0x17000231
    public T ActiveAPI { get; set; }
    // 0x17000232
    public T overrideAPI { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000109
  public sealed class Resources
  {
    // 0x06000A7F  slot 65535  no body
    internal static T[] ConvertObjects(UnityEngine.Object[] rawObjects);
    // 0x06000A80  slot 65535  RVA 0x02AA1674
    public static UnityEngine.Object[] FindObjectsOfTypeAll(System.Type type);
    // 0x06000A81  slot 65535  RVA 0x02AB79A0
    public static UnityEngine.Object Load(string path);
    // 0x06000A82  slot 65535  no body
    public static T Load(string path);
    // 0x06000A83  slot 65535  RVA 0x02AB7850
    public static UnityEngine.Object Load(string path, System.Type systemTypeInstance);
    // 0x06000A84  slot 65535  RVA 0x02AB7A28
    public static UnityEngine.Object GetBuiltinResource(System.Type type, string path);
    // 0x06000A85  slot 65535  no body
    public static T GetBuiltinResource(string path);
    // 0x06000A86  slot 65535  RVA 0x02AB7A78
    public static void UnloadAsset(UnityEngine.Object assetToUnload);
    // 0x06000A87  slot 65535  RVA 0x02AB7AEC
    public static UnityEngine.AsyncOperation UnloadUnusedAssets();
  }
}

namespace UnityEngine
{
  // token 0x0200010A
  public sealed interface RuntimeOcclusionCulling
  {
    // 0x06000A88  slot 65535  RVA 0x02AB7E68
    public static bool get_bEnableMaskedOcclusionCulling();
    // 0x06000A89  slot 65535  RVA 0x02AB7E9C
    public static int get_mocDepthBufferWidth();
    // 0x06000A8A  slot 65535  RVA 0x02AB7ED0
    public static int get_mocDepthBufferHeight();
    // 0x06000A8B  slot 65535  RVA 0x02AB7F04
    public static bool get_bMOCDrawDepthTexture();
    // 0x06000A8C  slot 65535  RVA 0x02AB7F38
    public static void set_bMOCDrawDepthTexture(bool value);
    // 0x06000A8D  slot 65535  RVA 0x02AB7F78
    public static UnityEngine.Texture2D get_mocDepthTexture();
    // 0x06000A8E  slot 65535  RVA 0x02AB7FAC
    public static void set_mocUseScreenRect(bool value);
    // 0x17000233
    public T bEnableMaskedOcclusionCulling { get; set; }
    // 0x17000234
    public T mocDepthBufferWidth { get; set; }
    // 0x17000235
    public T mocDepthBufferHeight { get; set; }
    // 0x17000236
    public T bMOCDrawDepthTexture { get; set; }
    // 0x17000237
    public T mocDepthTexture { get; set; }
    // 0x17000238
    public void mocUseScreenRect { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200010B
  public class AsyncOperation : UnityEngine.YieldInstruction
  {
    // 0x040004CC
    System.IntPtr m_Ptr;
    // 0x040004CD
    System.Action<UnityEngine.AsyncOperation> m_completeCallback;
    // 0x06000A8F  slot 65535  RVA 0x0323B044
    private static void InternalDestroy(System.IntPtr ptr);
    // 0x06000A90  slot 65535  RVA 0x0323B084
    public bool get_isDone();
    // 0x06000A91  slot 1  RVA 0x0323B0C4
    protected virtual void Finalize();
    // 0x06000A92  slot 65535  RVA 0x0323B160
    internal void InvokeCompletionEvent();
    // 0x06000A93  slot 65535  RVA 0x0323B1BC
    public void add_completed(System.Action<UnityEngine.AsyncOperation> value);
    // 0x06000A94  slot 65535  RVA 0x0323B29C
    public void remove_completed(System.Action<UnityEngine.AsyncOperation> value);
    // 0x06000A95  slot 65535  RVA 0x0323B318
    public void .ctor();
    // 0x17000239
    public T isDone { get; set; }
    // 0x1400000B
    public event System.Action<UnityEngine.AsyncOperation> completed;
  }
}

namespace UnityEngine
{
  // token 0x0200010C
  internal class AttributeHelperEngine
  {
    // 0x040004CE
    UnityEngine.DisallowMultipleComponent[] _disallowMultipleComponentArray;
    // 0x040004CF
    UnityEngine.ExecuteInEditMode[] _executeInEditModeArray;
    // 0x040004D0
    UnityEngine.RequireComponent[] _requireComponentArray;
    // 0x06000A96  slot 65535  RVA 0x0323B320
    private static System.Type GetParentTypeDisallowingMultipleInclusion(System.Type type);
    // 0x06000A97  slot 65535  RVA 0x0323B434
    private static System.Type[] GetRequiredComponents(System.Type klass);
    // 0x06000A98  slot 65535  RVA 0x0323B7A4
    private static int GetExecuteMode(System.Type klass);
    // 0x06000A99  slot 65535  RVA 0x0323B8C4
    private static int CheckIsEditorScript(System.Type klass);
    // 0x06000A9A  slot 65535  RVA 0x0323B9C0
    private static int GetDefaultExecutionOrderFor(System.Type klass);
    // 0x06000A9B  slot 65535  no body
    private static T GetCustomAttributeOfType(System.Type klass);
    // 0x06000A9C  slot 65535  RVA 0x0323BA4C
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x0200010D
  public sealed class DisallowMultipleComponent : System.Attribute
  {
    // 0x06000A9D  slot 65535  RVA 0x032533A8
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x0200010E
  public sealed class RequireComponent : System.Attribute
  {
    // 0x040004D1
    System.Type m_Type0;
    // 0x040004D2
    System.Type m_Type1;
    // 0x040004D3
    System.Type m_Type2;
    // 0x06000A9E  slot 65535  RVA 0x02AB7658
    public void .ctor(System.Type requiredComponent);
    // 0x06000A9F  slot 65535  RVA 0x02AB7684
    public void .ctor(System.Type requiredComponent, System.Type requiredComponent2);
  }
}

namespace UnityEngine
{
  // token 0x0200010F
  public sealed class AddComponentMenu : System.Attribute
  {
    // 0x040004D4
    string m_AddComponentMenu;
    // 0x040004D5
    int m_Ordering;
    // 0x06000AA0  slot 65535  RVA 0x032361E4
    public void .ctor(string menuName);
    // 0x06000AA1  slot 65535  RVA 0x03236214
    public void .ctor(string menuName, int order);
  }
}

namespace UnityEngine
{
  // token 0x02000110
  public sealed class CreateAssetMenuAttribute : System.Attribute
  {
    // 0x040004D6
    string <menuName>k__BackingField;
    // 0x040004D7
    string <fileName>k__BackingField;
    // 0x040004D8
    int <order>k__BackingField;
    // 0x06000AA2  slot 65535  RVA 0x0324D778
    public void set_menuName(string value);
    // 0x06000AA3  slot 65535  RVA 0x0324D780
    public void set_fileName(string value);
    // 0x06000AA4  slot 65535  RVA 0x0324D788
    public void set_order(int value);
    // 0x06000AA5  slot 65535  RVA 0x0324D790
    public void .ctor();
    // 0x1700023A
    public void menuName { get; set; }
    // 0x1700023B
    public void fileName { get; set; }
    // 0x1700023C
    public void order { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000111
  public sealed class ContextMenu : System.Attribute
  {
    // 0x040004D9
    string menuItem;
    // 0x040004DA
    bool validate;
    // 0x040004DB
    int priority;
    // 0x06000AA6  slot 65535  RVA 0x0324D520
    public void .ctor(string itemName);
    // 0x06000AA7  slot 65535  RVA 0x0324D55C
    public void .ctor(string itemName, bool isValidateFunction);
    // 0x06000AA8  slot 65535  RVA 0x0324D5A8
    public void .ctor(string itemName, bool isValidateFunction, int priority);
  }
}

namespace UnityEngine
{
  // token 0x02000112
  public sealed class ExecuteInEditMode : System.Attribute
  {
    // 0x06000AA9  slot 65535  RVA 0x03A97D18
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000113
  public sealed class ExecuteAlways : System.Attribute
  {
    // 0x06000AAA  slot 65535  RVA 0x03A97D10
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000114
  public sealed class HideInInspector : System.Attribute
  {
    // 0x06000AAB  slot 65535  RVA 0x03A9D588
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000115
  public sealed class HelpURLAttribute : System.Attribute
  {
    // 0x040004DC
    string m_Url;
    // 0x040004DD
    bool m_Dispatcher;
    // 0x040004DE
    string m_DispatchingFieldName;
    // 0x06000AAC  slot 65535  RVA 0x03A9D51C
    public void .ctor(string url);
  }
}

namespace UnityEngine
{
  // token 0x02000116
  public class DefaultExecutionOrder : System.Attribute
  {
    // 0x040004DF
    int m_Order;
    // 0x06000AAD  slot 65535  RVA 0x032530B4
    public void .ctor(int order);
    // 0x06000AAE  slot 65535  RVA 0x0323BA44
    public int get_order();
    // 0x1700023D
    public T order { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000117
  public class AssemblyIsEditorAssembly : System.Attribute
  {
  }
}

namespace UnityEngine
{
  // token 0x02000118
  public class ExcludeFromPresetAttribute : System.Attribute
  {
    // 0x06000AAF  slot 65535  RVA 0x03A97D08
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000119
  public class Behaviour : UnityEngine.Component
  {
    // 0x06000AB0  slot 65535  RVA 0x0323C090
    public bool get_enabled();
    // 0x06000AB1  slot 65535  RVA 0x0323C0D0
    public void set_enabled(bool value);
    // 0x06000AB2  slot 65535  RVA 0x0323C120
    public bool get_isActiveAndEnabled();
    // 0x06000AB3  slot 65535  RVA 0x0323C160
    public void .ctor();
    // 0x1700023E
    public T enabled { get; set; }
    // 0x1700023F
    public T isActiveAndEnabled { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200011A
  internal sealed struct CastHelper`1
  {
    // 0x040004E0
    T t;
    // 0x040004E1
    System.IntPtr onePointerFurtherThanT;
  }
}

namespace UnityEngine
{
  // token 0x0200011B
  internal sealed interface ClassLibraryInitializer
  {
    // 0x06000AB4  slot 65535  RVA 0x03244830
    private static void Init();
  }
}

namespace UnityEngine
{
  // token 0x0200011C
  public class Component
  {
    // 0x06000AB5  slot 65535  RVA 0x0324C088
    public UnityEngine.Transform get_transform();
    // 0x06000AB6  slot 65535  RVA 0x0324C0C8
    public UnityEngine.GameObject get_gameObject();
    // 0x06000AB7  slot 65535  RVA 0x0324C108
    public UnityEngine.Component GetComponent(System.Type type);
    // 0x06000AB8  slot 65535  RVA 0x0324C168
    internal void GetComponentFastPath(System.Type type, System.IntPtr oneFurtherThanResultValue);
    // 0x06000AB9  slot 65535  no body
    public T GetComponent();
    // 0x06000ABA  slot 65535  no body
    public bool TryGetComponent(T component);
    // 0x06000ABB  slot 65535  RVA 0x0324C1C0
    public UnityEngine.Component GetComponentInChildren(System.Type t, bool includeInactive);
    // 0x06000ABC  slot 65535  no body
    public T GetComponentInChildren(bool includeInactive);
    // 0x06000ABD  slot 65535  no body
    public T GetComponentInChildren();
    // 0x06000ABE  slot 65535  no body
    public T[] GetComponentsInChildren(bool includeInactive);
    // 0x06000ABF  slot 65535  no body
    public void GetComponentsInChildren(bool includeInactive, System.Collections.Generic.List<T> result);
    // 0x06000AC0  slot 65535  no body
    public T[] GetComponentsInChildren();
    // 0x06000AC1  slot 65535  no body
    public void GetComponentsInChildren(System.Collections.Generic.List<T> results);
    // 0x06000AC2  slot 65535  RVA 0x0324C228
    public UnityEngine.Component GetComponentInParent(System.Type t, bool includeInactive);
    // 0x06000AC3  slot 65535  RVA 0x0324C290
    public UnityEngine.Component GetComponentInParent(System.Type t);
    // 0x06000AC4  slot 65535  no body
    public T GetComponentInParent();
    // 0x06000AC5  slot 65535  no body
    public T[] GetComponentsInParent(bool includeInactive);
    // 0x06000AC6  slot 65535  no body
    public void GetComponentsInParent(bool includeInactive, System.Collections.Generic.List<T> results);
    // 0x06000AC7  slot 65535  no body
    public T[] GetComponentsInParent();
    // 0x06000AC8  slot 65535  RVA 0x0324C2F4
    private void GetComponentsForListInternal(System.Type searchType, object resultList);
    // 0x06000AC9  slot 65535  RVA 0x0324C34C
    public void GetComponents(System.Type type, System.Collections.Generic.List<UnityEngine.Component> results);
    // 0x06000ACA  slot 65535  no body
    public void GetComponents(System.Collections.Generic.List<T> results);
    // 0x06000ACB  slot 65535  RVA 0x0324C3A4
    public void set_tag(string value);
    // 0x06000ACC  slot 65535  no body
    public T[] GetComponents();
    // 0x06000ACD  slot 65535  RVA 0x0324C404
    public bool CompareTag(string tag);
    // 0x06000ACE  slot 65535  RVA 0x0324C464
    public void SendMessage(string methodName, object value);
    // 0x06000ACF  slot 65535  RVA 0x0324C528
    public void SendMessage(string methodName);
    // 0x06000AD0  slot 65535  RVA 0x0324C4C0
    public void SendMessage(string methodName, object value, UnityEngine.SendMessageOptions options);
    // 0x06000AD1  slot 65535  RVA 0x0323C164
    public void .ctor();
    // 0x17000240
    public T transform { get; set; }
    // 0x17000241
    public T gameObject { get; set; }
    // 0x17000242
    public void tag { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200011D
  public sealed class Coroutine : UnityEngine.YieldInstruction
  {
    // 0x040004E2
    System.IntPtr m_Ptr;
    // 0x06000AD2  slot 65535  RVA 0x0324D694
    private void .ctor();
    // 0x06000AD3  slot 1  RVA 0x0324D69C
    protected virtual void Finalize();
    // 0x06000AD4  slot 65535  RVA 0x0324D738
    private static void ReleaseCoroutine(System.IntPtr ptr);
  }
}

namespace UnityEngine
{
  // token 0x0200011E
  internal class SetupCoroutine
  {
    // 0x06000AD5  slot 65535  RVA 0x03625A6C
    public static void InvokeMoveNext(System.Collections.IEnumerator enumerator, System.IntPtr returnValueAddress);
    // 0x06000AD6  slot 65535  RVA 0x03625BB8
    public static object InvokeMember(object behaviour, string name, object variable);
  }
}

namespace UnityEngine
{
  // token 0x0200011F
  public interface CustomYieldInstruction
  {
    // 0x06000AD7  slot 7  no body
    public virtual bool get_keepWaiting();
    // 0x06000AD8  slot 5  RVA 0x0324F85C
    public virtual sealed object get_Current();
    // 0x06000AD9  slot 4  RVA 0x0324F864
    public virtual sealed bool MoveNext();
    // 0x06000ADA  slot 8  RVA 0x0324F870
    public virtual void Reset();
    // 0x06000ADB  slot 65535  RVA 0x0324F874
    protected void .ctor();
    // 0x17000243
    public T keepWaiting { get; set; }
    // 0x17000244
    public T Current { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000120
  internal class EnumInfo
  {
  }
}

namespace UnityEngine
{
  // token 0x02000121
  public class ExcludeFromObjectFactoryAttribute : System.Attribute
  {
    // 0x06000ADC  slot 65535  RVA 0x03A97D00
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000122
  internal sealed class ExtensionOfNativeClassAttribute : System.Attribute
  {
    // 0x06000ADD  slot 65535  RVA 0x03A97D20
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000123
  internal class FailedToLoadScriptObject
  {
  }
}

namespace UnityEngine
{
  // token 0x02000124
  public sealed class GameObject
  {
    // 0x06000ADE  slot 65535  RVA 0x03A9847C
    public static UnityEngine.GameObject CreatePrimitive(UnityEngine.PrimitiveType type);
    // 0x06000ADF  slot 65535  no body
    public T GetComponent();
    // 0x06000AE0  slot 65535  RVA 0x03A984BC
    public UnityEngine.Component GetComponent(System.Type type);
    // 0x06000AE1  slot 65535  RVA 0x03A9850C
    internal void GetComponentFastPath(System.Type type, System.IntPtr oneFurtherThanResultValue);
    // 0x06000AE2  slot 65535  RVA 0x03A98564
    internal UnityEngine.Component GetComponentByName(string type);
    // 0x06000AE3  slot 65535  RVA 0x03A985B4
    public UnityEngine.Component GetComponent(string type);
    // 0x06000AE4  slot 65535  RVA 0x03A98604
    public UnityEngine.Component GetComponentInChildren(System.Type type, bool includeInactive);
    // 0x06000AE5  slot 65535  RVA 0x03A9865C
    public UnityEngine.Component GetComponentInChildren(System.Type type);
    // 0x06000AE6  slot 65535  no body
    public T GetComponentInChildren();
    // 0x06000AE7  slot 65535  no body
    public T GetComponentInChildren(bool includeInactive);
    // 0x06000AE8  slot 65535  RVA 0x03A986B0
    public UnityEngine.Component GetComponentInParent(System.Type type, bool includeInactive);
    // 0x06000AE9  slot 65535  RVA 0x03A98708
    public UnityEngine.Component GetComponentInParent(System.Type type);
    // 0x06000AEA  slot 65535  no body
    public T GetComponentInParent();
    // 0x06000AEB  slot 65535  no body
    public T GetComponentInParent(bool includeInactive);
    // 0x06000AEC  slot 65535  RVA 0x03A9875C
    private System.Array GetComponentsInternal(System.Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList);
    // 0x06000AED  slot 65535  RVA 0x03A987E4
    public UnityEngine.Component[] GetComponents(System.Type type);
    // 0x06000AEE  slot 65535  no body
    public T[] GetComponents();
    // 0x06000AEF  slot 65535  RVA 0x03A98898
    public void GetComponents(System.Type type, System.Collections.Generic.List<UnityEngine.Component> results);
    // 0x06000AF0  slot 65535  no body
    public void GetComponents(System.Collections.Generic.List<T> results);
    // 0x06000AF1  slot 65535  RVA 0x03A98900
    public UnityEngine.Component[] GetComponentsInChildren(System.Type type);
    // 0x06000AF2  slot 65535  RVA 0x03A98908
    public UnityEngine.Component[] GetComponentsInChildren(System.Type type, bool includeInactive);
    // 0x06000AF3  slot 65535  no body
    public T[] GetComponentsInChildren(bool includeInactive);
    // 0x06000AF4  slot 65535  no body
    public void GetComponentsInChildren(bool includeInactive, System.Collections.Generic.List<T> results);
    // 0x06000AF5  slot 65535  no body
    public T[] GetComponentsInChildren();
    // 0x06000AF6  slot 65535  no body
    public void GetComponentsInChildren(System.Collections.Generic.List<T> results);
    // 0x06000AF7  slot 65535  RVA 0x03A989C0
    public UnityEngine.Component[] GetComponentsInParent(System.Type type);
    // 0x06000AF8  slot 65535  RVA 0x03A989C8
    public UnityEngine.Component[] GetComponentsInParent(System.Type type, bool includeInactive);
    // 0x06000AF9  slot 65535  no body
    public void GetComponentsInParent(bool includeInactive, System.Collections.Generic.List<T> results);
    // 0x06000AFA  slot 65535  no body
    public T[] GetComponentsInParent(bool includeInactive);
    // 0x06000AFB  slot 65535  no body
    public T[] GetComponentsInParent();
    // 0x06000AFC  slot 65535  no body
    public bool TryGetComponent(T component);
    // 0x06000AFD  slot 65535  RVA 0x03A98A80
    public bool TryGetComponent(System.Type type, UnityEngine.Component component);
    // 0x06000AFE  slot 65535  RVA 0x03A98B2C
    internal UnityEngine.Component TryGetComponentInternal(System.Type type);
    // 0x06000AFF  slot 65535  RVA 0x03A98B7C
    internal void TryGetComponentFastPath(System.Type type, System.IntPtr oneFurtherThanResultValue);
    // 0x06000B00  slot 65535  RVA 0x03A98BD4
    public static UnityEngine.GameObject FindWithTag(string tag);
    // 0x06000B01  slot 65535  RVA 0x03A98C54
    public void SendMessageUpwards(string methodName, UnityEngine.SendMessageOptions options);
    // 0x06000B02  slot 65535  RVA 0x03A98D18
    public void SendMessage(string methodName, UnityEngine.SendMessageOptions options);
    // 0x06000B03  slot 65535  RVA 0x03A98DDC
    public void BroadcastMessage(string methodName, UnityEngine.SendMessageOptions options);
    // 0x06000B04  slot 65535  RVA 0x03A98EA0
    internal UnityEngine.Component AddComponentInternal(string className);
    // 0x06000B05  slot 65535  RVA 0x03A98EF0
    private UnityEngine.Component Internal_AddComponentWithType(System.Type componentType);
    // 0x06000B06  slot 65535  RVA 0x03A98F40
    public UnityEngine.Component AddComponent(System.Type componentType);
    // 0x06000B07  slot 65535  no body
    public T AddComponent();
    // 0x06000B08  slot 65535  RVA 0x03A98F90
    public UnityEngine.Transform get_transform();
    // 0x06000B09  slot 65535  RVA 0x03A98FD0
    public int get_layer();
    // 0x06000B0A  slot 65535  RVA 0x03A99010
    public void set_layer(int value);
    // 0x06000B0B  slot 65535  RVA 0x03A99060
    public bool get_active();
    // 0x06000B0C  slot 65535  RVA 0x03A990A0
    public void set_active(bool value);
    // 0x06000B0D  slot 65535  RVA 0x03A990F0
    public void SetActive(bool value);
    // 0x06000B0E  slot 65535  RVA 0x03A99140
    public bool get_activeSelf();
    // 0x06000B0F  slot 65535  RVA 0x03A99180
    public bool get_activeInHierarchy();
    // 0x06000B10  slot 65535  RVA 0x03A991C0
    public void SetActiveRecursively(bool state);
    // 0x06000B11  slot 65535  RVA 0x03A99210
    public bool get_isStatic();
    // 0x06000B12  slot 65535  RVA 0x03A99250
    public void set_isStatic(bool value);
    // 0x06000B13  slot 65535  RVA 0x03A992A0
    internal bool get_isStaticBatchable();
    // 0x06000B14  slot 65535  RVA 0x03A992E0
    public string get_tag();
    // 0x06000B15  slot 65535  RVA 0x03A99320
    public void set_tag(string value);
    // 0x06000B16  slot 65535  RVA 0x03A99370
    public bool CompareTag(string tag);
    // 0x06000B17  slot 65535  RVA 0x03A98C14
    public static UnityEngine.GameObject FindGameObjectWithTag(string tag);
    // 0x06000B18  slot 65535  RVA 0x03A993C0
    public static UnityEngine.GameObject[] FindGameObjectsWithTag(string tag);
    // 0x06000B19  slot 65535  RVA 0x03A98CB0
    public void SendMessageUpwards(string methodName, object value, UnityEngine.SendMessageOptions options);
    // 0x06000B1A  slot 65535  RVA 0x03A99400
    public void SendMessageUpwards(string methodName, object value);
    // 0x06000B1B  slot 65535  RVA 0x03A9945C
    public void SendMessageUpwards(string methodName);
    // 0x06000B1C  slot 65535  RVA 0x03A98D74
    public void SendMessage(string methodName, object value, UnityEngine.SendMessageOptions options);
    // 0x06000B1D  slot 65535  RVA 0x03A994B4
    public void SendMessage(string methodName, object value);
    // 0x06000B1E  slot 65535  RVA 0x03A99510
    public void SendMessage(string methodName);
    // 0x06000B1F  slot 65535  RVA 0x03A98E38
    public void BroadcastMessage(string methodName, object parameter, UnityEngine.SendMessageOptions options);
    // 0x06000B20  slot 65535  RVA 0x03A99568
    public void BroadcastMessage(string methodName, object parameter);
    // 0x06000B21  slot 65535  RVA 0x03A995C4
    public void BroadcastMessage(string methodName);
    // 0x06000B22  slot 65535  RVA 0x03A9961C
    public void .ctor(string name);
    // 0x06000B23  slot 65535  RVA 0x03A99708
    public void .ctor();
    // 0x06000B24  slot 65535  RVA 0x03A99798
    public void .ctor(string name, System.Type[] components);
    // 0x06000B25  slot 65535  RVA 0x03A996B8
    private static void Internal_CreateGameObject(UnityEngine.GameObject self, string name);
    // 0x06000B26  slot 65535  RVA 0x03A998C4
    public static UnityEngine.GameObject Find(string name);
    // 0x06000B27  slot 65535  RVA 0x03A99904
    public UnityEngine.SceneManagement.Scene get_scene();
    // 0x06000B28  slot 65535  RVA 0x03A999AC
    public ulong get_sceneCullingMask();
    // 0x06000B29  slot 65535  RVA 0x03A999EC
    public UnityEngine.GameObject get_gameObject();
    // 0x06000B2A  slot 65535  RVA 0x03A9995C
    private void get_scene_Injected(UnityEngine.SceneManagement.Scene ret);
    // 0x17000245
    public T transform { get; set; }
    // 0x17000246
    public T layer { get; set; }
    // 0x17000247
    public T active { get; set; }
    // 0x17000248
    public T activeSelf { get; set; }
    // 0x17000249
    public T activeInHierarchy { get; set; }
    // 0x1700024A
    public T isStatic { get; set; }
    // 0x1700024B
    public T isStaticBatchable { get; set; }
    // 0x1700024C
    public T tag { get; set; }
    // 0x1700024D
    public T scene { get; set; }
    // 0x1700024E
    public T sceneCullingMask { get; set; }
    // 0x1700024F
    public T gameObject { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000125
  public sealed struct LayerMask
  {
    // 0x040004E3
    int m_Mask;
    // 0x06000B2B  slot 65535  RVA 0x03A9EA18
    public static int op_Implicit(UnityEngine.LayerMask mask);
    // 0x06000B2C  slot 65535  RVA 0x03A9EA1C
    public static UnityEngine.LayerMask op_Implicit(int intVal);
    // 0x06000B2D  slot 65535  RVA 0x03A9EA24
    public int get_value();
    // 0x06000B2E  slot 65535  RVA 0x03A9EA2C
    public void set_value(int value);
    // 0x06000B2F  slot 65535  RVA 0x03A9EA34
    public static string LayerToName(int layer);
    // 0x06000B30  slot 65535  RVA 0x03A9EA74
    public static int NameToLayer(string layerName);
    // 0x06000B31  slot 65535  RVA 0x03A9EAB4
    public static int GetMask(string[] layerNames);
    // 0x17000250
    public T value { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000126
  internal sealed interface ManagedStreamHelpers
  {
    // 0x06000B32  slot 65535  RVA 0x03AA3568
    internal static void ValidateLoadFromStream(System.IO.Stream stream);
    // 0x06000B33  slot 65535  RVA 0x03AA3670
    internal static void ManagedStreamRead(byte[] buffer, int offset, int count, System.IO.Stream stream, System.IntPtr returnValueAddress);
    // 0x06000B34  slot 65535  RVA 0x03AA3780
    internal static void ManagedStreamSeek(long offset, uint origin, System.IO.Stream stream, System.IntPtr returnValueAddress);
    // 0x06000B35  slot 65535  RVA 0x03AA3888
    internal static void ManagedStreamLength(System.IO.Stream stream, System.IntPtr returnValueAddress);
  }
}

namespace UnityEngine
{
  // token 0x02000127
  public class MonoBehaviour : UnityEngine.Behaviour
  {
    // 0x06000B36  slot 65535  RVA 0x02A9F31C
    public bool IsInvoking();
    // 0x06000B37  slot 65535  RVA 0x02A9F39C
    public void CancelInvoke();
    // 0x06000B38  slot 65535  RVA 0x02A9F41C
    public void Invoke(string methodName, float time);
    // 0x06000B39  slot 65535  RVA 0x02A9F4E8
    public void InvokeRepeating(string methodName, float time, float repeatRate);
    // 0x06000B3A  slot 65535  RVA 0x02A9F5B0
    public void CancelInvoke(string methodName);
    // 0x06000B3B  slot 65535  RVA 0x02A9F650
    public bool IsInvoking(string methodName);
    // 0x06000B3C  slot 65535  RVA 0x02A9F6F0
    public UnityEngine.Coroutine StartCoroutine(string methodName);
    // 0x06000B3D  slot 65535  RVA 0x02A9F6F8
    public UnityEngine.Coroutine StartCoroutine(string methodName, object value);
    // 0x06000B3E  slot 65535  RVA 0x02A9F8A0
    public UnityEngine.Coroutine StartCoroutine(System.Collections.IEnumerator routine);
    // 0x06000B3F  slot 65535  RVA 0x02A9F9EC
    public UnityEngine.Coroutine StartCoroutine_Auto(System.Collections.IEnumerator routine);
    // 0x06000B40  slot 65535  RVA 0x02A9F9F0
    public void StopCoroutine(System.Collections.IEnumerator routine);
    // 0x06000B41  slot 65535  RVA 0x02A9FB3C
    public void StopCoroutine(UnityEngine.Coroutine routine);
    // 0x06000B42  slot 65535  RVA 0x02A9FC88
    public void StopCoroutine(string methodName);
    // 0x06000B43  slot 65535  RVA 0x02A9FCD8
    public void StopAllCoroutines();
    // 0x06000B44  slot 65535  RVA 0x02A9FD18
    public bool get_useGUILayout();
    // 0x06000B45  slot 65535  RVA 0x02A9FD58
    public void set_useGUILayout(bool value);
    // 0x06000B46  slot 65535  RVA 0x02A9FDA8
    public static void print(object message);
    // 0x06000B47  slot 65535  RVA 0x02A9F3DC
    private static void Internal_CancelInvokeAll(UnityEngine.MonoBehaviour self);
    // 0x06000B48  slot 65535  RVA 0x02A9F35C
    private static bool Internal_IsInvokingAll(UnityEngine.MonoBehaviour self);
    // 0x06000B49  slot 65535  RVA 0x02A9F480
    private static void InvokeDelayed(UnityEngine.MonoBehaviour self, string methodName, float time, float repeatRate);
    // 0x06000B4A  slot 65535  RVA 0x02A9F600
    private static void CancelInvoke(UnityEngine.MonoBehaviour self, string methodName);
    // 0x06000B4B  slot 65535  RVA 0x02A9F6A0
    private static bool IsInvoking(UnityEngine.MonoBehaviour self, string methodName);
    // 0x06000B4C  slot 65535  RVA 0x02A9F808
    private static bool IsObjectMonoBehaviour(UnityEngine.Object obj);
    // 0x06000B4D  slot 65535  RVA 0x02A9F848
    private UnityEngine.Coroutine StartCoroutineManaged(string methodName, object value);
    // 0x06000B4E  slot 65535  RVA 0x02A9F99C
    private UnityEngine.Coroutine StartCoroutineManaged2(System.Collections.IEnumerator enumerator);
    // 0x06000B4F  slot 65535  RVA 0x02A9FC38
    private void StopCoroutineManaged(UnityEngine.Coroutine routine);
    // 0x06000B50  slot 65535  RVA 0x02A9FAEC
    private void StopCoroutineFromEnumeratorManaged(System.Collections.IEnumerator routine);
    // 0x06000B51  slot 65535  RVA 0x02A9FE0C
    internal string GetScriptClassName();
    // 0x06000B52  slot 65535  RVA 0x02A9FE4C
    public void .ctor();
    // 0x17000251
    public FieldType useGUILayout { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000128
  internal sealed class NoAllocHelpers
  {
    // 0x06000B53  slot 65535  no body
    public static void ResizeList(System.Collections.Generic.List<T> list, int size);
    // 0x06000B54  slot 65535  no body
    public static void EnsureListElemCount(System.Collections.Generic.List<T> list, int count);
    // 0x06000B55  slot 65535  RVA 0x02AA0008
    public static int SafeLength(System.Array values);
    // 0x06000B56  slot 65535  no body
    public static int SafeLength(System.Collections.Generic.List<T> values);
    // 0x06000B57  slot 65535  no body
    public static T[] ExtractArrayFromListT(System.Collections.Generic.List<T> list);
    // 0x06000B58  slot 65535  RVA 0x02AA0018
    internal static void Internal_ResizeList(object list, int size);
    // 0x06000B59  slot 65535  RVA 0x02AA0068
    public static System.Array ExtractArrayFromList(object list);
  }
}

namespace UnityEngine
{
  // token 0x02000129
  public sealed struct RangeInt
  {
    // 0x040004E4
    int start;
    // 0x040004E5
    int length;
    // 0x06000B5A  slot 65535  RVA 0x02AACAEC
    public int get_end();
    // 0x06000B5B  slot 65535  RVA 0x02AACAF8
    public void .ctor(int start, int length);
    // 0x17000252
    public T end { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200012A
  public sealed struct RenderLayerMask
  {
    // 0x040004E6
    int m_Mask;
    // 0x06000B5C  slot 65535  RVA 0x02AB0298
    public static int NameToLayer(string layerName);
    // 0x06000B5D  slot 65535  RVA 0x02AB02D8
    public static int GetMask(string[] layerNames);
  }
}

namespace UnityEngine
{
  // token 0x0200012B
  public sealed enum RuntimeInitializeLoadType
  {
    // 0x040004E7
    int value__;
    // 0x040004E8
    UnityEngine.RuntimeInitializeLoadType AfterSceneLoad;
    // 0x040004E9
    UnityEngine.RuntimeInitializeLoadType BeforeSceneLoad;
    // 0x040004EA
    UnityEngine.RuntimeInitializeLoadType AfterAssembliesLoaded;
    // 0x040004EB
    UnityEngine.RuntimeInitializeLoadType BeforeSplashScreen;
    // 0x040004EC
    UnityEngine.RuntimeInitializeLoadType SubsystemRegistration;
  }
}

namespace UnityEngine
{
  // token 0x0200012C
  public class RuntimeInitializeOnLoadMethodAttribute : UnityEngine.Scripting.PreserveAttribute
  {
    // 0x040004ED
    UnityEngine.RuntimeInitializeLoadType m_LoadType;
    // 0x06000B5E  slot 65535  RVA 0x02AB7E0C
    public void .ctor();
    // 0x06000B5F  slot 65535  RVA 0x02AB7E3C
    public void .ctor(UnityEngine.RuntimeInitializeLoadType loadType);
    // 0x06000B60  slot 65535  RVA 0x02AB7E34
    private void set_loadType(UnityEngine.RuntimeInitializeLoadType value);
    // 0x17000253
    public void loadType { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200012D
  public class ScriptableObject
  {
    // 0x06000B61  slot 65535  RVA 0x036245BC
    public void .ctor();
    // 0x06000B62  slot 65535  RVA 0x03624688
    public static UnityEngine.ScriptableObject CreateInstance(System.Type type);
    // 0x06000B63  slot 65535  no body
    public static T CreateInstance();
    // 0x06000B64  slot 65535  RVA 0x03624648
    private static void CreateScriptableObject(UnityEngine.ScriptableObject self);
    // 0x06000B65  slot 65535  RVA 0x036246CC
    internal static UnityEngine.ScriptableObject CreateScriptableObjectInstanceFromType(System.Type type, bool applyDefaultsAndReset);
  }
}

  // token 0x0200012F
  private sealed struct TestClass
  {
    // 0x040004EE
    int value;
  }

namespace UnityEngine
{
  // token 0x0200012E
  internal class ScriptingUtility
  {
    // 0x06000B66  slot 65535  RVA 0x03625A4C
    private static bool IsManagedCodeWorking();
  }
}

namespace UnityEngine
{
  // token 0x02000130
  public class SelectionBaseAttribute : System.Attribute
  {
    // 0x06000B67  slot 65535  RVA 0x03625A54
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000131
  public sealed interface StackTraceUtility
  {
    // 0x040004EF
    string projectFolder;
    // 0x06000B68  slot 65535  RVA 0x0362BEF8
    internal static void SetProjectFolder(string folder);
    // 0x06000B69  slot 65535  RVA 0x0362BFE8
    public static string ExtractStackTrace();
    // 0x06000B6A  slot 65535  RVA 0x0362C814
    internal static void ExtractStringFromExceptionInternal(object exceptiono, string message, string stackTrace);
    // 0x06000B6B  slot 65535  RVA 0x0362C138
    internal static string ExtractFormattedStackTrace(System.Diagnostics.StackTrace stackTrace);
    // 0x06000B6C  slot 65535  RVA 0x0362CB8C
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x02000132
  public class UnityException : System.Exception
  {
    // 0x06000B6D  slot 65535  RVA 0x036396F0
    public void .ctor();
    // 0x06000B6E  slot 65535  RVA 0x0362F888
    public void .ctor(string message);
    // 0x06000B6F  slot 65535  RVA 0x0363977C
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

  // token 0x02000134
  internal sealed enum CreateOptions
  {
    // 0x040004F0
    int value__;
    // 0x040004F1
    CreateOptions None;
    // 0x040004F2
    CreateOptions CreateNativeObject;
  }

  // token 0x02000135
  private sealed interface EncodingUtility
  {
    // 0x040004F3
    System.Collections.Generic.KeyValuePair<byte[], System.Text.Encoding>[] encodingLookup;
    // 0x040004F4
    System.Text.Encoding targetEncoding;
    // 0x06000B7A  slot 65535  RVA 0x04EBF09C
    private static void .cctor();
  }

namespace UnityEngine
{
  // token 0x02000133
  public class TextAsset
  {
    // 0x06000B70  slot 65535  RVA 0x0362E858
    public byte[] get_bytes();
    // 0x06000B71  slot 65535  RVA 0x0362E898
    private byte[] GetPreviewBytes(int maxByteCount);
    // 0x06000B72  slot 65535  RVA 0x0362E8E8
    private static void Internal_CreateInstance(UnityEngine.TextAsset self, string text);
    // 0x06000B73  slot 65535  RVA 0x0362E938
    public string get_text();
    // 0x06000B74  slot 3  RVA 0x0362EC74
    public virtual string ToString();
    // 0x06000B75  slot 65535  RVA 0x0362EC78
    public void .ctor();
    // 0x06000B76  slot 65535  RVA 0x0362ED3C
    public void .ctor(string text);
    // 0x06000B77  slot 65535  RVA 0x0362EC84
    internal void .ctor(CreateOptions options, string text);
    // 0x06000B78  slot 65535  RVA 0x0362ED48
    internal string GetPreview(int maxChars);
    // 0x06000B79  slot 65535  RVA 0x0362E97C
    internal static string DecodeString(byte[] bytes);
    // 0x17000254
    public T bytes { get; set; }
    // 0x17000255
    public T text { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000136
  public class TrackedReference
  {
    // 0x040004F5
    System.IntPtr m_Ptr;
    // 0x06000B7B  slot 65535  RVA 0x03634A40
    protected void .ctor();
    // 0x06000B7C  slot 65535  RVA 0x03634A48
    public static bool op_Equality(UnityEngine.TrackedReference x, UnityEngine.TrackedReference y);
    // 0x06000B7D  slot 65535  RVA 0x03634ADC
    public static bool op_Inequality(UnityEngine.TrackedReference x, UnityEngine.TrackedReference y);
    // 0x06000B7E  slot 0  RVA 0x03634AF8
    public virtual bool Equals(object o);
    // 0x06000B7F  slot 2  RVA 0x03634B84
    public virtual int GetHashCode();
    // 0x06000B80  slot 65535  RVA 0x03634B90
    public static bool op_Implicit(UnityEngine.TrackedReference exists);
  }
}

  // token 0x02000138
  private sealed class <>c
  {
    // 0x040004F6
    <>c <>9;
    // 0x040004F7
    System.UnhandledExceptionEventHandler <>9__0_0;
    // 0x06000B82  slot 65535  RVA 0x04EBF4C0
    private static void .cctor();
    // 0x06000B83  slot 65535  RVA 0x04EBF520
    public void .ctor();
    // 0x06000B84  slot 65535  RVA 0x04EBF528
    internal void <RegisterUECatcher>b__0_0(object sender, System.UnhandledExceptionEventArgs e);
  }

namespace UnityEngine
{
  // token 0x02000137
  internal sealed class UnhandledExceptionHandler
  {
    // 0x06000B81  slot 65535  RVA 0x03638340
    private static void RegisterUECatcher();
  }
}

namespace UnityEngine
{
  // token 0x02000139
  public sealed enum HideFlags
  {
    // 0x040004F8
    int value__;
    // 0x040004F9
    UnityEngine.HideFlags None;
    // 0x040004FA
    UnityEngine.HideFlags HideInHierarchy;
    // 0x040004FB
    UnityEngine.HideFlags HideInInspector;
    // 0x040004FC
    UnityEngine.HideFlags DontSaveInEditor;
    // 0x040004FD
    UnityEngine.HideFlags NotEditable;
    // 0x040004FE
    UnityEngine.HideFlags DontSaveInBuild;
    // 0x040004FF
    UnityEngine.HideFlags DontUnloadUnusedAsset;
    // 0x04000500
    UnityEngine.HideFlags DontSave;
    // 0x04000501
    UnityEngine.HideFlags HideAndDontSave;
  }
}

namespace UnityEngine
{
  // token 0x0200013A
  public sealed enum FindObjectsSortMode
  {
    // 0x04000502
    int value__;
    // 0x04000503
    UnityEngine.FindObjectsSortMode None;
    // 0x04000504
    UnityEngine.FindObjectsSortMode InstanceID;
  }
}

namespace UnityEngine
{
  // token 0x0200013B
  public sealed enum FindObjectsInactive
  {
    // 0x04000505
    int value__;
    // 0x04000506
    UnityEngine.FindObjectsInactive Exclude;
    // 0x04000507
    UnityEngine.FindObjectsInactive Include;
  }
}

namespace UnityEngine
{
  // token 0x0200013C
  public class Object
  {
    // 0x04000508
    System.IntPtr m_CachedPtr;
    // 0x04000509
    int OffsetOfInstanceIDInCPlusPlusObject;
    // 0x0400050A
    string objectIsNullMessage;
    // 0x0400050B
    string cloneDestroyedMessage;
    // 0x06000B85  slot 65535  RVA 0x02AA00B0
    public int GetInstanceID();
    // 0x06000B86  slot 2  RVA 0x02AA0224
    public virtual int GetHashCode();
    // 0x06000B87  slot 0  RVA 0x02AA022C
    public virtual bool Equals(object other);
    // 0x06000B88  slot 65535  RVA 0x02AA0470
    public static bool op_Implicit(UnityEngine.Object exists);
    // 0x06000B89  slot 65535  RVA 0x02AA03AC
    private static bool CompareBaseObjects(UnityEngine.Object lhs, UnityEngine.Object rhs);
    // 0x06000B8A  slot 65535  RVA 0x02AA0530
    private void EnsureRunningOnMainThread();
    // 0x06000B8B  slot 65535  RVA 0x02AA04E0
    private static bool IsNativeObjectAlive(UnityEngine.Object o);
    // 0x06000B8C  slot 65535  RVA 0x02AA062C
    private System.IntPtr GetCachedPtr();
    // 0x06000B8D  slot 65535  RVA 0x02AA0634
    public string get_name();
    // 0x06000B8E  slot 65535  RVA 0x02AA06F4
    public void set_name(string value);
    // 0x06000B8F  slot 65535  RVA 0x02AA07D4
    public static UnityEngine.Object Instantiate(UnityEngine.Object original, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000B90  slot 65535  RVA 0x02AA0A90
    public static UnityEngine.Object Instantiate(UnityEngine.Object original, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Transform parent);
    // 0x06000B91  slot 65535  RVA 0x02AA0D0C
    public static UnityEngine.Object Instantiate(UnityEngine.Object original);
    // 0x06000B92  slot 65535  RVA 0x02AA0E4C
    public static UnityEngine.Object Instantiate(UnityEngine.Object original, UnityEngine.Transform parent);
    // 0x06000B93  slot 65535  RVA 0x02AA0EC0
    public static UnityEngine.Object Instantiate(UnityEngine.Object original, UnityEngine.Transform parent, bool instantiateInWorldSpace);
    // 0x06000B94  slot 65535  no body
    public static T Instantiate(T original);
    // 0x06000B95  slot 65535  no body
    public static T Instantiate(T original, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000B96  slot 65535  no body
    public static T Instantiate(T original, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Transform parent);
    // 0x06000B97  slot 65535  no body
    public static T Instantiate(T original, UnityEngine.Transform parent);
    // 0x06000B98  slot 65535  no body
    public static T Instantiate(T original, UnityEngine.Transform parent, bool worldPositionStays);
    // 0x06000B99  slot 65535  RVA 0x02AA1084
    public static void Destroy(UnityEngine.Object obj, float t);
    // 0x06000B9A  slot 65535  RVA 0x02AA10D4
    public static void Destroy(UnityEngine.Object obj);
    // 0x06000B9B  slot 65535  RVA 0x02AA1158
    public static void DestroyImmediate(UnityEngine.Object obj, bool allowDestroyingAssets);
    // 0x06000B9C  slot 65535  RVA 0x02AA11A8
    public static void DestroyImmediate(UnityEngine.Object obj);
    // 0x06000B9D  slot 65535  RVA 0x02AA122C
    public static UnityEngine.Object[] FindObjectsOfType(System.Type type);
    // 0x06000B9E  slot 65535  RVA 0x02AA12B0
    public static UnityEngine.Object[] FindObjectsOfType(System.Type type, bool includeInactive);
    // 0x06000B9F  slot 65535  RVA 0x02AA1300
    public static UnityEngine.Object[] FindObjectsByType(System.Type type, UnityEngine.FindObjectsSortMode sortMode);
    // 0x06000BA0  slot 65535  RVA 0x02AA1394
    public static UnityEngine.Object[] FindObjectsByType(System.Type type, UnityEngine.FindObjectsInactive findObjectsInactive, UnityEngine.FindObjectsSortMode sortMode);
    // 0x06000BA1  slot 65535  RVA 0x02AA13EC
    public static void DontDestroyOnLoad(UnityEngine.Object target);
    // 0x06000BA2  slot 65535  RVA 0x02AA142C
    public UnityEngine.HideFlags get_hideFlags();
    // 0x06000BA3  slot 65535  RVA 0x02AA146C
    public void set_hideFlags(UnityEngine.HideFlags value);
    // 0x06000BA4  slot 65535  RVA 0x02AA14BC
    public static void DestroyObject(UnityEngine.Object obj, float t);
    // 0x06000BA5  slot 65535  RVA 0x02AA154C
    public static void DestroyObject(UnityEngine.Object obj);
    // 0x06000BA6  slot 65535  RVA 0x02AA15D0
    public static UnityEngine.Object[] FindSceneObjectsOfType(System.Type type);
    // 0x06000BA7  slot 65535  RVA 0x02AA1630
    public static UnityEngine.Object[] FindObjectsOfTypeIncludingAssets(System.Type type);
    // 0x06000BA8  slot 65535  no body
    public static T[] FindObjectsOfType();
    // 0x06000BA9  slot 65535  no body
    public static T[] FindObjectsByType(UnityEngine.FindObjectsSortMode sortMode);
    // 0x06000BAA  slot 65535  no body
    public static T[] FindObjectsOfType(bool includeInactive);
    // 0x06000BAB  slot 65535  no body
    public static T[] FindObjectsByType(UnityEngine.FindObjectsInactive findObjectsInactive, UnityEngine.FindObjectsSortMode sortMode);
    // 0x06000BAC  slot 65535  no body
    public static T FindObjectOfType();
    // 0x06000BAD  slot 65535  no body
    public static T FindObjectOfType(bool includeInactive);
    // 0x06000BAE  slot 65535  no body
    public static T FindFirstObjectByType();
    // 0x06000BAF  slot 65535  no body
    public static T FindAnyObjectByType();
    // 0x06000BB0  slot 65535  no body
    public static T FindFirstObjectByType(UnityEngine.FindObjectsInactive findObjectsInactive);
    // 0x06000BB1  slot 65535  no body
    public static T FindAnyObjectByType(UnityEngine.FindObjectsInactive findObjectsInactive);
    // 0x06000BB2  slot 65535  RVA 0x02AA1670
    public static UnityEngine.Object[] FindObjectsOfTypeAll(System.Type type);
    // 0x06000BB3  slot 65535  RVA 0x02AA099C
    private static void CheckNullArgument(object arg, string message);
    // 0x06000BB4  slot 65535  RVA 0x02AA16E8
    public static UnityEngine.Object FindObjectOfType(System.Type type);
    // 0x06000BB5  slot 65535  RVA 0x02AA178C
    public static UnityEngine.Object FindFirstObjectByType(System.Type type);
    // 0x06000BB6  slot 65535  RVA 0x02AA1844
    public static UnityEngine.Object FindAnyObjectByType(System.Type type);
    // 0x06000BB7  slot 65535  RVA 0x02AA18FC
    public static UnityEngine.Object FindObjectOfType(System.Type type, bool includeInactive);
    // 0x06000BB8  slot 65535  RVA 0x02AA19AC
    public static UnityEngine.Object FindFirstObjectByType(System.Type type, UnityEngine.FindObjectsInactive findObjectsInactive);
    // 0x06000BB9  slot 65535  RVA 0x02AA1A70
    public static UnityEngine.Object FindAnyObjectByType(System.Type type, UnityEngine.FindObjectsInactive findObjectsInactive);
    // 0x06000BBA  slot 3  RVA 0x02AA1B34
    public virtual string ToString();
    // 0x06000BBB  slot 65535  RVA 0x02AA033C
    public static bool op_Equality(UnityEngine.Object x, UnityEngine.Object y);
    // 0x06000BBC  slot 65535  RVA 0x02AA1BF4
    public static bool op_Inequality(UnityEngine.Object x, UnityEngine.Object y);
    // 0x06000BBD  slot 65535  RVA 0x02AA01F0
    private static int GetOffsetOfInstanceIDInCPlusPlusObject();
    // 0x06000BBE  slot 65535  RVA 0x02AA05F8
    private static bool CurrentThreadIsMainThread();
    // 0x06000BBF  slot 65535  RVA 0x02AA0E0C
    private static UnityEngine.Object Internal_CloneSingle(UnityEngine.Object data);
    // 0x06000BC0  slot 65535  RVA 0x02AA102C
    private static UnityEngine.Object Internal_CloneSingleWithParent(UnityEngine.Object data, UnityEngine.Transform parent, bool worldPositionStays);
    // 0x06000BC1  slot 65535  RVA 0x02AA09EC
    private static UnityEngine.Object Internal_InstantiateSingle(UnityEngine.Object data, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000BC2  slot 65535  RVA 0x02AA0C58
    private static UnityEngine.Object Internal_InstantiateSingleWithParent(UnityEngine.Object data, UnityEngine.Transform parent, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000BC3  slot 65535  RVA 0x02AA1BB4
    private static string ToString(UnityEngine.Object obj);
    // 0x06000BC4  slot 65535  RVA 0x02AA06B4
    private static string GetName(UnityEngine.Object obj);
    // 0x06000BC5  slot 65535  RVA 0x02AA1D30
    internal static bool IsPersistent(UnityEngine.Object obj);
    // 0x06000BC6  slot 65535  RVA 0x02AA0784
    private static void SetName(UnityEngine.Object obj, string name);
    // 0x06000BC7  slot 65535  RVA 0x02AA1D70
    internal static bool DoesObjectWithInstanceIDExist(int instanceID);
    // 0x06000BC8  slot 65535  RVA 0x02AA1DB0
    internal static UnityEngine.Object FindObjectFromInstanceID(int instanceID);
    // 0x06000BC9  slot 65535  RVA 0x02AA1DF0
    internal static UnityEngine.Object ForceLoadFromInstanceID(int instanceID);
    // 0x06000BCA  slot 65535  RVA 0x02AA1E30
    public void .ctor();
    // 0x06000BCB  slot 65535  RVA 0x02AA1E38
    private static void .cctor();
    // 0x06000BCC  slot 65535  RVA 0x02AA1C70
    private static UnityEngine.Object Internal_InstantiateSingle_Injected(UnityEngine.Object data, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000BCD  slot 65535  RVA 0x02AA1CC8
    private static UnityEngine.Object Internal_InstantiateSingleWithParent_Injected(UnityEngine.Object data, UnityEngine.Transform parent, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x17000256
    public T name { get; set; }
    // 0x17000257
    public FieldType hideFlags { get; set; }
  }
}

  // token 0x0200013E
  private sealed struct WorkRequest
  {
    // 0x04000510
    System.Threading.SendOrPostCallback m_DelagateCallback;
    // 0x04000511
    object m_DelagateState;
    // 0x04000512
    System.Threading.ManualResetEvent m_WaitHandle;
    // 0x06000BDA  slot 65535  RVA 0x04EBF5E8
    public void .ctor(System.Threading.SendOrPostCallback callback, object state, System.Threading.ManualResetEvent waitHandle);
    // 0x06000BDB  slot 65535  RVA 0x04EBF5F4
    public void Invoke();
  }

namespace UnityEngine
{
  // token 0x0200013D
  internal sealed class UnitySynchronizationContext : System.Threading.SynchronizationContext
  {
    // 0x0400050C
    System.Collections.Generic.List<WorkRequest> m_AsyncWorkQueue;
    // 0x0400050D
    System.Collections.Generic.List<WorkRequest> m_CurrentFrameWork;
    // 0x0400050E
    int m_MainThreadID;
    // 0x0400050F
    int m_TrackedCount;
    // 0x06000BCE  slot 65535  RVA 0x03639A74
    private void .ctor(int mainThreadID);
    // 0x06000BCF  slot 65535  RVA 0x03639B2C
    private void .ctor(System.Collections.Generic.List<WorkRequest> queue, int mainThreadID);
    // 0x06000BD0  slot 4  RVA 0x03639BC8
    public virtual void Send(System.Threading.SendOrPostCallback callback, object state);
    // 0x06000BD1  slot 6  RVA 0x03639E7C
    public virtual void OperationStarted();
    // 0x06000BD2  slot 7  RVA 0x03639E88
    public virtual void OperationCompleted();
    // 0x06000BD3  slot 5  RVA 0x03639E94
    public virtual void Post(System.Threading.SendOrPostCallback callback, object state);
    // 0x06000BD4  slot 8  RVA 0x03639F8C
    public virtual System.Threading.SynchronizationContext CreateCopy();
    // 0x06000BD5  slot 65535  RVA 0x03639FFC
    private void Exec();
    // 0x06000BD6  slot 65535  RVA 0x0363A180
    private bool HasPendingTasks();
    // 0x06000BD7  slot 65535  RVA 0x0363A1E4
    private static void InitializeSynchronizationContext();
    // 0x06000BD8  slot 65535  RVA 0x0363A260
    private static void ExecuteTasks();
    // 0x06000BD9  slot 65535  RVA 0x0363A2D4
    private static bool ExecutePendingTasks(long millisecondsTimeout);
  }
}

namespace UnityEngine
{
  // token 0x0200013F
  public sealed class WaitForEndOfFrame : UnityEngine.YieldInstruction
  {
    // 0x06000BDC  slot 65535  RVA 0x04EBB744
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000140
  public sealed class WaitForFixedUpdate : UnityEngine.YieldInstruction
  {
    // 0x06000BDD  slot 65535  RVA 0x04EBB754
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000141
  public sealed class WaitForSeconds : UnityEngine.YieldInstruction
  {
    // 0x04000513
    float m_Seconds;
    // 0x06000BDE  slot 65535  RVA 0x04EBB75C
    public void .ctor(float seconds);
  }
}

namespace UnityEngine
{
  // token 0x02000142
  public class WaitForSecondsRealtime : UnityEngine.CustomYieldInstruction
  {
    // 0x04000514
    float <waitTime>k__BackingField;
    // 0x04000515
    float m_WaitUntilTime;
    // 0x06000BDF  slot 65535  RVA 0x04EBB790
    public float get_waitTime();
    // 0x06000BE0  slot 65535  RVA 0x04EBB798
    public void set_waitTime(float value);
    // 0x06000BE1  slot 7  RVA 0x04EBB7A0
    public virtual bool get_keepWaiting();
    // 0x06000BE2  slot 65535  RVA 0x04EBB814
    public void .ctor(float time);
    // 0x06000BE3  slot 8  RVA 0x04EBB850
    public virtual void Reset();
    // 0x17000258
    public T waitTime { get; set; }
    // 0x17000259
    public T keepWaiting { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000143
  public sealed class WaitUntil : UnityEngine.CustomYieldInstruction
  {
    // 0x04000516
    System.Func<bool> m_Predicate;
    // 0x06000BE4  slot 7  RVA 0x04EBB85C
    public virtual bool get_keepWaiting();
    // 0x06000BE5  slot 65535  RVA 0x04EBB8BC
    public void .ctor(System.Func<bool> predicate);
    // 0x1700025A
    public T keepWaiting { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000144
  public sealed class WaitWhile : UnityEngine.CustomYieldInstruction
  {
    // 0x04000517
    System.Func<bool> m_Predicate;
    // 0x06000BE6  slot 7  RVA 0x04EBB8E8
    public virtual bool get_keepWaiting();
    // 0x06000BE7  slot 65535  RVA 0x04EBB93C
    public void .ctor(System.Func<bool> predicate);
    // 0x1700025B
    public T keepWaiting { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000145
  public class YieldInstruction
  {
    // 0x06000BE8  slot 65535  RVA 0x04EBB74C
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000146
  public sealed class SerializeField : System.Attribute
  {
    // 0x06000BE9  slot 65535  RVA 0x03625A5C
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000147
  public sealed class SerializeReference : System.Attribute
  {
    // 0x06000BEA  slot 65535  RVA 0x03625A64
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000148
  public sealed class PreferBinarySerialization : System.Attribute
  {
  }
}

namespace UnityEngine
{
  // token 0x02000149
  public interface ISerializationCallbackReceiver
  {
    // 0x06000BEB  slot 0  no body
    public virtual void OnBeforeSerialize();
    // 0x06000BEC  slot 1  no body
    public virtual void OnAfterDeserialize();
  }
}

namespace UnityEngine
{
  // token 0x0200014A
  public sealed class ComputeBuffer
  {
    // 0x04000518
    System.IntPtr m_Ptr;
    // 0x06000BED  slot 1  RVA 0x0324C580
    protected virtual void Finalize();
    // 0x06000BEE  slot 4  RVA 0x0324C6C8
    public virtual sealed void Dispose();
    // 0x06000BEF  slot 65535  RVA 0x0324C5EC
    private void Dispose(bool disposing);
    // 0x06000BF0  slot 65535  RVA 0x0324C778
    private static System.IntPtr InitBuffer(int count, int stride, UnityEngine.ComputeBufferType type, UnityEngine.ComputeBufferMode usage);
    // 0x06000BF1  slot 65535  RVA 0x0324C738
    private static void DestroyBuffer(UnityEngine.ComputeBuffer buf);
    // 0x06000BF2  slot 65535  RVA 0x0324C7E0
    public void .ctor(int count, int stride);
    // 0x06000BF3  slot 65535  RVA 0x0324C904
    public void .ctor(int count, int stride, UnityEngine.ComputeBufferType type);
    // 0x06000BF4  slot 65535  RVA 0x0324C90C
    public void .ctor(int count, int stride, UnityEngine.ComputeBufferType type, UnityEngine.ComputeBufferMode usage);
    // 0x06000BF5  slot 65535  RVA 0x0324C7EC
    internal void .ctor(int count, int stride, UnityEngine.ComputeBufferType type, UnityEngine.ComputeBufferMode usage, int stackDepth);
    // 0x06000BF6  slot 65535  RVA 0x0324C910
    public void Release();
    // 0x06000BF7  slot 65535  RVA 0x0324C914
    public bool IsValid();
    // 0x06000BF8  slot 65535  RVA 0x0324C95C
    public int get_count();
    // 0x06000BF9  slot 65535  RVA 0x0324C99C
    public int get_stride();
    // 0x06000BFA  slot 65535  RVA 0x0324C9DC
    public void SetData(System.Array data);
    // 0x06000BFB  slot 65535  no body
    public void SetData(System.Collections.Generic.List<T> data);
    // 0x06000BFC  slot 65535  no body
    public void SetData(Unity.Collections.NativeArray<T> data);
    // 0x06000BFD  slot 65535  RVA 0x0324CBC4
    public void SetData(System.Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count);
    // 0x06000BFE  slot 65535  no body
    public void SetData(Unity.Collections.NativeArray<T> data, int nativeBufferStartIndex, int computeBufferStartIndex, int count);
    // 0x06000BFF  slot 65535  RVA 0x0324CE40
    private void InternalSetNativeData(System.IntPtr data, int nativeBufferStartIndex, int computeBufferStartIndex, int count, int elemSize);
    // 0x06000C00  slot 65535  RVA 0x0324CB44
    private void InternalSetData(System.Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize);
    // 0x06000C01  slot 65535  RVA 0x0324CEC0
    public void GetData(System.Array data);
    // 0x06000C02  slot 65535  RVA 0x0324D074
    private void InternalGetData(System.Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize);
    // 0x06000C03  slot 65535  RVA 0x0324D0F4
    public void set_name(string value);
    // 0x06000C04  slot 65535  RVA 0x0324D144
    private void SetName(string name);
    // 0x1700025C
    public T count { get; set; }
    // 0x1700025D
    public TProcessor stride { get; set; }
    // 0x1700025E
    public void name { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200014B
  public sealed class ComputeShader
  {
    // 0x06000C05  slot 65535  RVA 0x0324D194
    public int FindKernel(string name);
    // 0x06000C06  slot 65535  RVA 0x0324D1E4
    public void SetFloat(int nameID, float val);
    // 0x06000C07  slot 65535  RVA 0x0324D244
    public void SetVector(int nameID, UnityEngine.Vector4 val);
    // 0x06000C08  slot 65535  RVA 0x0324D304
    public void SetTexture(int kernelIndex, int nameID, UnityEngine.Texture texture, int mipLevel);
    // 0x06000C09  slot 65535  RVA 0x0324D374
    public void EnableKeyword(string keyword);
    // 0x06000C0A  slot 65535  RVA 0x0324D3C4
    public void DisableKeyword(string keyword);
    // 0x06000C0B  slot 65535  RVA 0x0324D414
    private void SetShaderKeywords(string[] names);
    // 0x06000C0C  slot 65535  RVA 0x0324D464
    public void set_shaderKeywords(string[] value);
    // 0x06000C0D  slot 65535  RVA 0x0324D4B4
    public void SetTexture(int kernelIndex, int nameID, UnityEngine.Texture texture);
    // 0x06000C0E  slot 65535  RVA 0x0324D2AC
    private void SetVector_Injected(int nameID, UnityEngine.Vector4 val);
    // 0x1700025F
    public void shaderKeywords { get; set; }
  }
}

  // token 0x0200014D
  public sealed struct ShaderVariant
  {
    // 0x04000519
    UnityEngine.Shader shader;
    // 0x0400051A
    UnityEngine.Rendering.PassType passType;
    // 0x0400051B
    string[] keywords;
  }

namespace UnityEngine
{
  // token 0x0200014C
  public sealed class ShaderVariantCollection
  {
    // 0x06000C0F  slot 65535  RVA 0x03626CFC
    private bool AddVariant(UnityEngine.Shader shader, UnityEngine.Rendering.PassType passType, string[] keywords);
    // 0x06000C10  slot 65535  RVA 0x03626D64
    public void Clear();
    // 0x06000C11  slot 65535  RVA 0x03626DA4
    public void WarmUp();
    // 0x06000C12  slot 65535  RVA 0x03626DE4
    private static void Internal_Create(UnityEngine.ShaderVariantCollection svc);
    // 0x06000C13  slot 65535  RVA 0x03626E24
    public void .ctor();
    // 0x06000C14  slot 65535  RVA 0x03626EB0
    public bool Add(ShaderVariant variant);
  }
}

namespace UnityEngine
{
  // token 0x0200014E
  internal class LowerResBlitTexture
  {
    // 0x06000C15  slot 65535  RVA 0x03AA3564
    internal void LowerResBlitTextureDontStripMe();
  }
}

namespace UnityEngine
{
  // token 0x0200014F
  internal class PreloadData
  {
    // 0x06000C16  slot 65535  RVA 0x02AA9C30
    internal void PreloadDataDontStripMe();
  }
}

namespace UnityEngine
{
  // token 0x02000150
  public sealed enum OperatingSystemFamily
  {
    // 0x0400051C
    int value__;
    // 0x0400051D
    UnityEngine.OperatingSystemFamily Other;
    // 0x0400051E
    UnityEngine.OperatingSystemFamily MacOSX;
    // 0x0400051F
    UnityEngine.OperatingSystemFamily Windows;
    // 0x04000520
    UnityEngine.OperatingSystemFamily Linux;
  }
}

namespace UnityEngine
{
  // token 0x02000151
  public sealed enum DeviceType
  {
    // 0x04000521
    int value__;
    // 0x04000522
    UnityEngine.DeviceType Unknown;
    // 0x04000523
    UnityEngine.DeviceType Handheld;
    // 0x04000524
    UnityEngine.DeviceType Console;
    // 0x04000525
    UnityEngine.DeviceType Desktop;
  }
}

namespace UnityEngine
{
  // token 0x02000152
  public sealed class SystemInfo
  {
    // 0x06000C17  slot 65535  RVA 0x0362DBA4
    public static string get_operatingSystem();
    // 0x06000C18  slot 65535  RVA 0x0362DC0C
    public static UnityEngine.OperatingSystemFamily get_operatingSystemFamily();
    // 0x06000C19  slot 65535  RVA 0x036286B4
    public static string get_processorType();
    // 0x06000C1A  slot 65535  RVA 0x0362DCA8
    public static int get_systemMemorySize();
    // 0x06000C1B  slot 65535  RVA 0x0362DD10
    public static string get_deviceUniqueIdentifier();
    // 0x06000C1C  slot 65535  RVA 0x0362DD78
    public static string get_deviceName();
    // 0x06000C1D  slot 65535  RVA 0x0362DDE0
    public static string get_deviceModel();
    // 0x06000C1E  slot 65535  RVA 0x0362DE48
    public static UnityEngine.DeviceType get_deviceType();
    // 0x06000C1F  slot 65535  RVA 0x0362DEB0
    public static int get_graphicsMemorySize();
    // 0x06000C20  slot 65535  RVA 0x0362DF18
    public static string get_graphicsDeviceName();
    // 0x06000C21  slot 65535  RVA 0x0362DF80
    public static string get_graphicsDeviceVendor();
    // 0x06000C22  slot 65535  RVA 0x0362DFE8
    public static UnityEngine.Rendering.GraphicsDeviceType get_graphicsDeviceType();
    // 0x06000C23  slot 65535  RVA 0x0362E050
    public static bool get_graphicsUVStartsAtTop();
    // 0x06000C24  slot 65535  RVA 0x0362E0B8
    public static string get_graphicsDeviceVersion();
    // 0x06000C25  slot 65535  RVA 0x0362E120
    public static int get_graphicsShaderLevel();
    // 0x06000C26  slot 65535  RVA 0x0362E188
    public static bool get_hasHiddenSurfaceRemovalOnGPU();
    // 0x06000C27  slot 65535  RVA 0x0362E1F0
    public static bool get_supportsShadows();
    // 0x06000C28  slot 65535  RVA 0x0362E258
    public static bool get_supportsInstancing();
    // 0x06000C29  slot 65535  RVA 0x0362E2C0
    public static int get_supportedRenderTargetCount();
    // 0x06000C2A  slot 65535  RVA 0x0362E328
    public static bool get_supportsMultisampleAutoResolve();
    // 0x06000C2B  slot 65535  RVA 0x0362E390
    public static bool get_usesReversedZBuffer();
    // 0x06000C2C  slot 65535  RVA 0x0362E3F8
    private static bool IsValidEnumValue(System.Enum value);
    // 0x06000C2D  slot 65535  RVA 0x0362E47C
    public static bool SupportsRenderTextureFormat(UnityEngine.RenderTextureFormat format);
    // 0x06000C2E  slot 65535  RVA 0x0362E594
    public static bool SupportsTextureFormat(UnityEngine.TextureFormat format);
    // 0x06000C2F  slot 65535  RVA 0x0362E6AC
    public static bool get_supportsGraphicsFence();
    // 0x06000C30  slot 65535  RVA 0x0362DBD8
    private static string GetOperatingSystem();
    // 0x06000C31  slot 65535  RVA 0x0362DC40
    private static UnityEngine.OperatingSystemFamily GetOperatingSystemFamily();
    // 0x06000C32  slot 65535  RVA 0x0362DC74
    private static string GetProcessorType();
    // 0x06000C33  slot 65535  RVA 0x0362DCDC
    private static int GetPhysicalMemoryMB();
    // 0x06000C34  slot 65535  RVA 0x0362DD44
    private static string GetDeviceUniqueIdentifier();
    // 0x06000C35  slot 65535  RVA 0x0362DDAC
    private static string GetDeviceName();
    // 0x06000C36  slot 65535  RVA 0x0362DE14
    private static string GetDeviceModel();
    // 0x06000C37  slot 65535  RVA 0x0362DE7C
    private static UnityEngine.DeviceType GetDeviceType();
    // 0x06000C38  slot 65535  RVA 0x0362DEE4
    private static int GetGraphicsMemorySize();
    // 0x06000C39  slot 65535  RVA 0x0362DF4C
    private static string GetGraphicsDeviceName();
    // 0x06000C3A  slot 65535  RVA 0x0362DFB4
    private static string GetGraphicsDeviceVendor();
    // 0x06000C3B  slot 65535  RVA 0x0362E01C
    private static UnityEngine.Rendering.GraphicsDeviceType GetGraphicsDeviceType();
    // 0x06000C3C  slot 65535  RVA 0x0362E084
    private static bool GetGraphicsUVStartsAtTop();
    // 0x06000C3D  slot 65535  RVA 0x0362E0EC
    private static string GetGraphicsDeviceVersion();
    // 0x06000C3E  slot 65535  RVA 0x0362E154
    private static int GetGraphicsShaderLevel();
    // 0x06000C3F  slot 65535  RVA 0x0362E1BC
    private static bool HasHiddenSurfaceRemovalOnGPU();
    // 0x06000C40  slot 65535  RVA 0x0362E224
    private static bool SupportsShadows();
    // 0x06000C41  slot 65535  RVA 0x0362E28C
    private static bool SupportsInstancing();
    // 0x06000C42  slot 65535  RVA 0x0362E2F4
    private static int SupportedRenderTargetCount();
    // 0x06000C43  slot 65535  RVA 0x0362E35C
    private static bool SupportsMultisampleAutoResolve();
    // 0x06000C44  slot 65535  RVA 0x0362E3C4
    private static bool UsesReversedZBuffer();
    // 0x06000C45  slot 65535  RVA 0x0362E554
    private static bool HasRenderTextureNative(UnityEngine.RenderTextureFormat format);
    // 0x06000C46  slot 65535  RVA 0x0362E66C
    private static bool SupportsTextureFormatNative(UnityEngine.TextureFormat format);
    // 0x06000C47  slot 65535  RVA 0x0362E6E0
    private static bool SupportsGPUFence();
    // 0x06000C48  slot 65535  RVA 0x0362E714
    public static bool IsFormatSupported(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage);
    // 0x06000C49  slot 65535  RVA 0x0362E764
    public static UnityEngine.Experimental.Rendering.GraphicsFormat GetCompatibleFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage);
    // 0x06000C4A  slot 65535  RVA 0x0362E7B4
    public static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(UnityEngine.Experimental.Rendering.DefaultFormat format);
    // 0x17000260
    public T operatingSystem { get; set; }
    // 0x17000261
    public T operatingSystemFamily { get; set; }
    // 0x17000262
    public T processorType { get; set; }
    // 0x17000263
    public T systemMemorySize { get; set; }
    // 0x17000264
    public T deviceUniqueIdentifier { get; set; }
    // 0x17000265
    public T deviceName { get; set; }
    // 0x17000266
    public T deviceModel { get; set; }
    // 0x17000267
    public T deviceType { get; set; }
    // 0x17000268
    public T graphicsMemorySize { get; set; }
    // 0x17000269
    public T graphicsDeviceName { get; set; }
    // 0x1700026A
    public T graphicsDeviceVendor { get; set; }
    // 0x1700026B
    public T graphicsDeviceType { get; set; }
    // 0x1700026C
    public TProcessor graphicsUVStartsAtTop { get; set; }
    // 0x1700026D
    public ArrayType graphicsDeviceVersion { get; set; }
    // 0x1700026E
    public FieldType graphicsShaderLevel { get; set; }
    // 0x1700026F
    public ReturnType hasHiddenSurfaceRemovalOnGPU { get; set; }
    // 0x17000270
    public ReturnType supportsShadows { get; set; }
    // 0x17000271
    public FieldType supportsInstancing { get; set; }
    // 0x17000272
    public FieldType supportedRenderTargetCount { get; set; }
    // 0x17000273
    public FieldType supportsMultisampleAutoResolve { get; set; }
    // 0x17000274
    public FieldType usesReversedZBuffer { get; set; }
    // 0x17000275
    public ReturnType supportsGraphicsFence { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000153
  internal class SystemClock
  {
    // 0x04000526
    System.DateTime s_Epoch;
    // 0x06000C4B  slot 65535  RVA 0x0362DAC4
    public static System.DateTime get_now();
    // 0x06000C4C  slot 65535  RVA 0x0362DB20
    private static void .cctor();
    // 0x17000276
    public T now { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000154
  public class Time
  {
    // 0x06000C4D  slot 65535  RVA 0x036338D4
    public static float get_time();
    // 0x06000C4E  slot 65535  RVA 0x03633908
    public static double get_timeAsDouble();
    // 0x06000C4F  slot 65535  RVA 0x0363393C
    public static float get_timeSinceLevelLoad();
    // 0x06000C50  slot 65535  RVA 0x03633970
    public static double get_timeSinceLevelLoadAsDouble();
    // 0x06000C51  slot 65535  RVA 0x036339A4
    public static float get_deltaTime();
    // 0x06000C52  slot 65535  RVA 0x036339D8
    public static float get_fixedTime();
    // 0x06000C53  slot 65535  RVA 0x03633A0C
    public static double get_fixedTimeAsDouble();
    // 0x06000C54  slot 65535  RVA 0x03633A40
    public static float get_unscaledTime();
    // 0x06000C55  slot 65535  RVA 0x03633A74
    public static double get_unscaledTimeAsDouble();
    // 0x06000C56  slot 65535  RVA 0x03633AA8
    public static float get_fixedUnscaledTime();
    // 0x06000C57  slot 65535  RVA 0x03633ADC
    public static double get_fixedUnscaledTimeAsDouble();
    // 0x06000C58  slot 65535  RVA 0x03633B10
    public static float get_unscaledDeltaTime();
    // 0x06000C59  slot 65535  RVA 0x03633B44
    public static float get_fixedUnscaledDeltaTime();
    // 0x06000C5A  slot 65535  RVA 0x03633B78
    public static float get_fixedDeltaTime();
    // 0x06000C5B  slot 65535  RVA 0x03633BAC
    public static void set_fixedDeltaTime(float value);
    // 0x06000C5C  slot 65535  RVA 0x03633BF0
    public static float get_maximumDeltaTime();
    // 0x06000C5D  slot 65535  RVA 0x03633C24
    public static void set_maximumDeltaTime(float value);
    // 0x06000C5E  slot 65535  RVA 0x03633C68
    public static float get_smoothDeltaTime();
    // 0x06000C5F  slot 65535  RVA 0x03633C9C
    public static float get_maximumParticleDeltaTime();
    // 0x06000C60  slot 65535  RVA 0x03633CD0
    public static void set_maximumParticleDeltaTime(float value);
    // 0x06000C61  slot 65535  RVA 0x03633D14
    public static float get_timeScale();
    // 0x06000C62  slot 65535  RVA 0x03633D48
    public static void set_timeScale(float value);
    // 0x06000C63  slot 65535  RVA 0x03633D8C
    public static int get_frameCount();
    // 0x06000C64  slot 65535  RVA 0x03633DC0
    public static int get_renderedFrameCount();
    // 0x06000C65  slot 65535  RVA 0x03633DF4
    public static float get_realtimeSinceStartup();
    // 0x06000C66  slot 65535  RVA 0x03633E28
    public static double get_realtimeSinceStartupAsDouble();
    // 0x06000C67  slot 65535  RVA 0x03633E5C
    public static float get_captureDeltaTime();
    // 0x06000C68  slot 65535  RVA 0x03633E90
    public static void set_captureDeltaTime(float value);
    // 0x06000C69  slot 65535  RVA 0x03633ED4
    public static int get_captureFramerate();
    // 0x06000C6A  slot 65535  RVA 0x03633FE0
    public static void set_captureFramerate(int value);
    // 0x06000C6B  slot 65535  RVA 0x03634038
    public static bool get_inFixedTimeStep();
    // 0x06000C6C  slot 65535  RVA 0x0363406C
    public void .ctor();
    // 0x17000277
    public T time { get; set; }
    // 0x17000278
    public T timeAsDouble { get; set; }
    // 0x17000279
    public T timeSinceLevelLoad { get; set; }
    // 0x1700027A
    public T timeSinceLevelLoadAsDouble { get; set; }
    // 0x1700027B
    public T deltaTime { get; set; }
    // 0x1700027C
    public T fixedTime { get; set; }
    // 0x1700027D
    public T fixedTimeAsDouble { get; set; }
    // 0x1700027E
    public T unscaledTime { get; set; }
    // 0x1700027F
    public T unscaledTimeAsDouble { get; set; }
    // 0x17000280
    public T fixedUnscaledTime { get; set; }
    // 0x17000281
    public T fixedUnscaledTimeAsDouble { get; set; }
    // 0x17000282
    public T unscaledDeltaTime { get; set; }
    // 0x17000283
    public TProcessor fixedUnscaledDeltaTime { get; set; }
    // 0x17000284
    public ArrayType fixedDeltaTime { get; set; }
    // 0x17000285
    public ReturnType maximumDeltaTime { get; set; }
    // 0x17000286
    public FieldType smoothDeltaTime { get; set; }
    // 0x17000287
    public FieldType maximumParticleDeltaTime { get; set; }
    // 0x17000288
    public FieldType timeScale { get; set; }
    // 0x17000289
    public ReturnType frameCount { get; set; }
    // 0x1700028A
    public ReturnType renderedFrameCount { get; set; }
    // 0x1700028B
    public ReturnType realtimeSinceStartup { get; set; }
    // 0x1700028C
    public ReturnType realtimeSinceStartupAsDouble { get; set; }
    // 0x1700028D
    public T captureDeltaTime { get; set; }
    // 0x1700028E
    public FieldType captureFramerate { get; set; }
    // 0x1700028F
    public FieldType inFixedTimeStep { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000155
  internal sealed struct TouchScreenKeyboard_InternalConstructorHelperArguments
  {
    // 0x04000527
    uint keyboardType;
    // 0x04000528
    uint autocorrection;
    // 0x04000529
    uint multiline;
    // 0x0400052A
    uint secure;
    // 0x0400052B
    uint alert;
    // 0x0400052C
    int characterLimit;
  }
}

  // token 0x02000157
  public sealed enum Status
  {
    // 0x0400052F
    int value__;
    // 0x04000530
    Status Visible;
    // 0x04000531
    Status Done;
    // 0x04000532
    Status Canceled;
    // 0x04000533
    Status LostFocus;
  }

namespace UnityEngine
{
  // token 0x02000156
  public class TouchScreenKeyboard
  {
    // 0x0400052D
    System.IntPtr m_Ptr;
    // 0x0400052E
    bool <disableInPlaceEditing>k__BackingField;
    // 0x06000C6D  slot 65535  RVA 0x036340A0
    private static void Internal_Destroy(System.IntPtr ptr);
    // 0x06000C6E  slot 65535  RVA 0x036340E0
    private void Destroy();
    // 0x06000C6F  slot 1  RVA 0x0363419C
    protected virtual void Finalize();
    // 0x06000C70  slot 65535  RVA 0x03634204
    public void .ctor(string text, UnityEngine.TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit);
    // 0x06000C71  slot 65535  RVA 0x03634370
    private static System.IntPtr TouchScreenKeyboard_InternalConstructorHelper(UnityEngine.TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder);
    // 0x06000C72  slot 65535  RVA 0x036343C8
    public static bool get_isSupported();
    // 0x06000C73  slot 65535  RVA 0x03634424
    internal static bool get_disableInPlaceEditing();
    // 0x06000C74  slot 65535  RVA 0x03634470
    public static bool get_isInPlaceEditingAllowed();
    // 0x06000C75  slot 65535  RVA 0x036344EC
    private static bool IsInPlaceEditingAllowed();
    // 0x06000C76  slot 65535  RVA 0x03634520
    public static UnityEngine.TouchScreenKeyboard Open(string text, UnityEngine.TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit);
    // 0x06000C77  slot 65535  RVA 0x036345DC
    public string get_text();
    // 0x06000C78  slot 65535  RVA 0x0363461C
    public void set_text(string value);
    // 0x06000C79  slot 65535  RVA 0x0363466C
    public static void set_hideInput(bool value);
    // 0x06000C7A  slot 65535  RVA 0x036346AC
    public bool get_active();
    // 0x06000C7B  slot 65535  RVA 0x036346EC
    public void set_active(bool value);
    // 0x06000C7C  slot 65535  RVA 0x0363473C
    public Status get_status();
    // 0x06000C7D  slot 65535  RVA 0x0363477C
    public void set_characterLimit(int value);
    // 0x06000C7E  slot 65535  RVA 0x036347CC
    public bool get_canGetSelection();
    // 0x06000C7F  slot 65535  RVA 0x0363480C
    public bool get_canSetSelection();
    // 0x06000C80  slot 65535  RVA 0x0363484C
    public UnityEngine.RangeInt get_selection();
    // 0x06000C81  slot 65535  RVA 0x036348F8
    public void set_selection(UnityEngine.RangeInt value);
    // 0x06000C82  slot 65535  RVA 0x036348A8
    private static void GetSelection(int start, int length);
    // 0x06000C83  slot 65535  RVA 0x036349F0
    private static void SetSelection(int start, int length);
    // 0x17000290
    public T isSupported { get; set; }
    // 0x17000291
    public T disableInPlaceEditing { get; set; }
    // 0x17000292
    public T isInPlaceEditingAllowed { get; set; }
    // 0x17000293
    public T text { get; set; }
    // 0x17000294
    public void hideInput { get; set; }
    // 0x17000295
    public ArrayType active { get; set; }
    // 0x17000296
    public ReturnType status { get; set; }
    // 0x17000297
    public void characterLimit { get; set; }
    // 0x17000298
    public FieldType canGetSelection { get; set; }
    // 0x17000299
    public FieldType canSetSelection { get; set; }
    // 0x1700029A
    public FieldType selection { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000158
  public sealed enum TouchScreenKeyboardType
  {
    // 0x04000534
    int value__;
    // 0x04000535
    UnityEngine.TouchScreenKeyboardType Default;
    // 0x04000536
    UnityEngine.TouchScreenKeyboardType ASCIICapable;
    // 0x04000537
    UnityEngine.TouchScreenKeyboardType NumbersAndPunctuation;
    // 0x04000538
    UnityEngine.TouchScreenKeyboardType URL;
    // 0x04000539
    UnityEngine.TouchScreenKeyboardType NumberPad;
    // 0x0400053A
    UnityEngine.TouchScreenKeyboardType PhonePad;
    // 0x0400053B
    UnityEngine.TouchScreenKeyboardType NamePhonePad;
    // 0x0400053C
    UnityEngine.TouchScreenKeyboardType EmailAddress;
    // 0x0400053D
    UnityEngine.TouchScreenKeyboardType NintendoNetworkAccount;
    // 0x0400053E
    UnityEngine.TouchScreenKeyboardType Social;
    // 0x0400053F
    UnityEngine.TouchScreenKeyboardType Search;
    // 0x04000540
    UnityEngine.TouchScreenKeyboardType DecimalPad;
    // 0x04000541
    UnityEngine.TouchScreenKeyboardType OneTimeCode;
  }
}

namespace UnityEngine
{
  // token 0x02000159
  public sealed enum DrivenTransformProperties
  {
    // 0x04000542
    int value__;
    // 0x04000543
    UnityEngine.DrivenTransformProperties None;
    // 0x04000544
    UnityEngine.DrivenTransformProperties All;
    // 0x04000545
    UnityEngine.DrivenTransformProperties AnchoredPositionX;
    // 0x04000546
    UnityEngine.DrivenTransformProperties AnchoredPositionY;
    // 0x04000547
    UnityEngine.DrivenTransformProperties AnchoredPositionZ;
    // 0x04000548
    UnityEngine.DrivenTransformProperties Rotation;
    // 0x04000549
    UnityEngine.DrivenTransformProperties ScaleX;
    // 0x0400054A
    UnityEngine.DrivenTransformProperties ScaleY;
    // 0x0400054B
    UnityEngine.DrivenTransformProperties ScaleZ;
    // 0x0400054C
    UnityEngine.DrivenTransformProperties AnchorMinX;
    // 0x0400054D
    UnityEngine.DrivenTransformProperties AnchorMinY;
    // 0x0400054E
    UnityEngine.DrivenTransformProperties AnchorMaxX;
    // 0x0400054F
    UnityEngine.DrivenTransformProperties AnchorMaxY;
    // 0x04000550
    UnityEngine.DrivenTransformProperties SizeDeltaX;
    // 0x04000551
    UnityEngine.DrivenTransformProperties SizeDeltaY;
    // 0x04000552
    UnityEngine.DrivenTransformProperties PivotX;
    // 0x04000553
    UnityEngine.DrivenTransformProperties PivotY;
    // 0x04000554
    UnityEngine.DrivenTransformProperties AnchoredPosition;
    // 0x04000555
    UnityEngine.DrivenTransformProperties AnchoredPosition3D;
    // 0x04000556
    UnityEngine.DrivenTransformProperties Scale;
    // 0x04000557
    UnityEngine.DrivenTransformProperties AnchorMin;
    // 0x04000558
    UnityEngine.DrivenTransformProperties AnchorMax;
    // 0x04000559
    UnityEngine.DrivenTransformProperties Anchors;
    // 0x0400055A
    UnityEngine.DrivenTransformProperties SizeDelta;
    // 0x0400055B
    UnityEngine.DrivenTransformProperties Pivot;
  }
}

namespace UnityEngine
{
  // token 0x0200015A
  public sealed struct DrivenRectTransformTracker
  {
    // 0x06000C84  slot 65535  RVA 0x03A97CB4
    public void Add(UnityEngine.Object driver, UnityEngine.RectTransform rectTransform, UnityEngine.DrivenTransformProperties drivenProperties);
    // 0x06000C85  slot 65535  RVA 0x03A97CB8
    public void Clear();
  }
}

  // token 0x0200015C
  public sealed enum Axis
  {
    // 0x0400055D
    int value__;
    // 0x0400055E
    Axis Horizontal;
    // 0x0400055F
    Axis Vertical;
  }

  // token 0x0200015D
  public sealed class ReapplyDrivenProperties : System.MulticastDelegate
  {
    // 0x06000CA8  slot 65535  RVA 0x04EBEC8C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000CA9  slot 13  RVA 0x04EBECEC
    public virtual void Invoke(UnityEngine.RectTransform driven);
    // 0x06000CAA  slot 14  RVA 0x04EBF064
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.RectTransform driven, System.AsyncCallback callback, object object);
    // 0x06000CAB  slot 15  RVA 0x04EBF088
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x0200015B
  public sealed class RectTransform : UnityEngine.Transform
  {
    // 0x0400055C
    ReapplyDrivenProperties reapplyDrivenProperties;
    // 0x06000C86  slot 65535  RVA 0x02AAED68
    public UnityEngine.Rect get_rect();
    // 0x06000C87  slot 65535  RVA 0x02AAEE14
    public UnityEngine.Vector2 get_anchorMin();
    // 0x06000C88  slot 65535  RVA 0x02AAEEBC
    public void set_anchorMin(UnityEngine.Vector2 value);
    // 0x06000C89  slot 65535  RVA 0x02AAEF60
    public UnityEngine.Vector2 get_anchorMax();
    // 0x06000C8A  slot 65535  RVA 0x02AAF008
    public void set_anchorMax(UnityEngine.Vector2 value);
    // 0x06000C8B  slot 65535  RVA 0x02AAF0AC
    public UnityEngine.Vector2 get_anchoredPosition();
    // 0x06000C8C  slot 65535  RVA 0x02AAF154
    public void set_anchoredPosition(UnityEngine.Vector2 value);
    // 0x06000C8D  slot 65535  RVA 0x02AAF1F8
    public UnityEngine.Vector2 get_sizeDelta();
    // 0x06000C8E  slot 65535  RVA 0x02AAF2A0
    public void set_sizeDelta(UnityEngine.Vector2 value);
    // 0x06000C8F  slot 65535  RVA 0x02AAF344
    public UnityEngine.Vector2 get_pivot();
    // 0x06000C90  slot 65535  RVA 0x02AAF3EC
    public void set_pivot(UnityEngine.Vector2 value);
    // 0x06000C91  slot 65535  RVA 0x02AAF490
    public UnityEngine.Vector3 get_anchoredPosition3D();
    // 0x06000C92  slot 65535  RVA 0x02AAF4D4
    public void set_anchoredPosition3D(UnityEngine.Vector3 value);
    // 0x06000C93  slot 65535  RVA 0x02AAF518
    public UnityEngine.Vector2 get_offsetMin();
    // 0x06000C94  slot 65535  RVA 0x02AAF578
    public void set_offsetMin(UnityEngine.Vector2 value);
    // 0x06000C95  slot 65535  RVA 0x02AAF64C
    public UnityEngine.Vector2 get_offsetMax();
    // 0x06000C96  slot 65535  RVA 0x02AAF6CC
    public void set_offsetMax(UnityEngine.Vector2 value);
    // 0x06000C97  slot 65535  RVA 0x02AAF7A8
    public void ForceUpdateRectTransforms();
    // 0x06000C98  slot 65535  RVA 0x02AAF7E8
    public void GetLocalCorners(UnityEngine.Vector3[] fourCornersArray);
    // 0x06000C99  slot 65535  RVA 0x02AAF8E8
    public void GetWorldCorners(UnityEngine.Vector3[] fourCornersArray);
    // 0x06000C9A  slot 65535  RVA 0x02AAFA2C
    public void SetSizeWithCurrentAnchors(Axis axis, float size);
    // 0x06000C9B  slot 65535  RVA 0x02AAFBBC
    internal static void SendReapplyDrivenProperties(UnityEngine.RectTransform driven);
    // 0x06000C9C  slot 65535  RVA 0x02AAFAF4
    private UnityEngine.Vector2 GetParentSize();
    // 0x06000C9D  slot 65535  RVA 0x02AAEDC4
    private void get_rect_Injected(UnityEngine.Rect ret);
    // 0x06000C9E  slot 65535  RVA 0x02AAEE6C
    private void get_anchorMin_Injected(UnityEngine.Vector2 ret);
    // 0x06000C9F  slot 65535  RVA 0x02AAEF10
    private void set_anchorMin_Injected(UnityEngine.Vector2 value);
    // 0x06000CA0  slot 65535  RVA 0x02AAEFB8
    private void get_anchorMax_Injected(UnityEngine.Vector2 ret);
    // 0x06000CA1  slot 65535  RVA 0x02AAF05C
    private void set_anchorMax_Injected(UnityEngine.Vector2 value);
    // 0x06000CA2  slot 65535  RVA 0x02AAF104
    private void get_anchoredPosition_Injected(UnityEngine.Vector2 ret);
    // 0x06000CA3  slot 65535  RVA 0x02AAF1A8
    private void set_anchoredPosition_Injected(UnityEngine.Vector2 value);
    // 0x06000CA4  slot 65535  RVA 0x02AAF250
    private void get_sizeDelta_Injected(UnityEngine.Vector2 ret);
    // 0x06000CA5  slot 65535  RVA 0x02AAF2F4
    private void set_sizeDelta_Injected(UnityEngine.Vector2 value);
    // 0x06000CA6  slot 65535  RVA 0x02AAF39C
    private void get_pivot_Injected(UnityEngine.Vector2 ret);
    // 0x06000CA7  slot 65535  RVA 0x02AAF440
    private void set_pivot_Injected(UnityEngine.Vector2 value);
    // 0x1700029B
    public T rect { get; set; }
    // 0x1700029C
    public T anchorMin { get; set; }
    // 0x1700029D
    public T anchorMax { get; set; }
    // 0x1700029E
    public T anchoredPosition { get; set; }
    // 0x1700029F
    public T sizeDelta { get; set; }
    // 0x170002A0
    public T pivot { get; set; }
    // 0x170002A1
    public T anchoredPosition3D { get; set; }
    // 0x170002A2
    public ArrayType offsetMin { get; set; }
    // 0x170002A3
    public ReturnType offsetMax { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200015E
  internal sealed enum RotationOrder
  {
    // 0x04000560
    int value__;
    // 0x04000561
    UnityEngine.RotationOrder OrderXYZ;
    // 0x04000562
    UnityEngine.RotationOrder OrderXZY;
    // 0x04000563
    UnityEngine.RotationOrder OrderYZX;
    // 0x04000564
    UnityEngine.RotationOrder OrderYXZ;
    // 0x04000565
    UnityEngine.RotationOrder OrderZXY;
    // 0x04000566
    UnityEngine.RotationOrder OrderZYX;
  }
}

  // token 0x02000160
  private class Enumerator
  {
    // 0x04000567
    UnityEngine.Transform outer;
    // 0x04000568
    int currentIndex;
    // 0x06000D2F  slot 65535  RVA 0x04EBF418
    internal void .ctor(UnityEngine.Transform outer);
    // 0x06000D30  slot 5  RVA 0x04EBF44C
    public virtual sealed object get_Current();
    // 0x06000D31  slot 4  RVA 0x04EBF470
    public virtual sealed bool MoveNext();
    // 0x06000D32  slot 6  RVA 0x04EBF4B4
    public virtual sealed void Reset();
    // 0x170002B9
    public T Current { get; set; }
  }

namespace UnityEngine
{
  // token 0x0200015F
  public class Transform : UnityEngine.Component
  {
    // 0x06000CAC  slot 65535  RVA 0x03634D60
    protected void .ctor();
    // 0x06000CAD  slot 65535  RVA 0x03634D68
    public UnityEngine.Vector3 get_position();
    // 0x06000CAE  slot 65535  RVA 0x03634E18
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000CAF  slot 65535  RVA 0x03634EC0
    public UnityEngine.Vector3 get_localPosition();
    // 0x06000CB0  slot 65535  RVA 0x03634F70
    public void set_localPosition(UnityEngine.Vector3 value);
    // 0x06000CB1  slot 65535  RVA 0x03635018
    internal UnityEngine.Vector3 GetLocalEulerAngles(UnityEngine.RotationOrder order);
    // 0x06000CB2  slot 65535  RVA 0x036350E0
    internal void SetLocalEulerAngles(UnityEngine.Vector3 euler, UnityEngine.RotationOrder order);
    // 0x06000CB3  slot 65535  RVA 0x036351A0
    internal void SetLocalEulerHint(UnityEngine.Vector3 euler);
    // 0x06000CB4  slot 65535  RVA 0x03635248
    public UnityEngine.Vector3 get_eulerAngles();
    // 0x06000CB5  slot 65535  RVA 0x036352D4
    public void set_eulerAngles(UnityEngine.Vector3 value);
    // 0x06000CB6  slot 65535  RVA 0x03635354
    public UnityEngine.Vector3 get_localEulerAngles();
    // 0x06000CB7  slot 65535  RVA 0x036353E0
    public void set_localEulerAngles(UnityEngine.Vector3 value);
    // 0x06000CB8  slot 65535  RVA 0x03635460
    public UnityEngine.Vector3 get_right();
    // 0x06000CB9  slot 65535  RVA 0x03635508
    public void set_right(UnityEngine.Vector3 value);
    // 0x06000CBA  slot 65535  RVA 0x0363555C
    public UnityEngine.Vector3 get_up();
    // 0x06000CBB  slot 65535  RVA 0x03635604
    public void set_up(UnityEngine.Vector3 value);
    // 0x06000CBC  slot 65535  RVA 0x03635658
    public UnityEngine.Vector3 get_forward();
    // 0x06000CBD  slot 65535  RVA 0x03635700
    public void set_forward(UnityEngine.Vector3 value);
    // 0x06000CBE  slot 65535  RVA 0x03635278
    public UnityEngine.Quaternion get_rotation();
    // 0x06000CBF  slot 65535  RVA 0x036352FC
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x06000CC0  slot 65535  RVA 0x03635384
    public UnityEngine.Quaternion get_localRotation();
    // 0x06000CC1  slot 65535  RVA 0x03635408
    public void set_localRotation(UnityEngine.Quaternion value);
    // 0x06000CC2  slot 65535  RVA 0x03635868
    internal UnityEngine.RotationOrder get_rotationOrder();
    // 0x06000CC3  slot 65535  RVA 0x036358E8
    internal void set_rotationOrder(UnityEngine.RotationOrder value);
    // 0x06000CC4  slot 65535  RVA 0x036358A8
    internal int GetRotationOrderInternal();
    // 0x06000CC5  slot 65535  RVA 0x03635938
    internal void SetRotationOrderInternal(UnityEngine.RotationOrder rotationOrder);
    // 0x06000CC6  slot 65535  RVA 0x03635988
    public UnityEngine.Vector3 get_localScale();
    // 0x06000CC7  slot 65535  RVA 0x03635A38
    public void set_localScale(UnityEngine.Vector3 value);
    // 0x06000CC8  slot 65535  RVA 0x03635AE0
    public UnityEngine.Transform get_parent();
    // 0x06000CC9  slot 65535  RVA 0x03635B60
    public void set_parent(UnityEngine.Transform value);
    // 0x06000CCA  slot 65535  RVA 0x03635B20
    internal UnityEngine.Transform get_parentInternal();
    // 0x06000CCB  slot 65535  RVA 0x03635C40
    internal void set_parentInternal(UnityEngine.Transform value);
    // 0x06000CCC  slot 65535  RVA 0x03635C94
    private UnityEngine.Transform GetParent();
    // 0x06000CCD  slot 65535  RVA 0x03635CD4
    public void SetParent(UnityEngine.Transform p);
    // 0x06000CCE  slot 65535  RVA 0x03635D28
    public void SetParent(UnityEngine.Transform parent, bool worldPositionStays);
    // 0x06000CCF  slot 65535  RVA 0x03635D80
    public bool IsPositionBinding();
    // 0x06000CD0  slot 65535  RVA 0x03635DC0
    public bool IsRotationBinding();
    // 0x06000CD1  slot 65535  RVA 0x03635E00
    public bool IsScaleBinding();
    // 0x06000CD2  slot 65535  RVA 0x03635E40
    public UnityEngine.Matrix4x4 get_worldToLocalMatrix();
    // 0x06000CD3  slot 65535  RVA 0x03635F08
    public UnityEngine.Matrix4x4 get_localToWorldMatrix();
    // 0x06000CD4  slot 65535  RVA 0x03635FD0
    public void SetPositionAndRotation(UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000CD5  slot 65535  RVA 0x0363608C
    public void Translate(UnityEngine.Vector3 translation, UnityEngine.Space relativeTo);
    // 0x06000CD6  slot 65535  RVA 0x03636184
    public void Translate(UnityEngine.Vector3 translation);
    // 0x06000CD7  slot 65535  RVA 0x0363618C
    public void Translate(float x, float y, float z, UnityEngine.Space relativeTo);
    // 0x06000CD8  slot 65535  RVA 0x03636190
    public void Translate(float x, float y, float z);
    // 0x06000CD9  slot 65535  RVA 0x03636198
    public void Translate(UnityEngine.Vector3 translation, UnityEngine.Transform relativeTo);
    // 0x06000CDA  slot 65535  RVA 0x03636288
    public void Translate(float x, float y, float z, UnityEngine.Transform relativeTo);
    // 0x06000CDB  slot 65535  RVA 0x0363628C
    public void Rotate(UnityEngine.Vector3 eulers, UnityEngine.Space relativeTo);
    // 0x06000CDC  slot 65535  RVA 0x036363D4
    public void Rotate(UnityEngine.Vector3 eulers);
    // 0x06000CDD  slot 65535  RVA 0x036363DC
    public void Rotate(float xAngle, float yAngle, float zAngle, UnityEngine.Space relativeTo);
    // 0x06000CDE  slot 65535  RVA 0x036363E0
    public void Rotate(float xAngle, float yAngle, float zAngle);
    // 0x06000CDF  slot 65535  RVA 0x036363E8
    internal void RotateAroundInternal(UnityEngine.Vector3 axis, float angle);
    // 0x06000CE0  slot 65535  RVA 0x036364B0
    public void Rotate(UnityEngine.Vector3 axis, float angle, UnityEngine.Space relativeTo);
    // 0x06000CE1  slot 65535  RVA 0x03636548
    public void Rotate(UnityEngine.Vector3 axis, float angle);
    // 0x06000CE2  slot 65535  RVA 0x03636550
    public void RotateAround(UnityEngine.Vector3 point, UnityEngine.Vector3 axis, float angle);
    // 0x06000CE3  slot 65535  RVA 0x03636618
    public void LookAt(UnityEngine.Transform target, UnityEngine.Vector3 worldUp);
    // 0x06000CE4  slot 65535  RVA 0x036366E8
    public void LookAt(UnityEngine.Transform target);
    // 0x06000CE5  slot 65535  RVA 0x036366E4
    public void LookAt(UnityEngine.Vector3 worldPosition, UnityEngine.Vector3 worldUp);
    // 0x06000CE6  slot 65535  RVA 0x03636828
    public void LookAt(UnityEngine.Vector3 worldPosition);
    // 0x06000CE7  slot 65535  RVA 0x036367C4
    private void Internal_LookAt(UnityEngine.Vector3 worldPosition, UnityEngine.Vector3 worldUp);
    // 0x06000CE8  slot 65535  RVA 0x03636118
    public UnityEngine.Vector3 TransformDirection(UnityEngine.Vector3 direction);
    // 0x06000CE9  slot 65535  RVA 0x03636930
    public UnityEngine.Vector3 TransformDirection(float x, float y, float z);
    // 0x06000CEA  slot 65535  RVA 0x03636934
    public UnityEngine.Vector3 InverseTransformDirection(UnityEngine.Vector3 direction);
    // 0x06000CEB  slot 65535  RVA 0x036369F8
    public UnityEngine.Vector3 InverseTransformDirection(float x, float y, float z);
    // 0x06000CEC  slot 65535  RVA 0x036369FC
    public UnityEngine.Vector3 TransformVector(UnityEngine.Vector3 vector);
    // 0x06000CED  slot 65535  RVA 0x03636AC0
    public UnityEngine.Vector3 TransformVector(float x, float y, float z);
    // 0x06000CEE  slot 65535  RVA 0x03636AC4
    public UnityEngine.Vector3 InverseTransformVector(UnityEngine.Vector3 vector);
    // 0x06000CEF  slot 65535  RVA 0x03636B88
    public UnityEngine.Vector3 InverseTransformVector(float x, float y, float z);
    // 0x06000CF0  slot 65535  RVA 0x03636B8C
    public UnityEngine.Vector3 TransformPoint(UnityEngine.Vector3 position);
    // 0x06000CF1  slot 65535  RVA 0x03636C50
    public UnityEngine.Vector3 TransformPoint(float x, float y, float z);
    // 0x06000CF2  slot 65535  RVA 0x03636C54
    public UnityEngine.Vector3 InverseTransformPoint(UnityEngine.Vector3 position);
    // 0x06000CF3  slot 65535  RVA 0x03636D18
    public UnityEngine.Vector3 InverseTransformPoint(float x, float y, float z);
    // 0x06000CF4  slot 65535  RVA 0x03636D1C
    public UnityEngine.Transform get_root();
    // 0x06000CF5  slot 65535  RVA 0x03636D5C
    private UnityEngine.Transform GetRoot();
    // 0x06000CF6  slot 65535  RVA 0x03636D9C
    public int get_childCount();
    // 0x06000CF7  slot 65535  RVA 0x03636DDC
    public void DetachChildren();
    // 0x06000CF8  slot 65535  RVA 0x03636E1C
    public void SetAsFirstSibling();
    // 0x06000CF9  slot 65535  RVA 0x03636E5C
    public void SetAsLastSibling();
    // 0x06000CFA  slot 65535  RVA 0x03636E9C
    public void SetSiblingIndex(int index);
    // 0x06000CFB  slot 65535  RVA 0x03636EEC
    internal void MoveAfterSibling(UnityEngine.Transform transform, bool notifyEditorAndMarkDirty);
    // 0x06000CFC  slot 65535  RVA 0x03636F44
    public int GetSiblingIndex();
    // 0x06000CFD  slot 65535  RVA 0x03636F84
    private static UnityEngine.Transform FindRelativeTransformWithPath(UnityEngine.Transform transform, string path, bool isActiveOnly);
    // 0x06000CFE  slot 65535  RVA 0x03636FDC
    private static UnityEngine.Transform FindTransformWithPathInActiveScene(string path, bool isActiveOnly);
    // 0x06000CFF  slot 65535  RVA 0x0363702C
    public UnityEngine.Transform Find(string n);
    // 0x06000D00  slot 65535  RVA 0x036370CC
    public UnityEngine.Transform Find(string n, bool isActiveOnly);
    // 0x06000D01  slot 65535  RVA 0x03637170
    public static UnityEngine.Transform FindByPathInActiveScene(string n, bool isActiveOnly);
    // 0x06000D02  slot 65535  RVA 0x03637238
    internal void SendTransformChangedScale();
    // 0x06000D03  slot 65535  RVA 0x03637278
    public UnityEngine.Vector3 get_lossyScale();
    // 0x06000D04  slot 65535  RVA 0x03637328
    public bool IsChildOf(UnityEngine.Transform parent);
    // 0x06000D05  slot 65535  RVA 0x03637378
    public bool get_hasChanged();
    // 0x06000D06  slot 65535  RVA 0x036373B8
    public void set_hasChanged(bool value);
    // 0x06000D07  slot 65535  RVA 0x03637408
    public UnityEngine.Transform FindChild(string n);
    // 0x06000D08  slot 4  RVA 0x0363740C
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x06000D09  slot 65535  RVA 0x0363746C
    public void RotateAround(UnityEngine.Vector3 axis, float angle);
    // 0x06000D0A  slot 65535  RVA 0x03637534
    public void RotateAroundLocal(UnityEngine.Vector3 axis, float angle);
    // 0x06000D0B  slot 65535  RVA 0x036375FC
    public UnityEngine.Transform GetChild(int index);
    // 0x06000D0C  slot 65535  RVA 0x0363764C
    public int GetChildCount();
    // 0x06000D0D  slot 65535  RVA 0x0363768C
    public int get_hierarchyCapacity();
    // 0x06000D0E  slot 65535  RVA 0x0363770C
    public void set_hierarchyCapacity(int value);
    // 0x06000D0F  slot 65535  RVA 0x036376CC
    private int internal_getHierarchyCapacity();
    // 0x06000D10  slot 65535  RVA 0x0363775C
    private void internal_setHierarchyCapacity(int value);
    // 0x06000D11  slot 65535  RVA 0x036377AC
    public int get_hierarchyCount();
    // 0x06000D12  slot 65535  RVA 0x036377EC
    private int internal_getHierarchyCount();
    // 0x06000D13  slot 65535  RVA 0x0363782C
    internal bool IsNonUniformScaleTransform();
    // 0x06000D14  slot 65535  RVA 0x03634DC8
    private void get_position_Injected(UnityEngine.Vector3 ret);
    // 0x06000D15  slot 65535  RVA 0x03634E70
    private void set_position_Injected(UnityEngine.Vector3 value);
    // 0x06000D16  slot 65535  RVA 0x03634F20
    private void get_localPosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000D17  slot 65535  RVA 0x03634FC8
    private void set_localPosition_Injected(UnityEngine.Vector3 value);
    // 0x06000D18  slot 65535  RVA 0x03635088
    private void GetLocalEulerAngles_Injected(UnityEngine.RotationOrder order, UnityEngine.Vector3 ret);
    // 0x06000D19  slot 65535  RVA 0x03635148
    private void SetLocalEulerAngles_Injected(UnityEngine.Vector3 euler, UnityEngine.RotationOrder order);
    // 0x06000D1A  slot 65535  RVA 0x036351F8
    private void SetLocalEulerHint_Injected(UnityEngine.Vector3 euler);
    // 0x06000D1B  slot 65535  RVA 0x03635728
    private void get_rotation_Injected(UnityEngine.Quaternion ret);
    // 0x06000D1C  slot 65535  RVA 0x03635778
    private void set_rotation_Injected(UnityEngine.Quaternion value);
    // 0x06000D1D  slot 65535  RVA 0x036357C8
    private void get_localRotation_Injected(UnityEngine.Quaternion ret);
    // 0x06000D1E  slot 65535  RVA 0x03635818
    private void set_localRotation_Injected(UnityEngine.Quaternion value);
    // 0x06000D1F  slot 65535  RVA 0x036359E8
    private void get_localScale_Injected(UnityEngine.Vector3 ret);
    // 0x06000D20  slot 65535  RVA 0x03635A90
    private void set_localScale_Injected(UnityEngine.Vector3 value);
    // 0x06000D21  slot 65535  RVA 0x03635EB8
    private void get_worldToLocalMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x06000D22  slot 65535  RVA 0x03635F80
    private void get_localToWorldMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x06000D23  slot 65535  RVA 0x03636034
    private void SetPositionAndRotation_Injected(UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000D24  slot 65535  RVA 0x03636450
    private void RotateAroundInternal_Injected(UnityEngine.Vector3 axis, float angle);
    // 0x06000D25  slot 65535  RVA 0x03636880
    private void Internal_LookAt_Injected(UnityEngine.Vector3 worldPosition, UnityEngine.Vector3 worldUp);
    // 0x06000D26  slot 65535  RVA 0x036368D8
    private void TransformDirection_Injected(UnityEngine.Vector3 direction, UnityEngine.Vector3 ret);
    // 0x06000D27  slot 65535  RVA 0x036369A0
    private void InverseTransformDirection_Injected(UnityEngine.Vector3 direction, UnityEngine.Vector3 ret);
    // 0x06000D28  slot 65535  RVA 0x03636A68
    private void TransformVector_Injected(UnityEngine.Vector3 vector, UnityEngine.Vector3 ret);
    // 0x06000D29  slot 65535  RVA 0x03636B30
    private void InverseTransformVector_Injected(UnityEngine.Vector3 vector, UnityEngine.Vector3 ret);
    // 0x06000D2A  slot 65535  RVA 0x03636BF8
    private void TransformPoint_Injected(UnityEngine.Vector3 position, UnityEngine.Vector3 ret);
    // 0x06000D2B  slot 65535  RVA 0x03636CC0
    private void InverseTransformPoint_Injected(UnityEngine.Vector3 position, UnityEngine.Vector3 ret);
    // 0x06000D2C  slot 65535  RVA 0x036372D8
    private void get_lossyScale_Injected(UnityEngine.Vector3 ret);
    // 0x06000D2D  slot 65535  RVA 0x036374D4
    private void RotateAround_Injected(UnityEngine.Vector3 axis, float angle);
    // 0x06000D2E  slot 65535  RVA 0x0363759C
    private void RotateAroundLocal_Injected(UnityEngine.Vector3 axis, float angle);
    // 0x170002A4
    public T position { get; set; }
    // 0x170002A5
    public T localPosition { get; set; }
    // 0x170002A6
    public T eulerAngles { get; set; }
    // 0x170002A7
    public T localEulerAngles { get; set; }
    // 0x170002A8
    public TProcessor right { get; set; }
    // 0x170002A9
    public FieldType up { get; set; }
    // 0x170002AA
    public ReturnType forward { get; set; }
    // 0x170002AB
    public FieldType rotation { get; set; }
    // 0x170002AC
    public FieldType localRotation { get; set; }
    // 0x170002AD
    public ReturnType rotationOrder { get; set; }
    // 0x170002AE
    public T localScale { get; set; }
    // 0x170002AF
    public FieldType parent { get; set; }
    // 0x170002B0
    public FieldType parentInternal { get; set; }
    // 0x170002B1
    public T worldToLocalMatrix { get; set; }
    // 0x170002B2
    public T localToWorldMatrix { get; set; }
    // 0x170002B3
    public T root { get; set; }
    // 0x170002B4
    public T childCount { get; set; }
    // 0x170002B5
    public T lossyScale { get; set; }
    // 0x170002B6
    public T hasChanged { get; set; }
    // 0x170002B7
    public T hierarchyCapacity { get; set; }
    // 0x170002B8
    public T hierarchyCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000161
  public sealed enum SpriteMaskInteraction
  {
    // 0x04000569
    int value__;
    // 0x0400056A
    UnityEngine.SpriteMaskInteraction None;
    // 0x0400056B
    UnityEngine.SpriteMaskInteraction VisibleInsideMask;
    // 0x0400056C
    UnityEngine.SpriteMaskInteraction VisibleOutsideMask;
  }
}

namespace UnityEngine
{
  // token 0x02000162
  public sealed class SpriteRenderer : UnityEngine.Renderer
  {
    // 0x06000D33  slot 65535  RVA 0x0362BDA4
    public UnityEngine.Color get_color();
    // 0x06000D34  slot 65535  RVA 0x0362BE50
    public void set_color(UnityEngine.Color value);
    // 0x06000D35  slot 65535  RVA 0x0362BE00
    private void get_color_Injected(UnityEngine.Color ret);
    // 0x06000D36  slot 65535  RVA 0x0362BEA8
    private void set_color_Injected(UnityEngine.Color value);
    // 0x170002BA
    public T color { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000163
  public sealed enum SpriteMeshType
  {
    // 0x0400056D
    int value__;
    // 0x0400056E
    UnityEngine.SpriteMeshType FullRect;
    // 0x0400056F
    UnityEngine.SpriteMeshType Tight;
  }
}

namespace UnityEngine
{
  // token 0x02000164
  public sealed enum SpritePackingMode
  {
    // 0x04000570
    int value__;
    // 0x04000571
    UnityEngine.SpritePackingMode Tight;
    // 0x04000572
    UnityEngine.SpritePackingMode Rectangle;
  }
}

namespace UnityEngine
{
  // token 0x02000165
  public sealed enum SpritePackingRotation
  {
    // 0x04000573
    int value__;
    // 0x04000574
    UnityEngine.SpritePackingRotation None;
    // 0x04000575
    UnityEngine.SpritePackingRotation FlipHorizontal;
    // 0x04000576
    UnityEngine.SpritePackingRotation FlipVertical;
    // 0x04000577
    UnityEngine.SpritePackingRotation Rotate180;
    // 0x04000578
    UnityEngine.SpritePackingRotation Any;
  }
}

namespace UnityEngine
{
  // token 0x02000166
  public sealed class Sprite
  {
    // 0x06000D37  slot 65535  RVA 0x03629DB8
    private void .ctor();
    // 0x06000D38  slot 65535  RVA 0x03629E1C
    internal int GetPackingMode();
    // 0x06000D39  slot 65535  RVA 0x03629E5C
    internal int GetPackingRotation();
    // 0x06000D3A  slot 65535  RVA 0x03629E9C
    internal int GetPacked();
    // 0x06000D3B  slot 65535  RVA 0x03629EDC
    internal UnityEngine.Rect GetTextureRect();
    // 0x06000D3C  slot 65535  RVA 0x03629F88
    internal UnityEngine.Vector2 GetTextureRectOffset();
    // 0x06000D3D  slot 65535  RVA 0x0362A030
    internal UnityEngine.Vector4 GetInnerUVs();
    // 0x06000D3E  slot 65535  RVA 0x0362A0DC
    internal UnityEngine.Vector4 GetOuterUVs();
    // 0x06000D3F  slot 65535  RVA 0x0362A188
    internal UnityEngine.Vector4 GetPadding();
    // 0x06000D40  slot 65535  RVA 0x0362A234
    internal static UnityEngine.Sprite CreateSpriteWithoutTextureScripting(UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsToUnits, UnityEngine.Texture2D texture);
    // 0x06000D41  slot 65535  RVA 0x0362A30C
    internal static UnityEngine.Sprite CreateSprite(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit, uint extrude, UnityEngine.SpriteMeshType meshType, UnityEngine.Vector4 border, bool generateFallbackPhysicsShape);
    // 0x06000D42  slot 65535  RVA 0x0362A448
    public UnityEngine.Bounds get_bounds();
    // 0x06000D43  slot 65535  RVA 0x0362A504
    public UnityEngine.Rect get_rect();
    // 0x06000D44  slot 65535  RVA 0x0362A5B0
    public UnityEngine.Vector4 get_border();
    // 0x06000D45  slot 65535  RVA 0x0362A65C
    public UnityEngine.Texture2D get_texture();
    // 0x06000D46  slot 65535  RVA 0x0362A69C
    internal UnityEngine.Texture2D GetSecondaryTexture(int index);
    // 0x06000D47  slot 65535  RVA 0x0362A6EC
    public float get_pixelsPerUnit();
    // 0x06000D48  slot 65535  RVA 0x0362A72C
    public float get_spriteAtlasTextureScale();
    // 0x06000D49  slot 65535  RVA 0x0362A76C
    public UnityEngine.Texture2D get_associatedAlphaSplitTexture();
    // 0x06000D4A  slot 65535  RVA 0x0362A7AC
    public UnityEngine.Vector2 get_pivot();
    // 0x06000D4B  slot 65535  RVA 0x0362A854
    public bool get_packed();
    // 0x06000D4C  slot 65535  RVA 0x0362A8A0
    public UnityEngine.SpritePackingMode get_packingMode();
    // 0x06000D4D  slot 65535  RVA 0x0362A8E0
    public UnityEngine.SpritePackingRotation get_packingRotation();
    // 0x06000D4E  slot 65535  RVA 0x0362A920
    public UnityEngine.Rect get_textureRect();
    // 0x06000D4F  slot 65535  RVA 0x0362A9B0
    public UnityEngine.Vector2 get_textureRectOffset();
    // 0x06000D50  slot 65535  RVA 0x0362AAB8
    public UnityEngine.Vector2[] get_vertices();
    // 0x06000D51  slot 65535  RVA 0x0362AAF8
    public ushort[] get_triangles();
    // 0x06000D52  slot 65535  RVA 0x0362AB38
    public UnityEngine.Vector2[] get_uv();
    // 0x06000D53  slot 65535  RVA 0x0362AB78
    public int GetPhysicsShapeCount();
    // 0x06000D54  slot 65535  RVA 0x0362ABB8
    public int GetPhysicsShapePointCount(int shapeIdx);
    // 0x06000D55  slot 65535  RVA 0x0362ACD4
    private int Internal_GetPhysicsShapePointCount(int shapeIdx);
    // 0x06000D56  slot 65535  RVA 0x0362AD24
    public int GetPhysicsShape(int shapeIdx, System.Collections.Generic.List<UnityEngine.Vector2> physicsShape);
    // 0x06000D57  slot 65535  RVA 0x0362AE80
    private static void GetPhysicsShapeImpl(UnityEngine.Sprite sprite, int shapeIdx, System.Collections.Generic.List<UnityEngine.Vector2> physicsShape);
    // 0x06000D58  slot 65535  RVA 0x0362AED8
    public void OverridePhysicsShape(System.Collections.Generic.IList<UnityEngine.Vector2[]> physicsShapes);
    // 0x06000D59  slot 65535  RVA 0x0362B2E0
    private static void OverridePhysicsShapeCount(UnityEngine.Sprite sprite, int physicsShapeCount);
    // 0x06000D5A  slot 65535  RVA 0x0362B330
    private static void OverridePhysicsShape(UnityEngine.Sprite sprite, UnityEngine.Vector2[] physicsShape, int idx);
    // 0x06000D5B  slot 65535  RVA 0x0362B388
    public void OverrideGeometry(UnityEngine.Vector2[] vertices, ushort[] triangles);
    // 0x06000D5C  slot 65535  RVA 0x0362B3E0
    internal static UnityEngine.Sprite Create(UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsToUnits, UnityEngine.Texture2D texture);
    // 0x06000D5D  slot 65535  RVA 0x0362B3E4
    internal static UnityEngine.Sprite Create(UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsToUnits);
    // 0x06000D5E  slot 65535  RVA 0x0362B3EC
    public static UnityEngine.Sprite Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit, uint extrude, UnityEngine.SpriteMeshType meshType, UnityEngine.Vector4 border, bool generateFallbackPhysicsShape);
    // 0x06000D5F  slot 65535  RVA 0x0362B7D8
    public static UnityEngine.Sprite Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit, uint extrude, UnityEngine.SpriteMeshType meshType, UnityEngine.Vector4 border);
    // 0x06000D60  slot 65535  RVA 0x0362B7E8
    public static UnityEngine.Sprite Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit, uint extrude, UnityEngine.SpriteMeshType meshType);
    // 0x06000D61  slot 65535  RVA 0x0362B898
    public static UnityEngine.Sprite Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit, uint extrude);
    // 0x06000D62  slot 65535  RVA 0x0362B8A0
    public static UnityEngine.Sprite Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit);
    // 0x06000D63  slot 65535  RVA 0x0362B8AC
    public static UnityEngine.Sprite Create(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot);
    // 0x06000D64  slot 65535  RVA 0x03629F38
    private void GetTextureRect_Injected(UnityEngine.Rect ret);
    // 0x06000D65  slot 65535  RVA 0x03629FE0
    private void GetTextureRectOffset_Injected(UnityEngine.Vector2 ret);
    // 0x06000D66  slot 65535  RVA 0x0362A08C
    private void GetInnerUVs_Injected(UnityEngine.Vector4 ret);
    // 0x06000D67  slot 65535  RVA 0x0362A138
    private void GetOuterUVs_Injected(UnityEngine.Vector4 ret);
    // 0x06000D68  slot 65535  RVA 0x0362A1E4
    private void GetPadding_Injected(UnityEngine.Vector4 ret);
    // 0x06000D69  slot 65535  RVA 0x0362A2A4
    private static UnityEngine.Sprite CreateSpriteWithoutTextureScripting_Injected(UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsToUnits, UnityEngine.Texture2D texture);
    // 0x06000D6A  slot 65535  RVA 0x0362A3B0
    private static UnityEngine.Sprite CreateSprite_Injected(UnityEngine.Texture2D texture, UnityEngine.Rect rect, UnityEngine.Vector2 pivot, float pixelsPerUnit, uint extrude, UnityEngine.SpriteMeshType meshType, UnityEngine.Vector4 border, bool generateFallbackPhysicsShape);
    // 0x06000D6B  slot 65535  RVA 0x0362A4B4
    private void get_bounds_Injected(UnityEngine.Bounds ret);
    // 0x06000D6C  slot 65535  RVA 0x0362A560
    private void get_rect_Injected(UnityEngine.Rect ret);
    // 0x06000D6D  slot 65535  RVA 0x0362A60C
    private void get_border_Injected(UnityEngine.Vector4 ret);
    // 0x06000D6E  slot 65535  RVA 0x0362A804
    private void get_pivot_Injected(UnityEngine.Vector2 ret);
    // 0x170002BB
    public T bounds { get; set; }
    // 0x170002BC
    public TProcessor rect { get; set; }
    // 0x170002BD
    public ArrayType border { get; set; }
    // 0x170002BE
    public FieldType texture { get; set; }
    // 0x170002BF
    public ReturnType pixelsPerUnit { get; set; }
    // 0x170002C0
    public FieldType spriteAtlasTextureScale { get; set; }
    // 0x170002C1
    public FieldType associatedAlphaSplitTexture { get; set; }
    // 0x170002C2
    public FieldType pivot { get; set; }
    // 0x170002C3
    public FieldType packed { get; set; }
    // 0x170002C4
    public ReturnType packingMode { get; set; }
    // 0x170002C5
    public ReturnType packingRotation { get; set; }
    // 0x170002C6
    public ReturnType textureRect { get; set; }
    // 0x170002C7
    public ReturnType textureRectOffset { get; set; }
    // 0x170002C8
    public ReturnType vertices { get; set; }
    // 0x170002C9
    public T triangles { get; set; }
    // 0x170002CA
    public T uv { get; set; }
  }
}

namespace UnityEngine._Scripting.APIUpdating
{
  // token 0x02000167
  internal class APIUpdaterRuntimeHelpers
  {
    // 0x06000D6F  slot 65535  RVA 0x03235DD8
    internal static bool GetMovedFromAttributeDataForType(System.Type sourceType, string assembly, string nsp, string klass);
    // 0x06000D70  slot 65535  RVA 0x03235F20
    internal static bool GetObsoleteTypeRedirection(System.Type sourceType, string assemblyName, string nsp, string className);
  }
}

namespace UnityEngine.Sprites
{
  // token 0x02000168
  public sealed class DataUtility
  {
    // 0x06000D71  slot 65535  RVA 0x0324F87C
    public static UnityEngine.Vector4 GetInnerUV(UnityEngine.Sprite sprite);
    // 0x06000D72  slot 65535  RVA 0x0324F894
    public static UnityEngine.Vector4 GetOuterUV(UnityEngine.Sprite sprite);
    // 0x06000D73  slot 65535  RVA 0x0324F8AC
    public static UnityEngine.Vector4 GetPadding(UnityEngine.Sprite sprite);
    // 0x06000D74  slot 65535  RVA 0x0324F8C4
    public static UnityEngine.Vector2 GetMinSize(UnityEngine.Sprite sprite);
  }
}

namespace UnityEngine.U2D
{
  // token 0x02000169
  public sealed struct SpriteBone
  {
    // 0x04000579
    string m_Name;
    // 0x0400057A
    UnityEngine.Vector3 m_Position;
    // 0x0400057B
    UnityEngine.Quaternion m_Rotation;
    // 0x0400057C
    float m_Length;
    // 0x0400057D
    int m_ParentId;
  }
}

namespace UnityEngine.U2D
{
  // token 0x0200016A
  public class SpriteAtlasManager
  {
    // 0x0400057E
    System.Action<string, System.Action<UnityEngine.U2D.SpriteAtlas>> atlasRequested;
    // 0x0400057F
    System.Action<UnityEngine.U2D.SpriteAtlas> atlasRegistered;
    // 0x06000D75  slot 65535  RVA 0x0362B960
    private static bool RequestAtlas(string tag);
    // 0x06000D76  slot 65535  RVA 0x0362BA88
    public static void add_atlasRegistered(System.Action<UnityEngine.U2D.SpriteAtlas> value);
    // 0x06000D77  slot 65535  RVA 0x0362BB80
    public static void remove_atlasRegistered(System.Action<UnityEngine.U2D.SpriteAtlas> value);
    // 0x06000D78  slot 65535  RVA 0x0362BC78
    private static void PostRegisteredAtlas(UnityEngine.U2D.SpriteAtlas spriteAtlas);
    // 0x06000D79  slot 65535  RVA 0x0362BD0C
    internal static void Register(UnityEngine.U2D.SpriteAtlas spriteAtlas);
    // 0x06000D7A  slot 65535  RVA 0x0362BD4C
    private static void .cctor();
    // 0x1400000C
    public event System.Action<UnityEngine.U2D.SpriteAtlas> atlasRegistered;
  }
}

namespace UnityEngine.U2D
{
  // token 0x0200016B
  public class SpriteAtlas
  {
    // 0x06000D7B  slot 65535  RVA 0x0362B8C0
    public bool CanBindTo(UnityEngine.Sprite sprite);
    // 0x06000D7C  slot 65535  RVA 0x0362B910
    public UnityEngine.Sprite GetSprite(string name);
  }
}

namespace UnityEngine.Profiling
{
  // token 0x0200016C
  public sealed class Profiler
  {
    // 0x06000D7D  slot 65535  RVA 0x02AA9C3C
    public static void set_enabled(bool value);
    // 0x06000D7E  slot 65535  RVA 0x02AA9C7C
    public static long GetRuntimeMemorySizeLong(UnityEngine.Object o);
    // 0x170002CB
    public void enabled { get; set; }
  }
}

namespace UnityEngine.Profiling
{
  // token 0x0200016D
  public sealed class Recorder
  {
    // 0x04000580
    System.IntPtr m_Ptr;
    // 0x04000581
    UnityEngine.Profiling.Recorder s_InvalidRecorder;
    // 0x06000D7F  slot 65535  RVA 0x02AAD0C8
    internal void .ctor();
    // 0x06000D80  slot 65535  RVA 0x02AAD0D0
    internal void .ctor(System.IntPtr ptr);
    // 0x06000D81  slot 1  RVA 0x02AAD0FC
    protected virtual void Finalize();
    // 0x06000D82  slot 65535  RVA 0x02AAD23C
    public bool get_isValid();
    // 0x06000D83  slot 65535  RVA 0x02AAD1FC
    private static void DisposeNative(System.IntPtr ptr);
    // 0x06000D84  slot 65535  RVA 0x02AAD284
    public bool get_enabled();
    // 0x06000D85  slot 65535  RVA 0x02AAD31C
    public void set_enabled(bool value);
    // 0x06000D86  slot 65535  RVA 0x02AAD2DC
    private bool IsEnabled();
    // 0x06000D87  slot 65535  RVA 0x02AAD384
    private void SetEnabled(bool enabled);
    // 0x06000D88  slot 65535  RVA 0x02AAD3D4
    public long get_elapsedNanoseconds();
    // 0x06000D89  slot 65535  RVA 0x02AAD46C
    public long get_gpuElapsedNanoseconds();
    // 0x06000D8A  slot 65535  RVA 0x02AAD42C
    private long GetElapsedNanoseconds();
    // 0x06000D8B  slot 65535  RVA 0x02AAD4C4
    private long GetGpuElapsedNanoseconds();
    // 0x06000D8C  slot 65535  RVA 0x02AAD504
    public int get_sampleBlockCount();
    // 0x06000D8D  slot 65535  RVA 0x02AAD59C
    public int get_gpuSampleBlockCount();
    // 0x06000D8E  slot 65535  RVA 0x02AAD55C
    private int GetSampleBlockCount();
    // 0x06000D8F  slot 65535  RVA 0x02AAD5F4
    private int GetGpuSampleBlockCount();
    // 0x06000D90  slot 65535  RVA 0x02AAD634
    private static void .cctor();
    // 0x170002CC
    public T isValid { get; set; }
    // 0x170002CD
    public T enabled { get; set; }
    // 0x170002CE
    public T elapsedNanoseconds { get; set; }
    // 0x170002CF
    public T gpuElapsedNanoseconds { get; set; }
    // 0x170002D0
    public ArrayType sampleBlockCount { get; set; }
    // 0x170002D1
    public FieldType gpuSampleBlockCount { get; set; }
  }
}

namespace UnityEngine.Profiling
{
  // token 0x0200016E
  public class Sampler
  {
    // 0x04000582
    System.IntPtr m_Ptr;
    // 0x04000583
    UnityEngine.Profiling.Sampler s_InvalidSampler;
    // 0x06000D91  slot 65535  RVA 0x02AB7FEC
    internal void .ctor();
    // 0x06000D92  slot 65535  RVA 0x02AB7FF4
    public bool get_isValid();
    // 0x06000D93  slot 65535  RVA 0x02AB803C
    public UnityEngine.Profiling.Recorder GetRecorder();
    // 0x06000D94  slot 65535  RVA 0x02AB8140
    private static System.IntPtr GetRecorderInternal(System.IntPtr ptr);
    // 0x06000D95  slot 65535  RVA 0x02AB8180
    private static void .cctor();
    // 0x170002D2
    public T isValid { get; set; }
  }
}

namespace UnityEngine.Profiling
{
  // token 0x0200016F
  public sealed class CustomSampler : UnityEngine.Profiling.Sampler
  {
    // 0x04000584
    UnityEngine.Profiling.CustomSampler s_InvalidCustomSampler;
    // 0x06000D96  slot 65535  RVA 0x0324F5DC
    internal void .ctor();
    // 0x06000D97  slot 65535  RVA 0x0324F640
    internal void .ctor(System.IntPtr ptr);
    // 0x06000D98  slot 65535  RVA 0x0324F6B8
    public static UnityEngine.Profiling.CustomSampler Create(string name, bool collectGpuData);
    // 0x06000D99  slot 65535  RVA 0x0324F7B0
    private static System.IntPtr CreateInternal(string name, bool collectGpuData);
    // 0x06000D9A  slot 65535  RVA 0x0324F800
    private static void .cctor();
  }
}

namespace UnityEngine.Profiling.Experimental
{
  // token 0x02000170
  public sealed struct DebugScreenCapture
  {
    // 0x04000585
    Unity.Collections.NativeArray<byte> <rawImageDataReference>k__BackingField;
    // 0x04000586
    UnityEngine.TextureFormat <imageFormat>k__BackingField;
    // 0x04000587
    int <width>k__BackingField;
    // 0x04000588
    int <height>k__BackingField;
    // 0x06000D9B  slot 65535  RVA 0x03253094
    public void set_rawImageDataReference(Unity.Collections.NativeArray<byte> value);
    // 0x06000D9C  slot 65535  RVA 0x0325309C
    public void set_imageFormat(UnityEngine.TextureFormat value);
    // 0x06000D9D  slot 65535  RVA 0x032530A4
    public void set_width(int value);
    // 0x06000D9E  slot 65535  RVA 0x032530AC
    public void set_height(int value);
    // 0x170002D3
    public void rawImageDataReference { get; set; }
    // 0x170002D4
    public void imageFormat { get; set; }
    // 0x170002D5
    public void width { get; set; }
    // 0x170002D6
    public void height { get; set; }
  }
}

namespace UnityEngine.Profiling.Memory.Experimental
{
  // token 0x02000171
  public class MetaData
  {
    // 0x04000589
    string content;
    // 0x0400058A
    string platform;
    // 0x06000D9F  slot 65535  RVA 0x02A9F2D8
    public void .ctor();
  }
}

namespace UnityEngine.Profiling.Memory.Experimental
{
  // token 0x02000172
  public sealed class MemoryProfiler
  {
    // 0x0400058B
    System.Action<string, bool> m_SnapshotFinished;
    // 0x0400058C
    System.Action<string, bool, UnityEngine.Profiling.Experimental.DebugScreenCapture> m_SaveScreenshotToDisk;
    // 0x0400058D
    System.Action<UnityEngine.Profiling.Memory.Experimental.MetaData> createMetaData;
    // 0x06000DA0  slot 65535  RVA 0x03AAC04C
    private static byte[] PrepareMetadata();
    // 0x06000DA1  slot 65535  RVA 0x03AAC1E0
    internal static int WriteIntToByteArray(byte[] array, int offset, int value);
    // 0x06000DA2  slot 65535  RVA 0x03AAC280
    internal static int WriteStringToByteArray(byte[] array, int offset, string value);
    // 0x06000DA3  slot 65535  RVA 0x03AAC328
    private static void FinalizeSnapshot(string path, bool result);
    // 0x06000DA4  slot 65535  RVA 0x03AAC3BC
    private static void SaveScreenshotToDisk(string path, bool result, System.IntPtr pixelsPtr, int pixelsCount, UnityEngine.TextureFormat format, int width, int height);
  }
}

namespace UnityEngine.Jobs
{
  // token 0x02000173
  public interface IJobParallelForTransform
  {
    // 0x06000DA5  slot 0  no body
    public virtual void Execute(int index, UnityEngine.Jobs.TransformAccess transform);
  }
}

  // token 0x02000176
  private sealed struct TransformJobData
  {
    // 0x0400058F
    System.IntPtr TransformAccessArray;
    // 0x04000590
    int IsReadOnly;
  }

  // token 0x02000177
  public sealed class ExecuteJobFunction : System.MulticastDelegate
  {
    // 0x06000DAB  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000DAC  slot 13  no body
    public virtual void Invoke(T jobData, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex);
    // 0x06000DAD  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T jobData, System.IntPtr additionalPtr, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex, System.AsyncCallback callback, object object);
    // 0x06000DAE  slot 15  no body
    public virtual void EndInvoke(T jobData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, System.IAsyncResult result);
  }

  // token 0x02000175
  internal sealed struct TransformParallelForLoopStruct`1
  {
    // 0x0400058E
    System.IntPtr jobReflectionData;
    // 0x06000DA9  slot 65535  no body
    public static System.IntPtr Initialize();
    // 0x06000DAA  slot 65535  no body
    public static void Execute(T jobData, System.IntPtr jobData2, System.IntPtr bufferRangePatchData, Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex);
  }

namespace UnityEngine.Jobs
{
  // token 0x02000174
  public sealed interface IJobParallelForTransformExtensions
  {
    // 0x06000DA6  slot 65535  no body
    public static Unity.Jobs.JobHandle Schedule(T jobData, UnityEngine.Jobs.TransformAccessArray transforms, Unity.Jobs.JobHandle dependsOn);
    // 0x06000DA7  slot 65535  no body
    public static Unity.Jobs.JobHandle ScheduleNoFence(T jobData, UnityEngine.Jobs.TransformAccessArray transforms, Unity.Jobs.JobHandle dependsOn);
    // 0x06000DA8  slot 65535  no body
    public static Unity.Jobs.JobHandle ScheduleReadOnly(T jobData, UnityEngine.Jobs.TransformAccessArray transforms, int batchSize, Unity.Jobs.JobHandle dependsOn);
  }
}

namespace UnityEngine.Jobs
{
  // token 0x02000178
  public sealed struct TransformAccess
  {
    // 0x04000591
    System.IntPtr hierarchy;
    // 0x04000592
    int index;
    // 0x06000DAF  slot 65535  RVA 0x0363786C
    public UnityEngine.Vector3 get_position();
    // 0x06000DB0  slot 65535  RVA 0x0363791C
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000DB1  slot 65535  RVA 0x036379C4
    public UnityEngine.Quaternion get_rotation();
    // 0x06000DB2  slot 65535  RVA 0x03637A70
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x06000DB3  slot 65535  RVA 0x03637B18
    public void set_localPosition(UnityEngine.Vector3 value);
    // 0x06000DB4  slot 65535  RVA 0x03637BC0
    public void set_localRotation(UnityEngine.Quaternion value);
    // 0x06000DB5  slot 65535  RVA 0x03637C68
    public UnityEngine.Matrix4x4 get_localToWorldMatrix();
    // 0x06000DB6  slot 65535  RVA 0x03637D30
    public bool get_isValid();
    // 0x06000DB7  slot 65535  RVA 0x036378CC
    private static void GetPosition(UnityEngine.Jobs.TransformAccess access, UnityEngine.Vector3 p);
    // 0x06000DB8  slot 65535  RVA 0x03637974
    private static void SetPosition(UnityEngine.Jobs.TransformAccess access, UnityEngine.Vector3 p);
    // 0x06000DB9  slot 65535  RVA 0x03637A20
    private static void GetRotation(UnityEngine.Jobs.TransformAccess access, UnityEngine.Quaternion r);
    // 0x06000DBA  slot 65535  RVA 0x03637AC8
    private static void SetRotation(UnityEngine.Jobs.TransformAccess access, UnityEngine.Quaternion r);
    // 0x06000DBB  slot 65535  RVA 0x03637B70
    private static void SetLocalPosition(UnityEngine.Jobs.TransformAccess access, UnityEngine.Vector3 p);
    // 0x06000DBC  slot 65535  RVA 0x03637C18
    private static void SetLocalRotation(UnityEngine.Jobs.TransformAccess access, UnityEngine.Quaternion r);
    // 0x06000DBD  slot 65535  RVA 0x03637CE0
    private static void GetLocalToWorldMatrix(UnityEngine.Jobs.TransformAccess access, UnityEngine.Matrix4x4 m);
    // 0x170002D7
    public T position { get; set; }
    // 0x170002D8
    public T rotation { get; set; }
    // 0x170002D9
    public void localPosition { get; set; }
    // 0x170002DA
    public void localRotation { get; set; }
    // 0x170002DB
    public T localToWorldMatrix { get; set; }
    // 0x170002DC
    public T isValid { get; set; }
  }
}

namespace UnityEngine.Jobs
{
  // token 0x02000179
  public sealed struct TransformAccessArray
  {
    // 0x04000593
    System.IntPtr m_TransformArray;
    // 0x06000DBE  slot 65535  RVA 0x03637D78
    public void .ctor(int capacity, int desiredJobCount);
    // 0x06000DBF  slot 65535  RVA 0x03637DD4
    public static void Allocate(int capacity, int desiredJobCount, UnityEngine.Jobs.TransformAccessArray array);
    // 0x06000DC0  slot 65535  RVA 0x03637E80
    public bool get_isCreated();
    // 0x06000DC1  slot 4  RVA 0x03637EC8
    public virtual sealed void Dispose();
    // 0x06000DC2  slot 65535  RVA 0x03637F7C
    internal System.IntPtr GetTransformAccessArrayForSchedule();
    // 0x06000DC3  slot 65535  RVA 0x03637F84
    public UnityEngine.Transform get_Item(int index);
    // 0x06000DC4  slot 65535  RVA 0x03638024
    public void set_Item(int index, UnityEngine.Transform value);
    // 0x06000DC5  slot 65535  RVA 0x036380D4
    public int get_length();
    // 0x06000DC6  slot 65535  RVA 0x03638154
    public void Add(UnityEngine.Transform transform);
    // 0x06000DC7  slot 65535  RVA 0x03637E30
    private static System.IntPtr Create(int capacity, int desiredJobCount);
    // 0x06000DC8  slot 65535  RVA 0x03637F3C
    private static void DestroyTransformAccessArray(System.IntPtr transformArray);
    // 0x06000DC9  slot 65535  RVA 0x036381A4
    private static void Add(System.IntPtr transformArrayIntPtr, UnityEngine.Transform transform);
    // 0x06000DCA  slot 65535  RVA 0x036381F4
    internal static System.IntPtr GetSortedTransformAccess(System.IntPtr transformArrayIntPtr);
    // 0x06000DCB  slot 65535  RVA 0x03638234
    internal static System.IntPtr GetSortedToUserIndex(System.IntPtr transformArrayIntPtr);
    // 0x06000DCC  slot 65535  RVA 0x03638114
    internal static int GetLength(System.IntPtr transformArrayIntPtr);
    // 0x06000DCD  slot 65535  RVA 0x03637FD4
    internal static UnityEngine.Transform GetTransform(System.IntPtr transformArrayIntPtr, int index);
    // 0x06000DCE  slot 65535  RVA 0x0363807C
    internal static void SetTransform(System.IntPtr transformArrayIntPtr, int index, UnityEngine.Transform transform);
    // 0x170002DD
    public T isCreated { get; set; }
    // 0x170002DE
    public T Item { get; set; }
    // 0x170002DF
    public T length { get; set; }
  }
}

namespace UnityEngine.Events
{
  // token 0x0200017A
  public sealed enum PersistentListenerMode
  {
    // 0x04000594
    int value__;
    // 0x04000595
    UnityEngine.Events.PersistentListenerMode EventDefined;
    // 0x04000596
    UnityEngine.Events.PersistentListenerMode Void;
    // 0x04000597
    UnityEngine.Events.PersistentListenerMode Object;
    // 0x04000598
    UnityEngine.Events.PersistentListenerMode Int;
    // 0x04000599
    UnityEngine.Events.PersistentListenerMode Float;
    // 0x0400059A
    UnityEngine.Events.PersistentListenerMode String;
    // 0x0400059B
    UnityEngine.Events.PersistentListenerMode Bool;
  }
}

namespace UnityEngine.Events
{
  // token 0x0200017B
  internal class UnityEventTools
  {
    // 0x06000DCF  slot 65535  RVA 0x0363949C
    internal static string TidyAssemblyTypeName(string assemblyTypeName);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200017C
  internal class ArgumentCache
  {
    // 0x0400059C
    UnityEngine.Object m_ObjectArgument;
    // 0x0400059D
    string m_ObjectArgumentAssemblyTypeName;
    // 0x0400059E
    int m_IntArgument;
    // 0x0400059F
    float m_FloatArgument;
    // 0x040005A0
    string m_StringArgument;
    // 0x040005A1
    bool m_BoolArgument;
    // 0x06000DD0  slot 65535  RVA 0x0323AC14
    public UnityEngine.Object get_unityObjectArgument();
    // 0x06000DD1  slot 65535  RVA 0x0323AC1C
    public string get_unityObjectArgumentAssemblyTypeName();
    // 0x06000DD2  slot 65535  RVA 0x0323AC24
    public int get_intArgument();
    // 0x06000DD3  slot 65535  RVA 0x0323AC2C
    public float get_floatArgument();
    // 0x06000DD4  slot 65535  RVA 0x0323AC34
    public string get_stringArgument();
    // 0x06000DD5  slot 65535  RVA 0x0323AC3C
    public bool get_boolArgument();
    // 0x06000DD6  slot 4  RVA 0x0323AC44
    public virtual sealed void OnBeforeSerialize();
    // 0x06000DD7  slot 5  RVA 0x0323AC70
    public virtual sealed void OnAfterDeserialize();
    // 0x06000DD8  slot 65535  RVA 0x0323AC9C
    public void .ctor();
    // 0x170002E0
    public T unityObjectArgument { get; set; }
    // 0x170002E1
    public T unityObjectArgumentAssemblyTypeName { get; set; }
    // 0x170002E2
    public T intArgument { get; set; }
    // 0x170002E3
    public T floatArgument { get; set; }
    // 0x170002E4
    public T stringArgument { get; set; }
    // 0x170002E5
    public T boolArgument { get; set; }
  }
}

namespace UnityEngine.Events
{
  // token 0x0200017D
  internal interface BaseInvokableCall
  {
    // 0x06000DD9  slot 65535  RVA 0x0323BB10
    protected void .ctor();
    // 0x06000DDA  slot 65535  RVA 0x0323BB18
    protected void .ctor(object target, System.Reflection.MethodInfo function);
    // 0x06000DDB  slot 4  no body
    public virtual void Invoke(object[] args);
    // 0x06000DDC  slot 65535  no body
    protected static void ThrowOnInvalidArg(object arg);
    // 0x06000DDD  slot 65535  RVA 0x0323BBDC
    protected static bool AllowInvoke(System.Delegate delegate);
    // 0x06000DDE  slot 5  no body
    public virtual bool Find(object targetObj, System.Reflection.MethodInfo method);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200017E
  internal class InvokableCall : UnityEngine.Events.BaseInvokableCall
  {
    // 0x040005A2
    UnityEngine.Events.UnityAction Delegate;
    // 0x06000DDF  slot 65535  RVA 0x03A9D5CC
    private void add_Delegate(UnityEngine.Events.UnityAction value);
    // 0x06000DE0  slot 65535  RVA 0x03A9D66C
    private void remove_Delegate(UnityEngine.Events.UnityAction value);
    // 0x06000DE1  slot 65535  RVA 0x03A9D70C
    public void .ctor(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000DE2  slot 65535  RVA 0x03A9D7FC
    public void .ctor(UnityEngine.Events.UnityAction action);
    // 0x06000DE3  slot 4  RVA 0x03A9D82C
    public virtual void Invoke(object[] args);
    // 0x06000DE4  slot 65535  RVA 0x03A9D874
    public void Invoke();
    // 0x06000DE5  slot 5  RVA 0x03A9D8BC
    public virtual bool Find(object targetObj, System.Reflection.MethodInfo method);
    // 0x1400000D
    public event UnityEngine.Events.UnityAction Delegate;
  }
}

namespace UnityEngine.Events
{
  // token 0x0200017F
  internal class InvokableCall`1 : UnityEngine.Events.BaseInvokableCall
  {
    // 0x040005A3
    UnityEngine.Events.UnityAction<T1> Delegate;
    // 0x06000DE6  slot 65535  no body
    protected void add_Delegate(UnityEngine.Events.UnityAction<T1> value);
    // 0x06000DE7  slot 65535  no body
    protected void remove_Delegate(UnityEngine.Events.UnityAction<T1> value);
    // 0x06000DE8  slot 65535  no body
    public void .ctor(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000DE9  slot 65535  no body
    public void .ctor(UnityEngine.Events.UnityAction<T1> action);
    // 0x06000DEA  slot 4  no body
    public virtual void Invoke(object[] args);
    // 0x06000DEB  slot 6  no body
    public virtual void Invoke(T1 args0);
    // 0x06000DEC  slot 5  no body
    public virtual bool Find(object targetObj, System.Reflection.MethodInfo method);
    // 0x1400000E
    public event UnityEngine.Events.UnityAction<T1> Delegate;
  }
}

namespace UnityEngine.Events
{
  // token 0x02000180
  internal class InvokableCall`2 : UnityEngine.Events.BaseInvokableCall
  {
    // 0x040005A4
    UnityEngine.Events.UnityAction<T1, T2> Delegate;
    // 0x06000DED  slot 65535  no body
    protected void add_Delegate(UnityEngine.Events.UnityAction<T1, T2> value);
    // 0x06000DEE  slot 65535  no body
    protected void remove_Delegate(UnityEngine.Events.UnityAction<T1, T2> value);
    // 0x06000DEF  slot 65535  no body
    public void .ctor(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000DF0  slot 65535  no body
    public void .ctor(UnityEngine.Events.UnityAction<T1, T2> action);
    // 0x06000DF1  slot 4  no body
    public virtual void Invoke(object[] args);
    // 0x06000DF2  slot 65535  no body
    public void Invoke(T1 args0, T2 args1);
    // 0x06000DF3  slot 5  no body
    public virtual bool Find(object targetObj, System.Reflection.MethodInfo method);
    // 0x1400000F
    public event UnityEngine.Events.UnityAction<T1, T2> Delegate;
  }
}

namespace UnityEngine.Events
{
  // token 0x02000181
  internal class InvokableCall`3 : UnityEngine.Events.BaseInvokableCall
  {
    // 0x040005A5
    UnityEngine.Events.UnityAction<T1, T2, T3> Delegate;
    // 0x06000DF4  slot 65535  no body
    public void .ctor(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000DF5  slot 4  no body
    public virtual void Invoke(object[] args);
    // 0x06000DF6  slot 65535  no body
    public void Invoke(T1 args0, T2 args1, T3 args2);
    // 0x06000DF7  slot 5  no body
    public virtual bool Find(object targetObj, System.Reflection.MethodInfo method);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000182
  internal class InvokableCall`4 : UnityEngine.Events.BaseInvokableCall
  {
    // 0x040005A6
    UnityEngine.Events.UnityAction<T1, T2, T3, T4> Delegate;
    // 0x06000DF8  slot 65535  no body
    public void .ctor(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000DF9  slot 4  no body
    public virtual void Invoke(object[] args);
    // 0x06000DFA  slot 5  no body
    public virtual bool Find(object targetObj, System.Reflection.MethodInfo method);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000183
  internal class CachedInvokableCall`1 : UnityEngine.Events.InvokableCall<T>
  {
    // 0x040005A7
    T m_Arg1;
    // 0x06000DFB  slot 65535  no body
    public void .ctor(UnityEngine.Object target, System.Reflection.MethodInfo theFunction, T argument);
    // 0x06000DFC  slot 4  no body
    public virtual void Invoke(object[] args);
    // 0x06000DFD  slot 6  no body
    public virtual void Invoke(T arg0);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000184
  public sealed enum UnityEventCallState
  {
    // 0x040005A8
    int value__;
    // 0x040005A9
    UnityEngine.Events.UnityEventCallState Off;
    // 0x040005AA
    UnityEngine.Events.UnityEventCallState EditorAndRuntime;
    // 0x040005AB
    UnityEngine.Events.UnityEventCallState RuntimeOnly;
  }
}

namespace UnityEngine.Events
{
  // token 0x02000185
  internal class PersistentCall
  {
    // 0x040005AC
    UnityEngine.Object m_Target;
    // 0x040005AD
    string m_TargetAssemblyTypeName;
    // 0x040005AE
    string m_MethodName;
    // 0x040005AF
    UnityEngine.Events.PersistentListenerMode m_Mode;
    // 0x040005B0
    UnityEngine.Events.ArgumentCache m_Arguments;
    // 0x040005B1
    UnityEngine.Events.UnityEventCallState m_CallState;
    // 0x06000DFE  slot 65535  RVA 0x02AA2570
    public UnityEngine.Object get_target();
    // 0x06000DFF  slot 65535  RVA 0x02AA2578
    public string get_targetAssemblyTypeName();
    // 0x06000E00  slot 65535  RVA 0x02AA2630
    public string get_methodName();
    // 0x06000E01  slot 65535  RVA 0x02AA2638
    public UnityEngine.Events.PersistentListenerMode get_mode();
    // 0x06000E02  slot 65535  RVA 0x02AA2640
    public UnityEngine.Events.ArgumentCache get_arguments();
    // 0x06000E03  slot 65535  RVA 0x02AA2648
    public bool IsValid();
    // 0x06000E04  slot 65535  RVA 0x02AA2690
    public UnityEngine.Events.BaseInvokableCall GetRuntimeCall(UnityEngine.Events.UnityEventBase theEvent);
    // 0x06000E05  slot 65535  RVA 0x02AA29A8
    private static UnityEngine.Events.BaseInvokableCall GetObjectCall(UnityEngine.Object target, System.Reflection.MethodInfo method, UnityEngine.Events.ArgumentCache arguments);
    // 0x06000E06  slot 4  RVA 0x02AA2E2C
    public virtual sealed void OnBeforeSerialize();
    // 0x06000E07  slot 5  RVA 0x02AA2E58
    public virtual sealed void OnAfterDeserialize();
    // 0x06000E08  slot 65535  RVA 0x02AA2E84
    public void .ctor();
    // 0x170002E6
    public T target { get; set; }
    // 0x170002E7
    public T targetAssemblyTypeName { get; set; }
    // 0x170002E8
    public T methodName { get; set; }
    // 0x170002E9
    public T mode { get; set; }
    // 0x170002EA
    public T arguments { get; set; }
  }
}

namespace UnityEngine.Events
{
  // token 0x02000186
  internal class PersistentCallGroup
  {
    // 0x040005B2
    System.Collections.Generic.List<UnityEngine.Events.PersistentCall> m_Calls;
    // 0x06000E09  slot 65535  RVA 0x02AA2EF4
    public void .ctor();
    // 0x06000E0A  slot 65535  RVA 0x02AA2F70
    public int get_Count();
    // 0x06000E0B  slot 65535  RVA 0x02AA2FBC
    public UnityEngine.Events.PersistentCall GetListener(int index);
    // 0x06000E0C  slot 65535  RVA 0x02AA3030
    public void Initialize(UnityEngine.Events.InvokableCallList invokableList, UnityEngine.Events.UnityEventBase unityEventBase);
    // 0x170002EB
    public T Count { get; set; }
  }
}

namespace UnityEngine.Events
{
  // token 0x02000187
  internal class InvokableCallList
  {
    // 0x040005B3
    System.Collections.Generic.List<UnityEngine.Events.BaseInvokableCall> m_PersistentCalls;
    // 0x040005B4
    System.Collections.Generic.List<UnityEngine.Events.BaseInvokableCall> m_RuntimeCalls;
    // 0x040005B5
    System.Collections.Generic.List<UnityEngine.Events.BaseInvokableCall> m_ExecutingCalls;
    // 0x040005B6
    bool m_NeedsUpdate;
    // 0x06000E0D  slot 65535  RVA 0x03A9D918
    public void AddPersistentInvokableCall(UnityEngine.Events.BaseInvokableCall call);
    // 0x06000E0E  slot 65535  RVA 0x03A9D988
    public void AddListener(UnityEngine.Events.BaseInvokableCall call);
    // 0x06000E0F  slot 65535  RVA 0x03A9D9F8
    public void RemoveListener(object targetObj, System.Reflection.MethodInfo method);
    // 0x06000E10  slot 65535  RVA 0x03A9DBC0
    public void Clear();
    // 0x06000E11  slot 65535  RVA 0x03A9DC20
    public void ClearPersistent();
    // 0x06000E12  slot 65535  RVA 0x03A9DC80
    public System.Collections.Generic.List<UnityEngine.Events.BaseInvokableCall> PrepareInvoke();
    // 0x06000E13  slot 65535  RVA 0x03A9DD24
    public void .ctor();
  }
}

namespace UnityEngine.Events
{
  // token 0x02000188
  public interface UnityEventBase
  {
    // 0x040005B7
    UnityEngine.Events.InvokableCallList m_Calls;
    // 0x040005B8
    UnityEngine.Events.PersistentCallGroup m_PersistentCalls;
    // 0x040005B9
    bool m_CallsDirty;
    // 0x06000E14  slot 65535  RVA 0x036386F4
    protected void .ctor();
    // 0x06000E15  slot 4  RVA 0x03638D18
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000E16  slot 5  RVA 0x03638D54
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000E17  slot 6  no body
    protected virtual System.Reflection.MethodInfo FindMethod_Impl(string name, System.Type targetObjType);
    // 0x06000E18  slot 7  no body
    internal abstract UnityEngine.Events.BaseInvokableCall GetDelegate(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000E19  slot 65535  RVA 0x03638D58
    internal System.Reflection.MethodInfo FindMethod(UnityEngine.Events.PersistentCall call);
    // 0x06000E1A  slot 65535  RVA 0x03638FB8
    internal System.Reflection.MethodInfo FindMethod(string name, System.Type listenerType, UnityEngine.Events.PersistentListenerMode mode, System.Type argumentType);
    // 0x06000E1B  slot 65535  RVA 0x0363929C
    public int GetPersistentEventCount();
    // 0x06000E1C  slot 65535  RVA 0x036392B8
    public UnityEngine.Object GetPersistentTarget(int index);
    // 0x06000E1D  slot 65535  RVA 0x036392EC
    public string GetPersistentMethodName(int index);
    // 0x06000E1E  slot 65535  RVA 0x03638D1C
    private void DirtyPersistentCalls();
    // 0x06000E1F  slot 65535  RVA 0x03639378
    private void RebuildPersistentCallsIfNeeded();
    // 0x06000E20  slot 65535  RVA 0x036393BC
    protected void AddListener(object targetObj, System.Reflection.MethodInfo method);
    // 0x06000E21  slot 65535  RVA 0x0363882C
    internal void AddCall(UnityEngine.Events.BaseInvokableCall call);
    // 0x06000E22  slot 65535  RVA 0x03638894
    protected void RemoveListener(object targetObj, System.Reflection.MethodInfo method);
    // 0x06000E23  slot 65535  RVA 0x036393F8
    public void RemoveAllListeners();
    // 0x06000E24  slot 65535  RVA 0x03638CE8
    internal System.Collections.Generic.List<UnityEngine.Events.BaseInvokableCall> PrepareInvoke();
    // 0x06000E25  slot 3  RVA 0x03639414
    public virtual string ToString();
    // 0x06000E26  slot 65535  RVA 0x03638918
    public static System.Reflection.MethodInfo GetValidMethodInfo(System.Type objectType, string functionName, System.Type[] argumentTypes);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000189
  public sealed class UnityAction : System.MulticastDelegate
  {
    // 0x06000E27  slot 65535  RVA 0x03638448
    public void .ctor(object object, System.IntPtr method);
    // 0x06000E28  slot 13  RVA 0x036384A8
    public virtual void Invoke();
    // 0x06000E29  slot 14  RVA 0x036386B4
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000E2A  slot 15  RVA 0x036386E0
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200018A
  public class UnityEvent : UnityEngine.Events.UnityEventBase
  {
    // 0x040005BA
    object[] m_InvokeArray;
    // 0x06000E2B  slot 65535  RVA 0x036386EC
    public void .ctor();
    // 0x06000E2C  slot 65535  RVA 0x03638790
    public void AddListener(UnityEngine.Events.UnityAction call);
    // 0x06000E2D  slot 65535  RVA 0x03638848
    public void RemoveListener(UnityEngine.Events.UnityAction call);
    // 0x06000E2E  slot 6  RVA 0x036388B0
    protected virtual System.Reflection.MethodInfo FindMethod_Impl(string name, System.Type targetObjType);
    // 0x06000E2F  slot 7  RVA 0x03638AC8
    internal abstract UnityEngine.Events.BaseInvokableCall GetDelegate(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000E30  slot 65535  RVA 0x036387CC
    private static UnityEngine.Events.BaseInvokableCall GetDelegate(UnityEngine.Events.UnityAction action);
    // 0x06000E31  slot 65535  RVA 0x03638B38
    public void Invoke();
  }
}

namespace UnityEngine.Events
{
  // token 0x0200018B
  public sealed class UnityAction`1 : System.MulticastDelegate
  {
    // 0x06000E32  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000E33  slot 13  no body
    public virtual void Invoke(T0 arg0);
    // 0x06000E34  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T0 arg0, System.AsyncCallback callback, object object);
    // 0x06000E35  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200018C
  public class UnityEvent`1 : UnityEngine.Events.UnityEventBase
  {
    // 0x040005BB
    object[] m_InvokeArray;
    // 0x06000E36  slot 65535  no body
    public void .ctor();
    // 0x06000E37  slot 65535  no body
    public void AddListener(UnityEngine.Events.UnityAction<T0> call);
    // 0x06000E38  slot 65535  no body
    public void RemoveListener(UnityEngine.Events.UnityAction<T0> call);
    // 0x06000E39  slot 6  no body
    protected virtual System.Reflection.MethodInfo FindMethod_Impl(string name, System.Type targetObjType);
    // 0x06000E3A  slot 7  no body
    internal abstract UnityEngine.Events.BaseInvokableCall GetDelegate(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000E3B  slot 65535  no body
    private static UnityEngine.Events.BaseInvokableCall GetDelegate(UnityEngine.Events.UnityAction<T0> action);
    // 0x06000E3C  slot 65535  no body
    public void Invoke(T0 arg0);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200018D
  public sealed class UnityAction`2 : System.MulticastDelegate
  {
    // 0x06000E3D  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000E3E  slot 13  no body
    public virtual void Invoke(T0 arg0, T1 arg1);
    // 0x06000E3F  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T0 arg0, T1 arg1, System.AsyncCallback callback, object object);
    // 0x06000E40  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200018E
  public class UnityEvent`2 : UnityEngine.Events.UnityEventBase
  {
    // 0x040005BC
    object[] m_InvokeArray;
    // 0x06000E41  slot 65535  no body
    public void .ctor();
    // 0x06000E42  slot 65535  no body
    public void AddListener(UnityEngine.Events.UnityAction<T0, T1> call);
    // 0x06000E43  slot 6  no body
    protected virtual System.Reflection.MethodInfo FindMethod_Impl(string name, System.Type targetObjType);
    // 0x06000E44  slot 7  no body
    internal abstract UnityEngine.Events.BaseInvokableCall GetDelegate(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000E45  slot 65535  no body
    private static UnityEngine.Events.BaseInvokableCall GetDelegate(UnityEngine.Events.UnityAction<T0, T1> action);
    // 0x06000E46  slot 65535  no body
    public void Invoke(T0 arg0, T1 arg1);
  }
}

namespace UnityEngine.Events
{
  // token 0x0200018F
  public sealed class UnityAction`3 : System.MulticastDelegate
  {
    // 0x06000E47  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000E48  slot 13  no body
    public virtual void Invoke(T0 arg0, T1 arg1, T2 arg2);
    // 0x06000E49  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T0 arg0, T1 arg1, T2 arg2, System.AsyncCallback callback, object object);
    // 0x06000E4A  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000190
  public class UnityEvent`3 : UnityEngine.Events.UnityEventBase
  {
    // 0x040005BD
    object[] m_InvokeArray;
    // 0x06000E4B  slot 65535  no body
    public void .ctor();
    // 0x06000E4C  slot 6  no body
    protected virtual System.Reflection.MethodInfo FindMethod_Impl(string name, System.Type targetObjType);
    // 0x06000E4D  slot 7  no body
    internal abstract UnityEngine.Events.BaseInvokableCall GetDelegate(object target, System.Reflection.MethodInfo theFunction);
    // 0x06000E4E  slot 65535  no body
    public void Invoke(T0 arg0, T1 arg1, T2 arg2);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000191
  public sealed class UnityAction`4 : System.MulticastDelegate
  {
    // 0x06000E4F  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000E50  slot 13  no body
    public virtual void Invoke(T0 arg0, T1 arg1, T2 arg2, T3 arg3);
    // 0x06000E51  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T0 arg0, T1 arg1, T2 arg2, T3 arg3, System.AsyncCallback callback, object object);
    // 0x06000E52  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Events
{
  // token 0x02000192
  public class UnityEvent`4 : UnityEngine.Events.UnityEventBase
  {
    // 0x040005BE
    object[] m_InvokeArray;
    // 0x06000E53  slot 65535  no body
    public void .ctor();
    // 0x06000E54  slot 6  no body
    protected virtual System.Reflection.MethodInfo FindMethod_Impl(string name, System.Type targetObjType);
    // 0x06000E55  slot 7  no body
    internal abstract UnityEngine.Events.BaseInvokableCall GetDelegate(object target, System.Reflection.MethodInfo theFunction);
  }
}

namespace UnityEngine.Serialization
{
  // token 0x02000193
  public class FormerlySerializedAsAttribute : System.Attribute
  {
    // 0x040005BF
    string m_oldName;
    // 0x06000E56  slot 65535  RVA 0x03A98060
    public void .ctor(string oldName);
    // 0x06000E57  slot 65535  RVA 0x03A9808C
    public string get_oldName();
    // 0x170002EC
    public T oldName { get; set; }
  }
}

namespace UnityEngine.Scripting
{
  // token 0x02000194
  public sealed interface GarbageCollector
  {
    // 0x06000E58  slot 65535  RVA 0x03A999F0
    public static bool get_isIncremental();
    // 0x06000E59  slot 65535  RVA 0x03A99A24
    public static bool CollectIncremental(ulong nanoseconds);
    // 0x170002ED
    public T isIncremental { get; set; }
  }
}

namespace UnityEngine.Scripting
{
  // token 0x02000195
  public class PreserveAttribute : System.Attribute
  {
    // 0x06000E5A  slot 65535  RVA 0x02AA9C34
    public void .ctor();
  }
}

namespace UnityEngine.Scripting.APIUpdating
{
  // token 0x02000196
  internal sealed struct MovedFromAttributeData
  {
    // 0x040005C0
    string className;
    // 0x040005C1
    string nameSpace;
    // 0x040005C2
    string assembly;
    // 0x040005C3
    bool classHasChanged;
    // 0x040005C4
    bool nameSpaceHasChanged;
    // 0x040005C5
    bool assemblyHasChanged;
    // 0x040005C6
    bool autoUdpateAPI;
    // 0x06000E5B  slot 65535  RVA 0x02A9FED4
    public void Set(bool autoUpdateAPI, string sourceNamespace, string sourceAssembly, string sourceClassName);
  }
}

namespace UnityEngine.Scripting.APIUpdating
{
  // token 0x02000197
  public class MovedFromAttribute : System.Attribute
  {
    // 0x040005C7
    UnityEngine.Scripting.APIUpdating.MovedFromAttributeData data;
    // 0x06000E5C  slot 65535  RVA 0x02A9FE5C
    public void .ctor(bool autoUpdateAPI, string sourceNamespace, string sourceAssembly, string sourceClassName);
    // 0x06000E5D  slot 65535  RVA 0x02A9FF0C
    public void .ctor(string sourceNamespace);
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x02000198
  public sealed struct Scene
  {
    // 0x040005C8
    int m_Handle;
    // 0x06000E5E  slot 65535  RVA 0x02AB8294
    private static bool IsValidInternal(int sceneHandle);
    // 0x06000E5F  slot 65535  RVA 0x02AB82D4
    private static string GetPathInternal(int sceneHandle);
    // 0x06000E60  slot 65535  RVA 0x02AB8314
    private static string GetNameInternal(int sceneHandle);
    // 0x06000E61  slot 65535  RVA 0x02AB8354
    private static bool GetIsLoadedInternal(int sceneHandle);
    // 0x06000E62  slot 65535  RVA 0x02AB8394
    private static int GetBuildIndexInternal(int sceneHandle);
    // 0x06000E63  slot 65535  RVA 0x02AB83D4
    private static int GetRootCountInternal(int sceneHandle);
    // 0x06000E64  slot 65535  RVA 0x02AB8414
    private static void GetRootGameObjectsInternal(int sceneHandle, object resultRootList);
    // 0x06000E65  slot 65535  RVA 0x02AB8464
    public int get_handle();
    // 0x06000E66  slot 65535  RVA 0x02AB846C
    public bool IsValid();
    // 0x06000E67  slot 65535  RVA 0x02AB84AC
    public string get_path();
    // 0x06000E68  slot 65535  RVA 0x02AB84EC
    public string get_name();
    // 0x06000E69  slot 65535  RVA 0x02AB852C
    public bool get_isLoaded();
    // 0x06000E6A  slot 65535  RVA 0x02AB856C
    public int get_buildIndex();
    // 0x06000E6B  slot 65535  RVA 0x02AB85AC
    public int get_rootCount();
    // 0x06000E6C  slot 65535  RVA 0x02AB85EC
    public UnityEngine.GameObject[] GetRootGameObjects();
    // 0x06000E6D  slot 65535  RVA 0x02AB86C8
    public void GetRootGameObjects(System.Collections.Generic.List<UnityEngine.GameObject> rootGameObjects);
    // 0x06000E6E  slot 65535  RVA 0x02AB8918
    public static bool op_Equality(UnityEngine.SceneManagement.Scene lhs, UnityEngine.SceneManagement.Scene rhs);
    // 0x06000E6F  slot 2  RVA 0x02AB8924
    public virtual int GetHashCode();
    // 0x06000E70  slot 0  RVA 0x02AB892C
    public virtual bool Equals(object other);
    // 0x170002EE
    public T handle { get; set; }
    // 0x170002EF
    public T path { get; set; }
    // 0x170002F0
    public T name { get; set; }
    // 0x170002F1
    public T isLoaded { get; set; }
    // 0x170002F2
    public TProcessor buildIndex { get; set; }
    // 0x170002F3
    public ArrayType rootCount { get; set; }
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x02000199
  internal sealed interface SceneManagerAPIInternal
  {
    // 0x06000E71  slot 65535  RVA 0x02ABACEC
    public static int GetNumScenesInBuildSettings();
    // 0x06000E72  slot 65535  RVA 0x02ABAD78
    public static UnityEngine.SceneManagement.Scene GetSceneByBuildIndex(int buildIndex);
    // 0x06000E73  slot 65535  RVA 0x02ABAE3C
    public static UnityEngine.AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneParameters parameters, bool mustCompleteNextFrame);
    // 0x06000E74  slot 65535  RVA 0x02ABAF18
    public static UnityEngine.AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnityEngine.SceneManagement.UnloadSceneOptions options, bool outSuccess);
    // 0x06000E75  slot 65535  RVA 0x02ABAFF0
    private static void GetSceneByBuildIndex_Injected(int buildIndex, UnityEngine.SceneManagement.Scene ret);
    // 0x06000E76  slot 65535  RVA 0x02ABB040
    private static UnityEngine.AsyncOperation LoadSceneAsyncNameIndexInternal_Injected(string sceneName, int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneParameters parameters, bool mustCompleteNextFrame);
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x0200019A
  public class SceneManagerAPI
  {
    // 0x040005C9
    UnityEngine.SceneManagement.SceneManagerAPI s_DefaultAPI;
    // 0x040005CA
    UnityEngine.SceneManagement.SceneManagerAPI <overrideAPI>k__BackingField;
    // 0x06000E77  slot 65535  RVA 0x02AB8A50
    internal static UnityEngine.SceneManagement.SceneManagerAPI get_ActiveAPI();
    // 0x06000E78  slot 65535  RVA 0x02ABAC4C
    public static UnityEngine.SceneManagement.SceneManagerAPI get_overrideAPI();
    // 0x06000E79  slot 65535  RVA 0x02ABACB0
    protected internal void .ctor();
    // 0x06000E7A  slot 4  RVA 0x02ABACB8
    protected internal virtual int GetNumScenesInBuildSettings();
    // 0x06000E7B  slot 5  RVA 0x02ABAD20
    protected internal virtual UnityEngine.SceneManagement.Scene GetSceneByBuildIndex(int buildIndex);
    // 0x06000E7C  slot 6  RVA 0x02ABADD0
    protected internal virtual UnityEngine.AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneParameters parameters, bool mustCompleteNextFrame);
    // 0x06000E7D  slot 7  RVA 0x02ABAEA8
    protected internal virtual UnityEngine.AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnityEngine.SceneManagement.UnloadSceneOptions options, bool outSuccess);
    // 0x06000E7E  slot 8  RVA 0x02ABAF88
    protected internal virtual UnityEngine.AsyncOperation LoadFirstScene(bool mustLoadAsync);
    // 0x06000E7F  slot 65535  RVA 0x02ABAF90
    private static void .cctor();
    // 0x170002F4
    public T ActiveAPI { get; set; }
    // 0x170002F5
    public T overrideAPI { get; set; }
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x0200019B
  public class SceneManager
  {
    // 0x040005CB
    bool s_AllowLoadScene;
    // 0x040005CC
    UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode> sceneLoaded;
    // 0x040005CD
    UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene> sceneUnloaded;
    // 0x040005CE
    UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.Scene> activeSceneChanged;
    // 0x06000E80  slot 65535  RVA 0x02AB89B0
    public static int get_sceneCount();
    // 0x06000E81  slot 65535  RVA 0x02AB89E4
    public static int get_sceneCountInBuildSettings();
    // 0x06000E82  slot 65535  RVA 0x02AB8B14
    public static UnityEngine.SceneManagement.Scene GetActiveScene();
    // 0x06000E83  slot 65535  RVA 0x02AB8BDC
    public static bool SetActiveScene(UnityEngine.SceneManagement.Scene scene);
    // 0x06000E84  slot 65535  RVA 0x02AB8CA4
    public static UnityEngine.SceneManagement.Scene GetSceneByPath(string scenePath);
    // 0x06000E85  slot 65535  RVA 0x02AB8D8C
    public static UnityEngine.SceneManagement.Scene GetSceneByName(string name);
    // 0x06000E86  slot 65535  RVA 0x02AB8E74
    public static UnityEngine.SceneManagement.Scene GetSceneByBuildIndex(int buildIndex);
    // 0x06000E87  slot 65535  RVA 0x02AB8EF0
    public static UnityEngine.SceneManagement.Scene GetSceneAt(int index);
    // 0x06000E88  slot 65535  RVA 0x02AB8FD8
    public static UnityEngine.SceneManagement.Scene CreateScene(string sceneName, UnityEngine.SceneManagement.CreateSceneParameters parameters);
    // 0x06000E89  slot 65535  RVA 0x02AB90D0
    private static bool UnloadSceneInternal(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000E8A  slot 65535  RVA 0x02AB91B8
    private static UnityEngine.AsyncOperation UnloadSceneAsyncInternal(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000E8B  slot 65535  RVA 0x02AB929C
    private static UnityEngine.AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneParameters parameters, bool mustCompleteNextFrame);
    // 0x06000E8C  slot 65535  RVA 0x02AB938C
    private static UnityEngine.AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnityEngine.SceneManagement.UnloadSceneOptions options, bool outSuccess);
    // 0x06000E8D  slot 65535  RVA 0x02AB9488
    public static void MergeScenes(UnityEngine.SceneManagement.Scene sourceScene, UnityEngine.SceneManagement.Scene destinationScene);
    // 0x06000E8E  slot 65535  RVA 0x02AB956C
    public static void MoveGameObjectToScene(UnityEngine.GameObject go, UnityEngine.SceneManagement.Scene scene);
    // 0x06000E8F  slot 65535  RVA 0x02AB9650
    internal static UnityEngine.AsyncOperation LoadFirstScene_Internal(bool async);
    // 0x06000E90  slot 65535  RVA 0x02AB96C4
    public static void add_sceneLoaded(UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode> value);
    // 0x06000E91  slot 65535  RVA 0x02AB97BC
    public static void remove_sceneLoaded(UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode> value);
    // 0x06000E92  slot 65535  RVA 0x02AB98B4
    public static void add_sceneUnloaded(UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene> value);
    // 0x06000E93  slot 65535  RVA 0x02AB99AC
    public static void remove_sceneUnloaded(UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene> value);
    // 0x06000E94  slot 65535  RVA 0x02AB9AA4
    public static void add_activeSceneChanged(UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.Scene> value);
    // 0x06000E95  slot 65535  RVA 0x02AB9B9C
    public static void remove_activeSceneChanged(UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.Scene> value);
    // 0x06000E96  slot 65535  RVA 0x02AB9C94
    public static UnityEngine.SceneManagement.Scene[] GetAllScenes();
    // 0x06000E97  slot 65535  RVA 0x02AB9DE4
    public static UnityEngine.SceneManagement.Scene CreateScene(string sceneName);
    // 0x06000E98  slot 65535  RVA 0x02AB9E70
    public static void LoadScene(string sceneName, UnityEngine.SceneManagement.LoadSceneMode mode);
    // 0x06000E99  slot 65535  RVA 0x02AB9FA8
    public static void LoadScene(string sceneName);
    // 0x06000E9A  slot 65535  RVA 0x02AB9EFC
    public static UnityEngine.SceneManagement.Scene LoadScene(string sceneName, UnityEngine.SceneManagement.LoadSceneParameters parameters);
    // 0x06000E9B  slot 65535  RVA 0x02ABA030
    public static void LoadScene(int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneMode mode);
    // 0x06000E9C  slot 65535  RVA 0x02ABA168
    public static void LoadScene(int sceneBuildIndex);
    // 0x06000E9D  slot 65535  RVA 0x02ABA0BC
    public static UnityEngine.SceneManagement.Scene LoadScene(int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneParameters parameters);
    // 0x06000E9E  slot 65535  RVA 0x02ABA1F0
    public static UnityEngine.AsyncOperation LoadSceneAsync(int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneMode mode);
    // 0x06000E9F  slot 65535  RVA 0x02ABA2F4
    public static UnityEngine.AsyncOperation LoadSceneAsync(int sceneBuildIndex);
    // 0x06000EA0  slot 65535  RVA 0x02ABA27C
    public static UnityEngine.AsyncOperation LoadSceneAsync(int sceneBuildIndex, UnityEngine.SceneManagement.LoadSceneParameters parameters);
    // 0x06000EA1  slot 65535  RVA 0x02ABA37C
    public static UnityEngine.AsyncOperation LoadSceneAsync(string sceneName, UnityEngine.SceneManagement.LoadSceneMode mode);
    // 0x06000EA2  slot 65535  RVA 0x02ABA480
    public static UnityEngine.AsyncOperation LoadSceneAsync(string sceneName);
    // 0x06000EA3  slot 65535  RVA 0x02ABA408
    public static UnityEngine.AsyncOperation LoadSceneAsync(string sceneName, UnityEngine.SceneManagement.LoadSceneParameters parameters);
    // 0x06000EA4  slot 65535  RVA 0x02ABA508
    public static bool UnloadScene(UnityEngine.SceneManagement.Scene scene);
    // 0x06000EA5  slot 65535  RVA 0x02ABA56C
    public static bool UnloadScene(int sceneBuildIndex);
    // 0x06000EA6  slot 65535  RVA 0x02ABA604
    public static bool UnloadScene(string sceneName);
    // 0x06000EA7  slot 65535  RVA 0x02ABA688
    public static UnityEngine.AsyncOperation UnloadSceneAsync(int sceneBuildIndex);
    // 0x06000EA8  slot 65535  RVA 0x02ABA71C
    public static UnityEngine.AsyncOperation UnloadSceneAsync(string sceneName);
    // 0x06000EA9  slot 65535  RVA 0x02ABA79C
    public static UnityEngine.AsyncOperation UnloadSceneAsync(UnityEngine.SceneManagement.Scene scene);
    // 0x06000EAA  slot 65535  RVA 0x02ABA800
    public static UnityEngine.AsyncOperation UnloadSceneAsync(int sceneBuildIndex, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000EAB  slot 65535  RVA 0x02ABA898
    public static UnityEngine.AsyncOperation UnloadSceneAsync(string sceneName, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000EAC  slot 65535  RVA 0x02ABA91C
    public static UnityEngine.AsyncOperation UnloadSceneAsync(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000EAD  slot 65535  RVA 0x02ABA98C
    private static void Internal_SceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode);
    // 0x06000EAE  slot 65535  RVA 0x02ABAA60
    private static void Internal_SceneUnloaded(UnityEngine.SceneManagement.Scene scene);
    // 0x06000EAF  slot 65535  RVA 0x02ABAB20
    private static void Internal_ActiveSceneChanged(UnityEngine.SceneManagement.Scene previousActiveScene, UnityEngine.SceneManagement.Scene newActiveScene);
    // 0x06000EB0  slot 65535  RVA 0x02ABABF4
    public void .ctor();
    // 0x06000EB1  slot 65535  RVA 0x02ABABFC
    private static void .cctor();
    // 0x06000EB2  slot 65535  RVA 0x02AB8B9C
    private static void GetActiveScene_Injected(UnityEngine.SceneManagement.Scene ret);
    // 0x06000EB3  slot 65535  RVA 0x02AB8C64
    private static bool SetActiveScene_Injected(UnityEngine.SceneManagement.Scene scene);
    // 0x06000EB4  slot 65535  RVA 0x02AB8D3C
    private static void GetSceneByPath_Injected(string scenePath, UnityEngine.SceneManagement.Scene ret);
    // 0x06000EB5  slot 65535  RVA 0x02AB8E24
    private static void GetSceneByName_Injected(string name, UnityEngine.SceneManagement.Scene ret);
    // 0x06000EB6  slot 65535  RVA 0x02AB8F88
    private static void GetSceneAt_Injected(int index, UnityEngine.SceneManagement.Scene ret);
    // 0x06000EB7  slot 65535  RVA 0x02AB9078
    private static void CreateScene_Injected(string sceneName, UnityEngine.SceneManagement.CreateSceneParameters parameters, UnityEngine.SceneManagement.Scene ret);
    // 0x06000EB8  slot 65535  RVA 0x02AB9168
    private static bool UnloadSceneInternal_Injected(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000EB9  slot 65535  RVA 0x02AB924C
    private static UnityEngine.AsyncOperation UnloadSceneAsyncInternal_Injected(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.UnloadSceneOptions options);
    // 0x06000EBA  slot 65535  RVA 0x02AB951C
    private static void MergeScenes_Injected(UnityEngine.SceneManagement.Scene sourceScene, UnityEngine.SceneManagement.Scene destinationScene);
    // 0x06000EBB  slot 65535  RVA 0x02AB9600
    private static void MoveGameObjectToScene_Injected(UnityEngine.GameObject go, UnityEngine.SceneManagement.Scene scene);
    // 0x170002F6
    public T sceneCount { get; set; }
    // 0x170002F7
    public T sceneCountInBuildSettings { get; set; }
    // 0x14000010
    public event UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.LoadSceneMode> sceneLoaded;
    // 0x14000011
    public event UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene> sceneUnloaded;
    // 0x14000012
    public event UnityEngine.Events.UnityAction<UnityEngine.SceneManagement.Scene, UnityEngine.SceneManagement.Scene> activeSceneChanged;
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x0200019C
  public sealed enum LoadSceneMode
  {
    // 0x040005CF
    int value__;
    // 0x040005D0
    UnityEngine.SceneManagement.LoadSceneMode Single;
    // 0x040005D1
    UnityEngine.SceneManagement.LoadSceneMode Additive;
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x0200019D
  public sealed enum LocalPhysicsMode
  {
    // 0x040005D2
    int value__;
    // 0x040005D3
    UnityEngine.SceneManagement.LocalPhysicsMode None;
    // 0x040005D4
    UnityEngine.SceneManagement.LocalPhysicsMode Physics2D;
    // 0x040005D5
    UnityEngine.SceneManagement.LocalPhysicsMode Physics3D;
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x0200019E
  public sealed struct LoadSceneParameters
  {
    // 0x040005D6
    UnityEngine.SceneManagement.LoadSceneMode m_LoadSceneMode;
    // 0x040005D7
    UnityEngine.SceneManagement.LocalPhysicsMode m_LocalPhysicsMode;
    // 0x06000EBC  slot 65535  RVA 0x03AA2750
    public void .ctor(UnityEngine.SceneManagement.LoadSceneMode mode);
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x0200019F
  public sealed struct CreateSceneParameters
  {
    // 0x040005D8
    UnityEngine.SceneManagement.LocalPhysicsMode m_LocalPhysicsMode;
    // 0x06000EBD  slot 65535  RVA 0x0324D798
    public void .ctor(UnityEngine.SceneManagement.LocalPhysicsMode physicsMode);
  }
}

namespace UnityEngine.SceneManagement
{
  // token 0x020001A0
  public sealed enum UnloadSceneOptions
  {
    // 0x040005D9
    int value__;
    // 0x040005DA
    UnityEngine.SceneManagement.UnloadSceneOptions None;
    // 0x040005DB
    UnityEngine.SceneManagement.UnloadSceneOptions UnloadAllEmbeddedSceneObjects;
  }
}

namespace UnityEngine.LowLevel
{
  // token 0x020001A1
  internal sealed struct PlayerLoopSystemInternal
  {
    // 0x040005DC
    System.Type type;
    // 0x040005DD
    UpdateFunction updateDelegate;
    // 0x040005DE
    System.IntPtr updateFunction;
    // 0x040005DF
    System.IntPtr loopConditionFunction;
    // 0x040005E0
    int numSubSystems;
  }
}

  // token 0x020001A3
  public sealed class UpdateFunction : System.MulticastDelegate
  {
    // 0x06000EBF  slot 65535  RVA 0x04EBE90C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000EC0  slot 13  RVA 0x04EBE96C
    public virtual void Invoke();
    // 0x06000EC1  slot 14  RVA 0x04EBEB78
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000EC2  slot 15  RVA 0x04EBEBA4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.LowLevel
{
  // token 0x020001A2
  public sealed struct PlayerLoopSystem
  {
    // 0x040005E1
    System.Type type;
    // 0x040005E2
    UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList;
    // 0x040005E3
    UpdateFunction updateDelegate;
    // 0x040005E4
    System.IntPtr updateFunction;
    // 0x040005E5
    System.IntPtr loopConditionFunction;
    // 0x06000EBE  slot 3  RVA 0x02AA95F8
    public virtual string ToString();
  }
}

namespace UnityEngine.LowLevel
{
  // token 0x020001A4
  public class PlayerLoop
  {
    // 0x06000EC3  slot 65535  RVA 0x02AA9114
    public static UnityEngine.LowLevel.PlayerLoopSystem GetCurrentPlayerLoop();
    // 0x06000EC4  slot 65535  RVA 0x02AA9374
    public static void SetPlayerLoop(UnityEngine.LowLevel.PlayerLoopSystem loop);
    // 0x06000EC5  slot 65535  RVA 0x02AA945C
    private static int PlayerLoopSystemToInternal(UnityEngine.LowLevel.PlayerLoopSystem sys, System.Collections.Generic.List<UnityEngine.LowLevel.PlayerLoopSystemInternal> internalSys);
    // 0x06000EC6  slot 65535  RVA 0x02AA91C0
    private static UnityEngine.LowLevel.PlayerLoopSystem InternalToPlayerLoopSystem(UnityEngine.LowLevel.PlayerLoopSystemInternal[] internalSys, int offset);
    // 0x06000EC7  slot 65535  RVA 0x02AA918C
    private static UnityEngine.LowLevel.PlayerLoopSystemInternal[] GetCurrentPlayerLoopInternal();
    // 0x06000EC8  slot 65535  RVA 0x02AA95B8
    private static void SetPlayerLoopInternal(UnityEngine.LowLevel.PlayerLoopSystemInternal[] loop);
  }
}

  // token 0x020001A6
  public sealed struct WaitForLastPresentationAndUpdateTime
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001A5
  public sealed struct TimeUpdate
  {
  }
}

  // token 0x020001A8
  public sealed struct UpdateCameraMotionVectors
  {
  }

  // token 0x020001A9
  public sealed struct DirectorSampleTime
  {
  }

  // token 0x020001AA
  public sealed struct AsyncUploadTimeSlicedUpdate
  {
  }

  // token 0x020001AB
  public sealed struct SynchronizeState
  {
  }

  // token 0x020001AC
  public sealed struct SynchronizeInputs
  {
  }

  // token 0x020001AD
  public sealed struct XREarlyUpdate
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001A7
  public sealed struct Initialization
  {
  }
}

  // token 0x020001AF
  public sealed struct PollPlayerConnection
  {
  }

  // token 0x020001B0
  public sealed struct ProfilerStartFrame
  {
  }

  // token 0x020001B1
  public sealed struct PollHtcsPlayerConnection
  {
  }

  // token 0x020001B2
  public sealed struct GpuTimestamp
  {
  }

  // token 0x020001B3
  public sealed struct AnalyticsCoreStatsUpdate
  {
  }

  // token 0x020001B4
  public sealed struct UnityWebRequestUpdate
  {
  }

  // token 0x020001B5
  public sealed struct UpdateStreamingManager
  {
  }

  // token 0x020001B6
  public sealed struct ExecuteMainThreadJobs
  {
  }

  // token 0x020001B7
  public sealed struct ProcessMouseInWindow
  {
  }

  // token 0x020001B8
  public sealed struct ClearIntermediateRenderers
  {
  }

  // token 0x020001B9
  public sealed struct ClearLines
  {
  }

  // token 0x020001BA
  public sealed struct PresentBeforeUpdate
  {
  }

  // token 0x020001BB
  public sealed struct ResetFrameStatsAfterPresent
  {
  }

  // token 0x020001BC
  public sealed struct UpdateAsyncReadbackManager
  {
  }

  // token 0x020001BD
  public sealed struct UpdateTextureStreamingManager
  {
  }

  // token 0x020001BE
  public sealed struct UpdatePreloading
  {
  }

  // token 0x020001BF
  public sealed struct RendererNotifyInvisible
  {
  }

  // token 0x020001C0
  public sealed struct PlayerCleanupCachedData
  {
  }

  // token 0x020001C1
  public sealed struct UpdateMainGameViewRect
  {
  }

  // token 0x020001C2
  public sealed struct UpdateCanvasRectTransform
  {
  }

  // token 0x020001C3
  public sealed struct UpdateInputManager
  {
  }

  // token 0x020001C4
  public sealed struct ProcessRemoteInput
  {
  }

  // token 0x020001C5
  public sealed struct XRUpdate
  {
  }

  // token 0x020001C6
  public sealed struct ScriptRunDelayedStartupFrame
  {
  }

  // token 0x020001C7
  public sealed struct UpdateKinect
  {
  }

  // token 0x020001C8
  public sealed struct DeliverIosPlatformEvents
  {
  }

  // token 0x020001C9
  public sealed struct DispatchEventQueueEvents
  {
  }

  // token 0x020001CA
  public sealed struct PhysicsResetInterpolatedTransformPosition
  {
  }

  // token 0x020001CB
  public sealed struct SpriteAtlasManagerUpdate
  {
  }

  // token 0x020001CC
  public sealed struct TangoUpdate
  {
  }

  // token 0x020001CD
  public sealed struct ARCoreUpdate
  {
  }

  // token 0x020001CE
  public sealed struct PerformanceAnalyticsUpdate
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001AE
  public sealed struct EarlyUpdate
  {
  }
}

  // token 0x020001D0
  public sealed struct ClearLines
  {
  }

  // token 0x020001D1
  public sealed struct DirectorFixedSampleTime
  {
  }

  // token 0x020001D2
  public sealed struct AudioFixedUpdate
  {
  }

  // token 0x020001D3
  public sealed struct ScriptRunBehaviourFixedUpdate
  {
  }

  // token 0x020001D4
  public sealed struct DirectorFixedUpdate
  {
  }

  // token 0x020001D5
  public sealed struct LegacyFixedAnimationUpdate
  {
  }

  // token 0x020001D6
  public sealed struct XRFixedUpdate
  {
  }

  // token 0x020001D7
  public sealed struct PhysicsFixedUpdate
  {
  }

  // token 0x020001D8
  public sealed struct Physics2DFixedUpdate
  {
  }

  // token 0x020001D9
  private sealed struct PhysicsClothFixedUpdate
  {
  }

  // token 0x020001DA
  public sealed struct DirectorFixedUpdatePostPhysics
  {
  }

  // token 0x020001DB
  public sealed struct ScriptRunDelayedFixedFrameRate
  {
  }

  // token 0x020001DC
  public sealed struct NewInputFixedUpdate
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001CF
  public sealed struct FixedUpdate
  {
  }
}

  // token 0x020001DE
  public sealed struct PhysicsUpdate
  {
  }

  // token 0x020001DF
  public sealed struct Physics2DUpdate
  {
  }

  // token 0x020001E0
  public sealed struct CheckTexFieldInput
  {
  }

  // token 0x020001E1
  public sealed struct IMGUISendQueuedEvents
  {
  }

  // token 0x020001E2
  public sealed struct SendMouseEvents
  {
  }

  // token 0x020001E3
  public sealed struct AIUpdate
  {
  }

  // token 0x020001E4
  public sealed struct WindUpdate
  {
  }

  // token 0x020001E5
  public sealed struct UpdateVideo
  {
  }

  // token 0x020001E6
  public sealed struct NewInputUpdate
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001DD
  public sealed struct PreUpdate
  {
  }
}

  // token 0x020001E8
  public sealed struct ScriptRunBehaviourUpdate
  {
  }

  // token 0x020001E9
  public sealed struct DirectorUpdate
  {
  }

  // token 0x020001EA
  public sealed struct ScriptRunDelayedDynamicFrameRate
  {
  }

  // token 0x020001EB
  public sealed struct ScriptRunDelayedTasks
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001E7
  public sealed struct Update
  {
  }
}

  // token 0x020001ED
  public sealed struct Physics2DLateUpdate
  {
  }

  // token 0x020001EE
  public sealed struct AIUpdatePostScript
  {
  }

  // token 0x020001EF
  public sealed struct DirectorUpdateAnimationBegin
  {
  }

  // token 0x020001F0
  public sealed struct LegacyAnimationUpdate
  {
  }

  // token 0x020001F1
  public sealed struct DirectorUpdateAnimationEnd
  {
  }

  // token 0x020001F2
  public sealed struct DirectorDeferredEvaluate
  {
  }

  // token 0x020001F3
  public sealed struct UIElementsUpdatePanels
  {
  }

  // token 0x020001F4
  public sealed struct UpdateNetworkManager
  {
  }

  // token 0x020001F5
  public sealed struct UpdateMasterServerInterface
  {
  }

  // token 0x020001F6
  public sealed struct UNetUpdate
  {
  }

  // token 0x020001F7
  public sealed struct EndGraphicsJobsAfterScriptUpdate
  {
  }

  // token 0x020001F8
  public sealed struct ParticleSystemBeginUpdateAll
  {
  }

  // token 0x020001F9
  public sealed struct ScriptRunBehaviourLateUpdate
  {
  }

  // token 0x020001FA
  public sealed struct ConstraintManagerUpdate
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001EC
  public sealed struct PreLateUpdate
  {
  }
}

  // token 0x020001FC
  public sealed struct PlayerSendFrameStarted
  {
  }

  // token 0x020001FD
  public sealed struct UpdateRectTransform
  {
  }

  // token 0x020001FE
  public sealed struct UpdateCanvasRectTransform
  {
  }

  // token 0x020001FF
  public sealed struct PlayerUpdateCanvases
  {
  }

  // token 0x02000200
  public sealed struct UpdateAudio
  {
  }

  // token 0x02000201
  public sealed struct UpdateVideo
  {
  }

  // token 0x02000202
  public sealed struct DirectorLateUpdate
  {
  }

  // token 0x02000203
  public sealed struct ScriptRunDelayedDynamicFrameRate
  {
  }

  // token 0x02000204
  public sealed struct VFXUpdate
  {
  }

  // token 0x02000205
  public sealed struct ParticleSystemEndUpdateAll
  {
  }

  // token 0x02000206
  public sealed struct EndGraphicsJobsAfterScriptLateUpdate
  {
  }

  // token 0x02000207
  public sealed struct UpdateSubstance
  {
  }

  // token 0x02000208
  public sealed struct UpdateCustomRenderTextures
  {
  }

  // token 0x02000209
  public sealed struct XRPostLateUpdate
  {
  }

  // token 0x0200020A
  public sealed struct UpdateAllRenderers
  {
  }

  // token 0x0200020B
  public sealed struct UpdateLightProbeProxyVolumes
  {
  }

  // token 0x0200020C
  public sealed struct EnlightenRuntimeUpdate
  {
  }

  // token 0x0200020D
  public sealed struct UpdateAllSkinnedMeshes
  {
  }

  // token 0x0200020E
  public sealed struct ProcessWebSendMessages
  {
  }

  // token 0x0200020F
  public sealed struct SortingGroupsUpdate
  {
  }

  // token 0x02000210
  public sealed struct UpdateVideoTextures
  {
  }

  // token 0x02000211
  public sealed struct DirectorRenderImage
  {
  }

  // token 0x02000212
  public sealed struct PlayerEmitCanvasGeometry
  {
  }

  // token 0x02000213
  public sealed struct FinishFrameRendering
  {
  }

  // token 0x02000214
  public sealed struct BatchModeUpdate
  {
  }

  // token 0x02000215
  public sealed struct PlayerSendFrameComplete
  {
  }

  // token 0x02000216
  public sealed struct UpdateCaptureScreenshot
  {
  }

  // token 0x02000217
  public sealed struct PresentAfterDraw
  {
  }

  // token 0x02000218
  public sealed struct ClearImmediateRenderers
  {
  }

  // token 0x02000219
  public sealed struct XRPostPresent
  {
  }

  // token 0x0200021A
  public sealed struct UpdateResolution
  {
  }

  // token 0x0200021B
  public sealed struct InputEndFrame
  {
  }

  // token 0x0200021C
  public sealed struct GUIClearEvents
  {
  }

  // token 0x0200021D
  public sealed struct ShaderHandleErrors
  {
  }

  // token 0x0200021E
  public sealed struct ResetInputAxis
  {
  }

  // token 0x0200021F
  public sealed struct ThreadedLoadingDebug
  {
  }

  // token 0x02000220
  public sealed struct ProfilerSynchronizeStats
  {
  }

  // token 0x02000221
  public sealed struct MemoryFrameMaintenance
  {
  }

  // token 0x02000222
  public sealed struct ExecuteGameCenterCallbacks
  {
  }

  // token 0x02000223
  public sealed struct XRPreEndFrame
  {
  }

  // token 0x02000224
  public sealed struct ProfilerEndFrame
  {
  }

  // token 0x02000225
  public sealed struct PlayerSendFramePostPresent
  {
  }

  // token 0x02000226
  public sealed struct PhysicsSkinnedClothBeginUpdate
  {
  }

  // token 0x02000227
  public sealed struct PhysicsSkinnedClothFinishUpdate
  {
  }

  // token 0x02000228
  public sealed struct TriggerEndOfFrameCallbacks
  {
  }

namespace UnityEngine.PlayerLoop
{
  // token 0x020001FB
  public sealed struct PostLateUpdate
  {
  }
}

namespace UnityEngine.Networking.PlayerConnection
{
  // token 0x02000229
  public class MessageEventArgs
  {
    // 0x040005E6
    int playerId;
    // 0x040005E7
    byte[] data;
    // 0x06000EC9  slot 65535  RVA 0x02A9F2D0
    public void .ctor();
  }
}

  // token 0x0200022B
  private sealed class <>c__DisplayClass12_0
  {
    // 0x040005ED
    System.Guid messageId;
    // 0x06000EDD  slot 65535  RVA 0x04EBE3FC
    public void .ctor();
    // 0x06000EDE  slot 65535  RVA 0x04EBE404
    internal bool <Register>b__0(MessageTypeSubscribers x);
  }

  // token 0x0200022C
  private sealed class <>c__DisplayClass13_0
  {
    // 0x040005EE
    System.Guid messageId;
    // 0x06000EDF  slot 65535  RVA 0x04EBE4E4
    public void .ctor();
    // 0x06000EE0  slot 65535  RVA 0x04EBE4EC
    internal bool <Unregister>b__0(MessageTypeSubscribers x);
  }

  // token 0x0200022D
  private sealed class <>c__DisplayClass20_0
  {
    // 0x040005EF
    bool msgReceived;
    // 0x06000EE1  slot 65535  RVA 0x04EBE59C
    public void .ctor();
    // 0x06000EE2  slot 65535  RVA 0x04EBE5A4
    internal void <BlockUntilRecvMsg>b__0(UnityEngine.Networking.PlayerConnection.MessageEventArgs args);
  }

namespace UnityEngine.Networking.PlayerConnection
{
  // token 0x0200022A
  public class PlayerConnection : UnityEngine.ScriptableObject
  {
    // 0x040005E8
    UnityEngine.IPlayerEditorConnectionNative connectionNative;
    // 0x040005E9
    UnityEngine.Networking.PlayerConnection.PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents;
    // 0x040005EA
    System.Collections.Generic.List<int> m_connectedPlayers;
    // 0x040005EB
    bool m_IsInitilized;
    // 0x040005EC
    UnityEngine.Networking.PlayerConnection.PlayerConnection s_Instance;
    // 0x06000ECA  slot 65535  RVA 0x02AA6F10
    public static UnityEngine.Networking.PlayerConnection.PlayerConnection get_instance();
    // 0x06000ECB  slot 65535  RVA 0x02AA7068
    public bool get_isConnected();
    // 0x06000ECC  slot 65535  RVA 0x02AA6FB0
    private static UnityEngine.Networking.PlayerConnection.PlayerConnection CreateInstance();
    // 0x06000ECD  slot 65535  RVA 0x02AA7194
    public void OnEnable();
    // 0x06000ECE  slot 65535  RVA 0x02AA7118
    private UnityEngine.IPlayerEditorConnectionNative GetConnectionNativeApi();
    // 0x06000ECF  slot 4  RVA 0x02AA7268
    public virtual sealed void Register(System.Guid messageId, UnityEngine.Events.UnityAction<UnityEngine.Networking.PlayerConnection.MessageEventArgs> callback);
    // 0x06000ED0  slot 5  RVA 0x02AA767C
    public virtual sealed void Unregister(System.Guid messageId, UnityEngine.Events.UnityAction<UnityEngine.Networking.PlayerConnection.MessageEventArgs> callback);
    // 0x06000ED1  slot 6  RVA 0x02AA79C0
    public virtual sealed void RegisterConnection(UnityEngine.Events.UnityAction<int> callback);
    // 0x06000ED2  slot 7  RVA 0x02AA7B3C
    public virtual sealed void RegisterDisconnection(UnityEngine.Events.UnityAction<int> callback);
    // 0x06000ED3  slot 8  RVA 0x02AA7BA8
    public virtual sealed void UnregisterConnection(UnityEngine.Events.UnityAction<int> callback);
    // 0x06000ED4  slot 9  RVA 0x02AA7C14
    public virtual sealed void UnregisterDisconnection(UnityEngine.Events.UnityAction<int> callback);
    // 0x06000ED5  slot 10  RVA 0x02AA7C80
    public virtual sealed void Send(System.Guid messageId, byte[] data);
    // 0x06000ED6  slot 11  RVA 0x02AA7DFC
    public virtual sealed bool TrySend(System.Guid messageId, byte[] data);
    // 0x06000ED7  slot 65535  RVA 0x02AA7F78
    public bool BlockUntilRecvMsg(System.Guid messageId, int timeout);
    // 0x06000ED8  slot 12  RVA 0x02AA81B4
    public virtual sealed void DisconnectAll();
    // 0x06000ED9  slot 65535  RVA 0x02AA8264
    private static void MessageCallbackInternal(System.IntPtr data, ulong size, ulong guid, string messageId);
    // 0x06000EDA  slot 65535  RVA 0x02AA8814
    private static void ConnectedCallbackInternal(int playerId);
    // 0x06000EDB  slot 65535  RVA 0x02AA88AC
    private static void DisconnectedCallback(int playerId);
    // 0x06000EDC  slot 65535  RVA 0x02AA8944
    public void .ctor();
    // 0x170002F8
    public T instance { get; set; }
    // 0x170002F9
    public T isConnected { get; set; }
  }
}

  // token 0x0200022F
  public class MessageEvent : UnityEngine.Events.UnityEvent<UnityEngine.Networking.PlayerConnection.MessageEventArgs>
  {
    // 0x06000EE7  slot 65535  RVA 0x04EBE824
    public void .ctor();
  }

  // token 0x02000230
  public class ConnectionChangeEvent : UnityEngine.Events.UnityEvent<int>
  {
    // 0x06000EE8  slot 65535  RVA 0x04EBE7D8
    public void .ctor();
  }

  // token 0x02000231
  public class MessageTypeSubscribers
  {
    // 0x040005F3
    string m_messageTypeId;
    // 0x040005F4
    int subscriberCount;
    // 0x040005F5
    MessageEvent messageCallback;
    // 0x06000EE9  slot 65535  RVA 0x04EBE4B4
    public System.Guid get_MessageTypeId();
    // 0x06000EEA  slot 65535  RVA 0x04EBE870
    public void set_MessageTypeId(System.Guid value);
    // 0x06000EEB  slot 65535  RVA 0x04EBE8A8
    public void .ctor();
    // 0x170002FA
    public T MessageTypeId { get; set; }
  }

  // token 0x02000232
  private sealed class <>c__DisplayClass6_0
  {
    // 0x040005F6
    System.Guid messageId;
    // 0x06000EEC  slot 65535  RVA 0x04EBE5B0
    public void .ctor();
    // 0x06000EED  slot 65535  RVA 0x04EBE5B8
    internal bool <InvokeMessageIdSubscribers>b__0(MessageTypeSubscribers x);
  }

  // token 0x02000233
  private sealed class <>c__DisplayClass7_0
  {
    // 0x040005F7
    System.Guid messageId;
    // 0x06000EEE  slot 65535  RVA 0x04EBE668
    public void .ctor();
    // 0x06000EEF  slot 65535  RVA 0x04EBE670
    internal bool <AddAndCreate>b__0(MessageTypeSubscribers x);
  }

  // token 0x02000234
  private sealed class <>c__DisplayClass8_0
  {
    // 0x040005F8
    System.Guid messageId;
    // 0x06000EF0  slot 65535  RVA 0x04EBE720
    public void .ctor();
    // 0x06000EF1  slot 65535  RVA 0x04EBE728
    internal bool <UnregisterManagedCallback>b__0(MessageTypeSubscribers x);
  }

namespace UnityEngine.Networking.PlayerConnection
{
  // token 0x0200022E
  internal class PlayerEditorConnectionEvents
  {
    // 0x040005F0
    System.Collections.Generic.List<MessageTypeSubscribers> messageTypeSubscribers;
    // 0x040005F1
    ConnectionChangeEvent connectionEvent;
    // 0x040005F2
    ConnectionChangeEvent disconnectionEvent;
    // 0x06000EE3  slot 65535  RVA 0x02AA8390
    public void InvokeMessageIdSubscribers(System.Guid messageId, byte[] data, int playerId);
    // 0x06000EE4  slot 65535  RVA 0x02AA74DC
    public UnityEngine.Events.UnityEvent<UnityEngine.Networking.PlayerConnection.MessageEventArgs> AddAndCreate(System.Guid messageId);
    // 0x06000EE5  slot 65535  RVA 0x02AA7840
    public void UnregisterManagedCallback(System.Guid messageId, UnityEngine.Events.UnityAction<UnityEngine.Networking.PlayerConnection.MessageEventArgs> callback);
    // 0x06000EE6  slot 65535  RVA 0x02AA89E4
    public void .ctor();
  }
}

namespace UnityEngine.Internal
{
  // token 0x02000235
  public class DefaultValueAttribute : System.Attribute
  {
    // 0x040005F9
    object DefaultValue;
    // 0x06000EF2  slot 65535  RVA 0x032530E0
    public void .ctor(string value);
    // 0x06000EF3  slot 65535  RVA 0x0325310C
    public object get_Value();
    // 0x06000EF4  slot 0  RVA 0x03253114
    public virtual bool Equals(object obj);
    // 0x06000EF5  slot 2  RVA 0x032531DC
    public virtual int GetHashCode();
    // 0x170002FB
    public T Value { get; set; }
  }
}

namespace UnityEngine.Internal
{
  // token 0x02000236
  public class ExcludeFromDocsAttribute : System.Attribute
  {
    // 0x06000EF6  slot 65535  RVA 0x03A97CF8
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000237
  public sealed struct AsyncGPUReadbackRequest
  {
    // 0x040005FA
    System.IntPtr m_Ptr;
    // 0x040005FB
    int m_Version;
    // 0x06000EF7  slot 65535  no body
    public Unity.Collections.NativeArray<T> GetData(int layer);
    // 0x06000EF8  slot 65535  RVA 0x0323ACA4
    public bool get_done();
    // 0x06000EF9  slot 65535  RVA 0x0323AD24
    public bool get_hasError();
    // 0x06000EFA  slot 65535  RVA 0x0323ADA4
    public int get_layerCount();
    // 0x06000EFB  slot 65535  RVA 0x0323AE24
    public int get_layerDataSize();
    // 0x06000EFC  slot 65535  RVA 0x0323ACE4
    private bool IsDone();
    // 0x06000EFD  slot 65535  RVA 0x0323AD64
    private bool HasError();
    // 0x06000EFE  slot 65535  RVA 0x0323ADE4
    private int GetLayerCount();
    // 0x06000EFF  slot 65535  RVA 0x0323AE64
    private int GetLayerDataSize();
    // 0x06000F00  slot 65535  RVA 0x0323AFA4
    private System.IntPtr GetDataRaw(int layer);
    // 0x06000F01  slot 65535  RVA 0x0323AEA4
    private static bool IsDone_Injected(UnityEngine.Rendering.AsyncGPUReadbackRequest _unity_self);
    // 0x06000F02  slot 65535  RVA 0x0323AEE4
    private static bool HasError_Injected(UnityEngine.Rendering.AsyncGPUReadbackRequest _unity_self);
    // 0x06000F03  slot 65535  RVA 0x0323AF24
    private static int GetLayerCount_Injected(UnityEngine.Rendering.AsyncGPUReadbackRequest _unity_self);
    // 0x06000F04  slot 65535  RVA 0x0323AF64
    private static int GetLayerDataSize_Injected(UnityEngine.Rendering.AsyncGPUReadbackRequest _unity_self);
    // 0x06000F05  slot 65535  RVA 0x0323AFF4
    private static System.IntPtr GetDataRaw_Injected(UnityEngine.Rendering.AsyncGPUReadbackRequest _unity_self, int layer);
    // 0x170002FC
    public T done { get; set; }
    // 0x170002FD
    public T hasError { get; set; }
    // 0x170002FE
    public T layerCount { get; set; }
    // 0x170002FF
    public T layerDataSize { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000238
  internal sealed struct AsyncRequestNativeArrayData
  {
    // 0x040005FC
    void* nativeArrayBuffer;
    // 0x040005FD
    long lengthInBytes;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000239
  public sealed enum SynchronisationStage
  {
    // 0x040005FE
    int value__;
    // 0x040005FF
    UnityEngine.Rendering.SynchronisationStage VertexProcessing;
    // 0x04000600
    UnityEngine.Rendering.SynchronisationStage PixelProcessing;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200023A
  public sealed enum IndexFormat
  {
    // 0x04000601
    int value__;
    // 0x04000602
    UnityEngine.Rendering.IndexFormat UInt16;
    // 0x04000603
    UnityEngine.Rendering.IndexFormat UInt32;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200023B
  public sealed enum MeshUpdateFlags
  {
    // 0x04000604
    int value__;
    // 0x04000605
    UnityEngine.Rendering.MeshUpdateFlags Default;
    // 0x04000606
    UnityEngine.Rendering.MeshUpdateFlags DontValidateIndices;
    // 0x04000607
    UnityEngine.Rendering.MeshUpdateFlags DontResetBoneBounds;
    // 0x04000608
    UnityEngine.Rendering.MeshUpdateFlags DontNotifyMeshUsers;
    // 0x04000609
    UnityEngine.Rendering.MeshUpdateFlags DontRecalculateBounds;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200023C
  public sealed enum VertexAttributeFormat
  {
    // 0x0400060A
    int value__;
    // 0x0400060B
    UnityEngine.Rendering.VertexAttributeFormat Float32;
    // 0x0400060C
    UnityEngine.Rendering.VertexAttributeFormat Float16;
    // 0x0400060D
    UnityEngine.Rendering.VertexAttributeFormat UNorm8;
    // 0x0400060E
    UnityEngine.Rendering.VertexAttributeFormat SNorm8;
    // 0x0400060F
    UnityEngine.Rendering.VertexAttributeFormat UNorm16;
    // 0x04000610
    UnityEngine.Rendering.VertexAttributeFormat SNorm16;
    // 0x04000611
    UnityEngine.Rendering.VertexAttributeFormat UInt8;
    // 0x04000612
    UnityEngine.Rendering.VertexAttributeFormat SInt8;
    // 0x04000613
    UnityEngine.Rendering.VertexAttributeFormat UInt16;
    // 0x04000614
    UnityEngine.Rendering.VertexAttributeFormat SInt16;
    // 0x04000615
    UnityEngine.Rendering.VertexAttributeFormat UInt32;
    // 0x04000616
    UnityEngine.Rendering.VertexAttributeFormat SInt32;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200023D
  public sealed enum VertexAttribute
  {
    // 0x04000617
    int value__;
    // 0x04000618
    UnityEngine.Rendering.VertexAttribute Position;
    // 0x04000619
    UnityEngine.Rendering.VertexAttribute Normal;
    // 0x0400061A
    UnityEngine.Rendering.VertexAttribute Tangent;
    // 0x0400061B
    UnityEngine.Rendering.VertexAttribute Color;
    // 0x0400061C
    UnityEngine.Rendering.VertexAttribute TexCoord0;
    // 0x0400061D
    UnityEngine.Rendering.VertexAttribute TexCoord1;
    // 0x0400061E
    UnityEngine.Rendering.VertexAttribute TexCoord2;
    // 0x0400061F
    UnityEngine.Rendering.VertexAttribute TexCoord3;
    // 0x04000620
    UnityEngine.Rendering.VertexAttribute TexCoord4;
    // 0x04000621
    UnityEngine.Rendering.VertexAttribute TexCoord5;
    // 0x04000622
    UnityEngine.Rendering.VertexAttribute TexCoord6;
    // 0x04000623
    UnityEngine.Rendering.VertexAttribute TexCoord7;
    // 0x04000624
    UnityEngine.Rendering.VertexAttribute BlendWeight;
    // 0x04000625
    UnityEngine.Rendering.VertexAttribute BlendIndices;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200023E
  public sealed enum OpaqueSortMode
  {
    // 0x04000626
    int value__;
    // 0x04000627
    UnityEngine.Rendering.OpaqueSortMode Default;
    // 0x04000628
    UnityEngine.Rendering.OpaqueSortMode FrontToBack;
    // 0x04000629
    UnityEngine.Rendering.OpaqueSortMode NoDistanceSort;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200023F
  public sealed enum RenderBufferLoadAction
  {
    // 0x0400062A
    int value__;
    // 0x0400062B
    UnityEngine.Rendering.RenderBufferLoadAction Load;
    // 0x0400062C
    UnityEngine.Rendering.RenderBufferLoadAction Clear;
    // 0x0400062D
    UnityEngine.Rendering.RenderBufferLoadAction DontCare;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000240
  public sealed enum RenderBufferStoreAction
  {
    // 0x0400062E
    int value__;
    // 0x0400062F
    UnityEngine.Rendering.RenderBufferStoreAction Store;
    // 0x04000630
    UnityEngine.Rendering.RenderBufferStoreAction Resolve;
    // 0x04000631
    UnityEngine.Rendering.RenderBufferStoreAction StoreAndResolve;
    // 0x04000632
    UnityEngine.Rendering.RenderBufferStoreAction DontCare;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000241
  public sealed enum FastMemoryFlags
  {
    // 0x04000633
    int value__;
    // 0x04000634
    UnityEngine.Rendering.FastMemoryFlags None;
    // 0x04000635
    UnityEngine.Rendering.FastMemoryFlags SpillTop;
    // 0x04000636
    UnityEngine.Rendering.FastMemoryFlags SpillBottom;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000242
  public sealed enum BlendMode
  {
    // 0x04000637
    int value__;
    // 0x04000638
    UnityEngine.Rendering.BlendMode Zero;
    // 0x04000639
    UnityEngine.Rendering.BlendMode One;
    // 0x0400063A
    UnityEngine.Rendering.BlendMode DstColor;
    // 0x0400063B
    UnityEngine.Rendering.BlendMode SrcColor;
    // 0x0400063C
    UnityEngine.Rendering.BlendMode OneMinusDstColor;
    // 0x0400063D
    UnityEngine.Rendering.BlendMode SrcAlpha;
    // 0x0400063E
    UnityEngine.Rendering.BlendMode OneMinusSrcColor;
    // 0x0400063F
    UnityEngine.Rendering.BlendMode DstAlpha;
    // 0x04000640
    UnityEngine.Rendering.BlendMode OneMinusDstAlpha;
    // 0x04000641
    UnityEngine.Rendering.BlendMode SrcAlphaSaturate;
    // 0x04000642
    UnityEngine.Rendering.BlendMode OneMinusSrcAlpha;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000243
  public sealed enum BlendOp
  {
    // 0x04000643
    int value__;
    // 0x04000644
    UnityEngine.Rendering.BlendOp Add;
    // 0x04000645
    UnityEngine.Rendering.BlendOp Subtract;
    // 0x04000646
    UnityEngine.Rendering.BlendOp ReverseSubtract;
    // 0x04000647
    UnityEngine.Rendering.BlendOp Min;
    // 0x04000648
    UnityEngine.Rendering.BlendOp Max;
    // 0x04000649
    UnityEngine.Rendering.BlendOp LogicalClear;
    // 0x0400064A
    UnityEngine.Rendering.BlendOp LogicalSet;
    // 0x0400064B
    UnityEngine.Rendering.BlendOp LogicalCopy;
    // 0x0400064C
    UnityEngine.Rendering.BlendOp LogicalCopyInverted;
    // 0x0400064D
    UnityEngine.Rendering.BlendOp LogicalNoop;
    // 0x0400064E
    UnityEngine.Rendering.BlendOp LogicalInvert;
    // 0x0400064F
    UnityEngine.Rendering.BlendOp LogicalAnd;
    // 0x04000650
    UnityEngine.Rendering.BlendOp LogicalNand;
    // 0x04000651
    UnityEngine.Rendering.BlendOp LogicalOr;
    // 0x04000652
    UnityEngine.Rendering.BlendOp LogicalNor;
    // 0x04000653
    UnityEngine.Rendering.BlendOp LogicalXor;
    // 0x04000654
    UnityEngine.Rendering.BlendOp LogicalEquivalence;
    // 0x04000655
    UnityEngine.Rendering.BlendOp LogicalAndReverse;
    // 0x04000656
    UnityEngine.Rendering.BlendOp LogicalAndInverted;
    // 0x04000657
    UnityEngine.Rendering.BlendOp LogicalOrReverse;
    // 0x04000658
    UnityEngine.Rendering.BlendOp LogicalOrInverted;
    // 0x04000659
    UnityEngine.Rendering.BlendOp Multiply;
    // 0x0400065A
    UnityEngine.Rendering.BlendOp Screen;
    // 0x0400065B
    UnityEngine.Rendering.BlendOp Overlay;
    // 0x0400065C
    UnityEngine.Rendering.BlendOp Darken;
    // 0x0400065D
    UnityEngine.Rendering.BlendOp Lighten;
    // 0x0400065E
    UnityEngine.Rendering.BlendOp ColorDodge;
    // 0x0400065F
    UnityEngine.Rendering.BlendOp ColorBurn;
    // 0x04000660
    UnityEngine.Rendering.BlendOp HardLight;
    // 0x04000661
    UnityEngine.Rendering.BlendOp SoftLight;
    // 0x04000662
    UnityEngine.Rendering.BlendOp Difference;
    // 0x04000663
    UnityEngine.Rendering.BlendOp Exclusion;
    // 0x04000664
    UnityEngine.Rendering.BlendOp HSLHue;
    // 0x04000665
    UnityEngine.Rendering.BlendOp HSLSaturation;
    // 0x04000666
    UnityEngine.Rendering.BlendOp HSLColor;
    // 0x04000667
    UnityEngine.Rendering.BlendOp HSLLuminosity;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000244
  public sealed enum CompareFunction
  {
    // 0x04000668
    int value__;
    // 0x04000669
    UnityEngine.Rendering.CompareFunction Disabled;
    // 0x0400066A
    UnityEngine.Rendering.CompareFunction Never;
    // 0x0400066B
    UnityEngine.Rendering.CompareFunction Less;
    // 0x0400066C
    UnityEngine.Rendering.CompareFunction Equal;
    // 0x0400066D
    UnityEngine.Rendering.CompareFunction LessEqual;
    // 0x0400066E
    UnityEngine.Rendering.CompareFunction Greater;
    // 0x0400066F
    UnityEngine.Rendering.CompareFunction NotEqual;
    // 0x04000670
    UnityEngine.Rendering.CompareFunction GreaterEqual;
    // 0x04000671
    UnityEngine.Rendering.CompareFunction Always;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000245
  public sealed enum CullMode
  {
    // 0x04000672
    int value__;
    // 0x04000673
    UnityEngine.Rendering.CullMode Off;
    // 0x04000674
    UnityEngine.Rendering.CullMode Front;
    // 0x04000675
    UnityEngine.Rendering.CullMode Back;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000246
  public sealed enum ColorWriteMask
  {
    // 0x04000676
    int value__;
    // 0x04000677
    UnityEngine.Rendering.ColorWriteMask Alpha;
    // 0x04000678
    UnityEngine.Rendering.ColorWriteMask Blue;
    // 0x04000679
    UnityEngine.Rendering.ColorWriteMask Green;
    // 0x0400067A
    UnityEngine.Rendering.ColorWriteMask Red;
    // 0x0400067B
    UnityEngine.Rendering.ColorWriteMask All;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000247
  public sealed enum StencilOp
  {
    // 0x0400067C
    int value__;
    // 0x0400067D
    UnityEngine.Rendering.StencilOp Keep;
    // 0x0400067E
    UnityEngine.Rendering.StencilOp Zero;
    // 0x0400067F
    UnityEngine.Rendering.StencilOp Replace;
    // 0x04000680
    UnityEngine.Rendering.StencilOp IncrementSaturate;
    // 0x04000681
    UnityEngine.Rendering.StencilOp DecrementSaturate;
    // 0x04000682
    UnityEngine.Rendering.StencilOp Invert;
    // 0x04000683
    UnityEngine.Rendering.StencilOp IncrementWrap;
    // 0x04000684
    UnityEngine.Rendering.StencilOp DecrementWrap;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000248
  public sealed enum AmbientMode
  {
    // 0x04000685
    int value__;
    // 0x04000686
    UnityEngine.Rendering.AmbientMode Skybox;
    // 0x04000687
    UnityEngine.Rendering.AmbientMode Trilight;
    // 0x04000688
    UnityEngine.Rendering.AmbientMode Flat;
    // 0x04000689
    UnityEngine.Rendering.AmbientMode Custom;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000249
  public sealed enum CameraEvent
  {
    // 0x0400068A
    int value__;
    // 0x0400068B
    UnityEngine.Rendering.CameraEvent BeforeDepthTexture;
    // 0x0400068C
    UnityEngine.Rendering.CameraEvent AfterDepthTexture;
    // 0x0400068D
    UnityEngine.Rendering.CameraEvent BeforeDepthNormalsTexture;
    // 0x0400068E
    UnityEngine.Rendering.CameraEvent AfterDepthNormalsTexture;
    // 0x0400068F
    UnityEngine.Rendering.CameraEvent BeforeGBuffer;
    // 0x04000690
    UnityEngine.Rendering.CameraEvent AfterGBuffer;
    // 0x04000691
    UnityEngine.Rendering.CameraEvent BeforeLighting;
    // 0x04000692
    UnityEngine.Rendering.CameraEvent AfterLighting;
    // 0x04000693
    UnityEngine.Rendering.CameraEvent BeforeFinalPass;
    // 0x04000694
    UnityEngine.Rendering.CameraEvent AfterFinalPass;
    // 0x04000695
    UnityEngine.Rendering.CameraEvent BeforeForwardOpaque;
    // 0x04000696
    UnityEngine.Rendering.CameraEvent AfterForwardOpaque;
    // 0x04000697
    UnityEngine.Rendering.CameraEvent BeforeImageEffectsOpaque;
    // 0x04000698
    UnityEngine.Rendering.CameraEvent AfterImageEffectsOpaque;
    // 0x04000699
    UnityEngine.Rendering.CameraEvent BeforeSkybox;
    // 0x0400069A
    UnityEngine.Rendering.CameraEvent AfterSkybox;
    // 0x0400069B
    UnityEngine.Rendering.CameraEvent BeforeForwardAlpha;
    // 0x0400069C
    UnityEngine.Rendering.CameraEvent AfterForwardAlpha;
    // 0x0400069D
    UnityEngine.Rendering.CameraEvent BeforeImageEffects;
    // 0x0400069E
    UnityEngine.Rendering.CameraEvent AfterImageEffects;
    // 0x0400069F
    UnityEngine.Rendering.CameraEvent AfterEverything;
    // 0x040006A0
    UnityEngine.Rendering.CameraEvent BeforeReflections;
    // 0x040006A1
    UnityEngine.Rendering.CameraEvent AfterReflections;
    // 0x040006A2
    UnityEngine.Rendering.CameraEvent BeforeHaloAndLensFlares;
    // 0x040006A3
    UnityEngine.Rendering.CameraEvent AfterHaloAndLensFlares;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200024A
  internal sealed interface CameraEventUtils
  {
    // 0x06000F06  slot 65535  RVA 0x032436C4
    public static bool IsValid(UnityEngine.Rendering.CameraEvent value);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200024B
  public sealed enum LightEvent
  {
    // 0x040006A4
    int value__;
    // 0x040006A5
    UnityEngine.Rendering.LightEvent BeforeShadowMap;
    // 0x040006A6
    UnityEngine.Rendering.LightEvent AfterShadowMap;
    // 0x040006A7
    UnityEngine.Rendering.LightEvent BeforeScreenspaceMask;
    // 0x040006A8
    UnityEngine.Rendering.LightEvent AfterScreenspaceMask;
    // 0x040006A9
    UnityEngine.Rendering.LightEvent BeforeShadowMapPass;
    // 0x040006AA
    UnityEngine.Rendering.LightEvent AfterShadowMapPass;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200024C
  public sealed enum ShadowMapPass
  {
    // 0x040006AB
    int value__;
    // 0x040006AC
    UnityEngine.Rendering.ShadowMapPass PointlightPositiveX;
    // 0x040006AD
    UnityEngine.Rendering.ShadowMapPass PointlightNegativeX;
    // 0x040006AE
    UnityEngine.Rendering.ShadowMapPass PointlightPositiveY;
    // 0x040006AF
    UnityEngine.Rendering.ShadowMapPass PointlightNegativeY;
    // 0x040006B0
    UnityEngine.Rendering.ShadowMapPass PointlightPositiveZ;
    // 0x040006B1
    UnityEngine.Rendering.ShadowMapPass PointlightNegativeZ;
    // 0x040006B2
    UnityEngine.Rendering.ShadowMapPass DirectionalCascade0;
    // 0x040006B3
    UnityEngine.Rendering.ShadowMapPass DirectionalCascade1;
    // 0x040006B4
    UnityEngine.Rendering.ShadowMapPass DirectionalCascade2;
    // 0x040006B5
    UnityEngine.Rendering.ShadowMapPass DirectionalCascade3;
    // 0x040006B6
    UnityEngine.Rendering.ShadowMapPass Spotlight;
    // 0x040006B7
    UnityEngine.Rendering.ShadowMapPass Pointlight;
    // 0x040006B8
    UnityEngine.Rendering.ShadowMapPass Directional;
    // 0x040006B9
    UnityEngine.Rendering.ShadowMapPass All;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200024D
  public sealed enum BuiltinRenderTextureType
  {
    // 0x040006BA
    int value__;
    // 0x040006BB
    UnityEngine.Rendering.BuiltinRenderTextureType PropertyName;
    // 0x040006BC
    UnityEngine.Rendering.BuiltinRenderTextureType BufferPtr;
    // 0x040006BD
    UnityEngine.Rendering.BuiltinRenderTextureType RenderTexture;
    // 0x040006BE
    UnityEngine.Rendering.BuiltinRenderTextureType BindableTexture;
    // 0x040006BF
    UnityEngine.Rendering.BuiltinRenderTextureType None;
    // 0x040006C0
    UnityEngine.Rendering.BuiltinRenderTextureType CurrentActive;
    // 0x040006C1
    UnityEngine.Rendering.BuiltinRenderTextureType CameraTarget;
    // 0x040006C2
    UnityEngine.Rendering.BuiltinRenderTextureType Depth;
    // 0x040006C3
    UnityEngine.Rendering.BuiltinRenderTextureType DepthNormals;
    // 0x040006C4
    UnityEngine.Rendering.BuiltinRenderTextureType ResolvedDepth;
    // 0x040006C5
    UnityEngine.Rendering.BuiltinRenderTextureType PrepassNormalsSpec;
    // 0x040006C6
    UnityEngine.Rendering.BuiltinRenderTextureType PrepassLight;
    // 0x040006C7
    UnityEngine.Rendering.BuiltinRenderTextureType PrepassLightSpec;
    // 0x040006C8
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer0;
    // 0x040006C9
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer1;
    // 0x040006CA
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer2;
    // 0x040006CB
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer3;
    // 0x040006CC
    UnityEngine.Rendering.BuiltinRenderTextureType Reflections;
    // 0x040006CD
    UnityEngine.Rendering.BuiltinRenderTextureType MotionVectors;
    // 0x040006CE
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer4;
    // 0x040006CF
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer5;
    // 0x040006D0
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer6;
    // 0x040006D1
    UnityEngine.Rendering.BuiltinRenderTextureType GBuffer7;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200024E
  public sealed enum PassType
  {
    // 0x040006D2
    int value__;
    // 0x040006D3
    UnityEngine.Rendering.PassType Normal;
    // 0x040006D4
    UnityEngine.Rendering.PassType Vertex;
    // 0x040006D5
    UnityEngine.Rendering.PassType VertexLM;
    // 0x040006D6
    UnityEngine.Rendering.PassType VertexLMRGBM;
    // 0x040006D7
    UnityEngine.Rendering.PassType ForwardBase;
    // 0x040006D8
    UnityEngine.Rendering.PassType ForwardAdd;
    // 0x040006D9
    UnityEngine.Rendering.PassType LightPrePassBase;
    // 0x040006DA
    UnityEngine.Rendering.PassType LightPrePassFinal;
    // 0x040006DB
    UnityEngine.Rendering.PassType ShadowCaster;
    // 0x040006DC
    UnityEngine.Rendering.PassType Deferred;
    // 0x040006DD
    UnityEngine.Rendering.PassType Meta;
    // 0x040006DE
    UnityEngine.Rendering.PassType MotionVectors;
    // 0x040006DF
    UnityEngine.Rendering.PassType ScriptableRenderPipeline;
    // 0x040006E0
    UnityEngine.Rendering.PassType ScriptableRenderPipelineDefaultUnlit;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200024F
  public sealed enum ShadowCastingMode
  {
    // 0x040006E1
    int value__;
    // 0x040006E2
    UnityEngine.Rendering.ShadowCastingMode Off;
    // 0x040006E3
    UnityEngine.Rendering.ShadowCastingMode On;
    // 0x040006E4
    UnityEngine.Rendering.ShadowCastingMode TwoSided;
    // 0x040006E5
    UnityEngine.Rendering.ShadowCastingMode ShadowsOnly;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000250
  public sealed enum LightShadowResolution
  {
    // 0x040006E6
    int value__;
    // 0x040006E7
    UnityEngine.Rendering.LightShadowResolution FromQualitySettings;
    // 0x040006E8
    UnityEngine.Rendering.LightShadowResolution Low;
    // 0x040006E9
    UnityEngine.Rendering.LightShadowResolution Medium;
    // 0x040006EA
    UnityEngine.Rendering.LightShadowResolution High;
    // 0x040006EB
    UnityEngine.Rendering.LightShadowResolution VeryHigh;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000251
  public sealed enum GraphicsDeviceType
  {
    // 0x040006EC
    int value__;
    // 0x040006ED
    UnityEngine.Rendering.GraphicsDeviceType OpenGL2;
    // 0x040006EE
    UnityEngine.Rendering.GraphicsDeviceType Direct3D9;
    // 0x040006EF
    UnityEngine.Rendering.GraphicsDeviceType Direct3D11;
    // 0x040006F0
    UnityEngine.Rendering.GraphicsDeviceType PlayStation3;
    // 0x040006F1
    UnityEngine.Rendering.GraphicsDeviceType Null;
    // 0x040006F2
    UnityEngine.Rendering.GraphicsDeviceType Xbox360;
    // 0x040006F3
    UnityEngine.Rendering.GraphicsDeviceType OpenGLES2;
    // 0x040006F4
    UnityEngine.Rendering.GraphicsDeviceType OpenGLES3;
    // 0x040006F5
    UnityEngine.Rendering.GraphicsDeviceType PlayStationVita;
    // 0x040006F6
    UnityEngine.Rendering.GraphicsDeviceType PlayStation4;
    // 0x040006F7
    UnityEngine.Rendering.GraphicsDeviceType XboxOne;
    // 0x040006F8
    UnityEngine.Rendering.GraphicsDeviceType PlayStationMobile;
    // 0x040006F9
    UnityEngine.Rendering.GraphicsDeviceType Metal;
    // 0x040006FA
    UnityEngine.Rendering.GraphicsDeviceType OpenGLCore;
    // 0x040006FB
    UnityEngine.Rendering.GraphicsDeviceType Direct3D12;
    // 0x040006FC
    UnityEngine.Rendering.GraphicsDeviceType N3DS;
    // 0x040006FD
    UnityEngine.Rendering.GraphicsDeviceType Vulkan;
    // 0x040006FE
    UnityEngine.Rendering.GraphicsDeviceType Switch;
    // 0x040006FF
    UnityEngine.Rendering.GraphicsDeviceType XboxOneD3D12;
    // 0x04000700
    UnityEngine.Rendering.GraphicsDeviceType GameCoreXboxOne;
    // 0x04000701
    UnityEngine.Rendering.GraphicsDeviceType GameCoreScarlett;
    // 0x04000702
    UnityEngine.Rendering.GraphicsDeviceType GameCoreXboxSeries;
    // 0x04000703
    UnityEngine.Rendering.GraphicsDeviceType PlayStation5;
    // 0x04000704
    UnityEngine.Rendering.GraphicsDeviceType PlayStation5NGGC;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000252
  public sealed enum GraphicsTier
  {
    // 0x04000705
    int value__;
    // 0x04000706
    UnityEngine.Rendering.GraphicsTier Tier1;
    // 0x04000707
    UnityEngine.Rendering.GraphicsTier Tier2;
    // 0x04000708
    UnityEngine.Rendering.GraphicsTier Tier3;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000253
  public sealed struct RenderTargetIdentifier
  {
    // 0x04000709
    int AllDepthSlices;
    // 0x0400070A
    UnityEngine.Rendering.BuiltinRenderTextureType m_Type;
    // 0x0400070B
    int m_NameID;
    // 0x0400070C
    int m_InstanceID;
    // 0x0400070D
    System.IntPtr m_BufferPointer;
    // 0x0400070E
    int m_MipLevel;
    // 0x0400070F
    UnityEngine.CubemapFace m_CubeFace;
    // 0x04000710
    int m_DepthSlice;
    // 0x06000F07  slot 65535  RVA 0x02AB263C
    public void .ctor(UnityEngine.Rendering.BuiltinRenderTextureType type);
    // 0x06000F08  slot 65535  RVA 0x02AB26A0
    public void .ctor(int nameID);
    // 0x06000F09  slot 65535  RVA 0x02AB2704
    public void .ctor(int nameID, int mipLevel, UnityEngine.CubemapFace cubeFace, int depthSlice);
    // 0x06000F0A  slot 65535  RVA 0x02AB2778
    public void .ctor(UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier, int mipLevel, UnityEngine.CubemapFace cubeFace, int depthSlice);
    // 0x06000F0B  slot 65535  RVA 0x02AB27A4
    public void .ctor(UnityEngine.Texture tex);
    // 0x06000F0C  slot 65535  RVA 0x02AB28D8
    public static UnityEngine.Rendering.RenderTargetIdentifier op_Implicit(UnityEngine.Rendering.BuiltinRenderTextureType type);
    // 0x06000F0D  slot 65535  RVA 0x02AB2940
    public static UnityEngine.Rendering.RenderTargetIdentifier op_Implicit(int nameID);
    // 0x06000F0E  slot 65535  RVA 0x02AB29A0
    public static UnityEngine.Rendering.RenderTargetIdentifier op_Implicit(UnityEngine.Texture tex);
    // 0x06000F0F  slot 3  RVA 0x02AB2A08
    public virtual string ToString();
    // 0x06000F10  slot 2  RVA 0x02AB2CBC
    public virtual int GetHashCode();
    // 0x06000F11  slot 4  RVA 0x02AB2D14
    public virtual sealed bool Equals(UnityEngine.Rendering.RenderTargetIdentifier rhs);
    // 0x06000F12  slot 0  RVA 0x02AB2DB0
    public virtual bool Equals(object obj);
    // 0x06000F13  slot 65535  RVA 0x02AB2E4C
    public static bool op_Equality(UnityEngine.Rendering.RenderTargetIdentifier lhs, UnityEngine.Rendering.RenderTargetIdentifier rhs);
    // 0x06000F14  slot 65535  RVA 0x02AB2E80
    public static bool op_Inequality(UnityEngine.Rendering.RenderTargetIdentifier lhs, UnityEngine.Rendering.RenderTargetIdentifier rhs);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000254
  public sealed enum RenderTargetFlags
  {
    // 0x04000711
    int value__;
    // 0x04000712
    UnityEngine.Rendering.RenderTargetFlags None;
    // 0x04000713
    UnityEngine.Rendering.RenderTargetFlags ReadOnlyDepth;
    // 0x04000714
    UnityEngine.Rendering.RenderTargetFlags ReadOnlyStencil;
    // 0x04000715
    UnityEngine.Rendering.RenderTargetFlags ReadOnlyDepthStencil;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000255
  public sealed struct RenderTargetBinding
  {
    // 0x04000716
    UnityEngine.Rendering.RenderTargetIdentifier[] m_ColorRenderTargets;
    // 0x04000717
    UnityEngine.Rendering.RenderTargetIdentifier m_DepthRenderTarget;
    // 0x04000718
    UnityEngine.Rendering.RenderBufferLoadAction[] m_ColorLoadActions;
    // 0x04000719
    UnityEngine.Rendering.RenderBufferStoreAction[] m_ColorStoreActions;
    // 0x0400071A
    UnityEngine.Rendering.RenderBufferLoadAction m_DepthLoadAction;
    // 0x0400071B
    UnityEngine.Rendering.RenderBufferStoreAction m_DepthStoreAction;
    // 0x0400071C
    UnityEngine.Rendering.RenderTargetFlags m_Flags;
    // 0x06000F15  slot 65535  RVA 0x02AB23F4
    public UnityEngine.Rendering.RenderTargetIdentifier[] get_colorRenderTargets();
    // 0x06000F16  slot 65535  RVA 0x02AB23FC
    public UnityEngine.Rendering.RenderTargetIdentifier get_depthRenderTarget();
    // 0x06000F17  slot 65535  RVA 0x02AB2414
    public UnityEngine.Rendering.RenderBufferLoadAction[] get_colorLoadActions();
    // 0x06000F18  slot 65535  RVA 0x02AB241C
    public UnityEngine.Rendering.RenderBufferStoreAction[] get_colorStoreActions();
    // 0x06000F19  slot 65535  RVA 0x02AB2424
    public UnityEngine.Rendering.RenderBufferLoadAction get_depthLoadAction();
    // 0x06000F1A  slot 65535  RVA 0x02AB242C
    public UnityEngine.Rendering.RenderBufferStoreAction get_depthStoreAction();
    // 0x06000F1B  slot 65535  RVA 0x02AB2434
    public UnityEngine.Rendering.RenderTargetFlags get_flags();
    // 0x06000F1C  slot 65535  RVA 0x02AB243C
    public void .ctor(UnityEngine.Rendering.RenderTargetIdentifier[] colorRenderTargets, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions, UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions, UnityEngine.Rendering.RenderTargetIdentifier depthRenderTarget, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction);
    // 0x17000300
    public T colorRenderTargets { get; set; }
    // 0x17000301
    public T depthRenderTarget { get; set; }
    // 0x17000302
    public T colorLoadActions { get; set; }
    // 0x17000303
    public T colorStoreActions { get; set; }
    // 0x17000304
    public T depthLoadAction { get; set; }
    // 0x17000305
    public T depthStoreAction { get; set; }
    // 0x17000306
    public T flags { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000256
  public sealed enum ReflectionProbeUsage
  {
    // 0x0400071D
    int value__;
    // 0x0400071E
    UnityEngine.Rendering.ReflectionProbeUsage Off;
    // 0x0400071F
    UnityEngine.Rendering.ReflectionProbeUsage BlendProbes;
    // 0x04000720
    UnityEngine.Rendering.ReflectionProbeUsage BlendProbesAndSkybox;
    // 0x04000721
    UnityEngine.Rendering.ReflectionProbeUsage Simple;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000257
  public sealed struct ReflectionProbeBlendInfo
  {
    // 0x04000722
    UnityEngine.ReflectionProbe probe;
    // 0x04000723
    float weight;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000258
  public sealed enum ShadowSamplingMode
  {
    // 0x04000724
    int value__;
    // 0x04000725
    UnityEngine.Rendering.ShadowSamplingMode CompareDepths;
    // 0x04000726
    UnityEngine.Rendering.ShadowSamplingMode RawDepth;
    // 0x04000727
    UnityEngine.Rendering.ShadowSamplingMode None;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000259
  public sealed enum LightProbeUsage
  {
    // 0x04000728
    int value__;
    // 0x04000729
    UnityEngine.Rendering.LightProbeUsage Off;
    // 0x0400072A
    UnityEngine.Rendering.LightProbeUsage BlendProbes;
    // 0x0400072B
    UnityEngine.Rendering.LightProbeUsage UseProxyVolume;
    // 0x0400072C
    UnityEngine.Rendering.LightProbeUsage CustomProvided;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200025A
  public sealed enum BuiltinShaderDefine
  {
    // 0x0400072D
    int value__;
    // 0x0400072E
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_NO_DXT5nm;
    // 0x0400072F
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_NO_RGBM;
    // 0x04000730
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_USE_NATIVE_HDR;
    // 0x04000731
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_ENABLE_REFLECTION_BUFFERS;
    // 0x04000732
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_FRAMEBUFFER_FETCH_AVAILABLE;
    // 0x04000733
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_ENABLE_NATIVE_SHADOW_LOOKUPS;
    // 0x04000734
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_METAL_SHADOWS_USE_POINT_FILTERING;
    // 0x04000735
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_NO_CUBEMAP_ARRAY;
    // 0x04000736
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_NO_SCREENSPACE_SHADOWS;
    // 0x04000737
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_USE_DITHER_MASK_FOR_ALPHABLENDED_SHADOWS;
    // 0x04000738
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_PBS_USE_BRDF1;
    // 0x04000739
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_PBS_USE_BRDF2;
    // 0x0400073A
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_PBS_USE_BRDF3;
    // 0x0400073B
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_NO_FULL_STANDARD_SHADER;
    // 0x0400073C
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_SPECCUBE_BOX_PROJECTION;
    // 0x0400073D
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_SPECCUBE_BLENDING;
    // 0x0400073E
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_ENABLE_DETAIL_NORMALMAP;
    // 0x0400073F
    UnityEngine.Rendering.BuiltinShaderDefine SHADER_API_MOBILE;
    // 0x04000740
    UnityEngine.Rendering.BuiltinShaderDefine SHADER_API_DESKTOP;
    // 0x04000741
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_HARDWARE_TIER1;
    // 0x04000742
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_HARDWARE_TIER2;
    // 0x04000743
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_HARDWARE_TIER3;
    // 0x04000744
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_COLORSPACE_GAMMA;
    // 0x04000745
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_LIGHT_PROBE_PROXY_VOLUME;
    // 0x04000746
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_HALF_PRECISION_FRAGMENT_SHADER_REGISTERS;
    // 0x04000747
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_LIGHTMAP_DLDR_ENCODING;
    // 0x04000748
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_LIGHTMAP_RGBM_ENCODING;
    // 0x04000749
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_LIGHTMAP_FULL_HDR;
    // 0x0400074A
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_VIRTUAL_TEXTURING;
    // 0x0400074B
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_PRETRANSFORM_TO_DISPLAY_ORIENTATION;
    // 0x0400074C
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_ASTC_NORMALMAP_ENCODING;
    // 0x0400074D
    UnityEngine.Rendering.BuiltinShaderDefine SHADER_API_GLES30;
    // 0x0400074E
    UnityEngine.Rendering.BuiltinShaderDefine UNITY_UNIFIED_SHADER_PRECISION_MODEL;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200025B
  public sealed enum TextureDimension
  {
    // 0x0400074F
    int value__;
    // 0x04000750
    UnityEngine.Rendering.TextureDimension Unknown;
    // 0x04000751
    UnityEngine.Rendering.TextureDimension None;
    // 0x04000752
    UnityEngine.Rendering.TextureDimension Any;
    // 0x04000753
    UnityEngine.Rendering.TextureDimension Tex2D;
    // 0x04000754
    UnityEngine.Rendering.TextureDimension Tex3D;
    // 0x04000755
    UnityEngine.Rendering.TextureDimension Cube;
    // 0x04000756
    UnityEngine.Rendering.TextureDimension Tex2DArray;
    // 0x04000757
    UnityEngine.Rendering.TextureDimension CubeArray;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200025C
  public sealed enum ComputeQueueType
  {
    // 0x04000758
    int value__;
    // 0x04000759
    UnityEngine.Rendering.ComputeQueueType Default;
    // 0x0400075A
    UnityEngine.Rendering.ComputeQueueType Background;
    // 0x0400075B
    UnityEngine.Rendering.ComputeQueueType Urgent;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200025D
  public sealed enum CommandBufferExecutionFlags
  {
    // 0x0400075C
    int value__;
    // 0x0400075D
    UnityEngine.Rendering.CommandBufferExecutionFlags None;
    // 0x0400075E
    UnityEngine.Rendering.CommandBufferExecutionFlags AsyncCompute;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200025E
  public sealed enum RenderTextureSubElement
  {
    // 0x0400075F
    int value__;
    // 0x04000760
    UnityEngine.Rendering.RenderTextureSubElement Color;
    // 0x04000761
    UnityEngine.Rendering.RenderTextureSubElement Depth;
    // 0x04000762
    UnityEngine.Rendering.RenderTextureSubElement Stencil;
    // 0x04000763
    UnityEngine.Rendering.RenderTextureSubElement Default;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200025F
  public sealed enum SynchronisationStageFlags
  {
    // 0x04000764
    int value__;
    // 0x04000765
    UnityEngine.Rendering.SynchronisationStageFlags VertexProcessing;
    // 0x04000766
    UnityEngine.Rendering.SynchronisationStageFlags PixelProcessing;
    // 0x04000767
    UnityEngine.Rendering.SynchronisationStageFlags ComputeProcessing;
    // 0x04000768
    UnityEngine.Rendering.SynchronisationStageFlags AllGPUOperations;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000260
  public sealed enum GraphicsFenceType
  {
    // 0x04000769
    int value__;
    // 0x0400076A
    UnityEngine.Rendering.GraphicsFenceType AsyncQueueSynchronisation;
    // 0x0400076B
    UnityEngine.Rendering.GraphicsFenceType CPUSynchronisation;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000261
  public sealed struct GraphicsFence
  {
    // 0x0400076C
    System.IntPtr m_Ptr;
    // 0x0400076D
    int m_Version;
    // 0x0400076E
    UnityEngine.Rendering.GraphicsFenceType m_FenceType;
    // 0x06000F1D  slot 65535  RVA 0x03A9C3A8
    internal static UnityEngine.Rendering.SynchronisationStageFlags TranslateSynchronizationStageToFlags(UnityEngine.Rendering.SynchronisationStage s);
    // 0x06000F1E  slot 65535  RVA 0x03A9C3B8
    internal void InitPostAllocation();
    // 0x06000F1F  slot 65535  RVA 0x03A9C4E4
    internal bool IsFencePending();
    // 0x06000F20  slot 65535  RVA 0x03A9C57C
    internal void Validate();
    // 0x06000F21  slot 65535  RVA 0x03A9C49C
    private int GetPlatformNotSupportedVersion();
    // 0x06000F22  slot 65535  RVA 0x03A9C4A4
    private static int GetVersionNumber(System.IntPtr fencePtr);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000262
  public sealed class GraphicsSettings
  {
    // 0x06000F23  slot 65535  RVA 0x03A9CA68
    public static bool get_lightsUseLinearIntensity();
    // 0x06000F24  slot 65535  RVA 0x03A9CA9C
    public static void set_lightsUseLinearIntensity(bool value);
    // 0x06000F25  slot 65535  RVA 0x03A9CADC
    public static void set_defaultRenderingLayerMask(uint value);
    // 0x06000F26  slot 65535  RVA 0x03A9CB1C
    public static void set_useScriptableRenderPipelineBatching(bool value);
    // 0x06000F27  slot 65535  RVA 0x03A9CB5C
    public static void set_enableSRPBatchInstancing(bool value);
    // 0x06000F28  slot 65535  RVA 0x03A9CB9C
    public static bool HasShaderDefine(UnityEngine.Rendering.GraphicsTier tier, UnityEngine.Rendering.BuiltinShaderDefine defineHash);
    // 0x06000F29  slot 65535  RVA 0x03A9CBEC
    private static UnityEngine.ScriptableObject get_INTERNAL_currentRenderPipeline();
    // 0x06000F2A  slot 65535  RVA 0x03A9CC20
    public static UnityEngine.Rendering.RenderPipelineAsset get_currentRenderPipeline();
    // 0x06000F2B  slot 65535  RVA 0x03A9CCBC
    public static UnityEngine.Rendering.RenderPipelineAsset get_renderPipelineAsset();
    // 0x06000F2C  slot 65535  RVA 0x03A9CD5C
    public static void set_renderPipelineAsset(UnityEngine.Rendering.RenderPipelineAsset value);
    // 0x06000F2D  slot 65535  RVA 0x03A9CDDC
    private static UnityEngine.ScriptableObject get_INTERNAL_defaultRenderPipeline();
    // 0x06000F2E  slot 65535  RVA 0x03A9CE10
    private static void set_INTERNAL_defaultRenderPipeline(UnityEngine.ScriptableObject value);
    // 0x06000F2F  slot 65535  RVA 0x03A9CCC0
    public static UnityEngine.Rendering.RenderPipelineAsset get_defaultRenderPipeline();
    // 0x06000F30  slot 65535  RVA 0x03A9CD9C
    public static void set_defaultRenderPipeline(UnityEngine.Rendering.RenderPipelineAsset value);
    // 0x17000307
    public T lightsUseLinearIntensity { get; set; }
    // 0x17000308
    public void defaultRenderingLayerMask { get; set; }
    // 0x17000309
    public void useScriptableRenderPipelineBatching { get; set; }
    // 0x1700030A
    public void enableSRPBatchInstancing { get; set; }
    // 0x1700030B
    public T INTERNAL_currentRenderPipeline { get; set; }
    // 0x1700030C
    public T currentRenderPipeline { get; set; }
    // 0x1700030D
    public T renderPipelineAsset { get; set; }
    // 0x1700030E
    public T INTERNAL_defaultRenderPipeline { get; set; }
    // 0x1700030F
    public TProcessor defaultRenderPipeline { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000263
  public class OnDemandRendering
  {
    // 0x0400076F
    int m_RenderFrameInterval;
    // 0x06000F31  slot 65535  RVA 0x02AA1E88
    public static int get_renderFrameInterval();
    // 0x06000F32  slot 65535  RVA 0x02AA1EEC
    internal static void GetRenderFrameInterval(int frameInterval);
    // 0x06000F33  slot 65535  RVA 0x02AA1F50
    private static void .cctor();
    // 0x17000310
    public T renderFrameInterval { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000264
  public class CommandBuffer
  {
    // 0x04000770
    System.IntPtr m_Ptr;
    // 0x06000F34  slot 65535  RVA 0x03245F98
    public void RequestAsyncReadback(UnityEngine.ComputeBuffer src, System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> callback);
    // 0x06000F35  slot 65535  RVA 0x032460E4
    public void RequestAsyncReadback(UnityEngine.Texture src, int mipIndex, System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> callback);
    // 0x06000F36  slot 65535  RVA 0x032461F0
    public void RequestAsyncReadback(UnityEngine.Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> callback);
    // 0x06000F37  slot 65535  RVA 0x0324607C
    private void Internal_RequestAsyncReadback_1(UnityEngine.ComputeBuffer src, System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> callback, UnityEngine.Rendering.AsyncRequestNativeArrayData* nativeArrayData);
    // 0x06000F38  slot 65535  RVA 0x03246180
    private void Internal_RequestAsyncReadback_4(UnityEngine.Texture src, int mipIndex, System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> callback, UnityEngine.Rendering.AsyncRequestNativeArrayData* nativeArrayData);
    // 0x06000F39  slot 65535  RVA 0x03246294
    private void Internal_RequestAsyncReadback_5(UnityEngine.Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, System.Action<UnityEngine.Rendering.AsyncGPUReadbackRequest> callback, UnityEngine.Rendering.AsyncRequestNativeArrayData* nativeArrayData);
    // 0x06000F3A  slot 65535  RVA 0x03246314
    private static System.IntPtr InitBuffer();
    // 0x06000F3B  slot 65535  RVA 0x03246348
    private System.IntPtr CreateGPUFence_Internal(UnityEngine.Rendering.GraphicsFenceType fenceType, UnityEngine.Rendering.SynchronisationStageFlags stage);
    // 0x06000F3C  slot 65535  RVA 0x032463A0
    private void WaitOnGPUFence_Internal(System.IntPtr fencePtr, UnityEngine.Rendering.SynchronisationStageFlags stage);
    // 0x06000F3D  slot 65535  RVA 0x032463F8
    private void ReleaseBuffer();
    // 0x06000F3E  slot 65535  RVA 0x03246438
    public void SetComputeFloatParam(UnityEngine.ComputeShader computeShader, int nameID, float val);
    // 0x06000F3F  slot 65535  RVA 0x032464A0
    public void SetComputeIntParam(UnityEngine.ComputeShader computeShader, int nameID, int val);
    // 0x06000F40  slot 65535  RVA 0x03246508
    public void SetComputeVectorParam(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.Vector4 val);
    // 0x06000F41  slot 65535  RVA 0x032465E0
    public void SetComputeVectorArrayParam(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.Vector4[] values);
    // 0x06000F42  slot 65535  RVA 0x03246648
    public void SetComputeMatrixParam(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.Matrix4x4 val);
    // 0x06000F43  slot 65535  RVA 0x03246718
    private void Internal_SetComputeInts(UnityEngine.ComputeShader computeShader, int nameID, int[] values);
    // 0x06000F44  slot 65535  RVA 0x03246780
    private void Internal_SetComputeTextureParam(UnityEngine.ComputeShader computeShader, int kernelIndex, int nameID, UnityEngine.Rendering.RenderTargetIdentifier rt, int mipLevel, UnityEngine.Rendering.RenderTextureSubElement element);
    // 0x06000F45  slot 65535  RVA 0x03246808
    private void Internal_SetComputeBufferParam(UnityEngine.ComputeShader computeShader, int kernelIndex, int nameID, UnityEngine.ComputeBuffer buffer);
    // 0x06000F46  slot 65535  RVA 0x03246878
    private void Internal_SetComputeConstantComputeBufferParam(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.ComputeBuffer buffer, int offset, int size);
    // 0x06000F47  slot 65535  RVA 0x032468F8
    private void Internal_DispatchCompute(UnityEngine.ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ);
    // 0x06000F48  slot 65535  RVA 0x03246978
    private void Internal_DispatchComputeIndirect(UnityEngine.ComputeShader computeShader, int kernelIndex, UnityEngine.ComputeBuffer indirectBuffer, uint argsOffset);
    // 0x06000F49  slot 65535  RVA 0x032469E8
    private void CopyCounterValueCC(UnityEngine.ComputeBuffer src, UnityEngine.ComputeBuffer dst, uint dstOffsetBytes);
    // 0x06000F4A  slot 65535  RVA 0x03246A50
    public void set_name(string value);
    // 0x06000F4B  slot 65535  RVA 0x03246AA0
    public void Clear();
    // 0x06000F4C  slot 65535  RVA 0x03246AE0
    private void Internal_DrawMesh(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int submeshIndex, int shaderPass, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F4D  slot 65535  RVA 0x03246BF0
    private void Internal_DrawRenderer(UnityEngine.Renderer renderer, UnityEngine.Material material, int submeshIndex, int shaderPass);
    // 0x06000F4E  slot 65535  RVA 0x03246C60
    private void Internal_DrawProcedural(UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int shaderPass, UnityEngine.MeshTopology topology, int vertexCount, int instanceCount, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F4F  slot 65535  RVA 0x03246D90
    private void Internal_DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, UnityEngine.Matrix4x4[] matrices, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F50  slot 65535  RVA 0x03246E28
    private void Internal_DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, Unity.Collections.NativeArray<UnityEngine.Matrix4x4> matrices, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F51  slot 65535  RVA 0x03246F08
    private void Internal_DrawMeshInstancedWithNativeArray(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, System.IntPtr matrices, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F52  slot 65535  RVA 0x03246FA0
    private void Internal_DrawMeshInstancedProcedural(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F53  slot 65535  RVA 0x03247028
    private void Internal_DrawMeshInstancedIndirect(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, UnityEngine.ComputeBuffer bufferWithArgs, int argsOffset, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000F54  slot 65535  RVA 0x032470C0
    private void Internal_DrawOcclusionMesh(UnityEngine.RectInt normalizedCamViewport);
    // 0x06000F55  slot 65535  RVA 0x03247164
    public void ClearRandomWriteTargets();
    // 0x06000F56  slot 65535  RVA 0x032471A4
    public void SetViewport(UnityEngine.Rect pixelRect);
    // 0x06000F57  slot 65535  RVA 0x0324724C
    public void EnableScissorRect(UnityEngine.Rect scissor);
    // 0x06000F58  slot 65535  RVA 0x032472F4
    public void DisableScissorRect();
    // 0x06000F59  slot 65535  RVA 0x03247334
    private void Blit_Texture(UnityEngine.Texture source, UnityEngine.Rendering.RenderTargetIdentifier dest, UnityEngine.Material mat, int pass, UnityEngine.Vector2 scale, UnityEngine.Vector2 offset, int sourceDepthSlice, int destDepthSlice);
    // 0x06000F5A  slot 65535  RVA 0x03247478
    private void Blit_Identifier(UnityEngine.Rendering.RenderTargetIdentifier source, UnityEngine.Rendering.RenderTargetIdentifier dest, UnityEngine.Material mat, int pass, UnityEngine.Vector2 scale, UnityEngine.Vector2 offset, int sourceDepthSlice, int destDepthSlice);
    // 0x06000F5B  slot 65535  RVA 0x032475BC
    private void GetTemporaryRTWithDescriptor(int nameID, UnityEngine.RenderTextureDescriptor desc, UnityEngine.FilterMode filter);
    // 0x06000F5C  slot 65535  RVA 0x0324768C
    public void GetTemporaryRT(int nameID, UnityEngine.RenderTextureDescriptor desc, UnityEngine.FilterMode filter);
    // 0x06000F5D  slot 65535  RVA 0x0324770C
    public void ReleaseTemporaryRT(int nameID);
    // 0x06000F5E  slot 65535  RVA 0x0324775C
    public void ClearRenderTarget(bool clearDepth, bool clearColor, UnityEngine.Color backgroundColor, float depth);
    // 0x06000F5F  slot 65535  RVA 0x03247854
    public void ClearRenderTarget(bool clearDepth, bool clearColor, UnityEngine.Color backgroundColor);
    // 0x06000F60  slot 65535  RVA 0x032478F0
    public void SetGlobalFloat(int nameID, float value);
    // 0x06000F61  slot 65535  RVA 0x03247950
    public void SetGlobalInt(int nameID, int value);
    // 0x06000F62  slot 65535  RVA 0x032479A8
    public void SetGlobalVector(int nameID, UnityEngine.Vector4 value);
    // 0x06000F63  slot 65535  RVA 0x03247A68
    public void SetGlobalColor(int nameID, UnityEngine.Color value);
    // 0x06000F64  slot 65535  RVA 0x03247B28
    public void SetGlobalMatrix(int nameID, UnityEngine.Matrix4x4 value);
    // 0x06000F65  slot 65535  RVA 0x03247BD8
    public void EnableShaderKeyword(string keyword);
    // 0x06000F66  slot 65535  RVA 0x03247C28
    public void DisableShaderKeyword(string keyword);
    // 0x06000F67  slot 65535  RVA 0x03247C78
    public void SetViewProjectionMatrices(UnityEngine.Matrix4x4 view, UnityEngine.Matrix4x4 proj);
    // 0x06000F68  slot 65535  RVA 0x03247D28
    public void SetExecutionFlags(UnityEngine.Rendering.CommandBufferExecutionFlags flags);
    // 0x06000F69  slot 65535  RVA 0x03246024
    private bool ValidateAgainstExecutionFlags(UnityEngine.Rendering.CommandBufferExecutionFlags requiredFlags, UnityEngine.Rendering.CommandBufferExecutionFlags invalidFlags);
    // 0x06000F6A  slot 65535  RVA 0x03247D78
    public void SetGlobalFloatArray(int nameID, float[] values);
    // 0x06000F6B  slot 65535  RVA 0x03247DD0
    public void SetGlobalVectorArray(int nameID, UnityEngine.Vector4[] values);
    // 0x06000F6C  slot 65535  RVA 0x03247E28
    public void SetGlobalMatrixArray(int nameID, UnityEngine.Matrix4x4[] values);
    // 0x06000F6D  slot 65535  RVA 0x03247E80
    private void SetGlobalTexture_Impl(int nameID, UnityEngine.Rendering.RenderTargetIdentifier rt, UnityEngine.Rendering.RenderTextureSubElement element);
    // 0x06000F6E  slot 65535  RVA 0x03247EE8
    private void SetGlobalBufferInternal(int nameID, UnityEngine.ComputeBuffer value);
    // 0x06000F6F  slot 65535  RVA 0x03247F40
    public void BeginSample(string name);
    // 0x06000F70  slot 65535  RVA 0x03247F90
    public void EndSample(string name);
    // 0x06000F71  slot 65535  RVA 0x03247FE0
    public void BeginSample(UnityEngine.Profiling.CustomSampler sampler);
    // 0x06000F72  slot 65535  RVA 0x03248080
    public void EndSample(UnityEngine.Profiling.CustomSampler sampler);
    // 0x06000F73  slot 65535  RVA 0x03248030
    private void BeginSample_CustomSampler(UnityEngine.Profiling.CustomSampler sampler);
    // 0x06000F74  slot 65535  RVA 0x032480D0
    private void EndSample_CustomSampler(UnityEngine.Profiling.CustomSampler sampler);
    // 0x06000F75  slot 65535  RVA 0x03248120
    private void SetGlobalConstantBufferInternal(UnityEngine.ComputeBuffer buffer, int nameID, int offset, int size);
    // 0x06000F76  slot 65535  RVA 0x03248190
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier rt);
    // 0x06000F77  slot 65535  RVA 0x032482BC
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier rt, UnityEngine.Rendering.RenderBufferLoadAction loadAction, UnityEngine.Rendering.RenderBufferStoreAction storeAction);
    // 0x06000F78  slot 65535  RVA 0x032483C8
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier rt, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction);
    // 0x06000F79  slot 65535  RVA 0x032484EC
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier rt, int mipLevel);
    // 0x06000F7A  slot 65535  RVA 0x03248650
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier rt, int mipLevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x06000F7B  slot 65535  RVA 0x032487F4
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier color, UnityEngine.Rendering.RenderTargetIdentifier depth, int mipLevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x06000F7C  slot 65535  RVA 0x03248A50
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier color, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction);
    // 0x06000F7D  slot 65535  RVA 0x03248B90
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier[] colors);
    // 0x06000F7E  slot 65535  RVA 0x03248D98
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderTargetIdentifier depth);
    // 0x06000F7F  slot 65535  RVA 0x03248FEC
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderTargetIdentifier depth, int mipLevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x06000F80  slot 65535  RVA 0x03249278
    public void SetRenderTarget(UnityEngine.Rendering.RenderTargetBinding binding);
    // 0x06000F81  slot 65535  RVA 0x0324823C
    private void SetRenderTargetSingle_Internal(UnityEngine.Rendering.RenderTargetIdentifier rt, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction);
    // 0x06000F82  slot 65535  RVA 0x032489B8
    private void SetRenderTargetColorDepth_Internal(UnityEngine.Rendering.RenderTargetIdentifier color, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.RenderTargetFlags flags);
    // 0x06000F83  slot 65535  RVA 0x03248D28
    private void SetRenderTargetMultiColors_Internal(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions, UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions, UnityEngine.Rendering.RenderTargetFlags flags);
    // 0x06000F84  slot 65535  RVA 0x03248F54
    private void SetRenderTargetMulti_Internal(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions, UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.RenderTargetFlags flags);
    // 0x06000F85  slot 65535  RVA 0x032491CC
    private void SetRenderTargetMultiSubtarget(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions, UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, int mipLevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x06000F86  slot 65535  RVA 0x03249A7C
    public void SetComputeBufferData(UnityEngine.ComputeBuffer buffer, System.Array data);
    // 0x06000F87  slot 65535  no body
    public void SetComputeBufferData(UnityEngine.ComputeBuffer buffer, System.Collections.Generic.List<T> data);
    // 0x06000F88  slot 65535  no body
    public void SetComputeBufferData(UnityEngine.ComputeBuffer buffer, Unity.Collections.NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count);
    // 0x06000F89  slot 65535  RVA 0x03249C74
    private void InternalSetComputeBufferNativeData(UnityEngine.ComputeBuffer buffer, System.IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);
    // 0x06000F8A  slot 65535  RVA 0x03249BEC
    private void InternalSetComputeBufferData(UnityEngine.ComputeBuffer buffer, System.Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);
    // 0x06000F8B  slot 65535  RVA 0x03249CFC
    public void SetComputeBufferCounterValue(UnityEngine.ComputeBuffer buffer, uint counterValue);
    // 0x06000F8C  slot 1  RVA 0x03249D54
    protected virtual void Finalize();
    // 0x06000F8D  slot 4  RVA 0x03249E28
    public virtual sealed void Dispose();
    // 0x06000F8E  slot 65535  RVA 0x03249DC0
    private void Dispose(bool disposing);
    // 0x06000F8F  slot 65535  RVA 0x03249E98
    public void .ctor();
    // 0x06000F90  slot 65535  RVA 0x03249EE4
    public void Release();
    // 0x06000F91  slot 65535  RVA 0x03249EE8
    public UnityEngine.Rendering.GraphicsFence CreateAsyncGraphicsFence();
    // 0x06000F92  slot 65535  RVA 0x03249EF4
    public UnityEngine.Rendering.GraphicsFence CreateGraphicsFence(UnityEngine.Rendering.GraphicsFenceType fenceType, UnityEngine.Rendering.SynchronisationStageFlags stage);
    // 0x06000F93  slot 65535  RVA 0x03249F7C
    public void WaitOnAsyncGraphicsFence(UnityEngine.Rendering.GraphicsFence fence);
    // 0x06000F94  slot 65535  RVA 0x03249FC4
    public void WaitOnAsyncGraphicsFence(UnityEngine.Rendering.GraphicsFence fence, UnityEngine.Rendering.SynchronisationStage stage);
    // 0x06000F95  slot 65535  RVA 0x0324A00C
    public void WaitOnAsyncGraphicsFence(UnityEngine.Rendering.GraphicsFence fence, UnityEngine.Rendering.SynchronisationStageFlags stage);
    // 0x06000F96  slot 65535  RVA 0x0324A0E0
    public void SetComputeFloatParam(UnityEngine.ComputeShader computeShader, string name, float val);
    // 0x06000F97  slot 65535  RVA 0x0324A154
    public void SetComputeIntParams(UnityEngine.ComputeShader computeShader, int nameID, int[] values);
    // 0x06000F98  slot 65535  RVA 0x0324A1BC
    public void SetComputeTextureParam(UnityEngine.ComputeShader computeShader, int kernelIndex, string name, UnityEngine.Rendering.RenderTargetIdentifier rt);
    // 0x06000F99  slot 65535  RVA 0x0324A240
    public void SetComputeTextureParam(UnityEngine.ComputeShader computeShader, int kernelIndex, int nameID, UnityEngine.Rendering.RenderTargetIdentifier rt);
    // 0x06000F9A  slot 65535  RVA 0x0324A2B8
    public void SetComputeTextureParam(UnityEngine.ComputeShader computeShader, int kernelIndex, int nameID, UnityEngine.Rendering.RenderTargetIdentifier rt, int mipLevel);
    // 0x06000F9B  slot 65535  RVA 0x0324A33C
    public void SetComputeBufferParam(UnityEngine.ComputeShader computeShader, int kernelIndex, int nameID, UnityEngine.ComputeBuffer buffer);
    // 0x06000F9C  slot 65535  RVA 0x0324A3AC
    public void SetComputeConstantBufferParam(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.ComputeBuffer buffer, int offset, int size);
    // 0x06000F9D  slot 65535  RVA 0x0324A42C
    public void DispatchCompute(UnityEngine.ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ);
    // 0x06000F9E  slot 65535  RVA 0x0324A4AC
    public void DispatchCompute(UnityEngine.ComputeShader computeShader, int kernelIndex, UnityEngine.ComputeBuffer indirectBuffer, uint argsOffset);
    // 0x06000F9F  slot 65535  RVA 0x0324A51C
    public void DrawMesh(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int submeshIndex, int shaderPass, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FA0  slot 65535  RVA 0x0324A7B8
    public void DrawMesh(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int submeshIndex, int shaderPass);
    // 0x06000FA1  slot 65535  RVA 0x0324A7EC
    public void DrawMesh(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int submeshIndex);
    // 0x06000FA2  slot 65535  RVA 0x0324A824
    public void DrawMesh(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 matrix, UnityEngine.Material material);
    // 0x06000FA3  slot 65535  RVA 0x0324A860
    public void DrawRenderer(UnityEngine.Renderer renderer, UnityEngine.Material material, int submeshIndex, int shaderPass);
    // 0x06000FA4  slot 65535  RVA 0x0324AA98
    public void DrawProcedural(UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int shaderPass, UnityEngine.MeshTopology topology, int vertexCount, int instanceCount, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FA5  slot 65535  RVA 0x0324AC18
    public void DrawProcedural(UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int shaderPass, UnityEngine.MeshTopology topology, int vertexCount, int instanceCount);
    // 0x06000FA6  slot 65535  RVA 0x0324AC4C
    public void DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, UnityEngine.Matrix4x4[] matrices, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FA7  slot 65535  RVA 0x0324B024
    public void DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, UnityEngine.Matrix4x4[] matrices, int count);
    // 0x06000FA8  slot 65535  RVA 0x0324B044
    public void DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, Unity.Collections.NativeArray<UnityEngine.Matrix4x4> matrices, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FA9  slot 65535  RVA 0x0324B3E0
    public void DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, Unity.Collections.NativeArray<UnityEngine.Matrix4x4> matrices, int count);
    // 0x06000FAA  slot 65535  RVA 0x0324B400
    public void DrawMeshInstanced(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, Unity.Collections.NativeArray<UnityEngine.Matrix4x4> matrices);
    // 0x06000FAB  slot 65535  RVA 0x0324B424
    public void DrawMeshInstancedProcedural(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, int count, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FAC  slot 65535  RVA 0x0324B6A8
    public void DrawMeshInstancedIndirect(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, UnityEngine.ComputeBuffer bufferWithArgs, int argsOffset, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FAD  slot 65535  RVA 0x0324B8F4
    public void DrawMeshInstancedIndirect(UnityEngine.Mesh mesh, int submeshIndex, UnityEngine.Material material, int shaderPass, UnityEngine.ComputeBuffer bufferWithArgs);
    // 0x06000FAE  slot 65535  RVA 0x0324B918
    public void DrawOcclusionMesh(UnityEngine.RectInt normalizedCamViewport);
    // 0x06000FAF  slot 65535  RVA 0x0324B91C
    public void CopyCounterValue(UnityEngine.ComputeBuffer src, UnityEngine.ComputeBuffer dst, uint dstOffsetBytes);
    // 0x06000FB0  slot 65535  RVA 0x0324B984
    public void Blit(UnityEngine.Texture source, UnityEngine.Rendering.RenderTargetIdentifier dest, UnityEngine.Material mat, int pass);
    // 0x06000FB1  slot 65535  RVA 0x0324BA24
    public void Blit(UnityEngine.Rendering.RenderTargetIdentifier source, UnityEngine.Rendering.RenderTargetIdentifier dest, UnityEngine.Material mat, int pass);
    // 0x06000FB2  slot 65535  RVA 0x0324BAC4
    public void SetGlobalFloat(string name, float value);
    // 0x06000FB3  slot 65535  RVA 0x0324BB30
    public void SetGlobalInt(string name, int value);
    // 0x06000FB4  slot 65535  RVA 0x0324BB94
    public void SetGlobalVector(string name, UnityEngine.Vector4 value);
    // 0x06000FB5  slot 65535  RVA 0x0324BBF4
    public void SetGlobalMatrix(string name, UnityEngine.Matrix4x4 value);
    // 0x06000FB6  slot 65535  RVA 0x0324BC74
    public void SetGlobalTexture(string name, UnityEngine.Rendering.RenderTargetIdentifier value);
    // 0x06000FB7  slot 65535  RVA 0x0324BD60
    public void SetGlobalTexture(int nameID, UnityEngine.Rendering.RenderTargetIdentifier value);
    // 0x06000FB8  slot 65535  RVA 0x0324BCF8
    public void SetGlobalTexture(int nameID, UnityEngine.Rendering.RenderTargetIdentifier value, UnityEngine.Rendering.RenderTextureSubElement element);
    // 0x06000FB9  slot 65535  RVA 0x0324BDBC
    public void SetGlobalBuffer(string name, UnityEngine.ComputeBuffer value);
    // 0x06000FBA  slot 65535  RVA 0x0324BE20
    public void SetGlobalBuffer(int nameID, UnityEngine.ComputeBuffer value);
    // 0x06000FBB  slot 65535  RVA 0x0324BE78
    public void SetGlobalConstantBuffer(UnityEngine.ComputeBuffer buffer, int nameID, int offset, int size);
    // 0x06000FBC  slot 65535  RVA 0x03246578
    private void SetComputeVectorParam_Injected(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.Vector4 val);
    // 0x06000FBD  slot 65535  RVA 0x032466B0
    private void SetComputeMatrixParam_Injected(UnityEngine.ComputeShader computeShader, int nameID, UnityEngine.Matrix4x4 val);
    // 0x06000FBE  slot 65535  RVA 0x03246B68
    private void Internal_DrawMesh_Injected(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int submeshIndex, int shaderPass, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FBF  slot 65535  RVA 0x03246CF8
    private void Internal_DrawProcedural_Injected(UnityEngine.Matrix4x4 matrix, UnityEngine.Material material, int shaderPass, UnityEngine.MeshTopology topology, int vertexCount, int instanceCount, UnityEngine.MaterialPropertyBlock properties);
    // 0x06000FC0  slot 65535  RVA 0x03247114
    private void Internal_DrawOcclusionMesh_Injected(UnityEngine.RectInt normalizedCamViewport);
    // 0x06000FC1  slot 65535  RVA 0x032471FC
    private void SetViewport_Injected(UnityEngine.Rect pixelRect);
    // 0x06000FC2  slot 65535  RVA 0x032472A4
    private void EnableScissorRect_Injected(UnityEngine.Rect scissor);
    // 0x06000FC3  slot 65535  RVA 0x032473D8
    private void Blit_Texture_Injected(UnityEngine.Texture source, UnityEngine.Rendering.RenderTargetIdentifier dest, UnityEngine.Material mat, int pass, UnityEngine.Vector2 scale, UnityEngine.Vector2 offset, int sourceDepthSlice, int destDepthSlice);
    // 0x06000FC4  slot 65535  RVA 0x0324751C
    private void Blit_Identifier_Injected(UnityEngine.Rendering.RenderTargetIdentifier source, UnityEngine.Rendering.RenderTargetIdentifier dest, UnityEngine.Material mat, int pass, UnityEngine.Vector2 scale, UnityEngine.Vector2 offset, int sourceDepthSlice, int destDepthSlice);
    // 0x06000FC5  slot 65535  RVA 0x03247624
    private void GetTemporaryRTWithDescriptor_Injected(int nameID, UnityEngine.RenderTextureDescriptor desc, UnityEngine.FilterMode filter);
    // 0x06000FC6  slot 65535  RVA 0x032477DC
    private void ClearRenderTarget_Injected(bool clearDepth, bool clearColor, UnityEngine.Color backgroundColor, float depth);
    // 0x06000FC7  slot 65535  RVA 0x03247A10
    private void SetGlobalVector_Injected(int nameID, UnityEngine.Vector4 value);
    // 0x06000FC8  slot 65535  RVA 0x03247AD0
    private void SetGlobalColor_Injected(int nameID, UnityEngine.Color value);
    // 0x06000FC9  slot 65535  RVA 0x03247B80
    private void SetGlobalMatrix_Injected(int nameID, UnityEngine.Matrix4x4 value);
    // 0x06000FCA  slot 65535  RVA 0x03247CD0
    private void SetViewProjectionMatrices_Injected(UnityEngine.Matrix4x4 view, UnityEngine.Matrix4x4 proj);
    // 0x06000FCB  slot 65535  RVA 0x03249820
    private void SetRenderTargetSingle_Internal_Injected(UnityEngine.Rendering.RenderTargetIdentifier rt, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction);
    // 0x06000FCC  slot 65535  RVA 0x032498A0
    private void SetRenderTargetColorDepth_Internal_Injected(UnityEngine.Rendering.RenderTargetIdentifier color, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.RenderTargetFlags flags);
    // 0x06000FCD  slot 65535  RVA 0x03249938
    private void SetRenderTargetMulti_Internal_Injected(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions, UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.RenderTargetFlags flags);
    // 0x06000FCE  slot 65535  RVA 0x032499D0
    private void SetRenderTargetMultiSubtarget_Injected(UnityEngine.Rendering.RenderTargetIdentifier[] colors, UnityEngine.Rendering.RenderTargetIdentifier depth, UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions, UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, int mipLevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x17000311
    public void name { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000265
  public sealed interface CommandBufferExtensions
  {
    // 0x06000FCF  slot 65535  RVA 0x0324BEE8
    private static void Internal_SwitchIntoFastMemory(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier rt, UnityEngine.Rendering.FastMemoryFlags fastMemoryFlags, float residency, bool copyContents);
    // 0x06000FD0  slot 65535  RVA 0x0324BF60
    private static void Internal_SwitchOutOfFastMemory(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier rt, bool copyContents);
    // 0x06000FD1  slot 65535  RVA 0x0324BFB8
    public static void SwitchIntoFastMemory(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier rid, UnityEngine.Rendering.FastMemoryFlags fastMemoryFlags, float residency, bool copyContents);
    // 0x06000FD2  slot 65535  RVA 0x0324C030
    public static void SwitchOutOfFastMemory(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier rid, bool copyContents);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000266
  public class SplashScreen
  {
    // 0x06000FD3  slot 65535  RVA 0x036285D0
    public static bool get_isFinished();
    // 0x17000312
    public T isFinished { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000267
  public sealed struct SphericalHarmonicsL2
  {
    // 0x04000771
    float shr0;
    // 0x04000772
    float shr1;
    // 0x04000773
    float shr2;
    // 0x04000774
    float shr3;
    // 0x04000775
    float shr4;
    // 0x04000776
    float shr5;
    // 0x04000777
    float shr6;
    // 0x04000778
    float shr7;
    // 0x04000779
    float shr8;
    // 0x0400077A
    float shg0;
    // 0x0400077B
    float shg1;
    // 0x0400077C
    float shg2;
    // 0x0400077D
    float shg3;
    // 0x0400077E
    float shg4;
    // 0x0400077F
    float shg5;
    // 0x04000780
    float shg6;
    // 0x04000781
    float shg7;
    // 0x04000782
    float shg8;
    // 0x04000783
    float shb0;
    // 0x04000784
    float shb1;
    // 0x04000785
    float shb2;
    // 0x04000786
    float shb3;
    // 0x04000787
    float shb4;
    // 0x04000788
    float shb5;
    // 0x04000789
    float shb6;
    // 0x0400078A
    float shb7;
    // 0x0400078B
    float shb8;
    // 0x06000FD4  slot 65535  RVA 0x03627FD8
    public float get_Item(int rgb, int coefficient);
    // 0x06000FD5  slot 2  RVA 0x03628124
    public virtual int GetHashCode();
    // 0x06000FD6  slot 0  RVA 0x03628304
    public virtual bool Equals(object other);
    // 0x06000FD7  slot 4  RVA 0x036283C0
    public virtual sealed bool Equals(UnityEngine.Rendering.SphericalHarmonicsL2 other);
    // 0x06000FD8  slot 65535  RVA 0x03628414
    public static bool op_Equality(UnityEngine.Rendering.SphericalHarmonicsL2 lhs, UnityEngine.Rendering.SphericalHarmonicsL2 rhs);
    // 0x17000313
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000268
  public sealed struct BlendState
  {
    // 0x0400078C
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState0;
    // 0x0400078D
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState1;
    // 0x0400078E
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState2;
    // 0x0400078F
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState3;
    // 0x04000790
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState4;
    // 0x04000791
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState5;
    // 0x04000792
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState6;
    // 0x04000793
    UnityEngine.Rendering.RenderTargetBlendState m_BlendState7;
    // 0x04000794
    byte m_SeparateMRTBlendStates;
    // 0x04000795
    byte m_AlphaToMask;
    // 0x04000796
    short m_Padding;
    // 0x06000FD9  slot 65535  RVA 0x0323C1C8
    public static UnityEngine.Rendering.BlendState get_defaultValue();
    // 0x06000FDA  slot 65535  RVA 0x0323C23C
    public void .ctor(bool separateMRTBlend, bool alphaToMask);
    // 0x06000FDB  slot 4  RVA 0x0323C32C
    public virtual sealed bool Equals(UnityEngine.Rendering.BlendState other);
    // 0x06000FDC  slot 0  RVA 0x0323C410
    public virtual bool Equals(object obj);
    // 0x06000FDD  slot 2  RVA 0x0323C4AC
    public virtual int GetHashCode();
    // 0x17000314
    public T defaultValue { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000269
  internal sealed struct CoreCameraValues
  {
    // 0x04000797
    int filterMode;
    // 0x04000798
    uint cullingMask;
    // 0x04000799
    int instanceID;
    // 0x06000FDE  slot 4  RVA 0x032443B4
    public virtual sealed bool Equals(UnityEngine.Rendering.CoreCameraValues other);
    // 0x06000FDF  slot 0  RVA 0x0324D5F0
    public virtual bool Equals(object obj);
    // 0x06000FE0  slot 2  RVA 0x03244810
    public virtual int GetHashCode();
  }
}

  // token 0x0200026B
  public sealed struct <m_ShadowCullPlanes>e__FixedBuffer
  {
    // 0x040007BA
    byte FixedElementField;
  }

  // token 0x0200026C
  public sealed struct <m_CameraCullPlanes>e__FixedBuffer
  {
    // 0x040007BB
    byte FixedElementField;
  }

  // token 0x0200026D
  public sealed struct <layerCullDistances>e__FixedBuffer
  {
    // 0x040007BC
    float FixedElementField;
  }

namespace UnityEngine.Rendering
{
  // token 0x0200026A
  public sealed struct CameraProperties
  {
    // 0x0400079A
    UnityEngine.Rect screenRect;
    // 0x0400079B
    UnityEngine.Vector3 viewDir;
    // 0x0400079C
    float projectionNear;
    // 0x0400079D
    float projectionFar;
    // 0x0400079E
    float cameraNear;
    // 0x0400079F
    float cameraFar;
    // 0x040007A0
    float cameraAspect;
    // 0x040007A1
    UnityEngine.Matrix4x4 cameraToWorld;
    // 0x040007A2
    UnityEngine.Matrix4x4 actualWorldToClip;
    // 0x040007A3
    UnityEngine.Matrix4x4 cameraClipToWorld;
    // 0x040007A4
    UnityEngine.Matrix4x4 cameraWorldToClip;
    // 0x040007A5
    UnityEngine.Matrix4x4 implicitProjection;
    // 0x040007A6
    UnityEngine.Matrix4x4 stereoWorldToClipLeft;
    // 0x040007A7
    UnityEngine.Matrix4x4 stereoWorldToClipRight;
    // 0x040007A8
    UnityEngine.Matrix4x4 worldToCamera;
    // 0x040007A9
    UnityEngine.Vector3 up;
    // 0x040007AA
    UnityEngine.Vector3 right;
    // 0x040007AB
    UnityEngine.Vector3 transformDirection;
    // 0x040007AC
    UnityEngine.Vector3 cameraEuler;
    // 0x040007AD
    UnityEngine.Vector3 velocity;
    // 0x040007AE
    float farPlaneWorldSpaceLength;
    // 0x040007AF
    uint rendererCount;
    // 0x040007B0
    <m_ShadowCullPlanes>e__FixedBuffer m_ShadowCullPlanes;
    // 0x040007B1
    <m_CameraCullPlanes>e__FixedBuffer m_CameraCullPlanes;
    // 0x040007B2
    float baseFarDistance;
    // 0x040007B3
    UnityEngine.Vector3 shadowCullCenter;
    // 0x040007B4
    <layerCullDistances>e__FixedBuffer layerCullDistances;
    // 0x040007B5
    int layerCullSpherical;
    // 0x040007B6
    UnityEngine.Rendering.CoreCameraValues coreCameraValues;
    // 0x040007B7
    uint cameraType;
    // 0x040007B8
    int projectionIsOblique;
    // 0x040007B9
    int isImplicitProjectionMatrix;
    // 0x06000FE1  slot 65535  RVA 0x03243C84
    public UnityEngine.Plane GetShadowCullingPlane(int index);
    // 0x06000FE2  slot 65535  RVA 0x03243D60
    public UnityEngine.Plane GetCameraCullingPlane(int index);
    // 0x06000FE3  slot 4  RVA 0x03243E3C
    public virtual sealed bool Equals(UnityEngine.Rendering.CameraProperties other);
    // 0x06000FE4  slot 0  RVA 0x032443E8
    public virtual bool Equals(object obj);
    // 0x06000FE5  slot 2  RVA 0x03244484
    public virtual int GetHashCode();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200026E
  public sealed enum CullingOptions
  {
    // 0x040007BD
    int value__;
    // 0x040007BE
    UnityEngine.Rendering.CullingOptions None;
    // 0x040007BF
    UnityEngine.Rendering.CullingOptions ForceEvenIfCameraIsNotActive;
    // 0x040007C0
    UnityEngine.Rendering.CullingOptions OcclusionCull;
    // 0x040007C1
    UnityEngine.Rendering.CullingOptions NeedsLighting;
    // 0x040007C2
    UnityEngine.Rendering.CullingOptions NeedsReflectionProbes;
    // 0x040007C3
    UnityEngine.Rendering.CullingOptions Stereo;
    // 0x040007C4
    UnityEngine.Rendering.CullingOptions DisablePerObjectCulling;
    // 0x040007C5
    UnityEngine.Rendering.CullingOptions ShadowCasters;
  }
}

  // token 0x02000270
  public sealed struct <m_CullingPlanes>e__FixedBuffer
  {
    // 0x040007DC
    byte FixedElementField;
  }

  // token 0x02000271
  public sealed struct <m_LayerFarCullDistances>e__FixedBuffer
  {
    // 0x040007DD
    float FixedElementField;
  }

namespace UnityEngine.Rendering
{
  // token 0x0200026F
  public sealed struct ScriptableCullingParameters
  {
    // 0x040007C6
    int m_IsOrthographic;
    // 0x040007C7
    UnityEngine.Rendering.LODParameters m_LODParameters;
    // 0x040007C8
    int maximumCullingPlaneCount;
    // 0x040007C9
    <m_CullingPlanes>e__FixedBuffer m_CullingPlanes;
    // 0x040007CA
    int m_CullingPlaneCount;
    // 0x040007CB
    uint m_CullingMask;
    // 0x040007CC
    ulong m_SceneMask;
    // 0x040007CD
    int layerCount;
    // 0x040007CE
    <m_LayerFarCullDistances>e__FixedBuffer m_LayerFarCullDistances;
    // 0x040007CF
    int m_LayerCull;
    // 0x040007D0
    UnityEngine.Matrix4x4 m_CullingMatrix;
    // 0x040007D1
    UnityEngine.Vector3 m_Origin;
    // 0x040007D2
    float m_ShadowDistance;
    // 0x040007D3
    UnityEngine.Rendering.CullingOptions m_CullingOptions;
    // 0x040007D4
    UnityEngine.Rendering.ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria;
    // 0x040007D5
    UnityEngine.Rendering.CameraProperties m_CameraProperties;
    // 0x040007D6
    float m_AccurateOcclusionThreshold;
    // 0x040007D7
    int m_MaximumPortalCullingJobs;
    // 0x040007D8
    UnityEngine.Matrix4x4 m_StereoViewMatrix;
    // 0x040007D9
    UnityEngine.Matrix4x4 m_StereoProjectionMatrix;
    // 0x040007DA
    float m_StereoSeparationDistance;
    // 0x040007DB
    int m_maximumVisibleLights;
    // 0x06000FE6  slot 65535  RVA 0x02ABB578
    public int get_cullingPlaneCount();
    // 0x06000FE7  slot 65535  RVA 0x02ABB580
    public void set_shadowDistance(float value);
    // 0x06000FE8  slot 65535  RVA 0x02ABB588
    public UnityEngine.Rendering.CullingOptions get_cullingOptions();
    // 0x06000FE9  slot 65535  RVA 0x02ABB590
    public void set_cullingOptions(UnityEngine.Rendering.CullingOptions value);
    // 0x06000FEA  slot 65535  RVA 0x02ABB598
    public UnityEngine.Rendering.CameraProperties get_cameraProperties();
    // 0x06000FEB  slot 65535  RVA 0x02ABB5B8
    public float GetLayerCullingDistance(int layerIndex);
    // 0x06000FEC  slot 65535  RVA 0x02ABB688
    public UnityEngine.Plane GetCullingPlane(int index);
    // 0x06000FED  slot 4  RVA 0x02ABB768
    public virtual sealed bool Equals(UnityEngine.Rendering.ScriptableCullingParameters other);
    // 0x06000FEE  slot 0  RVA 0x02ABBB10
    public virtual bool Equals(object obj);
    // 0x06000FEF  slot 2  RVA 0x02ABBBAC
    public virtual int GetHashCode();
    // 0x06000FF0  slot 65535  RVA 0x02ABBCF4
    private static void .cctor();
    // 0x17000315
    public T cullingPlaneCount { get; set; }
    // 0x17000316
    public void shadowDistance { get; set; }
    // 0x17000317
    public T cullingOptions { get; set; }
    // 0x17000318
    public T cameraProperties { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000272
  public sealed struct CullingResults
  {
    // 0x040007DE
    System.IntPtr ptr;
    // 0x040007DF
    UnityEngine.Rendering.CullingAllocationInfo* m_AllocationInfo;
    // 0x06000FF1  slot 65535  RVA 0x0324E9C8
    private static int GetLightIndexCount(System.IntPtr cullingResultsPtr);
    // 0x06000FF2  slot 65535  RVA 0x0324EA08
    private static int GetReflectionProbeIndexCount(System.IntPtr cullingResultsPtr);
    // 0x06000FF3  slot 65535  RVA 0x0324EA48
    private static void FillLightAndReflectionProbeIndices(System.IntPtr cullingResultsPtr, UnityEngine.ComputeBuffer computeBuffer);
    // 0x06000FF4  slot 65535  RVA 0x0324EA98
    private static int GetLightIndexMapSize(System.IntPtr cullingResultsPtr);
    // 0x06000FF5  slot 65535  RVA 0x0324EAD8
    private static void FillLightIndexMap(System.IntPtr cullingResultsPtr, System.IntPtr indexMapPtr, int indexMapSize);
    // 0x06000FF6  slot 65535  RVA 0x0324EB30
    private static void SetLightIndexMap(System.IntPtr cullingResultsPtr, System.IntPtr indexMapPtr, int indexMapSize);
    // 0x06000FF7  slot 65535  RVA 0x0324EB88
    private static bool GetShadowCasterBounds(System.IntPtr cullingResultsPtr, int lightIndex, UnityEngine.Bounds bounds);
    // 0x06000FF8  slot 65535  RVA 0x0324EBE0
    private static bool ComputeSpotShadowMatricesAndCullingPrimitives(System.IntPtr cullingResultsPtr, int activeLightIndex, UnityEngine.Matrix4x4 viewMatrix, UnityEngine.Matrix4x4 projMatrix, UnityEngine.Rendering.ShadowSplitData shadowSplitData);
    // 0x06000FF9  slot 65535  RVA 0x0324EC50
    private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives(System.IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, UnityEngine.Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, UnityEngine.Matrix4x4 viewMatrix, UnityEngine.Matrix4x4 projMatrix, UnityEngine.Rendering.ShadowSplitData shadowSplitData, float customShadowDistance);
    // 0x06000FFA  slot 65535  RVA 0x0324EDD4
    private static bool GetUsedWithDynamicReflection(System.IntPtr cullingResultsPtr);
    // 0x06000FFB  slot 65535  RVA 0x0324EE14
    private static bool GetUsedWithDistortion(System.IntPtr cullingResultsPtr);
    // 0x06000FFC  slot 65535  RVA 0x0324EE54
    private static bool GetUsedWithSmokeDepth(System.IntPtr cullingResultsPtr);
    // 0x06000FFD  slot 65535  RVA 0x0324EE94
    public Unity.Collections.NativeArray<UnityEngine.Rendering.VisibleLight> get_visibleLights();
    // 0x06000FFE  slot 65535  RVA 0x0324EEF4
    public Unity.Collections.NativeArray<UnityEngine.Rendering.VisibleRenderer> get_visibleReflectionRenderers();
    // 0x06000FFF  slot 65535  no body
    private Unity.Collections.NativeArray<T> GetNativeArray(void* dataPointer, int length);
    // 0x06001000  slot 65535  RVA 0x0324EF54
    public int get_lightAndReflectionProbeIndexCount();
    // 0x06001001  slot 65535  RVA 0x0324EFD8
    public void FillLightAndReflectionProbeIndices(UnityEngine.ComputeBuffer computeBuffer);
    // 0x06001002  slot 65535  RVA 0x0324F028
    public Unity.Collections.NativeArray<int> GetLightIndexMap(Unity.Collections.Allocator allocator);
    // 0x06001003  slot 65535  RVA 0x0324F130
    public void SetLightIndexMap(Unity.Collections.NativeArray<int> lightIndexMap);
    // 0x06001004  slot 65535  RVA 0x0324F1D0
    public bool GetShadowCasterBounds(int lightIndex, UnityEngine.Bounds outBounds);
    // 0x06001005  slot 65535  RVA 0x0324F228
    public bool ComputeSpotShadowMatricesAndCullingPrimitives(int activeLightIndex, UnityEngine.Matrix4x4 viewMatrix, UnityEngine.Matrix4x4 projMatrix, UnityEngine.Rendering.ShadowSplitData shadowSplitData);
    // 0x06001006  slot 65535  RVA 0x0324F298
    public bool ComputeDirectionalShadowMatricesAndCullingPrimitives(int activeLightIndex, int splitIndex, int splitCount, UnityEngine.Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, UnityEngine.Matrix4x4 viewMatrix, UnityEngine.Matrix4x4 projMatrix, UnityEngine.Rendering.ShadowSplitData shadowSplitData, float customShadowDistance);
    // 0x06001007  slot 4  RVA 0x0324F2A0
    public virtual sealed bool Equals(UnityEngine.Rendering.CullingResults other);
    // 0x06001008  slot 0  RVA 0x0324F334
    public virtual bool Equals(object obj);
    // 0x06001009  slot 2  RVA 0x0324F3BC
    public virtual int GetHashCode();
    // 0x0600100A  slot 65535  RVA 0x0324F3F0
    public bool GetUsedWithDynamicReflection();
    // 0x0600100B  slot 65535  RVA 0x0324F430
    public bool GetUsedWithDistortion();
    // 0x0600100C  slot 65535  RVA 0x0324F470
    public bool GetUsedWithSmokeDepth();
    // 0x0600100D  slot 65535  RVA 0x0324ED1C
    private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected(System.IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, UnityEngine.Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, UnityEngine.Matrix4x4 viewMatrix, UnityEngine.Matrix4x4 projMatrix, UnityEngine.Rendering.ShadowSplitData shadowSplitData, float customShadowDistance);
    // 0x17000319
    public TProcessor visibleLights { get; set; }
    // 0x1700031A
    public ArrayType visibleReflectionRenderers { get; set; }
    // 0x1700031B
    public ReturnType lightAndReflectionProbeIndexCount { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000273
  internal sealed struct CullingAllocationInfo
  {
    // 0x040007E0
    UnityEngine.Rendering.VisibleLight* visibleLightsPtr;
    // 0x040007E1
    UnityEngine.Rendering.VisibleLight* visibleOffscreenVertexLightsPtr;
    // 0x040007E2
    UnityEngine.Rendering.VisibleReflectionProbe* visibleReflectionProbesPtr;
    // 0x040007E3
    UnityEngine.Rendering.VisibleRenderer* visibleReflectionRenderersPtr;
    // 0x040007E4
    int visibleLightCount;
    // 0x040007E5
    int visibleOffscreenVertexLightCount;
    // 0x040007E6
    int visibleReflectionProbeCount;
    // 0x040007E7
    int visibleReflectionRenderersCount;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000274
  public sealed struct DepthState
  {
    // 0x040007E8
    byte m_WriteEnabled;
    // 0x040007E9
    sbyte m_CompareFunction;
    // 0x0600100E  slot 65535  RVA 0x03253200
    public static UnityEngine.Rendering.DepthState get_defaultValue();
    // 0x0600100F  slot 65535  RVA 0x03253230
    public void .ctor(bool writeEnabled, UnityEngine.Rendering.CompareFunction compareFunction);
    // 0x06001010  slot 4  RVA 0x032532B0
    public virtual sealed bool Equals(UnityEngine.Rendering.DepthState other);
    // 0x06001011  slot 0  RVA 0x032532D8
    public virtual bool Equals(object obj);
    // 0x06001012  slot 2  RVA 0x03253368
    public virtual int GetHashCode();
    // 0x1700031C
    public T defaultValue { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000275
  internal sealed enum DrawRendererFlags
  {
    // 0x040007EA
    int value__;
    // 0x040007EB
    UnityEngine.Rendering.DrawRendererFlags None;
    // 0x040007EC
    UnityEngine.Rendering.DrawRendererFlags EnableDynamicBatching;
    // 0x040007ED
    UnityEngine.Rendering.DrawRendererFlags EnableInstancing;
  }
}

  // token 0x02000277
  public sealed struct <shaderPassNames>e__FixedBuffer
  {
    // 0x040007F8
    int FixedElementField;
  }

namespace UnityEngine.Rendering
{
  // token 0x02000276
  public sealed struct DrawingSettings
  {
    // 0x040007EE
    int kMaxShaderPasses;
    // 0x040007EF
    int maxShaderPasses;
    // 0x040007F0
    UnityEngine.Rendering.SortingSettings m_SortingSettings;
    // 0x040007F1
    <shaderPassNames>e__FixedBuffer shaderPassNames;
    // 0x040007F2
    UnityEngine.Rendering.PerObjectData m_PerObjectData;
    // 0x040007F3
    UnityEngine.Rendering.DrawRendererFlags m_Flags;
    // 0x040007F4
    int m_OverrideMaterialInstanceId;
    // 0x040007F5
    int m_OverrideMaterialPassIndex;
    // 0x040007F6
    int m_MainLightIndex;
    // 0x040007F7
    int m_UseSrpBatcher;
    // 0x06001013  slot 65535  RVA 0x03A97584
    public void .ctor(UnityEngine.Rendering.ShaderTagId shaderPassName, UnityEngine.Rendering.SortingSettings sortingSettings);
    // 0x06001014  slot 65535  RVA 0x03A97664
    public UnityEngine.Rendering.PerObjectData get_perObjectData();
    // 0x06001015  slot 65535  RVA 0x03A9766C
    public void set_perObjectData(UnityEngine.Rendering.PerObjectData value);
    // 0x06001016  slot 65535  RVA 0x03A97674
    public void set_enableDynamicBatching(bool value);
    // 0x06001017  slot 65535  RVA 0x03A97690
    public void set_enableInstancing(bool value);
    // 0x06001018  slot 65535  RVA 0x03A976AC
    public void set_overrideMaterial(UnityEngine.Material value);
    // 0x06001019  slot 65535  RVA 0x03A976E4
    public void set_overrideMaterialPassIndex(int value);
    // 0x0600101A  slot 65535  RVA 0x03A976EC
    public void set_mainLightIndex(int value);
    // 0x0600101B  slot 65535  RVA 0x03A976F4
    public UnityEngine.Rendering.ShaderTagId GetShaderPassName(int index);
    // 0x0600101C  slot 65535  RVA 0x03A9788C
    public void SetShaderPassName(int index, UnityEngine.Rendering.ShaderTagId shaderPassName);
    // 0x0600101D  slot 4  RVA 0x03A97A1C
    public virtual sealed bool Equals(UnityEngine.Rendering.DrawingSettings other);
    // 0x0600101E  slot 0  RVA 0x03A97B64
    public virtual bool Equals(object obj);
    // 0x0600101F  slot 2  RVA 0x03A97C00
    public virtual int GetHashCode();
    // 0x06001020  slot 65535  RVA 0x03A97C64
    private static void .cctor();
    // 0x1700031D
    public T perObjectData { get; set; }
    // 0x1700031E
    public void enableDynamicBatching { get; set; }
    // 0x1700031F
    public void enableInstancing { get; set; }
    // 0x17000320
    public void overrideMaterial { get; set; }
    // 0x17000321
    public void overrideMaterialPassIndex { get; set; }
    // 0x17000322
    public void mainLightIndex { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000278
  public sealed struct FilteringSettings
  {
    // 0x040007F9
    UnityEngine.Rendering.RenderQueueRange m_RenderQueueRange;
    // 0x040007FA
    int m_LayerMask;
    // 0x040007FB
    uint m_RenderingLayerMask;
    // 0x040007FC
    uint m_RenderingLayerExcludeMask;
    // 0x040007FD
    int m_ExcludeMotionVectorObjects;
    // 0x040007FE
    UnityEngine.Rendering.SortingLayerRange m_SortingLayerRange;
    // 0x06001021  slot 65535  RVA 0x03A97D28
    public void .ctor(System.Nullable<UnityEngine.Rendering.RenderQueueRange> renderQueueRange, int layerMask, uint renderingLayerMask, uint renderingLayerExcludeMask, int excludeMotionVectorObjects);
    // 0x06001022  slot 65535  RVA 0x03A97E04
    public void set_renderQueueRange(UnityEngine.Rendering.RenderQueueRange value);
    // 0x06001023  slot 65535  RVA 0x03A97E0C
    public void set_layerMask(int value);
    // 0x06001024  slot 65535  RVA 0x03A97E14
    public void set_renderingLayerMask(uint value);
    // 0x06001025  slot 65535  RVA 0x03A97E1C
    public void set_renderingLayerExcludeMask(uint value);
    // 0x06001026  slot 65535  RVA 0x03A97E24
    public void set_excludeMotionVectorObjects(bool value);
    // 0x06001027  slot 4  RVA 0x03A97E30
    public virtual sealed bool Equals(UnityEngine.Rendering.FilteringSettings other);
    // 0x06001028  slot 0  RVA 0x03A97E98
    public virtual bool Equals(object obj);
    // 0x06001029  slot 2  RVA 0x03A97F4C
    public virtual int GetHashCode();
    // 0x17000323
    public void renderQueueRange { get; set; }
    // 0x17000324
    public void layerMask { get; set; }
    // 0x17000325
    public void renderingLayerMask { get; set; }
    // 0x17000326
    public void renderingLayerExcludeMask { get; set; }
    // 0x17000327
    public void excludeMotionVectorObjects { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000279
  public sealed enum GizmoSubset
  {
    // 0x040007FF
    int value__;
    // 0x04000800
    UnityEngine.Rendering.GizmoSubset PreImageEffects;
    // 0x04000801
    UnityEngine.Rendering.GizmoSubset PostImageEffects;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200027A
  public sealed struct LODParameters
  {
    // 0x04000802
    int m_IsOrthographic;
    // 0x04000803
    UnityEngine.Vector3 m_CameraPosition;
    // 0x04000804
    float m_FieldOfView;
    // 0x04000805
    float m_OrthoSize;
    // 0x04000806
    int m_CameraPixelHeight;
    // 0x0600102A  slot 4  RVA 0x03A9E884
    public virtual sealed bool Equals(UnityEngine.Rendering.LODParameters other);
    // 0x0600102B  slot 0  RVA 0x03A9E90C
    public virtual bool Equals(object obj);
    // 0x0600102C  slot 2  RVA 0x03A9E9A8
    public virtual int GetHashCode();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200027B
  public sealed enum PerObjectData
  {
    // 0x04000807
    int value__;
    // 0x04000808
    UnityEngine.Rendering.PerObjectData None;
    // 0x04000809
    UnityEngine.Rendering.PerObjectData LightProbe;
    // 0x0400080A
    UnityEngine.Rendering.PerObjectData ReflectionProbes;
    // 0x0400080B
    UnityEngine.Rendering.PerObjectData LightProbeProxyVolume;
    // 0x0400080C
    UnityEngine.Rendering.PerObjectData Lightmaps;
    // 0x0400080D
    UnityEngine.Rendering.PerObjectData LightData;
    // 0x0400080E
    UnityEngine.Rendering.PerObjectData MotionVectors;
    // 0x0400080F
    UnityEngine.Rendering.PerObjectData LightIndices;
    // 0x04000810
    UnityEngine.Rendering.PerObjectData ReflectionProbeData;
    // 0x04000811
    UnityEngine.Rendering.PerObjectData OcclusionProbe;
    // 0x04000812
    UnityEngine.Rendering.PerObjectData OcclusionProbeProxyVolume;
    // 0x04000813
    UnityEngine.Rendering.PerObjectData ShadowMask;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200027C
  public sealed struct RasterState
  {
    // 0x04000814
    UnityEngine.Rendering.RasterState defaultValue;
    // 0x04000815
    UnityEngine.Rendering.CullMode m_CullingMode;
    // 0x04000816
    int m_OffsetUnits;
    // 0x04000817
    float m_OffsetFactor;
    // 0x04000818
    byte m_DepthClip;
    // 0x04000819
    byte m_Conservative;
    // 0x0400081A
    byte m_Padding1;
    // 0x0400081B
    byte m_Padding2;
    // 0x0600102D  slot 65535  RVA 0x02AACB00
    public void .ctor(UnityEngine.Rendering.CullMode cullingMode, int offsetUnits, float offsetFactor, bool depthClip);
    // 0x0600102E  slot 4  RVA 0x02AACBB0
    public virtual sealed bool Equals(UnityEngine.Rendering.RasterState other);
    // 0x0600102F  slot 0  RVA 0x02AACC28
    public virtual bool Equals(object obj);
    // 0x06001030  slot 2  RVA 0x02AACCB0
    public virtual int GetHashCode();
    // 0x06001031  slot 65535  RVA 0x02AACD1C
    private static void .cctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200027D
  public sealed enum ReflectionProbeSortingCriteria
  {
    // 0x0400081C
    int value__;
    // 0x0400081D
    UnityEngine.Rendering.ReflectionProbeSortingCriteria None;
    // 0x0400081E
    UnityEngine.Rendering.ReflectionProbeSortingCriteria Importance;
    // 0x0400081F
    UnityEngine.Rendering.ReflectionProbeSortingCriteria Size;
    // 0x04000820
    UnityEngine.Rendering.ReflectionProbeSortingCriteria ImportanceThenSize;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200027E
  public interface RenderPipeline
  {
    // 0x04000821
    bool <disposed>k__BackingField;
    // 0x06001032  slot 4  no body
    protected virtual void Render(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras);
    // 0x06001033  slot 5  RVA 0x02AB03E8
    protected virtual void ProcessRenderRequests(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera camera, System.Collections.Generic.List<RenderRequest> renderRequests);
    // 0x06001034  slot 65535  RVA 0x02AB03EC
    protected static void BeginFrameRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras);
    // 0x06001035  slot 65535  RVA 0x02AB0504
    protected static void BeginCameraRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera camera);
    // 0x06001036  slot 65535  RVA 0x02AB061C
    protected static void EndFrameRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras);
    // 0x06001037  slot 65535  RVA 0x02AB0734
    protected static void EndCameraRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera camera);
    // 0x06001038  slot 65535  RVA 0x02AB084C
    internal void InternalRender(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras);
    // 0x06001039  slot 65535  RVA 0x02AB08C8
    internal void InternalRenderWithRequests(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras, System.Collections.Generic.List<RenderRequest> renderRequests);
    // 0x0600103A  slot 65535  RVA 0x02AB0974
    public bool get_disposed();
    // 0x0600103B  slot 65535  RVA 0x02AB097C
    private void set_disposed(bool value);
    // 0x0600103C  slot 65535  RVA 0x02AB0988
    internal void Dispose();
    // 0x0600103D  slot 6  RVA 0x02AB0A0C
    protected virtual void Dispose(bool disposing);
    // 0x0600103E  slot 65535  RVA 0x02AB0A10
    protected void .ctor();
    // 0x17000328
    public T disposed { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200027F
  public interface RenderPipelineAsset : UnityEngine.ScriptableObject
  {
    // 0x0600103F  slot 65535  RVA 0x02AB0A18
    internal UnityEngine.Rendering.RenderPipeline InternalCreatePipeline();
    // 0x06001040  slot 4  RVA 0x02AB0D4C
    public virtual string[] get_renderingLayerMaskNames();
    // 0x06001041  slot 5  RVA 0x02AB0D54
    public virtual UnityEngine.Material get_defaultMaterial();
    // 0x06001042  slot 6  RVA 0x02AB0D5C
    public virtual UnityEngine.Shader get_autodeskInteractiveShader();
    // 0x06001043  slot 7  RVA 0x02AB0D64
    public virtual UnityEngine.Shader get_autodeskInteractiveTransparentShader();
    // 0x06001044  slot 8  RVA 0x02AB0D6C
    public virtual UnityEngine.Shader get_autodeskInteractiveMaskedShader();
    // 0x06001045  slot 9  RVA 0x02AB0D74
    public virtual UnityEngine.Shader get_terrainDetailLitShader();
    // 0x06001046  slot 10  RVA 0x02AB0D7C
    public virtual UnityEngine.Shader get_terrainDetailGrassShader();
    // 0x06001047  slot 11  RVA 0x02AB0D84
    public virtual UnityEngine.Shader get_terrainDetailGrassBillboardShader();
    // 0x06001048  slot 12  RVA 0x02AB0D8C
    public virtual UnityEngine.Material get_defaultParticleMaterial();
    // 0x06001049  slot 13  RVA 0x02AB0D94
    public virtual UnityEngine.Material get_defaultLineMaterial();
    // 0x0600104A  slot 14  RVA 0x02AB0D9C
    public virtual UnityEngine.Material get_defaultTerrainMaterial();
    // 0x0600104B  slot 15  RVA 0x02AB0DA4
    public virtual UnityEngine.Material get_defaultUIMaterial();
    // 0x0600104C  slot 16  RVA 0x02AB0DAC
    public virtual UnityEngine.Material get_defaultUIOverdrawMaterial();
    // 0x0600104D  slot 17  RVA 0x02AB0DB4
    public virtual UnityEngine.Material get_defaultUIETC1SupportedMaterial();
    // 0x0600104E  slot 18  RVA 0x02AB0DBC
    public virtual UnityEngine.Material get_default2DMaterial();
    // 0x0600104F  slot 19  RVA 0x02AB0DC4
    public virtual UnityEngine.Shader get_defaultShader();
    // 0x06001050  slot 20  RVA 0x02AB0DCC
    public virtual UnityEngine.Shader get_defaultSpeedTree7Shader();
    // 0x06001051  slot 21  RVA 0x02AB0DD4
    public virtual UnityEngine.Shader get_defaultSpeedTree8Shader();
    // 0x06001052  slot 22  no body
    protected virtual UnityEngine.Rendering.RenderPipeline CreatePipeline();
    // 0x06001053  slot 23  RVA 0x02AB0DDC
    protected virtual void OnValidate();
    // 0x06001054  slot 24  RVA 0x02AB12F4
    protected virtual void OnDisable();
    // 0x06001055  slot 65535  RVA 0x02AB134C
    protected void .ctor();
    // 0x17000329
    public T renderingLayerMaskNames { get; set; }
    // 0x1700032A
    public T defaultMaterial { get; set; }
    // 0x1700032B
    public T autodeskInteractiveShader { get; set; }
    // 0x1700032C
    public T autodeskInteractiveTransparentShader { get; set; }
    // 0x1700032D
    public T autodeskInteractiveMaskedShader { get; set; }
    // 0x1700032E
    public T terrainDetailLitShader { get; set; }
    // 0x1700032F
    public T terrainDetailGrassShader { get; set; }
    // 0x17000330
    public T terrainDetailGrassBillboardShader { get; set; }
    // 0x17000331
    public T defaultParticleMaterial { get; set; }
    // 0x17000332
    public T defaultLineMaterial { get; set; }
    // 0x17000333
    public T defaultTerrainMaterial { get; set; }
    // 0x17000334
    public TProcessor defaultUIMaterial { get; set; }
    // 0x17000335
    public ArrayType defaultUIOverdrawMaterial { get; set; }
    // 0x17000336
    public FieldType defaultUIETC1SupportedMaterial { get; set; }
    // 0x17000337
    public ReturnType default2DMaterial { get; set; }
    // 0x17000338
    public ReturnType defaultShader { get; set; }
    // 0x17000339
    public FieldType defaultSpeedTree7Shader { get; set; }
    // 0x1700033A
    public FieldType defaultSpeedTree8Shader { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000280
  public sealed interface RenderPipelineManager
  {
    // 0x04000822
    UnityEngine.Rendering.RenderPipelineAsset s_CurrentPipelineAsset;
    // 0x04000823
    UnityEngine.Camera[] s_Cameras;
    // 0x04000824
    int s_CameraCapacity;
    // 0x04000825
    UnityEngine.Rendering.RenderPipeline <currentPipeline>k__BackingField;
    // 0x04000826
    System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera[]> beginFrameRendering;
    // 0x04000827
    System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera> beginCameraRendering;
    // 0x04000828
    System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera[]> endFrameRendering;
    // 0x04000829
    System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera> endCameraRendering;
    // 0x06001056  slot 65535  RVA 0x02AB1354
    public static UnityEngine.Rendering.RenderPipeline get_currentPipeline();
    // 0x06001057  slot 65535  RVA 0x02AB13B8
    private static void set_currentPipeline(UnityEngine.Rendering.RenderPipeline value);
    // 0x06001058  slot 65535  RVA 0x02AB1420
    public static void add_beginFrameRendering(System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera[]> value);
    // 0x06001059  slot 65535  RVA 0x02AB1518
    public static void remove_beginFrameRendering(System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera[]> value);
    // 0x0600105A  slot 65535  RVA 0x02AB045C
    internal static void BeginFrameRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras);
    // 0x0600105B  slot 65535  RVA 0x02AB0574
    internal static void BeginCameraRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera camera);
    // 0x0600105C  slot 65535  RVA 0x02AB068C
    internal static void EndFrameRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera[] cameras);
    // 0x0600105D  slot 65535  RVA 0x02AB07A4
    internal static void EndCameraRendering(UnityEngine.Rendering.ScriptableRenderContext context, UnityEngine.Camera camera);
    // 0x0600105E  slot 65535  RVA 0x02AB0EBC
    internal static void CleanupRenderPipeline();
    // 0x0600105F  slot 65535  RVA 0x02AB1610
    private static void GetCameras(UnityEngine.Rendering.ScriptableRenderContext context);
    // 0x06001060  slot 65535  RVA 0x02AB179C
    private static void DoRenderLoop_Internal(UnityEngine.Rendering.RenderPipelineAsset pipe, System.IntPtr loopPtr, System.Collections.Generic.List<RenderRequest> renderRequests);
    // 0x06001061  slot 65535  RVA 0x02AB10C0
    internal static void PrepareRenderPipeline(UnityEngine.Rendering.RenderPipelineAsset pipelineAsset);
    // 0x06001062  slot 65535  RVA 0x02AB19C4
    private static void .cctor();
    // 0x1700033B
    public T currentPipeline { get; set; }
    // 0x14000013
    public event System.Action<UnityEngine.Rendering.ScriptableRenderContext, UnityEngine.Camera[]> beginFrameRendering;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000281
  public sealed struct RenderQueueRange
  {
    // 0x0400082A
    int m_LowerBound;
    // 0x0400082B
    int m_UpperBound;
    // 0x0400082C
    int k_MinimumBound;
    // 0x0400082D
    int minimumBound;
    // 0x0400082E
    int k_MaximumBound;
    // 0x0400082F
    int maximumBound;
    // 0x06001063  slot 65535  RVA 0x02AB1A38
    public void .ctor(int lowerBound, int upperBound);
    // 0x06001064  slot 65535  RVA 0x02AB1BD0
    public static UnityEngine.Rendering.RenderQueueRange get_all();
    // 0x06001065  slot 65535  RVA 0x02AB1BD8
    public static UnityEngine.Rendering.RenderQueueRange get_opaque();
    // 0x06001066  slot 65535  RVA 0x02AB1BE0
    public static UnityEngine.Rendering.RenderQueueRange get_transparent();
    // 0x06001067  slot 4  RVA 0x02AB1BEC
    public virtual sealed bool Equals(UnityEngine.Rendering.RenderQueueRange other);
    // 0x06001068  slot 0  RVA 0x02AB1C14
    public virtual bool Equals(object obj);
    // 0x06001069  slot 2  RVA 0x02AB1CA8
    public virtual int GetHashCode();
    // 0x0600106A  slot 65535  RVA 0x02AB1CBC
    private static void .cctor();
    // 0x1700033C
    public T all { get; set; }
    // 0x1700033D
    public T opaque { get; set; }
    // 0x1700033E
    public T transparent { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000282
  public sealed struct RenderStateBlock
  {
    // 0x04000830
    UnityEngine.Rendering.BlendState m_BlendState;
    // 0x04000831
    UnityEngine.Rendering.RasterState m_RasterState;
    // 0x04000832
    UnityEngine.Rendering.DepthState m_DepthState;
    // 0x04000833
    UnityEngine.Rendering.StencilState m_StencilState;
    // 0x04000834
    int m_StencilReference;
    // 0x04000835
    UnityEngine.Rendering.RenderStateMask m_Mask;
    // 0x0600106B  slot 65535  RVA 0x02AB2124
    public void .ctor(UnityEngine.Rendering.RenderStateMask mask);
    // 0x0600106C  slot 65535  RVA 0x02AB21F0
    public void set_rasterState(UnityEngine.Rendering.RasterState value);
    // 0x0600106D  slot 65535  RVA 0x02AB21FC
    public void set_depthState(UnityEngine.Rendering.DepthState value);
    // 0x0600106E  slot 65535  RVA 0x02AB2204
    public void set_stencilState(UnityEngine.Rendering.StencilState value);
    // 0x0600106F  slot 65535  RVA 0x02AB2210
    public void set_stencilReference(int value);
    // 0x06001070  slot 65535  RVA 0x02AB2218
    public UnityEngine.Rendering.RenderStateMask get_mask();
    // 0x06001071  slot 65535  RVA 0x02AB2220
    public void set_mask(UnityEngine.Rendering.RenderStateMask value);
    // 0x06001072  slot 4  RVA 0x02AB2228
    public virtual sealed bool Equals(UnityEngine.Rendering.RenderStateBlock other);
    // 0x06001073  slot 0  RVA 0x02AB22D8
    public virtual bool Equals(object obj);
    // 0x06001074  slot 2  RVA 0x02AB2374
    public virtual int GetHashCode();
    // 0x1700033F
    public void rasterState { get; set; }
    // 0x17000340
    public void depthState { get; set; }
    // 0x17000341
    public void stencilState { get; set; }
    // 0x17000342
    public void stencilReference { get; set; }
    // 0x17000343
    public T mask { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000283
  public sealed enum RenderStateMask
  {
    // 0x04000836
    int value__;
    // 0x04000837
    UnityEngine.Rendering.RenderStateMask Nothing;
    // 0x04000838
    UnityEngine.Rendering.RenderStateMask Blend;
    // 0x04000839
    UnityEngine.Rendering.RenderStateMask Raster;
    // 0x0400083A
    UnityEngine.Rendering.RenderStateMask Depth;
    // 0x0400083B
    UnityEngine.Rendering.RenderStateMask Stencil;
    // 0x0400083C
    UnityEngine.Rendering.RenderStateMask Everything;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000284
  public sealed struct RenderTargetBlendState
  {
    // 0x0400083D
    byte m_WriteMask;
    // 0x0400083E
    byte m_SourceColorBlendMode;
    // 0x0400083F
    byte m_DestinationColorBlendMode;
    // 0x04000840
    byte m_SourceAlphaBlendMode;
    // 0x04000841
    byte m_DestinationAlphaBlendMode;
    // 0x04000842
    byte m_ColorBlendOperation;
    // 0x04000843
    byte m_AlphaBlendOperation;
    // 0x04000844
    byte m_Padding;
    // 0x06001075  slot 65535  RVA 0x02AB2464
    public static UnityEngine.Rendering.RenderTargetBlendState get_defaultValue();
    // 0x06001076  slot 65535  RVA 0x02AB2470
    public void .ctor(UnityEngine.Rendering.ColorWriteMask writeMask, UnityEngine.Rendering.BlendMode sourceColorBlendMode, UnityEngine.Rendering.BlendMode destinationColorBlendMode, UnityEngine.Rendering.BlendMode sourceAlphaBlendMode, UnityEngine.Rendering.BlendMode destinationAlphaBlendMode, UnityEngine.Rendering.BlendOp colorBlendOperation, UnityEngine.Rendering.BlendOp alphaBlendOperation);
    // 0x06001077  slot 4  RVA 0x02AB2494
    public virtual sealed bool Equals(UnityEngine.Rendering.RenderTargetBlendState other);
    // 0x06001078  slot 0  RVA 0x02AB2508
    public virtual bool Equals(object obj);
    // 0x06001079  slot 2  RVA 0x02AB2590
    public virtual int GetHashCode();
    // 0x17000344
    public T defaultValue { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000285
  public sealed struct ScriptableRenderContext
  {
    // 0x04000845
    UnityEngine.Rendering.ShaderTagId kRenderTypeTag;
    // 0x04000846
    System.IntPtr m_Ptr;
    // 0x0600107A  slot 65535  RVA 0x0362471C
    private static void Internal_RenderOcclusionDepthBufferAsync(UnityEngine.Rendering.ScriptableCullingParameters parameters);
    // 0x0600107B  slot 65535  RVA 0x0362475C
    private static void Internal_Cull(UnityEngine.Rendering.ScriptableCullingParameters parameters, UnityEngine.Rendering.ScriptableRenderContext renderLoop, System.IntPtr results);
    // 0x0600107C  slot 65535  RVA 0x03624850
    internal static void InitializeSortSettings(UnityEngine.Camera camera, UnityEngine.Rendering.SortingSettings sortingSettings);
    // 0x0600107D  slot 65535  RVA 0x036248A0
    private void Submit_Internal();
    // 0x0600107E  slot 65535  RVA 0x03624960
    private int GetNumberOfCameras_Internal();
    // 0x0600107F  slot 65535  RVA 0x03624A20
    private UnityEngine.Camera GetCamera_Internal(int index);
    // 0x06001080  slot 65535  RVA 0x03624B00
    private void DrawRenderers_Internal(System.IntPtr cullResults, UnityEngine.Rendering.DrawingSettings drawingSettings, UnityEngine.Rendering.FilteringSettings filteringSettings, UnityEngine.Rendering.ShaderTagId tagName, bool isPassTagName, System.IntPtr tagValues, System.IntPtr stateBlocks, int stateCount);
    // 0x06001081  slot 65535  RVA 0x03624C8C
    private void DrawShadows_Internal(System.IntPtr shadowDrawingSettings);
    // 0x06001082  slot 65535  RVA 0x03624D6C
    private void ExecuteCommandBuffer_Internal(UnityEngine.Rendering.CommandBuffer commandBuffer);
    // 0x06001083  slot 65535  RVA 0x03624E4C
    private void ExecuteCommandBufferAsync_Internal(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x06001084  slot 65535  RVA 0x03624F3C
    private void SetupCameraProperties_Internal(UnityEngine.Camera camera, bool stereoSetup, int eye);
    // 0x06001085  slot 65535  RVA 0x0362504C
    private void DrawSkybox_Internal(UnityEngine.Camera camera);
    // 0x06001086  slot 65535  RVA 0x0362512C
    internal void .ctor(System.IntPtr ptr);
    // 0x06001087  slot 65535  RVA 0x03625134
    public void Submit();
    // 0x06001088  slot 65535  RVA 0x03625138
    internal int GetNumberOfCameras();
    // 0x06001089  slot 65535  RVA 0x0362513C
    internal UnityEngine.Camera GetCamera(int index);
    // 0x0600108A  slot 65535  RVA 0x03625140
    public void DrawRenderers(UnityEngine.Rendering.CullingResults cullingResults, UnityEngine.Rendering.DrawingSettings drawingSettings, UnityEngine.Rendering.FilteringSettings filteringSettings);
    // 0x0600108B  slot 65535  RVA 0x036251FC
    public void DrawRenderers(UnityEngine.Rendering.CullingResults cullingResults, UnityEngine.Rendering.DrawingSettings drawingSettings, UnityEngine.Rendering.FilteringSettings filteringSettings, UnityEngine.Rendering.RenderStateBlock stateBlock);
    // 0x0600108C  slot 65535  RVA 0x036252E0
    public void DrawShadows(UnityEngine.Rendering.ShadowDrawingSettings settings);
    // 0x0600108D  slot 65535  RVA 0x03625310
    public void ExecuteCommandBuffer(UnityEngine.Rendering.CommandBuffer commandBuffer);
    // 0x0600108E  slot 65535  RVA 0x0362536C
    public void ExecuteCommandBufferAsync(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x0600108F  slot 65535  RVA 0x036253C8
    public void SetupCameraProperties(UnityEngine.Camera camera, bool stereoSetup);
    // 0x06001090  slot 65535  RVA 0x036253D4
    public void SetupCameraProperties(UnityEngine.Camera camera, bool stereoSetup, int eye);
    // 0x06001091  slot 65535  RVA 0x036253DC
    public void DrawSkybox(UnityEngine.Camera camera);
    // 0x06001092  slot 65535  RVA 0x036253E0
    public static void RenderOcclusionDepthBufferAsync(UnityEngine.Rendering.ScriptableCullingParameters parameters);
    // 0x06001093  slot 65535  RVA 0x03625460
    public UnityEngine.Rendering.CullingResults Cull(UnityEngine.Rendering.ScriptableCullingParameters parameters);
    // 0x06001094  slot 4  RVA 0x03625500
    public virtual sealed bool Equals(UnityEngine.Rendering.ScriptableRenderContext other);
    // 0x06001095  slot 0  RVA 0x03625574
    public virtual bool Equals(object obj);
    // 0x06001096  slot 2  RVA 0x036255FC
    public virtual int GetHashCode();
    // 0x06001097  slot 65535  RVA 0x03625604
    private static void .cctor();
    // 0x06001098  slot 65535  RVA 0x036247F8
    private static void Internal_Cull_Injected(UnityEngine.Rendering.ScriptableCullingParameters parameters, UnityEngine.Rendering.ScriptableRenderContext renderLoop, System.IntPtr results);
    // 0x06001099  slot 65535  RVA 0x03624920
    private static void Submit_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self);
    // 0x0600109A  slot 65535  RVA 0x036249E0
    private static int GetNumberOfCameras_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self);
    // 0x0600109B  slot 65535  RVA 0x03624AB0
    private static UnityEngine.Camera GetCamera_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, int index);
    // 0x0600109C  slot 65535  RVA 0x03624BEC
    private static void DrawRenderers_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, System.IntPtr cullResults, UnityEngine.Rendering.DrawingSettings drawingSettings, UnityEngine.Rendering.FilteringSettings filteringSettings, UnityEngine.Rendering.ShaderTagId tagName, bool isPassTagName, System.IntPtr tagValues, System.IntPtr stateBlocks, int stateCount);
    // 0x0600109D  slot 65535  RVA 0x03624D1C
    private static void DrawShadows_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, System.IntPtr shadowDrawingSettings);
    // 0x0600109E  slot 65535  RVA 0x03624DFC
    private static void ExecuteCommandBuffer_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, UnityEngine.Rendering.CommandBuffer commandBuffer);
    // 0x0600109F  slot 65535  RVA 0x03624EE4
    private static void ExecuteCommandBufferAsync_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Rendering.ComputeQueueType queueType);
    // 0x060010A0  slot 65535  RVA 0x03624FE4
    private static void SetupCameraProperties_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, UnityEngine.Camera camera, bool stereoSetup, int eye);
    // 0x060010A1  slot 65535  RVA 0x036250DC
    private static void DrawSkybox_Internal_Injected(UnityEngine.Rendering.ScriptableRenderContext _unity_self, UnityEngine.Camera camera);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000286
  public sealed struct ShaderTagId
  {
    // 0x04000847
    UnityEngine.Rendering.ShaderTagId none;
    // 0x04000848
    int m_Id;
    // 0x060010A2  slot 65535  RVA 0x03625690
    public void .ctor(string name);
    // 0x060010A3  slot 65535  RVA 0x03626B2C
    internal int get_id();
    // 0x060010A4  slot 65535  RVA 0x03626B34
    internal void set_id(int value);
    // 0x060010A5  slot 65535  RVA 0x03626B3C
    public string get_name();
    // 0x060010A6  slot 0  RVA 0x03626B7C
    public virtual bool Equals(object obj);
    // 0x060010A7  slot 4  RVA 0x03626C00
    public virtual sealed bool Equals(UnityEngine.Rendering.ShaderTagId other);
    // 0x060010A8  slot 2  RVA 0x03626C10
    public virtual int GetHashCode();
    // 0x060010A9  slot 65535  RVA 0x03626C34
    public static bool op_Equality(UnityEngine.Rendering.ShaderTagId tag1, UnityEngine.Rendering.ShaderTagId tag2);
    // 0x060010AA  slot 65535  RVA 0x03626C40
    public static bool op_Inequality(UnityEngine.Rendering.ShaderTagId tag1, UnityEngine.Rendering.ShaderTagId tag2);
    // 0x060010AB  slot 65535  RVA 0x03626CB0
    private static void .cctor();
    // 0x17000345
    public T id { get; set; }
    // 0x17000346
    public T name { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000287
  public sealed struct ShadowDrawingSettings
  {
    // 0x04000849
    UnityEngine.Rendering.CullingResults m_CullingResults;
    // 0x0400084A
    int m_LightIndex;
    // 0x0400084B
    int m_UseRenderingLayerMaskTest;
    // 0x0400084C
    UnityEngine.Rendering.ShadowSplitData m_SplitData;
    // 0x060010AC  slot 65535  RVA 0x03626F18
    public void set_useRenderingLayerMaskTest(bool value);
    // 0x060010AD  slot 65535  RVA 0x03626F24
    public UnityEngine.Rendering.ShadowSplitData get_splitData();
    // 0x060010AE  slot 65535  RVA 0x03626F44
    public void set_splitData(UnityEngine.Rendering.ShadowSplitData value);
    // 0x060010AF  slot 65535  RVA 0x03626F60
    public void .ctor(UnityEngine.Rendering.CullingResults cullingResults, int lightIndex);
    // 0x060010B0  slot 4  RVA 0x03627088
    public virtual sealed bool Equals(UnityEngine.Rendering.ShadowDrawingSettings other);
    // 0x060010B1  slot 0  RVA 0x0362728C
    public virtual bool Equals(object obj);
    // 0x060010B2  slot 2  RVA 0x03627328
    public virtual int GetHashCode();
    // 0x17000347
    public void useRenderingLayerMaskTest { get; set; }
    // 0x17000348
    public T splitData { get; set; }
  }
}

  // token 0x02000289
  public sealed struct <m_CullingPlanes>e__FixedBuffer
  {
    // 0x04000853
    byte FixedElementField;
  }

namespace UnityEngine.Rendering
{
  // token 0x02000288
  public sealed struct ShadowSplitData
  {
    // 0x0400084D
    int maximumCullingPlaneCount;
    // 0x0400084E
    int m_CullingPlaneCount;
    // 0x0400084F
    <m_CullingPlanes>e__FixedBuffer m_CullingPlanes;
    // 0x04000850
    UnityEngine.Vector4 m_CullingSphere;
    // 0x04000851
    float m_ShadowCascadeBlendCullingFactor;
    // 0x04000852
    float m_CullingNearPlane;
    // 0x060010B3  slot 65535  RVA 0x036273BC
    public int get_cullingPlaneCount();
    // 0x060010B4  slot 65535  RVA 0x036273C4
    public UnityEngine.Vector4 get_cullingSphere();
    // 0x060010B5  slot 65535  RVA 0x036273D0
    public void set_cullingSphere(UnityEngine.Vector4 value);
    // 0x060010B6  slot 65535  RVA 0x03626F9C
    public void set_shadowCascadeBlendCullingFactor(float value);
    // 0x060010B7  slot 65535  RVA 0x036273DC
    public UnityEngine.Plane GetCullingPlane(int index);
    // 0x060010B8  slot 4  RVA 0x03627138
    public virtual sealed bool Equals(UnityEngine.Rendering.ShadowSplitData other);
    // 0x060010B9  slot 0  RVA 0x036274DC
    public virtual bool Equals(object obj);
    // 0x060010BA  slot 2  RVA 0x0362738C
    public virtual int GetHashCode();
    // 0x060010BB  slot 65535  RVA 0x03627578
    private static void .cctor();
    // 0x17000349
    public T cullingPlaneCount { get; set; }
    // 0x1700034A
    public T cullingSphere { get; set; }
    // 0x1700034B
    public void shadowCascadeBlendCullingFactor { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200028A
  public sealed enum SortingCriteria
  {
    // 0x04000854
    int value__;
    // 0x04000855
    UnityEngine.Rendering.SortingCriteria None;
    // 0x04000856
    UnityEngine.Rendering.SortingCriteria SortingLayer;
    // 0x04000857
    UnityEngine.Rendering.SortingCriteria RenderQueue;
    // 0x04000858
    UnityEngine.Rendering.SortingCriteria BackToFront;
    // 0x04000859
    UnityEngine.Rendering.SortingCriteria QuantizedFrontToBack;
    // 0x0400085A
    UnityEngine.Rendering.SortingCriteria OptimizeStateChanges;
    // 0x0400085B
    UnityEngine.Rendering.SortingCriteria CanvasOrder;
    // 0x0400085C
    UnityEngine.Rendering.SortingCriteria RendererPriority;
    // 0x0400085D
    UnityEngine.Rendering.SortingCriteria CommonOpaque;
    // 0x0400085E
    UnityEngine.Rendering.SortingCriteria CommonTransparent;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200028B
  public sealed struct SortingLayerRange
  {
    // 0x0400085F
    short m_LowerBound;
    // 0x04000860
    short m_UpperBound;
    // 0x060010BC  slot 65535  RVA 0x03627B1C
    public static UnityEngine.Rendering.SortingLayerRange get_all();
    // 0x060010BD  slot 4  RVA 0x03627B24
    public virtual sealed bool Equals(UnityEngine.Rendering.SortingLayerRange other);
    // 0x060010BE  slot 0  RVA 0x03627B48
    public virtual bool Equals(object obj);
    // 0x060010BF  slot 2  RVA 0x03627BD8
    public virtual int GetHashCode();
    // 0x1700034C
    public T all { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200028C
  public sealed enum DistanceMetric
  {
    // 0x04000861
    int value__;
    // 0x04000862
    UnityEngine.Rendering.DistanceMetric Perspective;
    // 0x04000863
    UnityEngine.Rendering.DistanceMetric Orthographic;
    // 0x04000864
    UnityEngine.Rendering.DistanceMetric CustomAxis;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200028D
  public sealed struct SortingSettings
  {
    // 0x04000865
    UnityEngine.Matrix4x4 m_WorldToCameraMatrix;
    // 0x04000866
    UnityEngine.Vector3 m_CameraPosition;
    // 0x04000867
    UnityEngine.Vector3 m_CustomAxis;
    // 0x04000868
    UnityEngine.Rendering.SortingCriteria m_Criteria;
    // 0x04000869
    UnityEngine.Rendering.DistanceMetric m_DistanceMetric;
    // 0x0400086A
    UnityEngine.Matrix4x4 m_PreviousVPMatrix;
    // 0x0400086B
    UnityEngine.Matrix4x4 m_NonJitteredVPMatrix;
    // 0x060010C0  slot 65535  RVA 0x03627BE0
    public void .ctor(UnityEngine.Camera camera);
    // 0x060010C1  slot 65535  RVA 0x03627C70
    public UnityEngine.Rendering.SortingCriteria get_criteria();
    // 0x060010C2  slot 65535  RVA 0x03627C78
    public void set_criteria(UnityEngine.Rendering.SortingCriteria value);
    // 0x060010C3  slot 4  RVA 0x03627C80
    public virtual sealed bool Equals(UnityEngine.Rendering.SortingSettings other);
    // 0x060010C4  slot 0  RVA 0x03627DF8
    public virtual bool Equals(object obj);
    // 0x060010C5  slot 2  RVA 0x03627E94
    public virtual int GetHashCode();
    // 0x1700034D
    public T criteria { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200028E
  public sealed struct StencilState
  {
    // 0x0400086C
    byte m_Enabled;
    // 0x0400086D
    byte m_ReadMask;
    // 0x0400086E
    byte m_WriteMask;
    // 0x0400086F
    byte m_Padding;
    // 0x04000870
    byte m_CompareFunctionFront;
    // 0x04000871
    byte m_PassOperationFront;
    // 0x04000872
    byte m_FailOperationFront;
    // 0x04000873
    byte m_ZFailOperationFront;
    // 0x04000874
    byte m_CompareFunctionBack;
    // 0x04000875
    byte m_PassOperationBack;
    // 0x04000876
    byte m_FailOperationBack;
    // 0x04000877
    byte m_ZFailOperationBack;
    // 0x060010C6  slot 65535  RVA 0x0362CBF0
    public static UnityEngine.Rendering.StencilState get_defaultValue();
    // 0x060010C7  slot 65535  RVA 0x0362CC50
    public void .ctor(bool enabled, byte readMask, byte writeMask, UnityEngine.Rendering.CompareFunction compareFunction, UnityEngine.Rendering.StencilOp passOperation, UnityEngine.Rendering.StencilOp failOperation, UnityEngine.Rendering.StencilOp zFailOperation);
    // 0x060010C8  slot 65535  RVA 0x0362CC80
    public void .ctor(bool enabled, byte readMask, byte writeMask, UnityEngine.Rendering.CompareFunction compareFunctionFront, UnityEngine.Rendering.StencilOp passOperationFront, UnityEngine.Rendering.StencilOp failOperationFront, UnityEngine.Rendering.StencilOp zFailOperationFront, UnityEngine.Rendering.CompareFunction compareFunctionBack, UnityEngine.Rendering.StencilOp passOperationBack, UnityEngine.Rendering.StencilOp failOperationBack, UnityEngine.Rendering.StencilOp zFailOperationBack);
    // 0x060010C9  slot 65535  RVA 0x0362CD70
    public bool get_enabled();
    // 0x060010CA  slot 65535  RVA 0x0362CDD8
    public void set_enabled(bool value);
    // 0x060010CB  slot 65535  RVA 0x0362CE50
    public void SetCompareFunction(UnityEngine.Rendering.CompareFunction value);
    // 0x060010CC  slot 65535  RVA 0x0362CE6C
    public void SetPassOperation(UnityEngine.Rendering.StencilOp value);
    // 0x060010CD  slot 65535  RVA 0x0362CE88
    public void SetFailOperation(UnityEngine.Rendering.StencilOp value);
    // 0x060010CE  slot 65535  RVA 0x0362CEA4
    public void SetZFailOperation(UnityEngine.Rendering.StencilOp value);
    // 0x060010CF  slot 65535  RVA 0x0362CE5C
    public void set_compareFunctionFront(UnityEngine.Rendering.CompareFunction value);
    // 0x060010D0  slot 65535  RVA 0x0362CE78
    public void set_passOperationFront(UnityEngine.Rendering.StencilOp value);
    // 0x060010D1  slot 65535  RVA 0x0362CE94
    public void set_failOperationFront(UnityEngine.Rendering.StencilOp value);
    // 0x060010D2  slot 65535  RVA 0x0362CEB0
    public void set_zFailOperationFront(UnityEngine.Rendering.StencilOp value);
    // 0x060010D3  slot 65535  RVA 0x0362CE64
    public void set_compareFunctionBack(UnityEngine.Rendering.CompareFunction value);
    // 0x060010D4  slot 65535  RVA 0x0362CE80
    public void set_passOperationBack(UnityEngine.Rendering.StencilOp value);
    // 0x060010D5  slot 65535  RVA 0x0362CE9C
    public void set_failOperationBack(UnityEngine.Rendering.StencilOp value);
    // 0x060010D6  slot 65535  RVA 0x0362CEB8
    public void set_zFailOperationBack(UnityEngine.Rendering.StencilOp value);
    // 0x060010D7  slot 4  RVA 0x0362CEC0
    public virtual sealed bool Equals(UnityEngine.Rendering.StencilState other);
    // 0x060010D8  slot 0  RVA 0x0362CF70
    public virtual bool Equals(object obj);
    // 0x060010D9  slot 2  RVA 0x0362CFFC
    public virtual int GetHashCode();
    // 0x1700034E
    public T defaultValue { get; set; }
    // 0x1700034F
    public T enabled { get; set; }
    // 0x17000350
    public void compareFunctionFront { get; set; }
    // 0x17000351
    public void passOperationFront { get; set; }
    // 0x17000352
    public void failOperationFront { get; set; }
    // 0x17000353
    public void zFailOperationFront { get; set; }
    // 0x17000354
    public void compareFunctionBack { get; set; }
    // 0x17000355
    public void passOperationBack { get; set; }
    // 0x17000356
    public void failOperationBack { get; set; }
    // 0x17000357
    public void zFailOperationBack { get; set; }
  }
}

  // token 0x02000290
  public sealed enum ReflectionProbeModes
  {
    // 0x04000894
    int value__;
    // 0x04000895
    ReflectionProbeModes None;
    // 0x04000896
    ReflectionProbeModes Rotation;
  }

  // token 0x02000291
  public sealed enum LightmapMixedBakeModes
  {
    // 0x04000897
    int value__;
    // 0x04000898
    LightmapMixedBakeModes None;
    // 0x04000899
    LightmapMixedBakeModes IndirectOnly;
    // 0x0400089A
    LightmapMixedBakeModes Subtractive;
    // 0x0400089B
    LightmapMixedBakeModes Shadowmask;
  }

namespace UnityEngine.Rendering
{
  // token 0x0200028F
  public class SupportedRenderingFeatures
  {
    // 0x04000878
    UnityEngine.Rendering.SupportedRenderingFeatures s_Active;
    // 0x04000879
    ReflectionProbeModes <reflectionProbeModes>k__BackingField;
    // 0x0400087A
    LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField;
    // 0x0400087B
    LightmapMixedBakeModes <mixedLightingModes>k__BackingField;
    // 0x0400087C
    UnityEngine.LightmapBakeType <lightmapBakeTypes>k__BackingField;
    // 0x0400087D
    UnityEngine.LightmapsMode <lightmapsModes>k__BackingField;
    // 0x0400087E
    bool <enlighten>k__BackingField;
    // 0x0400087F
    bool <lightProbeProxyVolumes>k__BackingField;
    // 0x04000880
    bool <motionVectors>k__BackingField;
    // 0x04000881
    bool <receiveShadows>k__BackingField;
    // 0x04000882
    bool <reflectionProbes>k__BackingField;
    // 0x04000883
    bool <rendererPriority>k__BackingField;
    // 0x04000884
    bool <terrainDetailUnsupported>k__BackingField;
    // 0x04000885
    bool <rendersUIOverlay>k__BackingField;
    // 0x04000886
    bool <overridesEnvironmentLighting>k__BackingField;
    // 0x04000887
    bool <overridesFog>k__BackingField;
    // 0x04000888
    bool <overridesRealtimeReflectionProbes>k__BackingField;
    // 0x04000889
    bool <overridesOtherLightingSettings>k__BackingField;
    // 0x0400088A
    bool <editableMaterialRenderQueue>k__BackingField;
    // 0x0400088B
    bool <overridesLODBias>k__BackingField;
    // 0x0400088C
    bool <overridesVRS>k__BackingField;
    // 0x0400088D
    bool <overridesMaximumLODLevel>k__BackingField;
    // 0x0400088E
    bool <rendererProbes>k__BackingField;
    // 0x0400088F
    bool <particleSystemInstancing>k__BackingField;
    // 0x04000890
    bool <autoAmbientProbeBaking>k__BackingField;
    // 0x04000891
    bool <autoDefaultReflectionProbeBaking>k__BackingField;
    // 0x04000892
    bool <overridesShadowmask>k__BackingField;
    // 0x04000893
    string <overrideShadowmaskMessage>k__BackingField;
    // 0x060010DA  slot 65535  RVA 0x0362D0F8
    public static UnityEngine.Rendering.SupportedRenderingFeatures get_active();
    // 0x060010DB  slot 65535  RVA 0x0362D244
    public static void set_active(UnityEngine.Rendering.SupportedRenderingFeatures value);
    // 0x060010DC  slot 65535  RVA 0x0362D2AC
    public LightmapMixedBakeModes get_defaultMixedLightingModes();
    // 0x060010DD  slot 65535  RVA 0x0362D2B4
    public LightmapMixedBakeModes get_mixedLightingModes();
    // 0x060010DE  slot 65535  RVA 0x0362D2BC
    public UnityEngine.LightmapBakeType get_lightmapBakeTypes();
    // 0x060010DF  slot 65535  RVA 0x0362D2C4
    public UnityEngine.LightmapsMode get_lightmapsModes();
    // 0x060010E0  slot 65535  RVA 0x0362D2CC
    public bool get_enlighten();
    // 0x060010E1  slot 65535  RVA 0x0362D2D4
    public bool get_rendersUIOverlay();
    // 0x060010E2  slot 65535  RVA 0x0362D2DC
    public bool get_autoAmbientProbeBaking();
    // 0x060010E3  slot 65535  RVA 0x0362D2E4
    public bool get_autoDefaultReflectionProbeBaking();
    // 0x060010E4  slot 65535  RVA 0x0362D2EC
    internal static void FallbackMixedLightingModeByRef(System.IntPtr fallbackModePtr);
    // 0x060010E5  slot 65535  RVA 0x0362D44C
    internal static bool IsMixedLightingModeSupported(UnityEngine.MixedLightingMode mixedMode);
    // 0x060010E6  slot 65535  RVA 0x0362D4C4
    internal static void IsMixedLightingModeSupportedByRef(UnityEngine.MixedLightingMode mixedMode, System.IntPtr isSupportedPtr);
    // 0x060010E7  slot 65535  RVA 0x0362D5F0
    internal static bool IsLightmapBakeTypeSupported(UnityEngine.LightmapBakeType bakeType);
    // 0x060010E8  slot 65535  RVA 0x0362D668
    internal static void IsLightmapBakeTypeSupportedByRef(UnityEngine.LightmapBakeType bakeType, System.IntPtr isSupportedPtr);
    // 0x060010E9  slot 65535  RVA 0x0362D78C
    internal static void IsLightmapsModeSupportedByRef(UnityEngine.LightmapsMode mode, System.IntPtr isSupportedPtr);
    // 0x060010EA  slot 65535  RVA 0x0362D824
    internal static void IsLightmapperSupportedByRef(int lightmapper, System.IntPtr isSupportedPtr);
    // 0x060010EB  slot 65535  RVA 0x0362D8BC
    internal static void IsUIOverlayRenderedBySRP(System.IntPtr isSupportedPtr);
    // 0x060010EC  slot 65535  RVA 0x0362D940
    internal static void IsAutoAmbientProbeBakingSupported(System.IntPtr isSupportedPtr);
    // 0x060010ED  slot 65535  RVA 0x0362D9C4
    internal static void IsAutoDefaultReflectionProbeBakingSupported(System.IntPtr isSupportedPtr);
    // 0x060010EE  slot 65535  RVA 0x0362DA48
    internal static void FallbackLightmapperByRef(System.IntPtr lightmapperPtr);
    // 0x060010EF  slot 65535  RVA 0x0362D1B4
    public void .ctor();
    // 0x060010F0  slot 65535  RVA 0x0362DA68
    private static void .cctor();
    // 0x17000358
    public T active { get; set; }
    // 0x17000359
    public T defaultMixedLightingModes { get; set; }
    // 0x1700035A
    public T mixedLightingModes { get; set; }
    // 0x1700035B
    public T lightmapBakeTypes { get; set; }
    // 0x1700035C
    public T lightmapsModes { get; set; }
    // 0x1700035D
    public T enlighten { get; set; }
    // 0x1700035E
    public T rendersUIOverlay { get; set; }
    // 0x1700035F
    public T autoAmbientProbeBaking { get; set; }
    // 0x17000360
    public T autoDefaultReflectionProbeBaking { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000292
  public sealed struct VisibleLight
  {
    // 0x0400089C
    UnityEngine.LightType m_LightType;
    // 0x0400089D
    UnityEngine.Color m_FinalColor;
    // 0x0400089E
    UnityEngine.Rect m_ScreenRect;
    // 0x0400089F
    UnityEngine.Matrix4x4 m_LocalToWorldMatrix;
    // 0x040008A0
    float m_Range;
    // 0x040008A1
    float m_SpotAngle;
    // 0x040008A2
    int m_InstanceId;
    // 0x040008A3
    UnityEngine.Rendering.VisibleLightFlags m_Flags;
    // 0x060010F1  slot 65535  RVA 0x04EBB048
    public UnityEngine.Light get_light();
    // 0x060010F2  slot 65535  RVA 0x04EBB0E0
    public UnityEngine.LightType get_lightType();
    // 0x060010F3  slot 65535  RVA 0x04EBB0E8
    public UnityEngine.Color get_finalColor();
    // 0x060010F4  slot 65535  RVA 0x04EBB0F4
    public UnityEngine.Matrix4x4 get_localToWorldMatrix();
    // 0x060010F5  slot 65535  RVA 0x04EBB110
    public float get_range();
    // 0x060010F6  slot 65535  RVA 0x04EBB118
    public float get_spotAngle();
    // 0x060010F7  slot 4  RVA 0x04EBB120
    public virtual sealed bool Equals(UnityEngine.Rendering.VisibleLight other);
    // 0x060010F8  slot 0  RVA 0x04EBB224
    public virtual bool Equals(object obj);
    // 0x060010F9  slot 2  RVA 0x04EBB2C0
    public virtual int GetHashCode();
    // 0x17000361
    public T light { get; set; }
    // 0x17000362
    public T lightType { get; set; }
    // 0x17000363
    public T finalColor { get; set; }
    // 0x17000364
    public T localToWorldMatrix { get; set; }
    // 0x17000365
    public T range { get; set; }
    // 0x17000366
    public T spotAngle { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000293
  internal sealed enum VisibleLightFlags
  {
    // 0x040008A4
    int value__;
    // 0x040008A5
    UnityEngine.Rendering.VisibleLightFlags IntersectsNearPlane;
    // 0x040008A6
    UnityEngine.Rendering.VisibleLightFlags IntersectsFarPlane;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000294
  public sealed struct VisibleReflectionProbe
  {
    // 0x040008A7
    UnityEngine.Bounds m_Bounds;
    // 0x040008A8
    UnityEngine.Matrix4x4 m_LocalToWorldMatrix;
    // 0x040008A9
    UnityEngine.Vector4 m_HdrData;
    // 0x040008AA
    UnityEngine.Vector3 m_Center;
    // 0x040008AB
    float m_BlendDistance;
    // 0x040008AC
    int m_Importance;
    // 0x040008AD
    int m_BoxProjection;
    // 0x040008AE
    int m_InstanceId;
    // 0x040008AF
    int m_TextureId;
    // 0x060010FA  slot 4  RVA 0x04EBB360
    public virtual sealed bool Equals(UnityEngine.Rendering.VisibleReflectionProbe other);
    // 0x060010FB  slot 0  RVA 0x04EBB4AC
    public virtual bool Equals(object obj);
    // 0x060010FC  slot 2  RVA 0x04EBB548
    public virtual int GetHashCode();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000295
  public sealed struct VisibleRenderer
  {
    // 0x040008B0
    int m_InstanceId;
    // 0x060010FD  slot 65535  RVA 0x04EBB5F4
    public UnityEngine.Renderer get_renderer();
    // 0x060010FE  slot 4  RVA 0x04EBB6A8
    public virtual sealed bool Equals(UnityEngine.Rendering.VisibleRenderer other);
    // 0x060010FF  slot 0  RVA 0x04EBB6B8
    public virtual bool Equals(object obj);
    // 0x06001100  slot 2  RVA 0x04EBB73C
    public virtual int GetHashCode();
    // 0x17000367
    public T renderer { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000296
  public sealed struct BatchVisibility
  {
    // 0x040008B1
    int offset;
    // 0x040008B2
    int instancesCount;
    // 0x040008B3
    int visibleCount;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000297
  public sealed struct BatchCullingContext
  {
    // 0x040008B4
    Unity.Collections.NativeArray<UnityEngine.Plane> cullingPlanes;
    // 0x040008B5
    Unity.Collections.NativeArray<UnityEngine.Rendering.BatchVisibility> batchVisibility;
    // 0x040008B6
    Unity.Collections.NativeArray<int> visibleIndices;
    // 0x040008B7
    Unity.Collections.NativeArray<int> visibleIndicesY;
    // 0x040008B8
    UnityEngine.Rendering.LODParameters lodParameters;
    // 0x040008B9
    UnityEngine.Matrix4x4 cullingMatrix;
    // 0x040008BA
    float nearPlane;
    // 0x06001101  slot 65535  RVA 0x0323BC90
    internal void .ctor(Unity.Collections.NativeArray<UnityEngine.Plane> inCullingPlanes, Unity.Collections.NativeArray<UnityEngine.Rendering.BatchVisibility> inOutBatchVisibility, Unity.Collections.NativeArray<int> outVisibleIndices, Unity.Collections.NativeArray<int> outVisibleIndicesY, UnityEngine.Rendering.LODParameters inLodParameters, UnityEngine.Matrix4x4 inCullingMatrix, float inNearPlane);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000298
  internal sealed struct BatchRendererCullingOutput
  {
    // 0x040008BB
    Unity.Jobs.JobHandle cullingJobsFence;
    // 0x040008BC
    UnityEngine.Matrix4x4 cullingMatrix;
    // 0x040008BD
    UnityEngine.Plane* cullingPlanes;
    // 0x040008BE
    UnityEngine.Rendering.BatchVisibility* batchVisibility;
    // 0x040008BF
    int* visibleIndices;
    // 0x040008C0
    int* visibleIndicesY;
    // 0x040008C1
    int cullingPlanesCount;
    // 0x040008C2
    int batchVisibilityCount;
    // 0x040008C3
    int visibleIndicesCount;
    // 0x040008C4
    float nearPlane;
  }
}

  // token 0x0200029A
  public sealed class OnPerformCulling : System.MulticastDelegate
  {
    // 0x06001103  slot 65535  RVA 0x04EBC5A0
    public void .ctor(object object, System.IntPtr method);
    // 0x06001104  slot 13  RVA 0x04EBC600
    public virtual Unity.Jobs.JobHandle Invoke(UnityEngine.Rendering.BatchRendererGroup rendererGroup, UnityEngine.Rendering.BatchCullingContext cullingContext);
    // 0x06001105  slot 14  RVA 0x04EBCB14
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Rendering.BatchRendererGroup rendererGroup, UnityEngine.Rendering.BatchCullingContext cullingContext, System.AsyncCallback callback, object object);
    // 0x06001106  slot 15  RVA 0x04EBCBAC
    public virtual Unity.Jobs.JobHandle EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.Rendering
{
  // token 0x02000299
  public class BatchRendererGroup
  {
    // 0x040008C5
    System.IntPtr m_GroupHandle;
    // 0x040008C6
    OnPerformCulling m_PerformCulling;
    // 0x06001102  slot 65535  RVA 0x0323BCE4
    private static void InvokeOnPerformCulling(UnityEngine.Rendering.BatchRendererGroup group, UnityEngine.Rendering.BatchRendererCullingOutput context, UnityEngine.Rendering.LODParameters lodParameters);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200029B
  public sealed struct ShaderKeyword
  {
    // 0x040008C7
    int m_KeywordIndex;
    // 0x06001107  slot 65535  RVA 0x03626A98
    internal static int GetGlobalKeywordIndex(string keyword);
    // 0x06001108  slot 65535  RVA 0x03626AD8
    public void .ctor(string keywordName);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200029C
  public sealed enum ShaderPropertyType
  {
    // 0x040008C8
    int value__;
    // 0x040008C9
    UnityEngine.Rendering.ShaderPropertyType Color;
    // 0x040008CA
    UnityEngine.Rendering.ShaderPropertyType Vector;
    // 0x040008CB
    UnityEngine.Rendering.ShaderPropertyType Float;
    // 0x040008CC
    UnityEngine.Rendering.ShaderPropertyType Range;
    // 0x040008CD
    UnityEngine.Rendering.ShaderPropertyType Texture;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200029D
  public sealed enum ShaderPropertyFlags
  {
    // 0x040008CE
    int value__;
    // 0x040008CF
    UnityEngine.Rendering.ShaderPropertyFlags None;
    // 0x040008D0
    UnityEngine.Rendering.ShaderPropertyFlags HideInInspector;
    // 0x040008D1
    UnityEngine.Rendering.ShaderPropertyFlags PerRendererData;
    // 0x040008D2
    UnityEngine.Rendering.ShaderPropertyFlags NoScaleOffset;
    // 0x040008D3
    UnityEngine.Rendering.ShaderPropertyFlags Normal;
    // 0x040008D4
    UnityEngine.Rendering.ShaderPropertyFlags HDR;
    // 0x040008D5
    UnityEngine.Rendering.ShaderPropertyFlags Gamma;
    // 0x040008D6
    UnityEngine.Rendering.ShaderPropertyFlags NonModifiableTextureData;
    // 0x040008D7
    UnityEngine.Rendering.ShaderPropertyFlags MainTexture;
    // 0x040008D8
    UnityEngine.Rendering.ShaderPropertyFlags MainColor;
  }
}

  // token 0x0200029F
  internal sealed enum Flags
  {
    // 0x040008E2
    int value__;
    // 0x040008E3
    Flags Evaluate;
    // 0x040008E4
    Flags SeekOccured;
    // 0x040008E5
    Flags Loop;
    // 0x040008E6
    Flags Hold;
    // 0x040008E7
    Flags EffectivePlayStateDelayed;
    // 0x040008E8
    Flags EffectivePlayStatePlaying;
  }

  // token 0x020002A0
  public sealed enum EvaluationType
  {
    // 0x040008E9
    int value__;
    // 0x040008EA
    EvaluationType Evaluate;
    // 0x040008EB
    EvaluationType Playback;
  }

namespace UnityEngine.Playables
{
  // token 0x0200029E
  public sealed struct FrameData
  {
    // 0x040008D9
    ulong m_FrameID;
    // 0x040008DA
    double m_DeltaTime;
    // 0x040008DB
    float m_Weight;
    // 0x040008DC
    float m_EffectiveWeight;
    // 0x040008DD
    double m_EffectiveParentDelay;
    // 0x040008DE
    float m_EffectiveParentSpeed;
    // 0x040008DF
    float m_EffectiveSpeed;
    // 0x040008E0
    Flags m_Flags;
    // 0x040008E1
    UnityEngine.Playables.PlayableOutput m_Output;
    // 0x06001109  slot 65535  RVA 0x03A98094
    private bool HasFlags(Flags flag);
    // 0x0600110A  slot 65535  RVA 0x03A980A4
    public ulong get_frameId();
    // 0x0600110B  slot 65535  RVA 0x03A980AC
    public float get_deltaTime();
    // 0x0600110C  slot 65535  RVA 0x03A980B8
    public float get_weight();
    // 0x0600110D  slot 65535  RVA 0x03A980C0
    public float get_effectiveParentSpeed();
    // 0x0600110E  slot 65535  RVA 0x03A980C8
    public float get_effectiveSpeed();
    // 0x0600110F  slot 65535  RVA 0x03A980D0
    public EvaluationType get_evaluationType();
    // 0x06001110  slot 65535  RVA 0x03A980E0
    public bool get_timeLooped();
    // 0x06001111  slot 65535  RVA 0x03A980EC
    public bool get_timeHeld();
    // 0x06001112  slot 65535  RVA 0x03A980F8
    public UnityEngine.Playables.PlayableOutput get_output();
    // 0x06001113  slot 65535  RVA 0x03A98104
    public UnityEngine.Playables.PlayState get_effectivePlayState();
    // 0x17000368
    public T frameId { get; set; }
    // 0x17000369
    public T deltaTime { get; set; }
    // 0x1700036A
    public T weight { get; set; }
    // 0x1700036B
    public T effectiveParentSpeed { get; set; }
    // 0x1700036C
    public T effectiveSpeed { get; set; }
    // 0x1700036D
    public T evaluationType { get; set; }
    // 0x1700036E
    public T timeLooped { get; set; }
    // 0x1700036F
    public T timeHeld { get; set; }
    // 0x17000370
    public T output { get; set; }
    // 0x17000371
    public T effectivePlayState { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A1
  public interface INotification
  {
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A2
  public interface INotificationReceiver
  {
    // 0x06001114  slot 0  no body
    public virtual void OnNotify(UnityEngine.Playables.Playable origin, UnityEngine.Playables.INotification notification, object context);
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A3
  public interface IPlayable
  {
    // 0x06001115  slot 0  no body
    public virtual UnityEngine.Playables.PlayableHandle GetHandle();
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A4
  public interface IPlayableBehaviour
  {
    // 0x06001116  slot 0  no body
    public virtual void OnGraphStart(UnityEngine.Playables.Playable playable);
    // 0x06001117  slot 1  no body
    public virtual void OnGraphStop(UnityEngine.Playables.Playable playable);
    // 0x06001118  slot 2  no body
    public virtual void OnPlayableCreate(UnityEngine.Playables.Playable playable);
    // 0x06001119  slot 3  no body
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x0600111A  slot 4  no body
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600111B  slot 5  no body
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600111C  slot 6  no body
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600111D  slot 7  no body
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A5
  public interface IPlayableOutput
  {
    // 0x0600111E  slot 0  no body
    public virtual UnityEngine.Playables.PlayableOutputHandle GetHandle();
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A6
  public sealed enum DirectorWrapMode
  {
    // 0x040008EC
    int value__;
    // 0x040008ED
    UnityEngine.Playables.DirectorWrapMode Hold;
    // 0x040008EE
    UnityEngine.Playables.DirectorWrapMode Loop;
    // 0x040008EF
    UnityEngine.Playables.DirectorWrapMode None;
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A7
  public sealed struct Playable
  {
    // 0x040008F0
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040008F1
    UnityEngine.Playables.Playable m_NullPlayable;
    // 0x0600111F  slot 65535  RVA 0x02AA3544
    public static UnityEngine.Playables.Playable get_Null();
    // 0x06001120  slot 65535  RVA 0x02AA35A8
    public static UnityEngine.Playables.Playable Create(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x06001121  slot 65535  RVA 0x02AA367C
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x06001122  slot 4  RVA 0x02AA3684
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x06001123  slot 65535  RVA 0x02AA3690
    public System.Type GetPlayableType();
    // 0x06001124  slot 5  RVA 0x02AA3738
    public virtual sealed bool Equals(UnityEngine.Playables.Playable other);
    // 0x06001125  slot 65535  RVA 0x02AA384C
    private static void .cctor();
    // 0x17000372
    public T Null { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A8
  public interface IPlayableAsset
  {
    // 0x06001126  slot 0  no body
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06001127  slot 1  no body
    public virtual double get_duration();
    // 0x17000373
    public T duration { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002A9
  public interface PlayableAsset : UnityEngine.ScriptableObject
  {
    // 0x06001128  slot 6  no body
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06001129  slot 7  RVA 0x02AA392C
    public virtual double get_duration();
    // 0x0600112A  slot 8  RVA 0x02AA3990
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x0600112B  slot 65535  RVA 0x02AA39F4
    internal static void Internal_CreatePlayable(UnityEngine.Playables.PlayableAsset asset, UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, System.IntPtr ptr);
    // 0x0600112C  slot 65535  RVA 0x02AA3ADC
    internal static void Internal_GetPlayableAssetDuration(UnityEngine.Playables.PlayableAsset asset, System.IntPtr ptrToDouble);
    // 0x0600112D  slot 65535  RVA 0x02AA3B10
    protected void .ctor();
    // 0x17000374
    public T duration { get; set; }
    // 0x17000375
    public T outputs { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002AA
  public interface PlayableBehaviour
  {
    // 0x0600112E  slot 65535  RVA 0x02AA3B18
    public void .ctor();
    // 0x0600112F  slot 13  RVA 0x02AA3B20
    public virtual void OnGraphStart(UnityEngine.Playables.Playable playable);
    // 0x06001130  slot 14  RVA 0x02AA3B24
    public virtual void OnGraphStop(UnityEngine.Playables.Playable playable);
    // 0x06001131  slot 15  RVA 0x02AA3B28
    public virtual void OnPlayableCreate(UnityEngine.Playables.Playable playable);
    // 0x06001132  slot 16  RVA 0x02AA3B2C
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06001133  slot 17  RVA 0x02AA3B30
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06001134  slot 18  RVA 0x02AA3B34
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06001135  slot 19  RVA 0x02AA3B38
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06001136  slot 20  RVA 0x02AA3B3C
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06001137  slot 21  RVA 0x02AA3B40
    public virtual object Clone();
  }
}

  // token 0x020002AC
  internal sealed class CreateOutputMethod : System.MulticastDelegate
  {
    // 0x0600113C  slot 65535  RVA 0x04EBE048
    public void .ctor(object object, System.IntPtr method);
    // 0x0600113D  slot 13  RVA 0x04EBE0A8
    public virtual UnityEngine.Playables.PlayableOutput Invoke(UnityEngine.Playables.PlayableGraph graph, string name);
    // 0x0600113E  slot 14  RVA 0x04EBE338
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Playables.PlayableGraph graph, string name, System.AsyncCallback callback, object object);
    // 0x0600113F  slot 15  RVA 0x04EBE3CC
    public virtual UnityEngine.Playables.PlayableOutput EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.Playables
{
  // token 0x020002AB
  public sealed struct PlayableBinding
  {
    // 0x040008F2
    string m_StreamName;
    // 0x040008F3
    UnityEngine.Object m_SourceObject;
    // 0x040008F4
    System.Type m_SourceBindingType;
    // 0x040008F5
    CreateOutputMethod m_CreateOutputMethod;
    // 0x040008F6
    UnityEngine.Playables.PlayableBinding[] None;
    // 0x040008F7
    double DefaultDuration;
    // 0x06001138  slot 65535  RVA 0x02AA3B48
    public UnityEngine.Object get_sourceObject();
    // 0x06001139  slot 65535  RVA 0x02AA3B50
    internal UnityEngine.Playables.PlayableOutput CreateOutput(UnityEngine.Playables.PlayableGraph graph);
    // 0x0600113A  slot 65535  RVA 0x02AA3C48
    internal static UnityEngine.Playables.PlayableBinding CreateInternal(string name, UnityEngine.Object sourceObject, System.Type sourceType, CreateOutputMethod createFunction);
    // 0x0600113B  slot 65535  RVA 0x02AA3C54
    private static void .cctor();
    // 0x17000376
    public T sourceObject { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002AD
  public sealed enum PlayableTraversalMode
  {
    // 0x040008F8
    int value__;
    // 0x040008F9
    UnityEngine.Playables.PlayableTraversalMode Mix;
    // 0x040008FA
    UnityEngine.Playables.PlayableTraversalMode Passthrough;
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002AE
  public sealed interface PlayableExtensions
  {
    // 0x06001140  slot 65535  no body
    public static bool IsNull(U playable);
    // 0x06001141  slot 65535  no body
    public static bool IsValid(U playable);
    // 0x06001142  slot 65535  no body
    public static void Destroy(U playable);
    // 0x06001143  slot 65535  no body
    public static UnityEngine.Playables.PlayableGraph GetGraph(U playable);
    // 0x06001144  slot 65535  no body
    public static UnityEngine.Playables.PlayState GetPlayState(U playable);
    // 0x06001145  slot 65535  no body
    public static void Play(U playable);
    // 0x06001146  slot 65535  no body
    public static void Pause(U playable);
    // 0x06001147  slot 65535  no body
    public static void SetSpeed(U playable, double value);
    // 0x06001148  slot 65535  no body
    public static double GetSpeed(U playable);
    // 0x06001149  slot 65535  no body
    public static void SetDuration(U playable, double value);
    // 0x0600114A  slot 65535  no body
    public static double GetDuration(U playable);
    // 0x0600114B  slot 65535  no body
    public static void SetTime(U playable, double value);
    // 0x0600114C  slot 65535  no body
    public static double GetTime(U playable);
    // 0x0600114D  slot 65535  no body
    public static double GetPreviousTime(U playable);
    // 0x0600114E  slot 65535  no body
    public static bool IsDone(U playable);
    // 0x0600114F  slot 65535  no body
    public static void SetPropagateSetTime(U playable, bool value);
    // 0x06001150  slot 65535  no body
    public static void SetInputCount(U playable, int value);
    // 0x06001151  slot 65535  no body
    public static int GetInputCount(U playable);
    // 0x06001152  slot 65535  no body
    public static UnityEngine.Playables.Playable GetInput(U playable, int inputPort);
    // 0x06001153  slot 65535  no body
    public static void SetInputWeight(U playable, int inputIndex, float weight);
    // 0x06001154  slot 65535  no body
    public static void SetInputWeight(U playable, V input, float weight);
    // 0x06001155  slot 65535  no body
    public static float GetInputWeight(U playable, int inputIndex);
    // 0x06001156  slot 65535  no body
    public static void SetTraversalMode(U playable, UnityEngine.Playables.PlayableTraversalMode mode);
    // 0x06001157  slot 65535  no body
    internal static UnityEngine.Playables.DirectorWrapMode GetTimeWrapMode(U playable);
    // 0x06001158  slot 65535  no body
    internal static void SetTimeWrapMode(U playable, UnityEngine.Playables.DirectorWrapMode value);
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002AF
  public sealed enum DirectorUpdateMode
  {
    // 0x040008FB
    int value__;
    // 0x040008FC
    UnityEngine.Playables.DirectorUpdateMode DSPClock;
    // 0x040008FD
    UnityEngine.Playables.DirectorUpdateMode GameTime;
    // 0x040008FE
    UnityEngine.Playables.DirectorUpdateMode UnscaledGameTime;
    // 0x040008FF
    UnityEngine.Playables.DirectorUpdateMode Manual;
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B0
  public sealed struct PlayableGraph
  {
    // 0x04000900
    System.IntPtr m_Handle;
    // 0x04000901
    uint m_Version;
    // 0x06001159  slot 65535  RVA 0x02AA3CD0
    public UnityEngine.Playables.Playable GetRootPlayable(int index);
    // 0x0600115A  slot 65535  no body
    public bool Connect(U source, int sourceOutputPort, V destination, int destinationInputPort);
    // 0x0600115B  slot 65535  no body
    public void Disconnect(U input, int inputPort);
    // 0x0600115C  slot 65535  no body
    public void DestroyPlayable(U playable);
    // 0x0600115D  slot 65535  RVA 0x02AA3D3C
    public void Evaluate();
    // 0x0600115E  slot 65535  RVA 0x02AA3DD0
    public static UnityEngine.Playables.PlayableGraph Create(string name);
    // 0x0600115F  slot 65535  RVA 0x02AA3E78
    public void Destroy();
    // 0x06001160  slot 65535  RVA 0x02AA3EF8
    public bool IsValid();
    // 0x06001161  slot 65535  RVA 0x02AA3F78
    public bool IsPlaying();
    // 0x06001162  slot 65535  RVA 0x02AA3FF8
    public void Play();
    // 0x06001163  slot 65535  RVA 0x02AA4078
    public void Stop();
    // 0x06001164  slot 65535  RVA 0x02AA3D80
    public void Evaluate(float deltaTime);
    // 0x06001165  slot 65535  RVA 0x02AA4148
    public void SetTimeUpdateMode(UnityEngine.Playables.DirectorUpdateMode value);
    // 0x06001166  slot 65535  RVA 0x02AA41E8
    public UnityEngine.IExposedPropertyTable GetResolver();
    // 0x06001167  slot 65535  RVA 0x02AA4268
    public int GetPlayableCount();
    // 0x06001168  slot 65535  RVA 0x02AA42E8
    public int GetRootPlayableCount();
    // 0x06001169  slot 65535  RVA 0x02AA3624
    internal UnityEngine.Playables.PlayableHandle CreatePlayableHandle();
    // 0x0600116A  slot 65535  RVA 0x02AA43B8
    internal bool CreateScriptOutputInternal(string name, UnityEngine.Playables.PlayableOutputHandle handle);
    // 0x0600116B  slot 65535  RVA 0x02AA3CD4
    internal UnityEngine.Playables.PlayableHandle GetRootPlayableInternal(int index);
    // 0x0600116C  slot 65535  RVA 0x02AA44C0
    private bool ConnectInternal(UnityEngine.Playables.PlayableHandle source, int sourceOutputPort, UnityEngine.Playables.PlayableHandle destination, int destinationInputPort);
    // 0x0600116D  slot 65535  RVA 0x02AA45A8
    private void DisconnectInternal(UnityEngine.Playables.PlayableHandle playable, int inputPort);
    // 0x0600116E  slot 65535  RVA 0x02AA4664
    private void DestroyPlayableInternal(UnityEngine.Playables.PlayableHandle playable);
    // 0x0600116F  slot 65535  RVA 0x02AA3E28
    private static void Create_Injected(string name, UnityEngine.Playables.PlayableGraph ret);
    // 0x06001170  slot 65535  RVA 0x02AA3EB8
    private static void Destroy_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001171  slot 65535  RVA 0x02AA3F38
    private static bool IsValid_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001172  slot 65535  RVA 0x02AA3FB8
    private static bool IsPlaying_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001173  slot 65535  RVA 0x02AA4038
    private static void Play_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001174  slot 65535  RVA 0x02AA40B8
    private static void Stop_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001175  slot 65535  RVA 0x02AA40F8
    private static void Evaluate_Injected(UnityEngine.Playables.PlayableGraph _unity_self, float deltaTime);
    // 0x06001176  slot 65535  RVA 0x02AA4198
    private static void SetTimeUpdateMode_Injected(UnityEngine.Playables.PlayableGraph _unity_self, UnityEngine.Playables.DirectorUpdateMode value);
    // 0x06001177  slot 65535  RVA 0x02AA4228
    private static UnityEngine.IExposedPropertyTable GetResolver_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001178  slot 65535  RVA 0x02AA42A8
    private static int GetPlayableCount_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x06001179  slot 65535  RVA 0x02AA4328
    private static int GetRootPlayableCount_Injected(UnityEngine.Playables.PlayableGraph _unity_self);
    // 0x0600117A  slot 65535  RVA 0x02AA4368
    private static void CreatePlayableHandle_Injected(UnityEngine.Playables.PlayableGraph _unity_self, UnityEngine.Playables.PlayableHandle ret);
    // 0x0600117B  slot 65535  RVA 0x02AA4410
    private static bool CreateScriptOutputInternal_Injected(UnityEngine.Playables.PlayableGraph _unity_self, string name, UnityEngine.Playables.PlayableOutputHandle handle);
    // 0x0600117C  slot 65535  RVA 0x02AA4468
    private static void GetRootPlayableInternal_Injected(UnityEngine.Playables.PlayableGraph _unity_self, int index, UnityEngine.Playables.PlayableHandle ret);
    // 0x0600117D  slot 65535  RVA 0x02AA4538
    private static bool ConnectInternal_Injected(UnityEngine.Playables.PlayableGraph _unity_self, UnityEngine.Playables.PlayableHandle source, int sourceOutputPort, UnityEngine.Playables.PlayableHandle destination, int destinationInputPort);
    // 0x0600117E  slot 65535  RVA 0x02AA460C
    private static void DisconnectInternal_Injected(UnityEngine.Playables.PlayableGraph _unity_self, UnityEngine.Playables.PlayableHandle playable, int inputPort);
    // 0x0600117F  slot 65535  RVA 0x02AA46B8
    private static void DestroyPlayableInternal_Injected(UnityEngine.Playables.PlayableGraph _unity_self, UnityEngine.Playables.PlayableHandle playable);
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B1
  public sealed enum PlayState
  {
    // 0x04000902
    int value__;
    // 0x04000903
    UnityEngine.Playables.PlayState Paused;
    // 0x04000904
    UnityEngine.Playables.PlayState Playing;
    // 0x04000905
    UnityEngine.Playables.PlayState Delayed;
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B2
  public sealed struct PlayableHandle
  {
    // 0x04000906
    System.IntPtr m_Handle;
    // 0x04000907
    uint m_Version;
    // 0x04000908
    UnityEngine.Playables.PlayableHandle m_Null;
    // 0x06001180  slot 65535  no body
    internal T GetObject();
    // 0x06001181  slot 65535  no body
    internal bool IsPlayableOfType();
    // 0x06001182  slot 65535  RVA 0x02AA38C8
    public static UnityEngine.Playables.PlayableHandle get_Null();
    // 0x06001183  slot 65535  RVA 0x02AA4708
    internal UnityEngine.Playables.Playable GetInput(int inputPort);
    // 0x06001184  slot 65535  RVA 0x02AA47B4
    internal bool SetInputWeight(int inputIndex, float weight);
    // 0x06001185  slot 65535  RVA 0x02AA48B8
    internal float GetInputWeight(int inputIndex);
    // 0x06001186  slot 65535  RVA 0x02AA4978
    internal void Destroy();
    // 0x06001187  slot 65535  RVA 0x02AA37B8
    public static bool op_Equality(UnityEngine.Playables.PlayableHandle x, UnityEngine.Playables.PlayableHandle y);
    // 0x06001188  slot 0  RVA 0x02AA4AB0
    public virtual bool Equals(object p);
    // 0x06001189  slot 4  RVA 0x02AA4B38
    public virtual sealed bool Equals(UnityEngine.Playables.PlayableHandle other);
    // 0x0600118A  slot 2  RVA 0x02AA4BC4
    public virtual int GetHashCode();
    // 0x0600118B  slot 65535  RVA 0x02AA4A78
    internal static bool CompareVersion(UnityEngine.Playables.PlayableHandle lhs, UnityEngine.Playables.PlayableHandle rhs);
    // 0x0600118C  slot 65535  RVA 0x02AA47FC
    internal bool CheckInputBounds(int inputIndex);
    // 0x0600118D  slot 65535  RVA 0x02AA4BFC
    internal bool CheckInputBounds(int inputIndex, bool acceptAny);
    // 0x0600118E  slot 65535  RVA 0x02AA4E98
    internal bool IsNull();
    // 0x0600118F  slot 65535  RVA 0x02AA4F58
    internal bool IsValid();
    // 0x06001190  slot 65535  RVA 0x02AA36B8
    internal System.Type GetPlayableType();
    // 0x06001191  slot 65535  RVA 0x02AA5058
    internal void SetScriptInstance(object scriptInstance);
    // 0x06001192  slot 65535  RVA 0x02AA5138
    internal UnityEngine.Playables.PlayState GetPlayState();
    // 0x06001193  slot 65535  RVA 0x02AA51F8
    internal void Play();
    // 0x06001194  slot 65535  RVA 0x02AA52B8
    internal void Pause();
    // 0x06001195  slot 65535  RVA 0x02AA5378
    internal double GetSpeed();
    // 0x06001196  slot 65535  RVA 0x02AA5438
    internal void SetSpeed(double value);
    // 0x06001197  slot 65535  RVA 0x02AA5518
    internal double GetTime();
    // 0x06001198  slot 65535  RVA 0x02AA55D8
    internal void SetTime(double value);
    // 0x06001199  slot 65535  RVA 0x02AA56B8
    internal bool IsDone();
    // 0x0600119A  slot 65535  RVA 0x02AA5778
    internal double GetDuration();
    // 0x0600119B  slot 65535  RVA 0x02AA5838
    internal void SetDuration(double value);
    // 0x0600119C  slot 65535  RVA 0x02AA5918
    internal void SetPropagateSetTime(bool value);
    // 0x0600119D  slot 65535  RVA 0x02AA49E0
    internal UnityEngine.Playables.PlayableGraph GetGraph();
    // 0x0600119E  slot 65535  RVA 0x02AA4E18
    internal int GetInputCount();
    // 0x0600119F  slot 65535  RVA 0x02AA5A88
    internal void SetInputCount(int value);
    // 0x060011A0  slot 65535  RVA 0x02AA5B68
    internal void SetInputWeight(UnityEngine.Playables.PlayableHandle input, float weight);
    // 0x060011A1  slot 65535  RVA 0x02AA5C6C
    internal double GetPreviousTime();
    // 0x060011A2  slot 65535  RVA 0x02AA5D2C
    internal void SetTraversalMode(UnityEngine.Playables.PlayableTraversalMode mode);
    // 0x060011A3  slot 65535  RVA 0x02AA5E0C
    internal UnityEngine.Playables.DirectorWrapMode GetTimeWrapMode();
    // 0x060011A4  slot 65535  RVA 0x02AA5ECC
    internal void SetTimeWrapMode(UnityEngine.Playables.DirectorWrapMode mode);
    // 0x060011A5  slot 65535  RVA 0x02AA5FAC
    private object GetScriptInstance();
    // 0x060011A6  slot 65535  RVA 0x02AA470C
    private UnityEngine.Playables.PlayableHandle GetInputHandle(int index);
    // 0x060011A7  slot 65535  RVA 0x02AA4818
    private void SetInputWeightFromIndex(int index, float weight);
    // 0x060011A8  slot 65535  RVA 0x02AA48E8
    private float GetInputWeightFromIndex(int index);
    // 0x060011A9  slot 65535  RVA 0x02AA6174
    private static void .cctor();
    // 0x060011AA  slot 65535  RVA 0x02AA4F18
    private static bool IsNull_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011AB  slot 65535  RVA 0x02AA4FD8
    private static bool IsValid_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011AC  slot 65535  RVA 0x02AA5018
    private static System.Type GetPlayableType_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011AD  slot 65535  RVA 0x02AA50E8
    private static void SetScriptInstance_Injected(UnityEngine.Playables.PlayableHandle _unity_self, object scriptInstance);
    // 0x060011AE  slot 65535  RVA 0x02AA51B8
    private static UnityEngine.Playables.PlayState GetPlayState_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011AF  slot 65535  RVA 0x02AA5278
    private static void Play_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011B0  slot 65535  RVA 0x02AA5338
    private static void Pause_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011B1  slot 65535  RVA 0x02AA53F8
    private static double GetSpeed_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011B2  slot 65535  RVA 0x02AA54C8
    private static void SetSpeed_Injected(UnityEngine.Playables.PlayableHandle _unity_self, double value);
    // 0x060011B3  slot 65535  RVA 0x02AA5598
    private static double GetTime_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011B4  slot 65535  RVA 0x02AA5668
    private static void SetTime_Injected(UnityEngine.Playables.PlayableHandle _unity_self, double value);
    // 0x060011B5  slot 65535  RVA 0x02AA5738
    private static bool IsDone_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011B6  slot 65535  RVA 0x02AA57F8
    private static double GetDuration_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011B7  slot 65535  RVA 0x02AA58C8
    private static void SetDuration_Injected(UnityEngine.Playables.PlayableHandle _unity_self, double value);
    // 0x060011B8  slot 65535  RVA 0x02AA59A8
    private static void SetPropagateSetTime_Injected(UnityEngine.Playables.PlayableHandle _unity_self, bool value);
    // 0x060011B9  slot 65535  RVA 0x02AA59F8
    private static void GetGraph_Injected(UnityEngine.Playables.PlayableHandle _unity_self, UnityEngine.Playables.PlayableGraph ret);
    // 0x060011BA  slot 65535  RVA 0x02AA5A48
    private static int GetInputCount_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011BB  slot 65535  RVA 0x02AA5B18
    private static void SetInputCount_Injected(UnityEngine.Playables.PlayableHandle _unity_self, int value);
    // 0x060011BC  slot 65535  RVA 0x02AA5C0C
    private static void SetInputWeight_Injected(UnityEngine.Playables.PlayableHandle _unity_self, UnityEngine.Playables.PlayableHandle input, float weight);
    // 0x060011BD  slot 65535  RVA 0x02AA5CEC
    private static double GetPreviousTime_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011BE  slot 65535  RVA 0x02AA5DBC
    private static void SetTraversalMode_Injected(UnityEngine.Playables.PlayableHandle _unity_self, UnityEngine.Playables.PlayableTraversalMode mode);
    // 0x060011BF  slot 65535  RVA 0x02AA5E8C
    private static UnityEngine.Playables.DirectorWrapMode GetTimeWrapMode_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011C0  slot 65535  RVA 0x02AA5F5C
    private static void SetTimeWrapMode_Injected(UnityEngine.Playables.PlayableHandle _unity_self, UnityEngine.Playables.DirectorWrapMode mode);
    // 0x060011C1  slot 65535  RVA 0x02AA602C
    private static object GetScriptInstance_Injected(UnityEngine.Playables.PlayableHandle _unity_self);
    // 0x060011C2  slot 65535  RVA 0x02AA606C
    private static void GetInputHandle_Injected(UnityEngine.Playables.PlayableHandle _unity_self, int index, UnityEngine.Playables.PlayableHandle ret);
    // 0x060011C3  slot 65535  RVA 0x02AA60C4
    private static void SetInputWeightFromIndex_Injected(UnityEngine.Playables.PlayableHandle _unity_self, int index, float weight);
    // 0x060011C4  slot 65535  RVA 0x02AA6124
    private static float GetInputWeightFromIndex_Injected(UnityEngine.Playables.PlayableHandle _unity_self, int index);
    // 0x17000377
    public T Null { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B3
  public sealed struct PlayableOutput
  {
    // 0x04000909
    UnityEngine.Playables.PlayableOutputHandle m_Handle;
    // 0x0400090A
    UnityEngine.Playables.PlayableOutput m_NullPlayableOutput;
    // 0x060011C5  slot 65535  RVA 0x02AA3BE4
    public static UnityEngine.Playables.PlayableOutput get_Null();
    // 0x060011C6  slot 65535  RVA 0x02AA61C0
    internal void .ctor(UnityEngine.Playables.PlayableOutputHandle handle);
    // 0x060011C7  slot 4  RVA 0x02AA61C8
    public virtual sealed UnityEngine.Playables.PlayableOutputHandle GetHandle();
    // 0x060011C8  slot 65535  no body
    public bool IsPlayableOutputOfType();
    // 0x060011C9  slot 5  RVA 0x02AA61D4
    public virtual sealed bool Equals(UnityEngine.Playables.PlayableOutput other);
    // 0x060011CA  slot 65535  RVA 0x02AA62E8
    private static void .cctor();
    // 0x17000378
    public T Null { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B4
  public sealed interface PlayableOutputExtensions
  {
    // 0x060011CB  slot 65535  no body
    public static void SetReferenceObject(U output, UnityEngine.Object value);
    // 0x060011CC  slot 65535  no body
    public static UnityEngine.Object GetUserData(U output);
    // 0x060011CD  slot 65535  no body
    public static void SetUserData(U output, UnityEngine.Object value);
    // 0x060011CE  slot 65535  no body
    public static UnityEngine.Playables.Playable GetSourcePlayable(U output);
    // 0x060011CF  slot 65535  no body
    public static void SetSourcePlayable(U output, V value);
    // 0x060011D0  slot 65535  no body
    public static void SetSourcePlayable(U output, V value, int port);
    // 0x060011D1  slot 65535  no body
    public static int GetSourceOutputPort(U output);
    // 0x060011D2  slot 65535  no body
    public static void SetWeight(U output, float value);
    // 0x060011D3  slot 65535  no body
    public static void PushNotification(U output, UnityEngine.Playables.Playable origin, UnityEngine.Playables.INotification notification, object context);
    // 0x060011D4  slot 65535  no body
    public static void AddNotificationReceiver(U output, UnityEngine.Playables.INotificationReceiver receiver);
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B5
  public sealed struct PlayableOutputHandle
  {
    // 0x0400090B
    System.IntPtr m_Handle;
    // 0x0400090C
    uint m_Version;
    // 0x0400090D
    UnityEngine.Playables.PlayableOutputHandle m_Null;
    // 0x060011D5  slot 65535  RVA 0x02AA6364
    public static UnityEngine.Playables.PlayableOutputHandle get_Null();
    // 0x060011D6  slot 65535  no body
    internal bool IsPlayableOutputOfType();
    // 0x060011D7  slot 2  RVA 0x02AA63C8
    public virtual int GetHashCode();
    // 0x060011D8  slot 65535  RVA 0x02AA6254
    public static bool op_Equality(UnityEngine.Playables.PlayableOutputHandle lhs, UnityEngine.Playables.PlayableOutputHandle rhs);
    // 0x060011D9  slot 0  RVA 0x02AA6438
    public virtual bool Equals(object p);
    // 0x060011DA  slot 4  RVA 0x02AA64C0
    public virtual sealed bool Equals(UnityEngine.Playables.PlayableOutputHandle other);
    // 0x060011DB  slot 65535  RVA 0x02AA6400
    internal static bool CompareVersion(UnityEngine.Playables.PlayableOutputHandle lhs, UnityEngine.Playables.PlayableOutputHandle rhs);
    // 0x060011DC  slot 65535  RVA 0x02AA654C
    internal bool IsValid();
    // 0x060011DD  slot 65535  RVA 0x02AA660C
    internal System.Type GetPlayableOutputType();
    // 0x060011DE  slot 65535  RVA 0x02AA66CC
    internal void SetReferenceObject(UnityEngine.Object target);
    // 0x060011DF  slot 65535  RVA 0x02AA67AC
    internal UnityEngine.Object GetUserData();
    // 0x060011E0  slot 65535  RVA 0x02AA686C
    internal void SetUserData(UnityEngine.Object target);
    // 0x060011E1  slot 65535  RVA 0x02AA694C
    internal UnityEngine.Playables.PlayableHandle GetSourcePlayable();
    // 0x060011E2  slot 65535  RVA 0x02AA6A34
    internal void SetSourcePlayable(UnityEngine.Playables.PlayableHandle target, int port);
    // 0x060011E3  slot 65535  RVA 0x02AA6B30
    internal int GetSourceOutputPort();
    // 0x060011E4  slot 65535  RVA 0x02AA6BF0
    internal void SetWeight(float weight);
    // 0x060011E5  slot 65535  RVA 0x02AA6CD0
    internal void PushNotification(UnityEngine.Playables.PlayableHandle origin, UnityEngine.Playables.INotification notification, object context);
    // 0x060011E6  slot 65535  RVA 0x02AA6DE4
    internal void AddNotificationReceiver(UnityEngine.Playables.INotificationReceiver receiver);
    // 0x060011E7  slot 65535  RVA 0x02AA6EC4
    private static void .cctor();
    // 0x060011E8  slot 65535  RVA 0x02AA65CC
    private static bool IsValid_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self);
    // 0x060011E9  slot 65535  RVA 0x02AA668C
    private static System.Type GetPlayableOutputType_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self);
    // 0x060011EA  slot 65535  RVA 0x02AA675C
    private static void SetReferenceObject_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, UnityEngine.Object target);
    // 0x060011EB  slot 65535  RVA 0x02AA682C
    private static UnityEngine.Object GetUserData_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self);
    // 0x060011EC  slot 65535  RVA 0x02AA68FC
    private static void SetUserData_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, UnityEngine.Object target);
    // 0x060011ED  slot 65535  RVA 0x02AA69E4
    private static void GetSourcePlayable_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, UnityEngine.Playables.PlayableHandle ret);
    // 0x060011EE  slot 65535  RVA 0x02AA6AD8
    private static void SetSourcePlayable_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, UnityEngine.Playables.PlayableHandle target, int port);
    // 0x060011EF  slot 65535  RVA 0x02AA6BB0
    private static int GetSourceOutputPort_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self);
    // 0x060011F0  slot 65535  RVA 0x02AA6C80
    private static void SetWeight_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, float weight);
    // 0x060011F1  slot 65535  RVA 0x02AA6D7C
    private static void PushNotification_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, UnityEngine.Playables.PlayableHandle origin, UnityEngine.Playables.INotification notification, object context);
    // 0x060011F2  slot 65535  RVA 0x02AA6E74
    private static void AddNotificationReceiver_Injected(UnityEngine.Playables.PlayableOutputHandle _unity_self, UnityEngine.Playables.INotificationReceiver receiver);
    // 0x17000379
    public T Null { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B6
  public sealed struct ScriptPlayable`1
  {
    // 0x0400090E
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x0400090F
    UnityEngine.Playables.ScriptPlayable<T> m_NullPlayable;
    // 0x060011F3  slot 65535  no body
    public static UnityEngine.Playables.ScriptPlayable<T> get_Null();
    // 0x060011F4  slot 65535  no body
    public static UnityEngine.Playables.ScriptPlayable<T> Create(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x060011F5  slot 65535  no body
    public static UnityEngine.Playables.ScriptPlayable<T> Create(UnityEngine.Playables.PlayableGraph graph, T template, int inputCount);
    // 0x060011F6  slot 65535  no body
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, T template, int inputCount);
    // 0x060011F7  slot 65535  no body
    private static object CreateScriptInstance();
    // 0x060011F8  slot 65535  no body
    private static object CloneScriptInstance(UnityEngine.Playables.IPlayableBehaviour source);
    // 0x060011F9  slot 65535  no body
    private static object CloneScriptInstanceFromEngineObject(UnityEngine.Object source);
    // 0x060011FA  slot 65535  no body
    private static object CloneScriptInstanceFromIClonable(System.ICloneable source);
    // 0x060011FB  slot 65535  no body
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060011FC  slot 4  no body
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060011FD  slot 65535  no body
    public T GetBehaviour();
    // 0x060011FE  slot 65535  no body
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Playables.ScriptPlayable<T> playable);
    // 0x060011FF  slot 65535  no body
    public static UnityEngine.Playables.ScriptPlayable<T> op_Explicit(UnityEngine.Playables.Playable playable);
    // 0x06001200  slot 5  no body
    public virtual sealed bool Equals(UnityEngine.Playables.ScriptPlayable<T> other);
    // 0x06001201  slot 65535  no body
    private static void .cctor();
    // 0x1700037A
    public T Null { get; set; }
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B7
  public sealed interface ScriptPlayableBinding
  {
    // 0x06001202  slot 65535  RVA 0x02ABB2E4
    public static UnityEngine.Playables.PlayableBinding Create(string name, UnityEngine.Object key, System.Type type);
    // 0x06001203  slot 65535  RVA 0x02ABB3A8
    private static UnityEngine.Playables.PlayableOutput CreateScriptOutput(UnityEngine.Playables.PlayableGraph graph, string name);
  }
}

namespace UnityEngine.Playables
{
  // token 0x020002B8
  public sealed struct ScriptPlayableOutput
  {
    // 0x04000910
    UnityEngine.Playables.PlayableOutputHandle m_Handle;
    // 0x06001204  slot 65535  RVA 0x02ABB3AC
    public static UnityEngine.Playables.ScriptPlayableOutput Create(UnityEngine.Playables.PlayableGraph graph, string name);
    // 0x06001205  slot 65535  RVA 0x02ABB4B0
    internal void .ctor(UnityEngine.Playables.PlayableOutputHandle handle);
    // 0x06001206  slot 65535  RVA 0x02ABB42C
    public static UnityEngine.Playables.ScriptPlayableOutput get_Null();
    // 0x06001207  slot 4  RVA 0x02ABB56C
    public virtual sealed UnityEngine.Playables.PlayableOutputHandle GetHandle();
    // 0x06001208  slot 65535  RVA 0x02ABB428
    public static UnityEngine.Playables.PlayableOutput op_Implicit(UnityEngine.Playables.ScriptPlayableOutput output);
    // 0x1700037B
    public T Null { get; set; }
  }
}

namespace UnityEngine.Diagnostics
{
  // token 0x020002B9
  public sealed enum ForcedCrashCategory
  {
    // 0x04000911
    int value__;
    // 0x04000912
    UnityEngine.Diagnostics.ForcedCrashCategory AccessViolation;
    // 0x04000913
    UnityEngine.Diagnostics.ForcedCrashCategory FatalError;
    // 0x04000914
    UnityEngine.Diagnostics.ForcedCrashCategory Abort;
    // 0x04000915
    UnityEngine.Diagnostics.ForcedCrashCategory PureVirtualFunction;
    // 0x04000916
    UnityEngine.Diagnostics.ForcedCrashCategory MonoAbort;
  }
}

namespace UnityEngine.Diagnostics
{
  // token 0x020002BA
  public sealed interface Utils
  {
    // 0x06001209  slot 65535  RVA 0x0363A864
    public static void ForceCrash(UnityEngine.Diagnostics.ForcedCrashCategory crashCategory);
  }
}

namespace UnityEngine.Experimental.U2D
{
  // token 0x020002BB
  internal sealed struct SpriteIntermediateRendererInfo
  {
    // 0x04000917
    int SpriteID;
    // 0x04000918
    int TextureID;
    // 0x04000919
    int MaterialID;
    // 0x0400091A
    UnityEngine.Color Color;
    // 0x0400091B
    UnityEngine.Matrix4x4 Transform;
    // 0x0400091C
    UnityEngine.Bounds Bounds;
    // 0x0400091D
    int Layer;
    // 0x0400091E
    int SortingLayer;
    // 0x0400091F
    int SortingOrder;
    // 0x04000920
    ulong SceneCullingMask;
    // 0x04000921
    System.IntPtr IndexData;
    // 0x04000922
    System.IntPtr VertexData;
    // 0x04000923
    int IndexCount;
    // 0x04000924
    int VertexCount;
    // 0x04000925
    int ShaderChannelMask;
  }
}

namespace UnityEngine.Experimental.U2D
{
  // token 0x020002BC
  internal class SpriteRendererGroup
  {
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002BD
  public sealed enum LightType
  {
    // 0x04000926
    byte value__;
    // 0x04000927
    UnityEngine.Experimental.GlobalIllumination.LightType Directional;
    // 0x04000928
    UnityEngine.Experimental.GlobalIllumination.LightType Point;
    // 0x04000929
    UnityEngine.Experimental.GlobalIllumination.LightType Spot;
    // 0x0400092A
    UnityEngine.Experimental.GlobalIllumination.LightType Rectangle;
    // 0x0400092B
    UnityEngine.Experimental.GlobalIllumination.LightType Disc;
    // 0x0400092C
    UnityEngine.Experimental.GlobalIllumination.LightType SpotPyramidShape;
    // 0x0400092D
    UnityEngine.Experimental.GlobalIllumination.LightType SpotBoxShape;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002BE
  public sealed enum LightMode
  {
    // 0x0400092E
    byte value__;
    // 0x0400092F
    UnityEngine.Experimental.GlobalIllumination.LightMode Realtime;
    // 0x04000930
    UnityEngine.Experimental.GlobalIllumination.LightMode Mixed;
    // 0x04000931
    UnityEngine.Experimental.GlobalIllumination.LightMode Baked;
    // 0x04000932
    UnityEngine.Experimental.GlobalIllumination.LightMode Unknown;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002BF
  public sealed enum FalloffType
  {
    // 0x04000933
    byte value__;
    // 0x04000934
    UnityEngine.Experimental.GlobalIllumination.FalloffType InverseSquared;
    // 0x04000935
    UnityEngine.Experimental.GlobalIllumination.FalloffType InverseSquaredNoRangeAttenuation;
    // 0x04000936
    UnityEngine.Experimental.GlobalIllumination.FalloffType Linear;
    // 0x04000937
    UnityEngine.Experimental.GlobalIllumination.FalloffType Legacy;
    // 0x04000938
    UnityEngine.Experimental.GlobalIllumination.FalloffType Undefined;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C0
  public sealed enum AngularFalloffType
  {
    // 0x04000939
    byte value__;
    // 0x0400093A
    UnityEngine.Experimental.GlobalIllumination.AngularFalloffType LUT;
    // 0x0400093B
    UnityEngine.Experimental.GlobalIllumination.AngularFalloffType AnalyticAndInnerAngle;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C1
  public sealed struct LinearColor
  {
    // 0x0400093C
    float m_red;
    // 0x0400093D
    float m_green;
    // 0x0400093E
    float m_blue;
    // 0x0400093F
    float m_intensity;
    // 0x0600120A  slot 65535  RVA 0x03AA114C
    public float get_red();
    // 0x0600120B  slot 65535  RVA 0x03AA1154
    public void set_red(float value);
    // 0x0600120C  slot 65535  RVA 0x03AA120C
    public float get_green();
    // 0x0600120D  slot 65535  RVA 0x03AA1214
    public void set_green(float value);
    // 0x0600120E  slot 65535  RVA 0x03AA12CC
    public float get_blue();
    // 0x0600120F  slot 65535  RVA 0x03AA12D4
    public void set_blue(float value);
    // 0x06001210  slot 65535  RVA 0x03AA0D04
    public static UnityEngine.Experimental.GlobalIllumination.LinearColor Convert(UnityEngine.Color color, float intensity);
    // 0x06001211  slot 65535  RVA 0x03AA273C
    public static UnityEngine.Experimental.GlobalIllumination.LinearColor Black();
    // 0x1700037C
    public T red { get; set; }
    // 0x1700037D
    public T green { get; set; }
    // 0x1700037E
    public T blue { get; set; }
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C2
  public sealed struct DirectionalLight
  {
    // 0x04000940
    int instanceID;
    // 0x04000941
    bool shadow;
    // 0x04000942
    UnityEngine.Experimental.GlobalIllumination.LightMode mode;
    // 0x04000943
    UnityEngine.Vector3 position;
    // 0x04000944
    UnityEngine.Quaternion orientation;
    // 0x04000945
    UnityEngine.Experimental.GlobalIllumination.LinearColor color;
    // 0x04000946
    UnityEngine.Experimental.GlobalIllumination.LinearColor indirectColor;
    // 0x04000947
    float penumbraWidthRadian;
    // 0x04000948
    UnityEngine.Vector3 direction;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C3
  public sealed struct PointLight
  {
    // 0x04000949
    int instanceID;
    // 0x0400094A
    bool shadow;
    // 0x0400094B
    UnityEngine.Experimental.GlobalIllumination.LightMode mode;
    // 0x0400094C
    UnityEngine.Vector3 position;
    // 0x0400094D
    UnityEngine.Quaternion orientation;
    // 0x0400094E
    UnityEngine.Experimental.GlobalIllumination.LinearColor color;
    // 0x0400094F
    UnityEngine.Experimental.GlobalIllumination.LinearColor indirectColor;
    // 0x04000950
    float range;
    // 0x04000951
    float sphereRadius;
    // 0x04000952
    UnityEngine.Experimental.GlobalIllumination.FalloffType falloff;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C4
  public sealed struct SpotLight
  {
    // 0x04000953
    int instanceID;
    // 0x04000954
    bool shadow;
    // 0x04000955
    UnityEngine.Experimental.GlobalIllumination.LightMode mode;
    // 0x04000956
    UnityEngine.Vector3 position;
    // 0x04000957
    UnityEngine.Quaternion orientation;
    // 0x04000958
    UnityEngine.Experimental.GlobalIllumination.LinearColor color;
    // 0x04000959
    UnityEngine.Experimental.GlobalIllumination.LinearColor indirectColor;
    // 0x0400095A
    float range;
    // 0x0400095B
    float sphereRadius;
    // 0x0400095C
    float coneAngle;
    // 0x0400095D
    float innerConeAngle;
    // 0x0400095E
    UnityEngine.Experimental.GlobalIllumination.FalloffType falloff;
    // 0x0400095F
    UnityEngine.Experimental.GlobalIllumination.AngularFalloffType angularFalloff;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C5
  public sealed struct RectangleLight
  {
    // 0x04000960
    int instanceID;
    // 0x04000961
    bool shadow;
    // 0x04000962
    UnityEngine.Experimental.GlobalIllumination.LightMode mode;
    // 0x04000963
    UnityEngine.Vector3 position;
    // 0x04000964
    UnityEngine.Quaternion orientation;
    // 0x04000965
    UnityEngine.Experimental.GlobalIllumination.LinearColor color;
    // 0x04000966
    UnityEngine.Experimental.GlobalIllumination.LinearColor indirectColor;
    // 0x04000967
    float range;
    // 0x04000968
    float width;
    // 0x04000969
    float height;
    // 0x0400096A
    UnityEngine.Experimental.GlobalIllumination.FalloffType falloff;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C6
  public sealed struct DiscLight
  {
    // 0x0400096B
    int instanceID;
    // 0x0400096C
    bool shadow;
    // 0x0400096D
    UnityEngine.Experimental.GlobalIllumination.LightMode mode;
    // 0x0400096E
    UnityEngine.Vector3 position;
    // 0x0400096F
    UnityEngine.Quaternion orientation;
    // 0x04000970
    UnityEngine.Experimental.GlobalIllumination.LinearColor color;
    // 0x04000971
    UnityEngine.Experimental.GlobalIllumination.LinearColor indirectColor;
    // 0x04000972
    float range;
    // 0x04000973
    float radius;
    // 0x04000974
    UnityEngine.Experimental.GlobalIllumination.FalloffType falloff;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C7
  public sealed struct Cookie
  {
    // 0x04000975
    int instanceID;
    // 0x04000976
    float scale;
    // 0x04000977
    UnityEngine.Vector2 sizes;
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C8
  public sealed struct LightDataGI
  {
    // 0x04000978
    int instanceID;
    // 0x04000979
    int cookieID;
    // 0x0400097A
    float cookieScale;
    // 0x0400097B
    UnityEngine.Experimental.GlobalIllumination.LinearColor color;
    // 0x0400097C
    UnityEngine.Experimental.GlobalIllumination.LinearColor indirectColor;
    // 0x0400097D
    UnityEngine.Quaternion orientation;
    // 0x0400097E
    UnityEngine.Vector3 position;
    // 0x0400097F
    float range;
    // 0x04000980
    float coneAngle;
    // 0x04000981
    float innerConeAngle;
    // 0x04000982
    float shape0;
    // 0x04000983
    float shape1;
    // 0x04000984
    UnityEngine.Experimental.GlobalIllumination.LightType type;
    // 0x04000985
    UnityEngine.Experimental.GlobalIllumination.LightMode mode;
    // 0x04000986
    byte shadow;
    // 0x04000987
    UnityEngine.Experimental.GlobalIllumination.FalloffType falloff;
    // 0x06001212  slot 65535  RVA 0x03AA0474
    public void Init(UnityEngine.Experimental.GlobalIllumination.DirectionalLight light, UnityEngine.Experimental.GlobalIllumination.Cookie cookie);
    // 0x06001213  slot 65535  RVA 0x03AA04F0
    public void Init(UnityEngine.Experimental.GlobalIllumination.PointLight light, UnityEngine.Experimental.GlobalIllumination.Cookie cookie);
    // 0x06001214  slot 65535  RVA 0x03AA0568
    public void Init(UnityEngine.Experimental.GlobalIllumination.SpotLight light, UnityEngine.Experimental.GlobalIllumination.Cookie cookie);
    // 0x06001215  slot 65535  RVA 0x03AA05F8
    public void Init(UnityEngine.Experimental.GlobalIllumination.RectangleLight light, UnityEngine.Experimental.GlobalIllumination.Cookie cookie);
    // 0x06001216  slot 65535  RVA 0x03AA0678
    public void Init(UnityEngine.Experimental.GlobalIllumination.DiscLight light, UnityEngine.Experimental.GlobalIllumination.Cookie cookie);
    // 0x06001217  slot 65535  RVA 0x03AA06F0
    public void InitNoBake(int lightInstanceID);
  }
}

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002C9
  public sealed interface LightmapperUtils
  {
    // 0x06001218  slot 65535  RVA 0x03AA0C2C
    public static UnityEngine.Experimental.GlobalIllumination.LightMode Extract(UnityEngine.LightmapBakeType baketype);
    // 0x06001219  slot 65535  RVA 0x03AA0C4C
    public static UnityEngine.Experimental.GlobalIllumination.LinearColor ExtractIndirect(UnityEngine.Light l);
    // 0x0600121A  slot 65535  RVA 0x03AA1038
    public static float ExtractInnerCone(UnityEngine.Light l);
    // 0x0600121B  slot 65535  RVA 0x03AA10BC
    private static UnityEngine.Color ExtractColorTemperature(UnityEngine.Light l);
    // 0x0600121C  slot 65535  RVA 0x03AA10F8
    private static void ApplyColorTemperature(UnityEngine.Color cct, UnityEngine.Experimental.GlobalIllumination.LinearColor lightColor);
    // 0x0600121D  slot 65535  RVA 0x03AA138C
    public static void Extract(UnityEngine.Light l, UnityEngine.Experimental.GlobalIllumination.DirectionalLight dir);
    // 0x0600121E  slot 65535  RVA 0x03AA1594
    public static void Extract(UnityEngine.Light l, UnityEngine.Experimental.GlobalIllumination.PointLight point);
    // 0x0600121F  slot 65535  RVA 0x03AA17D0
    public static void Extract(UnityEngine.Light l, UnityEngine.Experimental.GlobalIllumination.SpotLight spot);
    // 0x06001220  slot 65535  RVA 0x03AA1A50
    public static void Extract(UnityEngine.Light l, UnityEngine.Experimental.GlobalIllumination.RectangleLight rect);
    // 0x06001221  slot 65535  RVA 0x03AA1C8C
    public static void Extract(UnityEngine.Light l, UnityEngine.Experimental.GlobalIllumination.DiscLight disc);
    // 0x06001222  slot 65535  RVA 0x03AA1EC8
    public static void Extract(UnityEngine.Light l, UnityEngine.Experimental.GlobalIllumination.Cookie cookie);
  }
}

  // token 0x020002CB
  public sealed class RequestLightsDelegate : System.MulticastDelegate
  {
    // 0x06001228  slot 65535  RVA 0x04EBDB8C
    public void .ctor(object object, System.IntPtr method);
    // 0x06001229  slot 13  RVA 0x04EBDBEC
    public virtual void Invoke(UnityEngine.Light[] requests, Unity.Collections.NativeArray<UnityEngine.Experimental.GlobalIllumination.LightDataGI> lightsOutput);
    // 0x0600122A  slot 14  RVA 0x04EBDFA4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Light[] requests, Unity.Collections.NativeArray<UnityEngine.Experimental.GlobalIllumination.LightDataGI> lightsOutput, System.AsyncCallback callback, object object);
    // 0x0600122B  slot 15  RVA 0x04EBE03C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x020002CC
  private sealed class <>c
  {
    // 0x0400098A
    <>c <>9;
    // 0x0600122C  slot 65535  RVA 0x04EBD8C0
    private static void .cctor();
    // 0x0600122D  slot 65535  RVA 0x04EBD920
    public void .ctor();
    // 0x0600122E  slot 65535  RVA 0x04EBD928
    internal void <.cctor>b__7_0(UnityEngine.Light[] requests, Unity.Collections.NativeArray<UnityEngine.Experimental.GlobalIllumination.LightDataGI> lightsOutput);
  }

namespace UnityEngine.Experimental.GlobalIllumination
{
  // token 0x020002CA
  public sealed interface Lightmapping
  {
    // 0x04000988
    RequestLightsDelegate s_DefaultDelegate;
    // 0x04000989
    RequestLightsDelegate s_RequestLightsDelegate;
    // 0x06001223  slot 65535  RVA 0x03AA20B0
    public static void SetDelegate(RequestLightsDelegate del);
    // 0x06001224  slot 65535  RVA 0x03AA213C
    public static RequestLightsDelegate GetDelegate();
    // 0x06001225  slot 65535  RVA 0x03AA21A0
    public static void ResetDelegate();
    // 0x06001226  slot 65535  RVA 0x03AA2208
    internal static void RequestLights(UnityEngine.Light[] lights, System.IntPtr outLightsPtr, int outLightsCount);
    // 0x06001227  slot 65535  RVA 0x03AA22D0
    private static void .cctor();
  }
}

namespace UnityEngine.Experimental.Playables
{
  // token 0x020002CD
  public sealed struct CameraPlayable
  {
    // 0x0400098B
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x0600122F  slot 4  RVA 0x03243BF4
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x06001230  slot 5  RVA 0x03243C00
    public virtual sealed bool Equals(UnityEngine.Experimental.Playables.CameraPlayable other);
  }
}

namespace UnityEngine.Experimental.Playables
{
  // token 0x020002CE
  public sealed struct MaterialEffectPlayable
  {
    // 0x0400098C
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x06001231  slot 4  RVA 0x03AA7F74
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x06001232  slot 5  RVA 0x03AA7F80
    public virtual sealed bool Equals(UnityEngine.Experimental.Playables.MaterialEffectPlayable other);
  }
}

namespace UnityEngine.Experimental.Playables
{
  // token 0x020002CF
  public sealed struct TextureMixerPlayable
  {
    // 0x0400098D
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x06001233  slot 4  RVA 0x03633838
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x06001234  slot 5  RVA 0x03633844
    public virtual sealed bool Equals(UnityEngine.Experimental.Playables.TextureMixerPlayable other);
  }
}

namespace UnityEngine.Experimental.Playables
{
  // token 0x020002D0
  public sealed struct TexturePlayableOutput
  {
    // 0x0400098E
    UnityEngine.Playables.PlayableOutputHandle m_Handle;
    // 0x06001235  slot 4  RVA 0x036338C8
    public virtual sealed UnityEngine.Playables.PlayableOutputHandle GetHandle();
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D1
  internal class BuiltinRuntimeReflectionSystem
  {
    // 0x06001236  slot 4  RVA 0x0323DBC4
    public virtual sealed bool TickRealtimeProbes();
    // 0x06001237  slot 5  RVA 0x0323DC2C
    public virtual sealed void Dispose();
    // 0x06001238  slot 65535  RVA 0x0323DC30
    private void Dispose(bool disposing);
    // 0x06001239  slot 65535  RVA 0x0323DBF8
    private static bool BuiltinUpdate();
    // 0x0600123A  slot 65535  RVA 0x0323DC34
    private static UnityEngine.Experimental.Rendering.BuiltinRuntimeReflectionSystem Internal_BuiltinRuntimeReflectionSystem_New();
    // 0x0600123B  slot 65535  RVA 0x0323DC8C
    public void .ctor();
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D2
  public interface IScriptableRuntimeReflectionSystem
  {
    // 0x0600123C  slot 0  no body
    public virtual bool TickRealtimeProbes();
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D3
  public sealed interface ScriptableRuntimeReflectionSystemSettings
  {
    // 0x0400098F
    UnityEngine.Experimental.Rendering.ScriptableRuntimeReflectionSystemWrapper s_Instance;
    // 0x0600123D  slot 65535  RVA 0x036256E4
    private static void set_Internal_ScriptableRuntimeReflectionSystemSettings_system(UnityEngine.Experimental.Rendering.IScriptableRuntimeReflectionSystem value);
    // 0x0600123E  slot 65535  RVA 0x03625860
    private static UnityEngine.Experimental.Rendering.ScriptableRuntimeReflectionSystemWrapper get_Internal_ScriptableRuntimeReflectionSystemSettings_instance();
    // 0x0600123F  slot 65535  RVA 0x036258C4
    private static void ScriptingDirtyReflectionSystemInstance();
    // 0x06001240  slot 65535  RVA 0x036258F8
    private static void .cctor();
    // 0x1700037F
    public void Internal_ScriptableRuntimeReflectionSystemSettings_system { get; set; }
    // 0x17000380
    public T Internal_ScriptableRuntimeReflectionSystemSettings_instance { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D4
  internal class ScriptableRuntimeReflectionSystemWrapper
  {
    // 0x04000990
    UnityEngine.Experimental.Rendering.IScriptableRuntimeReflectionSystem <implementation>k__BackingField;
    // 0x06001241  slot 65535  RVA 0x03625974
    internal UnityEngine.Experimental.Rendering.IScriptableRuntimeReflectionSystem get_implementation();
    // 0x06001242  slot 65535  RVA 0x0362597C
    internal void set_implementation(UnityEngine.Experimental.Rendering.IScriptableRuntimeReflectionSystem value);
    // 0x06001243  slot 65535  RVA 0x03625984
    private void Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes(bool result);
    // 0x06001244  slot 65535  RVA 0x0362596C
    public void .ctor();
    // 0x17000381
    public T implementation { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D5
  public sealed enum TextureCreationFlags
  {
    // 0x04000991
    int value__;
    // 0x04000992
    UnityEngine.Experimental.Rendering.TextureCreationFlags None;
    // 0x04000993
    UnityEngine.Experimental.Rendering.TextureCreationFlags MipChain;
    // 0x04000994
    UnityEngine.Experimental.Rendering.TextureCreationFlags Crunch;
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D6
  public sealed enum FormatUsage
  {
    // 0x04000995
    int value__;
    // 0x04000996
    UnityEngine.Experimental.Rendering.FormatUsage Sample;
    // 0x04000997
    UnityEngine.Experimental.Rendering.FormatUsage Linear;
    // 0x04000998
    UnityEngine.Experimental.Rendering.FormatUsage Sparse;
    // 0x04000999
    UnityEngine.Experimental.Rendering.FormatUsage Render;
    // 0x0400099A
    UnityEngine.Experimental.Rendering.FormatUsage Blend;
    // 0x0400099B
    UnityEngine.Experimental.Rendering.FormatUsage GetPixels;
    // 0x0400099C
    UnityEngine.Experimental.Rendering.FormatUsage SetPixels;
    // 0x0400099D
    UnityEngine.Experimental.Rendering.FormatUsage SetPixels32;
    // 0x0400099E
    UnityEngine.Experimental.Rendering.FormatUsage ReadPixels;
    // 0x0400099F
    UnityEngine.Experimental.Rendering.FormatUsage LoadStore;
    // 0x040009A0
    UnityEngine.Experimental.Rendering.FormatUsage MSAA2x;
    // 0x040009A1
    UnityEngine.Experimental.Rendering.FormatUsage MSAA4x;
    // 0x040009A2
    UnityEngine.Experimental.Rendering.FormatUsage MSAA8x;
    // 0x040009A3
    UnityEngine.Experimental.Rendering.FormatUsage StencilSampling;
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D7
  public sealed enum DefaultFormat
  {
    // 0x040009A4
    int value__;
    // 0x040009A5
    UnityEngine.Experimental.Rendering.DefaultFormat LDR;
    // 0x040009A6
    UnityEngine.Experimental.Rendering.DefaultFormat HDR;
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D8
  public sealed enum GraphicsFormat
  {
    // 0x040009A7
    int value__;
    // 0x040009A8
    UnityEngine.Experimental.Rendering.GraphicsFormat None;
    // 0x040009A9
    UnityEngine.Experimental.Rendering.GraphicsFormat R8_SRGB;
    // 0x040009AA
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8_SRGB;
    // 0x040009AB
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8_SRGB;
    // 0x040009AC
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8A8_SRGB;
    // 0x040009AD
    UnityEngine.Experimental.Rendering.GraphicsFormat R8_UNorm;
    // 0x040009AE
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8_UNorm;
    // 0x040009AF
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8_UNorm;
    // 0x040009B0
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8A8_UNorm;
    // 0x040009B1
    UnityEngine.Experimental.Rendering.GraphicsFormat R8_SNorm;
    // 0x040009B2
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8_SNorm;
    // 0x040009B3
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8_SNorm;
    // 0x040009B4
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8A8_SNorm;
    // 0x040009B5
    UnityEngine.Experimental.Rendering.GraphicsFormat R8_UInt;
    // 0x040009B6
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8_UInt;
    // 0x040009B7
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8_UInt;
    // 0x040009B8
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8A8_UInt;
    // 0x040009B9
    UnityEngine.Experimental.Rendering.GraphicsFormat R8_SInt;
    // 0x040009BA
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8_SInt;
    // 0x040009BB
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8_SInt;
    // 0x040009BC
    UnityEngine.Experimental.Rendering.GraphicsFormat R8G8B8A8_SInt;
    // 0x040009BD
    UnityEngine.Experimental.Rendering.GraphicsFormat R16_UNorm;
    // 0x040009BE
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16_UNorm;
    // 0x040009BF
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16_UNorm;
    // 0x040009C0
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16A16_UNorm;
    // 0x040009C1
    UnityEngine.Experimental.Rendering.GraphicsFormat R16_SNorm;
    // 0x040009C2
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16_SNorm;
    // 0x040009C3
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16_SNorm;
    // 0x040009C4
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16A16_SNorm;
    // 0x040009C5
    UnityEngine.Experimental.Rendering.GraphicsFormat R16_UInt;
    // 0x040009C6
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16_UInt;
    // 0x040009C7
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16_UInt;
    // 0x040009C8
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16A16_UInt;
    // 0x040009C9
    UnityEngine.Experimental.Rendering.GraphicsFormat R16_SInt;
    // 0x040009CA
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16_SInt;
    // 0x040009CB
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16_SInt;
    // 0x040009CC
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16A16_SInt;
    // 0x040009CD
    UnityEngine.Experimental.Rendering.GraphicsFormat R32_UInt;
    // 0x040009CE
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32_UInt;
    // 0x040009CF
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32B32_UInt;
    // 0x040009D0
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32B32A32_UInt;
    // 0x040009D1
    UnityEngine.Experimental.Rendering.GraphicsFormat R32_SInt;
    // 0x040009D2
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32_SInt;
    // 0x040009D3
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32B32_SInt;
    // 0x040009D4
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32B32A32_SInt;
    // 0x040009D5
    UnityEngine.Experimental.Rendering.GraphicsFormat R16_SFloat;
    // 0x040009D6
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16_SFloat;
    // 0x040009D7
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16_SFloat;
    // 0x040009D8
    UnityEngine.Experimental.Rendering.GraphicsFormat R16G16B16A16_SFloat;
    // 0x040009D9
    UnityEngine.Experimental.Rendering.GraphicsFormat R32_SFloat;
    // 0x040009DA
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32_SFloat;
    // 0x040009DB
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32B32_SFloat;
    // 0x040009DC
    UnityEngine.Experimental.Rendering.GraphicsFormat R32G32B32A32_SFloat;
    // 0x040009DD
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8_SRGB;
    // 0x040009DE
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8A8_SRGB;
    // 0x040009DF
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8_UNorm;
    // 0x040009E0
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8A8_UNorm;
    // 0x040009E1
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8_SNorm;
    // 0x040009E2
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8A8_SNorm;
    // 0x040009E3
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8_UInt;
    // 0x040009E4
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8A8_UInt;
    // 0x040009E5
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8_SInt;
    // 0x040009E6
    UnityEngine.Experimental.Rendering.GraphicsFormat B8G8R8A8_SInt;
    // 0x040009E7
    UnityEngine.Experimental.Rendering.GraphicsFormat R4G4B4A4_UNormPack16;
    // 0x040009E8
    UnityEngine.Experimental.Rendering.GraphicsFormat B4G4R4A4_UNormPack16;
    // 0x040009E9
    UnityEngine.Experimental.Rendering.GraphicsFormat R5G6B5_UNormPack16;
    // 0x040009EA
    UnityEngine.Experimental.Rendering.GraphicsFormat B5G6R5_UNormPack16;
    // 0x040009EB
    UnityEngine.Experimental.Rendering.GraphicsFormat R5G5B5A1_UNormPack16;
    // 0x040009EC
    UnityEngine.Experimental.Rendering.GraphicsFormat B5G5R5A1_UNormPack16;
    // 0x040009ED
    UnityEngine.Experimental.Rendering.GraphicsFormat A1R5G5B5_UNormPack16;
    // 0x040009EE
    UnityEngine.Experimental.Rendering.GraphicsFormat E5B9G9R9_UFloatPack32;
    // 0x040009EF
    UnityEngine.Experimental.Rendering.GraphicsFormat B10G11R11_UFloatPack32;
    // 0x040009F0
    UnityEngine.Experimental.Rendering.GraphicsFormat A2B10G10R10_UNormPack32;
    // 0x040009F1
    UnityEngine.Experimental.Rendering.GraphicsFormat A2B10G10R10_UIntPack32;
    // 0x040009F2
    UnityEngine.Experimental.Rendering.GraphicsFormat A2B10G10R10_SIntPack32;
    // 0x040009F3
    UnityEngine.Experimental.Rendering.GraphicsFormat A2R10G10B10_UNormPack32;
    // 0x040009F4
    UnityEngine.Experimental.Rendering.GraphicsFormat A2R10G10B10_UIntPack32;
    // 0x040009F5
    UnityEngine.Experimental.Rendering.GraphicsFormat A2R10G10B10_SIntPack32;
    // 0x040009F6
    UnityEngine.Experimental.Rendering.GraphicsFormat A2R10G10B10_XRSRGBPack32;
    // 0x040009F7
    UnityEngine.Experimental.Rendering.GraphicsFormat A2R10G10B10_XRUNormPack32;
    // 0x040009F8
    UnityEngine.Experimental.Rendering.GraphicsFormat R10G10B10_XRSRGBPack32;
    // 0x040009F9
    UnityEngine.Experimental.Rendering.GraphicsFormat R10G10B10_XRUNormPack32;
    // 0x040009FA
    UnityEngine.Experimental.Rendering.GraphicsFormat A10R10G10B10_XRSRGBPack32;
    // 0x040009FB
    UnityEngine.Experimental.Rendering.GraphicsFormat A10R10G10B10_XRUNormPack32;
    // 0x040009FC
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_DXT1_SRGB;
    // 0x040009FD
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_DXT1_SRGB;
    // 0x040009FE
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_DXT1_UNorm;
    // 0x040009FF
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_DXT1_UNorm;
    // 0x04000A00
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_DXT3_SRGB;
    // 0x04000A01
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_DXT3_UNorm;
    // 0x04000A02
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_DXT5_SRGB;
    // 0x04000A03
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_DXT5_UNorm;
    // 0x04000A04
    UnityEngine.Experimental.Rendering.GraphicsFormat R_BC4_UNorm;
    // 0x04000A05
    UnityEngine.Experimental.Rendering.GraphicsFormat R_BC4_SNorm;
    // 0x04000A06
    UnityEngine.Experimental.Rendering.GraphicsFormat RG_BC5_UNorm;
    // 0x04000A07
    UnityEngine.Experimental.Rendering.GraphicsFormat RG_BC5_SNorm;
    // 0x04000A08
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_BC6H_UFloat;
    // 0x04000A09
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_BC6H_SFloat;
    // 0x04000A0A
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_BC7_SRGB;
    // 0x04000A0B
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_BC7_UNorm;
    // 0x04000A0C
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_PVRTC_2Bpp_SRGB;
    // 0x04000A0D
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_PVRTC_2Bpp_UNorm;
    // 0x04000A0E
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_PVRTC_4Bpp_SRGB;
    // 0x04000A0F
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_PVRTC_4Bpp_UNorm;
    // 0x04000A10
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_PVRTC_2Bpp_SRGB;
    // 0x04000A11
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_PVRTC_2Bpp_UNorm;
    // 0x04000A12
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_PVRTC_4Bpp_SRGB;
    // 0x04000A13
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_PVRTC_4Bpp_UNorm;
    // 0x04000A14
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_ETC_UNorm;
    // 0x04000A15
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_ETC2_SRGB;
    // 0x04000A16
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_ETC2_UNorm;
    // 0x04000A17
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_A1_ETC2_SRGB;
    // 0x04000A18
    UnityEngine.Experimental.Rendering.GraphicsFormat RGB_A1_ETC2_UNorm;
    // 0x04000A19
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ETC2_SRGB;
    // 0x04000A1A
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ETC2_UNorm;
    // 0x04000A1B
    UnityEngine.Experimental.Rendering.GraphicsFormat R_EAC_UNorm;
    // 0x04000A1C
    UnityEngine.Experimental.Rendering.GraphicsFormat R_EAC_SNorm;
    // 0x04000A1D
    UnityEngine.Experimental.Rendering.GraphicsFormat RG_EAC_UNorm;
    // 0x04000A1E
    UnityEngine.Experimental.Rendering.GraphicsFormat RG_EAC_SNorm;
    // 0x04000A1F
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC4X4_SRGB;
    // 0x04000A20
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC4X4_UNorm;
    // 0x04000A21
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC5X5_SRGB;
    // 0x04000A22
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC5X5_UNorm;
    // 0x04000A23
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC6X6_SRGB;
    // 0x04000A24
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC6X6_UNorm;
    // 0x04000A25
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC8X8_SRGB;
    // 0x04000A26
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC8X8_UNorm;
    // 0x04000A27
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC10X10_SRGB;
    // 0x04000A28
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC10X10_UNorm;
    // 0x04000A29
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC12X12_SRGB;
    // 0x04000A2A
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC12X12_UNorm;
    // 0x04000A2B
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC4X4_UFloat;
    // 0x04000A2C
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC5X5_UFloat;
    // 0x04000A2D
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC6X6_UFloat;
    // 0x04000A2E
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC8X8_UFloat;
    // 0x04000A2F
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC10X10_UFloat;
    // 0x04000A30
    UnityEngine.Experimental.Rendering.GraphicsFormat RGBA_ASTC12X12_UFloat;
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002D9
  public sealed enum RayTracingMode
  {
    // 0x04000A31
    int value__;
    // 0x04000A32
    UnityEngine.Experimental.Rendering.RayTracingMode Off;
    // 0x04000A33
    UnityEngine.Experimental.Rendering.RayTracingMode Static;
    // 0x04000A34
    UnityEngine.Experimental.Rendering.RayTracingMode DynamicTransform;
    // 0x04000A35
    UnityEngine.Experimental.Rendering.RayTracingMode DynamicGeometry;
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x020002DA
  public class GraphicsFormatUtility
  {
    // 0x06001245  slot 65535  RVA 0x03A9C600
    internal static UnityEngine.Experimental.Rendering.GraphicsFormat GetFormat(UnityEngine.Texture texture);
    // 0x06001246  slot 65535  RVA 0x03A9C640
    public static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(UnityEngine.TextureFormat format, bool isSRGB);
    // 0x06001247  slot 65535  RVA 0x03A9C690
    private static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat_Native_TextureFormat(UnityEngine.TextureFormat format, bool isSRGB);
    // 0x06001248  slot 65535  RVA 0x03A9C6E0
    public static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(UnityEngine.RenderTextureFormat format, bool isSRGB);
    // 0x06001249  slot 65535  RVA 0x03A9C730
    private static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(UnityEngine.RenderTextureFormat format, bool isSRGB);
    // 0x0600124A  slot 65535  RVA 0x03A9C780
    public static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(UnityEngine.RenderTextureFormat format, UnityEngine.RenderTextureReadWrite readWrite);
    // 0x0600124B  slot 65535  RVA 0x03A9C7F0
    public static bool IsSRGBFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x0600124C  slot 65535  RVA 0x03A9C830
    public static UnityEngine.Experimental.Rendering.GraphicsFormat GetLinearFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x0600124D  slot 65535  RVA 0x03A9C870
    public static UnityEngine.RenderTextureFormat GetRenderTextureFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x0600124E  slot 65535  RVA 0x03A9C8B0
    public static string GetFormatString(UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x0600124F  slot 65535  RVA 0x03A9C8F0
    internal static bool IsCompressedTextureFormat(UnityEngine.TextureFormat format);
    // 0x06001250  slot 65535  RVA 0x03A9C930
    private static bool CanDecompressFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, bool wholeImage);
    // 0x06001251  slot 65535  RVA 0x03A9C980
    internal static bool CanDecompressFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x06001252  slot 65535  RVA 0x03A9C9C4
    public static bool IsPVRTCFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x06001253  slot 65535  RVA 0x03A9CA04
    public static bool IsCrunchFormat(UnityEngine.TextureFormat format);
    // 0x06001254  slot 65535  RVA 0x03A9CA28
    public static uint GetBlockSize(UnityEngine.Experimental.Rendering.GraphicsFormat format);
  }
}