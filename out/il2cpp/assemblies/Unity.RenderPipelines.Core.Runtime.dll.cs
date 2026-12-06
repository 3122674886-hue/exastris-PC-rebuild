// Unity.RenderPipelines.Core.Runtime.dll (294 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04750738
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x03CEC070
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class IsUnmanagedAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x03CEC078
    public void .ctor();
  }
}

  // token 0x02000005
  public class SceneRenderPipeline : UnityEngine.MonoBehaviour
  {
    // 0x04000001
    UnityEngine.Rendering.RenderPipelineAsset renderPipelineAsset;
    // 0x06000004  slot 65535  RVA 0x0398B8F8
    private void OnEnable();
    // 0x06000005  slot 65535  RVA 0x0398B94C
    private void OnValidate();
    // 0x06000006  slot 65535  RVA 0x0398B9A0
    public void .ctor();
  }

namespace UnityEngine.Experimental.Rendering
{
  // token 0x02000006
  public sealed struct RendererList
  {
    // 0x04000002
    UnityEngine.Rendering.ShaderTagId s_EmptyName;
    // 0x04000003
    UnityEngine.Experimental.Rendering.RendererList nullRendererList;
    // 0x04000004
    bool <isValid>k__BackingField;
    // 0x04000005
    UnityEngine.Rendering.CullingResults cullingResult;
    // 0x04000006
    UnityEngine.Rendering.DrawingSettings drawSettings;
    // 0x04000007
    UnityEngine.Rendering.FilteringSettings filteringSettings;
    // 0x04000008
    System.Nullable<UnityEngine.Rendering.RenderStateBlock> stateBlock;
    // 0x06000007  slot 65535  RVA 0x0398AFC8
    public bool get_isValid();
    // 0x06000008  slot 65535  RVA 0x0398AFD0
    private void set_isValid(bool value);
    // 0x06000009  slot 65535  RVA 0x0398A54C
    public static UnityEngine.Experimental.Rendering.RendererList Create(UnityEngine.Experimental.Rendering.RendererListDesc desc);
    // 0x0600000A  slot 65535  RVA 0x0398B0F4
    private static void .cctor();
    // 0x17000001
    public T isValid { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering
{
  // token 0x02000007
  public sealed struct RendererListDesc
  {
    // 0x04000009
    UnityEngine.Rendering.SortingCriteria sortingCriteria;
    // 0x0400000A
    UnityEngine.Rendering.PerObjectData rendererConfiguration;
    // 0x0400000B
    UnityEngine.Rendering.RenderQueueRange renderQueueRange;
    // 0x0400000C
    System.Nullable<UnityEngine.Rendering.RenderStateBlock> stateBlock;
    // 0x0400000D
    UnityEngine.Material overrideMaterial;
    // 0x0400000E
    bool excludeObjectMotionVectors;
    // 0x0400000F
    int layerMask;
    // 0x04000010
    int overrideMaterialPassIndex;
    // 0x04000011
    UnityEngine.Rendering.CullingResults <cullingResult>k__BackingField;
    // 0x04000012
    UnityEngine.Camera <camera>k__BackingField;
    // 0x04000013
    UnityEngine.Rendering.ShaderTagId <passName>k__BackingField;
    // 0x04000014
    UnityEngine.Rendering.ShaderTagId[] <passNames>k__BackingField;
    // 0x0600000B  slot 65535  RVA 0x0398B184
    internal UnityEngine.Rendering.CullingResults get_cullingResult();
    // 0x0600000C  slot 65535  RVA 0x0398B190
    private void set_cullingResult(UnityEngine.Rendering.CullingResults value);
    // 0x0600000D  slot 65535  RVA 0x0398B198
    internal UnityEngine.Camera get_camera();
    // 0x0600000E  slot 65535  RVA 0x0398B1A0
    internal void set_camera(UnityEngine.Camera value);
    // 0x0600000F  slot 65535  RVA 0x0398B1A8
    internal UnityEngine.Rendering.ShaderTagId get_passName();
    // 0x06000010  slot 65535  RVA 0x0398B1B0
    private void set_passName(UnityEngine.Rendering.ShaderTagId value);
    // 0x06000011  slot 65535  RVA 0x0398B1B8
    internal UnityEngine.Rendering.ShaderTagId[] get_passNames();
    // 0x06000012  slot 65535  RVA 0x0398B1C0
    private void set_passNames(UnityEngine.Rendering.ShaderTagId[] value);
    // 0x06000013  slot 65535  RVA 0x0398B1C8
    public void .ctor(UnityEngine.Rendering.ShaderTagId passName, UnityEngine.Rendering.CullingResults cullingResult, UnityEngine.Camera camera);
    // 0x06000014  slot 65535  RVA 0x0398B228
    public void .ctor(UnityEngine.Rendering.ShaderTagId[] passNames, UnityEngine.Rendering.CullingResults cullingResult, UnityEngine.Camera camera);
    // 0x06000015  slot 65535  RVA 0x0398AFDC
    public bool IsValid();
    // 0x17000002
    public T cullingResult { get; set; }
    // 0x17000003
    public T camera { get; set; }
    // 0x17000004
    public T passName { get; set; }
    // 0x17000005
    public T passNames { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000008
  public sealed enum DepthAccess
  {
    // 0x04000015
    int value__;
    // 0x04000016
    UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess Read;
    // 0x04000017
    UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess Write;
    // 0x04000018
    UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess ReadWrite;
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000009
  public class RenderGraphContext
  {
    // 0x04000019
    UnityEngine.Rendering.ScriptableRenderContext renderContext;
    // 0x0400001A
    UnityEngine.Rendering.CommandBuffer cmd;
    // 0x0400001B
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool renderGraphPool;
    // 0x0400001C
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDefaultResources defaultResources;
    // 0x06000016  slot 65535  RVA 0x03CF5A58
    public void .ctor();
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200000A
  public sealed struct RenderGraphParameters
  {
    // 0x0400001D
    int currentFrameIndex;
    // 0x0400001E
    UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext;
    // 0x0400001F
    UnityEngine.Rendering.CommandBuffer commandBuffer;
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200000B
  internal class RenderGraphDebugParams
  {
    // 0x04000020
    bool clearRenderTargetsAtCreation;
    // 0x04000021
    bool clearRenderTargetsAtRelease;
    // 0x04000022
    bool disablePassCulling;
    // 0x04000023
    bool immediateMode;
    // 0x04000024
    bool logFrameInformation;
    // 0x04000025
    bool logResources;
    // 0x06000017  slot 65535  RVA 0x03CF5AFC
    public void RegisterDebug(string name);
    // 0x06000018  slot 65535  RVA 0x03CF6170
    public void UnRegisterDebug(string name);
    // 0x06000019  slot 65535  RVA 0x03CF5958
    public void .ctor();
    // 0x0600001A  slot 65535  RVA 0x03CFF0FC
    private bool <RegisterDebug>b__6_0();
    // 0x0600001B  slot 65535  RVA 0x03CFF104
    private void <RegisterDebug>b__6_1(bool value);
    // 0x0600001C  slot 65535  RVA 0x03CFF110
    private bool <RegisterDebug>b__6_2();
    // 0x0600001D  slot 65535  RVA 0x03CFF118
    private void <RegisterDebug>b__6_3(bool value);
    // 0x0600001E  slot 65535  RVA 0x03CFF124
    private bool <RegisterDebug>b__6_4();
    // 0x0600001F  slot 65535  RVA 0x03CFF12C
    private void <RegisterDebug>b__6_5(bool value);
    // 0x06000020  slot 65535  RVA 0x03CFF138
    private void <RegisterDebug>b__6_6();
    // 0x06000021  slot 65535  RVA 0x03CFF144
    private void <RegisterDebug>b__6_7();
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200000C
  public sealed class RenderFunc`1 : System.MulticastDelegate
  {
    // 0x06000022  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000023  slot 13  no body
    public virtual void Invoke(PassData data, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext renderGraphContext);
    // 0x06000024  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(PassData data, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext renderGraphContext, System.AsyncCallback callback, object object);
    // 0x06000025  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x0200000E
  public sealed struct PassDebugData
  {
    // 0x04000028
    string name;
    // 0x04000029
    System.Collections.Generic.List<int>[] resourceReadLists;
    // 0x0400002A
    System.Collections.Generic.List<int>[] resourceWriteLists;
    // 0x0400002B
    bool culled;
    // 0x0400002C
    bool generateDebugData;
  }

  // token 0x0200000F
  public sealed struct ResourceDebugData
  {
    // 0x0400002D
    string name;
    // 0x0400002E
    bool imported;
    // 0x0400002F
    int creationPassIndex;
    // 0x04000030
    int releasePassIndex;
    // 0x04000031
    System.Collections.Generic.List<int> consumerList;
    // 0x04000032
    System.Collections.Generic.List<int> producerList;
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200000D
  internal class RenderGraphDebugData
  {
    // 0x04000026
    System.Collections.Generic.List<PassDebugData> passList;
    // 0x04000027
    System.Collections.Generic.List<ResourceDebugData>[] resourceLists;
    // 0x06000026  slot 65535  RVA 0x03CFDF14
    public void Clear();
    // 0x06000027  slot 65535  RVA 0x03CF5A60
    public void .ctor();
  }
}

  // token 0x02000011
  internal sealed struct CompiledResourceInfo
  {
    // 0x0400004B
    System.Collections.Generic.List<int> producers;
    // 0x0400004C
    System.Collections.Generic.List<int> consumers;
    // 0x0400004D
    bool resourceCreated;
    // 0x0400004E
    int refCount;
    // 0x06000069  slot 65535  RVA 0x04ECCE94
    public void Reset();
  }

  // token 0x02000012
  internal sealed struct CompiledPassInfo
  {
    // 0x0400004F
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass pass;
    // 0x04000050
    System.Collections.Generic.List<int>[] resourceCreateList;
    // 0x04000051
    System.Collections.Generic.List<int>[] resourceReleaseList;
    // 0x04000052
    int refCount;
    // 0x04000053
    bool culled;
    // 0x04000054
    bool hasSideEffect;
    // 0x04000055
    int syncToPassIndex;
    // 0x04000056
    int syncFromPassIndex;
    // 0x04000057
    bool needGraphicsFence;
    // 0x04000058
    UnityEngine.Rendering.GraphicsFence fence;
    // 0x04000059
    bool enableAsyncCompute;
    // 0x0600006A  slot 65535  RVA 0x04ECCBDC
    public bool get_allowPassCulling();
    // 0x0600006B  slot 65535  RVA 0x04ECCC3C
    public void Reset(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass pass);
    // 0x17000009
    public T allowPassCulling { get; set; }
  }

  // token 0x02000013
  private class ProfilingScopePassData
  {
    // 0x0400005A
    UnityEngine.Rendering.ProfilingSampler sampler;
    // 0x0600006C  slot 65535  RVA 0x04ECD3C8
    public void .ctor();
  }

  // token 0x02000014
  internal sealed class OnGraphRegisteredDelegate : System.MulticastDelegate
  {
    // 0x0600006D  slot 65535  RVA 0x04ECCFC0
    public void .ctor(object object, System.IntPtr method);
    // 0x0600006E  slot 13  RVA 0x04ECD020
    public virtual void Invoke(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph);
    // 0x0600006F  slot 14  RVA 0x04ECD398
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph graph, System.AsyncCallback callback, object object);
    // 0x06000070  slot 15  RVA 0x04ECD3BC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000015
  private sealed class <>c
  {
    // 0x0400005B
    <>c <>9;
    // 0x0400005C
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderFunc<ProfilingScopePassData> <>9__52_0;
    // 0x0400005D
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderFunc<ProfilingScopePassData> <>9__53_0;
    // 0x06000071  slot 65535  RVA 0x04ECCB1C
    private static void .cctor();
    // 0x06000072  slot 65535  RVA 0x04ECCB7C
    public void .ctor();
    // 0x06000073  slot 65535  RVA 0x04ECCB84
    internal void <BeginProfilingSampler>b__52_0(ProfilingScopePassData data, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext ctx);
    // 0x06000074  slot 65535  RVA 0x04ECCBB0
    internal void <EndProfilingSampler>b__53_0(ProfilingScopePassData data, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext ctx);
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000010
  public class RenderGraph
  {
    // 0x04000033
    int kMaxMRTCount;
    // 0x04000034
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry m_Resources;
    // 0x04000035
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool m_RenderGraphPool;
    // 0x04000036
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass> m_RenderPasses;
    // 0x04000037
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> m_RendererLists;
    // 0x04000038
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugParams m_DebugParameters;
    // 0x04000039
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogger m_Logger;
    // 0x0400003A
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDefaultResources m_DefaultResources;
    // 0x0400003B
    System.Collections.Generic.Dictionary<int, UnityEngine.Rendering.ProfilingSampler> m_DefaultProfilingSamplers;
    // 0x0400003C
    bool m_ExecutionExceptionWasRaised;
    // 0x0400003D
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext m_RenderGraphContext;
    // 0x0400003E
    UnityEngine.Rendering.CommandBuffer m_PreviousCommandBuffer;
    // 0x0400003F
    int m_CurrentImmediatePassIndex;
    // 0x04000040
    System.Collections.Generic.List<int>[] m_ImmediateModeResourceList;
    // 0x04000041
    UnityEngine.Rendering.DynamicArray<CompiledResourceInfo>[] m_CompiledResourcesInfos;
    // 0x04000042
    UnityEngine.Rendering.DynamicArray<CompiledPassInfo> m_CompiledPassInfos;
    // 0x04000043
    System.Collections.Generic.Stack<int> m_CullingStack;
    // 0x04000044
    int m_ExecutionCount;
    // 0x04000045
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData m_RenderGraphDebugData;
    // 0x04000046
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph> s_RegisteredGraphs;
    // 0x04000047
    string <name>k__BackingField;
    // 0x04000048
    bool <requireDebugData>k__BackingField;
    // 0x04000049
    OnGraphRegisteredDelegate onGraphRegistered;
    // 0x0400004A
    OnGraphRegisteredDelegate onGraphUnregistered;
    // 0x06000028  slot 65535  RVA 0x03CF52C4
    public string get_name();
    // 0x06000029  slot 65535  RVA 0x03CF52CC
    private void set_name(string value);
    // 0x0600002A  slot 65535  RVA 0x03CF52D4
    internal static bool get_requireDebugData();
    // 0x0600002B  slot 65535  RVA 0x03CF5338
    internal static void set_requireDebugData(bool value);
    // 0x0600002C  slot 65535  RVA 0x03CF53A4
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDefaultResources get_defaultResources();
    // 0x0600002D  slot 65535  RVA 0x03CF53FC
    public void .ctor(string name);
    // 0x0600002E  slot 65535  RVA 0x03CF605C
    public void Cleanup();
    // 0x0600002F  slot 65535  RVA 0x03CF62B8
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData GetDebugData();
    // 0x06000030  slot 65535  RVA 0x03CF6310
    public void EndFrame();
    // 0x06000031  slot 65535  RVA 0x03CF638C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle ImportTexture(UnityEngine.Rendering.RTHandle rt);
    // 0x06000032  slot 65535  RVA 0x03CF63F8
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle ImportBackbuffer(UnityEngine.Rendering.RenderTargetIdentifier rt);
    // 0x06000033  slot 65535  RVA 0x03CF64AC
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle CreateTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc desc);
    // 0x06000034  slot 65535  RVA 0x03CF651C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle CreateTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x06000035  slot 65535  RVA 0x03CF65D8
    public void CreateTextureIfInvalid(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc desc, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x06000036  slot 65535  RVA 0x03CF6674
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc GetTextureDesc(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x06000037  slot 65535  RVA 0x03CF6710
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle CreateRendererList(UnityEngine.Experimental.Rendering.RendererListDesc desc);
    // 0x06000038  slot 65535  RVA 0x03CF677C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle ImportComputeBuffer(UnityEngine.ComputeBuffer computeBuffer);
    // 0x06000039  slot 65535  RVA 0x03CF67E8
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle CreateComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc desc);
    // 0x0600003A  slot 65535  RVA 0x03CF6858
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle CreateComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle computeBuffer);
    // 0x0600003B  slot 65535  RVA 0x03CF6900
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc GetComputeBufferDesc(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle computeBuffer);
    // 0x0600003C  slot 65535  no body
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder AddRenderPass(string passName, PassData passData, UnityEngine.Rendering.ProfilingSampler sampler);
    // 0x0600003D  slot 65535  no body
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder AddRenderPass(string passName, PassData passData);
    // 0x0600003E  slot 65535  RVA 0x03CF6998
    public void Begin(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphParameters parameters);
    // 0x0600003F  slot 65535  RVA 0x03CF701C
    public void Execute();
    // 0x06000040  slot 65535  RVA 0x03CF873C
    public void BeginProfilingSampler(UnityEngine.Rendering.ProfilingSampler sampler);
    // 0x06000041  slot 65535  RVA 0x03CF8A88
    public void EndProfilingSampler(UnityEngine.Rendering.ProfilingSampler sampler);
    // 0x06000042  slot 65535  RVA 0x03CF8CA8
    internal static System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph> GetRegisteredRenderGraphs();
    // 0x06000043  slot 65535  RVA 0x03CF8D40
    internal UnityEngine.Rendering.DynamicArray<CompiledPassInfo> GetCompiledPassInfos();
    // 0x06000044  slot 65535  RVA 0x03CF8534
    internal void ClearCompiledGraph();
    // 0x06000045  slot 65535  RVA 0x03CF86C4
    private void InvalidateContext();
    // 0x06000046  slot 65535  RVA 0x03CF8F0C
    internal void OnPassAdded(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass pass);
    // 0x06000047  slot 65535  RVA 0x03CF9004
    internal static void add_onGraphRegistered(OnGraphRegisteredDelegate value);
    // 0x06000048  slot 65535  RVA 0x03CF90FC
    internal static void remove_onGraphRegistered(OnGraphRegisteredDelegate value);
    // 0x06000049  slot 65535  RVA 0x03CF91F4
    internal static void add_onGraphUnregistered(OnGraphRegisteredDelegate value);
    // 0x0600004A  slot 65535  RVA 0x03CF92EC
    internal static void remove_onGraphUnregistered(OnGraphRegisteredDelegate value);
    // 0x0600004B  slot 65535  RVA 0x03CF93E4
    private void InitResourceInfosData(UnityEngine.Rendering.DynamicArray<CompiledResourceInfo> resourceInfos, int count);
    // 0x0600004C  slot 65535  RVA 0x03CF94EC
    private void InitializeCompilationData();
    // 0x0600004D  slot 65535  RVA 0x03CF96B8
    private void CountReferences();
    // 0x0600004E  slot 65535  RVA 0x03CF9DC0
    private void CullOutputlessPasses();
    // 0x0600004F  slot 65535  RVA 0x03CFA120
    private void CullUnusedPasses();
    // 0x06000050  slot 65535  RVA 0x03CFACA4
    private void UpdatePassSynchronization(CompiledPassInfo currentPassInfo, CompiledPassInfo producerPassInfo, int currentPassIndex, int lastProducer, int intLastSyncIndex);
    // 0x06000051  slot 65535  RVA 0x03CFAD58
    private void UpdateResourceSynchronization(int lastGraphicsPipeSync, int lastComputePipeSync, int currentPassIndex, CompiledResourceInfo resource);
    // 0x06000052  slot 65535  RVA 0x03CFAF14
    private int GetLatestProducerIndex(int passIndex, CompiledResourceInfo info);
    // 0x06000053  slot 65535  RVA 0x03CFB09C
    private int GetLatestValidReadIndex(CompiledResourceInfo info);
    // 0x06000054  slot 65535  RVA 0x03CFB1D8
    private int GetFirstValidWriteIndex(CompiledResourceInfo info);
    // 0x06000055  slot 65535  RVA 0x03CFB314
    private int GetLatestValidWriteIndex(CompiledResourceInfo info);
    // 0x06000056  slot 65535  RVA 0x03CFB450
    private void UpdateResourceAllocationAndSynchronization();
    // 0x06000057  slot 65535  RVA 0x03CF73F4
    internal void CompileRenderGraph();
    // 0x06000058  slot 65535  RVA 0x03CFBDD8
    private CompiledPassInfo CompilePassImmediatly(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass pass);
    // 0x06000059  slot 65535  RVA 0x03CF8F8C
    private void ExecutePassImmediatly(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass pass);
    // 0x0600005A  slot 65535  RVA 0x03CFC5F4
    private void ExecuteCompiledPass(CompiledPassInfo passInfo, int passIndex);
    // 0x0600005B  slot 65535  RVA 0x03CF746C
    private void ExecuteRenderGraph();
    // 0x0600005C  slot 65535  RVA 0x03CFD448
    private void PreRenderPassSetRenderTargets(CompiledPassInfo passInfo, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext);
    // 0x0600005D  slot 65535  RVA 0x03CFCD34
    private void PreRenderPassExecute(CompiledPassInfo passInfo, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext);
    // 0x0600005E  slot 65535  RVA 0x03CFD0BC
    private void PostRenderPassExecute(CompiledPassInfo passInfo, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext);
    // 0x0600005F  slot 65535  RVA 0x03CF8D98
    private void ClearRenderPasses();
    // 0x06000060  slot 65535  RVA 0x03CF82AC
    private void ReleaseImmediateModeResources();
    // 0x06000061  slot 65535  RVA 0x03CF6DEC
    private void LogFrameInformation();
    // 0x06000062  slot 65535  RVA 0x03CFBC84
    private void LogRendererListsCreation();
    // 0x06000063  slot 65535  RVA 0x03CFCA00
    private void LogRenderPassBegin(CompiledPassInfo passInfo);
    // 0x06000064  slot 65535  RVA 0x03CFA858
    private void LogCulledPasses();
    // 0x06000065  slot 65535  RVA 0x03CFDBF0
    private UnityEngine.Rendering.ProfilingSampler GetDefaultProfilingSampler(string name);
    // 0x06000066  slot 65535  RVA 0x03CFDD18
    private void UpdateImportedResourceLifeTime(ResourceDebugData data, System.Collections.Generic.List<int> passList);
    // 0x06000067  slot 65535  RVA 0x03CF7540
    private void GenerateDebugData();
    // 0x06000068  slot 65535  RVA 0x03CFE0C8
    private static void .cctor();
    // 0x17000006
    public T name { get; set; }
    // 0x17000007
    public T requireDebugData { get; set; }
    // 0x17000008
    public T defaultResources { get; set; }
    // 0x14000001
    public event OnGraphRegisteredDelegate onGraphRegistered;
    // 0x14000002
    public event OnGraphRegisteredDelegate onGraphUnregistered;
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000016
  public sealed struct RenderGraphProfilingScope
  {
    // 0x0400005E
    bool m_Disposed;
    // 0x0400005F
    UnityEngine.Rendering.ProfilingSampler m_Sampler;
    // 0x04000060
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph m_RenderGraph;
    // 0x06000075  slot 65535  RVA 0x03CFFA48
    public void .ctor(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, UnityEngine.Rendering.ProfilingSampler sampler);
    // 0x06000076  slot 4  RVA 0x03CFFA6C
    public virtual sealed void Dispose();
    // 0x06000077  slot 65535  RVA 0x03CFFAC8
    private void Dispose(bool disposing);
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000017
  public sealed struct RenderGraphBuilder
  {
    // 0x04000061
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass m_RenderPass;
    // 0x04000062
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry m_Resources;
    // 0x04000063
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph m_RenderGraph;
    // 0x04000064
    bool m_Disposed;
    // 0x06000078  slot 65535  RVA 0x03CFE168
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle UseColorBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input, int index);
    // 0x06000079  slot 65535  RVA 0x03CFE378
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle UseDepthBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input, UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess flags);
    // 0x0600007A  slot 65535  RVA 0x03CFE4B8
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle ReadTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input);
    // 0x0600007B  slot 65535  RVA 0x03CFE700
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle WriteTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input);
    // 0x0600007C  slot 65535  RVA 0x03CFE868
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle ReadWriteTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle input);
    // 0x0600007D  slot 65535  RVA 0x03CFE908
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle CreateTransientTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc desc);
    // 0x0600007E  slot 65535  RVA 0x03CFEA7C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle CreateTransientTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x0600007F  slot 65535  RVA 0x03CFEB58
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle UseRendererList(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle input);
    // 0x06000080  slot 65535  RVA 0x03CFEC68
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle ReadComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle input);
    // 0x06000081  slot 65535  RVA 0x03CFECE4
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle WriteComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle input);
    // 0x06000082  slot 65535  RVA 0x03CFED74
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle CreateTransientComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc desc);
    // 0x06000083  slot 65535  RVA 0x03CFEE10
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle CreateTransientComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle computebuffer);
    // 0x06000084  slot 65535  no body
    public void SetRenderFunc(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderFunc<PassData> renderFunc);
    // 0x06000085  slot 65535  RVA 0x03CFEEDC
    public void EnableAsyncCompute(bool value);
    // 0x06000086  slot 65535  RVA 0x03CF895C
    public void AllowPassCulling(bool value);
    // 0x06000087  slot 4  RVA 0x03CF8A2C
    public virtual sealed void Dispose();
    // 0x06000088  slot 65535  RVA 0x03CFF088
    internal void .ctor(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass renderPass, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry resources, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph);
    // 0x06000089  slot 65535  RVA 0x03CFF00C
    private void Dispose(bool disposing);
    // 0x0600008A  slot 65535  RVA 0x03CFE210
    private void CheckResource(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x0600008B  slot 65535  RVA 0x03CF89C4
    internal void GenerateDebugData(bool value);
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000018
  public class RenderGraphDefaultResources
  {
    // 0x04000065
    bool m_IsValid;
    // 0x04000066
    UnityEngine.Rendering.RTHandle m_BlackTexture2D;
    // 0x04000067
    UnityEngine.Rendering.RTHandle m_WhiteTexture2D;
    // 0x04000068
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <blackTexture>k__BackingField;
    // 0x04000069
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <whiteTexture>k__BackingField;
    // 0x0400006A
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <clearTextureXR>k__BackingField;
    // 0x0400006B
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <magentaTextureXR>k__BackingField;
    // 0x0400006C
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <blackTextureXR>k__BackingField;
    // 0x0400006D
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <blackTextureArrayXR>k__BackingField;
    // 0x0400006E
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <blackUIntTextureXR>k__BackingField;
    // 0x0400006F
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <blackTexture3DXR>k__BackingField;
    // 0x04000070
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <whiteTextureXR>k__BackingField;
    // 0x0600008C  slot 65535  RVA 0x03CFF150
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_blackTexture();
    // 0x0600008D  slot 65535  RVA 0x03CFF158
    private void set_blackTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x0600008E  slot 65535  RVA 0x03CFF160
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_whiteTexture();
    // 0x0600008F  slot 65535  RVA 0x03CFF168
    private void set_whiteTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x06000090  slot 65535  RVA 0x03CFF170
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_clearTextureXR();
    // 0x06000091  slot 65535  RVA 0x03CFF178
    private void set_clearTextureXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x06000092  slot 65535  RVA 0x03CFF180
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_magentaTextureXR();
    // 0x06000093  slot 65535  RVA 0x03CFF188
    private void set_magentaTextureXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x06000094  slot 65535  RVA 0x03CFF190
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_blackTextureXR();
    // 0x06000095  slot 65535  RVA 0x03CFF198
    private void set_blackTextureXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x06000096  slot 65535  RVA 0x03CFF1A0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_blackTextureArrayXR();
    // 0x06000097  slot 65535  RVA 0x03CFF1A8
    private void set_blackTextureArrayXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x06000098  slot 65535  RVA 0x03CFF1B0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_blackUIntTextureXR();
    // 0x06000099  slot 65535  RVA 0x03CFF1B8
    private void set_blackUIntTextureXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x0600009A  slot 65535  RVA 0x03CFF1C0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_blackTexture3DXR();
    // 0x0600009B  slot 65535  RVA 0x03CFF1C8
    private void set_blackTexture3DXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x0600009C  slot 65535  RVA 0x03CFF1D0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_whiteTextureXR();
    // 0x0600009D  slot 65535  RVA 0x03CFF1D8
    private void set_whiteTextureXR(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x0600009E  slot 65535  RVA 0x03CF59C4
    internal void .ctor();
    // 0x0600009F  slot 65535  RVA 0x03CF6250
    internal void Cleanup();
    // 0x060000A0  slot 65535  RVA 0x03CF6C78
    internal void InitializeForRendering(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph);
    // 0x1700000A
    public T blackTexture { get; set; }
    // 0x1700000B
    public T whiteTexture { get; set; }
    // 0x1700000C
    public T clearTextureXR { get; set; }
    // 0x1700000D
    public T magentaTextureXR { get; set; }
    // 0x1700000E
    public T blackTextureXR { get; set; }
    // 0x1700000F
    public T blackTextureArrayXR { get; set; }
    // 0x17000010
    public TProcessor blackUIntTextureXR { get; set; }
    // 0x17000011
    public FieldType blackTexture3DXR { get; set; }
    // 0x17000012
    public ReturnType whiteTextureXR { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000019
  internal sealed struct RenderGraphLogIndent
  {
    // 0x04000071
    int m_Indentation;
    // 0x04000072
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogger m_Logger;
    // 0x04000073
    bool m_Disposed;
    // 0x060000A1  slot 65535  RVA 0x03CFCD0C
    public void .ctor(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogger logger, int indentation);
    // 0x060000A2  slot 4  RVA 0x03CFD3EC
    public virtual sealed void Dispose();
    // 0x060000A3  slot 65535  RVA 0x03CFF29C
    private void Dispose(bool disposing);
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200001A
  internal class RenderGraphLogger
  {
    // 0x04000074
    System.Text.StringBuilder m_Builder;
    // 0x04000075
    int m_CurrentIndentation;
    // 0x060000A4  slot 65535  RVA 0x03CF6C10
    public void Initialize();
    // 0x060000A5  slot 65535  RVA 0x03CFF1E0
    public void IncrementIndentation(int value);
    // 0x060000A6  slot 65535  RVA 0x03CFF31C
    public void DecrementIndentation(int value);
    // 0x060000A7  slot 65535  RVA 0x03CFA79C
    public void LogLine(string format, object[] args);
    // 0x060000A8  slot 65535  RVA 0x03CF8660
    public string GetLog();
    // 0x060000A9  slot 65535  RVA 0x03CF5960
    public void .ctor();
  }
}

  // token 0x0200001C
  private class SharedObjectPool`1
  {
    // 0x04000079
    System.Collections.Generic.Stack<T> m_Pool;
    // 0x0400007A
    System.Lazy<SharedObjectPool<T>> s_Instance;
    // 0x060000B0  slot 65535  no body
    public T Get();
    // 0x060000B1  slot 65535  no body
    public void Release(T value);
    // 0x060000B2  slot 65535  no body
    public static SharedObjectPool<T> get_sharedPool();
    // 0x060000B3  slot 65535  no body
    public void .ctor();
    // 0x060000B4  slot 65535  no body
    private static void .cctor();
    // 0x17000013
    public T sharedPool { get; set; }
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200001B
  public sealed class RenderGraphObjectPool
  {
    // 0x04000076
    System.Collections.Generic.Dictionary<System.ValueTuple<System.Type, int>, System.Collections.Generic.Stack<object>> m_ArrayPool;
    // 0x04000077
    System.Collections.Generic.List<System.ValueTuple<object, System.ValueTuple<System.Type, int>>> m_AllocatedArrays;
    // 0x04000078
    System.Collections.Generic.List<UnityEngine.MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks;
    // 0x060000AA  slot 65535  RVA 0x03CF5860
    internal void .ctor();
    // 0x060000AB  slot 65535  no body
    public T[] GetTempArray(int size);
    // 0x060000AC  slot 65535  RVA 0x03CFF3E4
    public UnityEngine.MaterialPropertyBlock GetTempMaterialPropertyBlock();
    // 0x060000AD  slot 65535  RVA 0x03CFD864
    internal void ReleaseAllTempAlloc();
    // 0x060000AE  slot 65535  no body
    internal T Get();
    // 0x060000AF  slot 65535  no body
    internal void Release(T value);
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200001D
  internal interface RenderGraphPass
  {
    // 0x0400007B
    string <name>k__BackingField;
    // 0x0400007C
    int <index>k__BackingField;
    // 0x0400007D
    UnityEngine.Rendering.ProfilingSampler <customSampler>k__BackingField;
    // 0x0400007E
    bool <enableAsyncCompute>k__BackingField;
    // 0x0400007F
    bool <allowPassCulling>k__BackingField;
    // 0x04000080
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle <depthBuffer>k__BackingField;
    // 0x04000081
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] <colorBuffers>k__BackingField;
    // 0x04000082
    int <colorBufferMaxIndex>k__BackingField;
    // 0x04000083
    int <refCount>k__BackingField;
    // 0x04000084
    bool <generateDebugData>k__BackingField;
    // 0x04000085
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] resourceReadLists;
    // 0x04000086
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] resourceWriteLists;
    // 0x04000087
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle>[] transientResourceList;
    // 0x04000088
    System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> usedRendererListList;
    // 0x060000B5  slot 65535  no body
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderFunc<PassData> GetExecuteDelegate();
    // 0x060000B6  slot 4  no body
    public virtual void Execute(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext renderGraphContext);
    // 0x060000B7  slot 5  no body
    public virtual void Release(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool pool);
    // 0x060000B8  slot 6  no body
    public virtual bool HasRenderFunc();
    // 0x060000B9  slot 65535  RVA 0x03CFF4F0
    public string get_name();
    // 0x060000BA  slot 65535  RVA 0x03CFF4F8
    protected void set_name(string value);
    // 0x060000BB  slot 65535  RVA 0x03CFF500
    public int get_index();
    // 0x060000BC  slot 65535  RVA 0x03CFF508
    protected void set_index(int value);
    // 0x060000BD  slot 65535  RVA 0x03CFF510
    public UnityEngine.Rendering.ProfilingSampler get_customSampler();
    // 0x060000BE  slot 65535  RVA 0x03CFF518
    protected void set_customSampler(UnityEngine.Rendering.ProfilingSampler value);
    // 0x060000BF  slot 65535  RVA 0x03CFF520
    public bool get_enableAsyncCompute();
    // 0x060000C0  slot 65535  RVA 0x03CFF528
    protected void set_enableAsyncCompute(bool value);
    // 0x060000C1  slot 65535  RVA 0x03CFF534
    public bool get_allowPassCulling();
    // 0x060000C2  slot 65535  RVA 0x03CFF53C
    protected void set_allowPassCulling(bool value);
    // 0x060000C3  slot 65535  RVA 0x03CFF548
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_depthBuffer();
    // 0x060000C4  slot 65535  RVA 0x03CFF550
    protected void set_depthBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle value);
    // 0x060000C5  slot 65535  RVA 0x03CFF558
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] get_colorBuffers();
    // 0x060000C6  slot 65535  RVA 0x03CFF560
    protected void set_colorBuffers(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle[] value);
    // 0x060000C7  slot 65535  RVA 0x03CFF568
    public int get_colorBufferMaxIndex();
    // 0x060000C8  slot 65535  RVA 0x03CFF570
    protected void set_colorBufferMaxIndex(int value);
    // 0x060000C9  slot 65535  RVA 0x03CFF578
    public int get_refCount();
    // 0x060000CA  slot 65535  RVA 0x03CFF580
    protected void set_refCount(int value);
    // 0x060000CB  slot 65535  RVA 0x03CFF588
    public bool get_generateDebugData();
    // 0x060000CC  slot 65535  RVA 0x03CFF590
    protected void set_generateDebugData(bool value);
    // 0x060000CD  slot 65535  RVA 0x03CFF59C
    public void .ctor();
    // 0x060000CE  slot 65535  RVA 0x03CFF7F8
    public void Clear();
    // 0x060000CF  slot 65535  RVA 0x03CFE790
    public void AddResourceWrite(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x060000D0  slot 65535  RVA 0x03CFE628
    public void AddResourceRead(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x060000D1  slot 65535  RVA 0x03CFE9A4
    public void AddTransientResource(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x060000D2  slot 65535  RVA 0x03CFEBC8
    public void UseRendererList(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle rendererList);
    // 0x060000D3  slot 65535  RVA 0x03CFEF44
    public void EnableAsyncCompute(bool value);
    // 0x060000D4  slot 65535  RVA 0x03CFEFA8
    public void AllowPassCulling(bool value);
    // 0x060000D5  slot 65535  RVA 0x03CFF098
    public void GenerateDebugData(bool value);
    // 0x060000D6  slot 65535  RVA 0x03CFE26C
    public void SetColorBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle resource, int index);
    // 0x060000D7  slot 65535  RVA 0x03CFE420
    public void SetDepthBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle resource, UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess flags);
    // 0x17000014
    public T name { get; set; }
    // 0x17000015
    public T index { get; set; }
    // 0x17000016
    public T customSampler { get; set; }
    // 0x17000017
    public T enableAsyncCompute { get; set; }
    // 0x17000018
    public TProcessor allowPassCulling { get; set; }
    // 0x17000019
    public FieldType depthBuffer { get; set; }
    // 0x1700001A
    public ReturnType colorBuffers { get; set; }
    // 0x1700001B
    public FieldType colorBufferMaxIndex { get; set; }
    // 0x1700001C
    public FieldType refCount { get; set; }
    // 0x1700001D
    public ReturnType generateDebugData { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200001E
  internal sealed class RenderGraphPass`1 : UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphPass
  {
    // 0x04000089
    PassData data;
    // 0x0400008A
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderFunc<PassData> renderFunc;
    // 0x060000D8  slot 4  no body
    public virtual void Execute(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext renderGraphContext);
    // 0x060000D9  slot 65535  no body
    public void Initialize(int passIndex, PassData passData, string passName, UnityEngine.Rendering.ProfilingSampler sampler);
    // 0x060000DA  slot 5  no body
    public virtual void Release(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool pool);
    // 0x060000DB  slot 6  no body
    public virtual bool HasRenderFunc();
    // 0x060000DC  slot 65535  no body
    public void .ctor();
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200001F
  internal sealed enum RenderGraphProfileId
  {
    // 0x0400008B
    int value__;
    // 0x0400008C
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphProfileId RenderGraphClear;
    // 0x0400008D
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphProfileId RenderGraphClearDebug;
  }
}

  // token 0x02000021
  private sealed struct ResourceLogInfo
  {
    // 0x04000092
    string name;
    // 0x04000093
    long size;
  }

  // token 0x02000022
  private sealed class <>c
  {
    // 0x04000094
    <Type> <>9;
    // 0x04000095
    System.Comparison<ResourceLogInfo<Type>> <>9__16_0;
    // 0x060000EB  slot 65535  no body
    private static void .cctor();
    // 0x060000EC  slot 65535  no body
    public void .ctor();
    // 0x060000ED  slot 65535  no body
    internal int <LogResources>b__16_0(ResourceLogInfo<Type> a, ResourceLogInfo<Type> b);
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000020
  internal interface RenderGraphResourcePool`1
  {
    // 0x0400008E
    System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<System.ValueTuple<Type, int>>> m_ResourcePool;
    // 0x0400008F
    System.Collections.Generic.List<System.ValueTuple<int, Type>> m_FrameAllocatedResources;
    // 0x04000090
    int s_CurrentFrameIndex;
    // 0x04000091
    int kStaleResourceLifetime;
    // 0x060000DD  slot 4  no body
    protected virtual void ReleaseInternalResource(Type res);
    // 0x060000DE  slot 5  no body
    protected virtual string GetResourceName(Type res);
    // 0x060000DF  slot 6  no body
    protected virtual long GetResourceSize(Type res);
    // 0x060000E0  slot 7  no body
    protected virtual string GetResourceTypeName();
    // 0x060000E1  slot 65535  no body
    public void ReleaseResource(int hash, Type resource, int currentFrameIndex);
    // 0x060000E2  slot 65535  no body
    public bool TryGetResource(int hashCode, Type resource);
    // 0x060000E3  slot 8  no body
    public virtual void PurgeUnusedResources(int currentFrameIndex);
    // 0x060000E4  slot 65535  no body
    public void Cleanup();
    // 0x060000E5  slot 65535  no body
    public void RegisterFrameAllocation(int hash, Type value);
    // 0x060000E6  slot 65535  no body
    public void UnregisterFrameAllocation(int hash, Type value);
    // 0x060000E7  slot 65535  no body
    public void CheckFrameAllocation(bool onException, int frameIndex);
    // 0x060000E8  slot 65535  no body
    public void LogResources(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogger logger);
    // 0x060000E9  slot 65535  no body
    protected static bool ShouldReleaseResource(int lastUsedFrameIndex, int currentFrameIndex);
    // 0x060000EA  slot 65535  no body
    protected void .ctor();
  }
}

  // token 0x02000024
  private sealed class <>c
  {
    // 0x04000096
    <>c <>9;
    // 0x04000097
    System.Predicate<System.ValueTuple<UnityEngine.Rendering.RTHandle, int>> <>9__4_0;
    // 0x060000F4  slot 65535  RVA 0x04ECD7F0
    private static void .cctor();
    // 0x060000F5  slot 65535  RVA 0x04ECD850
    public void .ctor();
    // 0x060000F6  slot 65535  RVA 0x04ECD858
    internal bool <PurgeUnusedResources>b__4_0(System.ValueTuple<UnityEngine.Rendering.RTHandle, int> obj);
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000023
  internal class TexturePool : UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourcePool<UnityEngine.Rendering.RTHandle>
  {
    // 0x060000EE  slot 4  RVA 0x0398ED58
    protected virtual void ReleaseInternalResource(UnityEngine.Rendering.RTHandle res);
    // 0x060000EF  slot 5  RVA 0x0398EDB8
    protected virtual string GetResourceName(UnityEngine.Rendering.RTHandle res);
    // 0x060000F0  slot 6  RVA 0x0398EE24
    protected virtual long GetResourceSize(UnityEngine.Rendering.RTHandle res);
    // 0x060000F1  slot 7  RVA 0x0398EE8C
    protected virtual string GetResourceTypeName();
    // 0x060000F2  slot 8  RVA 0x0398EF04
    public virtual void PurgeUnusedResources(int currentFrameIndex);
    // 0x060000F3  slot 65535  RVA 0x0398716C
    public void .ctor();
  }
}

  // token 0x02000026
  private sealed class <>c
  {
    // 0x04000098
    <>c <>9;
    // 0x04000099
    System.Predicate<System.ValueTuple<UnityEngine.ComputeBuffer, int>> <>9__4_0;
    // 0x060000FD  slot 65535  RVA 0x03997614
    private static void .cctor();
    // 0x060000FE  slot 65535  RVA 0x03997674
    public void .ctor();
    // 0x060000FF  slot 65535  RVA 0x0399767C
    internal bool <PurgeUnusedResources>b__4_0(System.ValueTuple<UnityEngine.ComputeBuffer, int> obj);
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000025
  internal class ComputeBufferPool : UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourcePool<UnityEngine.ComputeBuffer>
  {
    // 0x060000F7  slot 4  RVA 0x042D3C7C
    protected virtual void ReleaseInternalResource(UnityEngine.ComputeBuffer res);
    // 0x060000F8  slot 5  RVA 0x042D3CE4
    protected virtual string GetResourceName(UnityEngine.ComputeBuffer res);
    // 0x060000F9  slot 6  RVA 0x042D3D78
    protected virtual long GetResourceSize(UnityEngine.ComputeBuffer res);
    // 0x060000FA  slot 7  RVA 0x042D3DFC
    protected virtual string GetResourceTypeName();
    // 0x060000FB  slot 8  RVA 0x042D3E7C
    public virtual void PurgeUnusedResources(int currentFrameIndex);
    // 0x060000FC  slot 65535  RVA 0x042D4118
    public void .ctor();
  }
}

  // token 0x02000028
  private class IRenderGraphResource
  {
    // 0x040000A5
    bool imported;
    // 0x040000A6
    int cachedHash;
    // 0x040000A7
    int transientPassIndex;
    // 0x040000A8
    uint writeCount;
    // 0x040000A9
    bool wasReleased;
    // 0x040000AA
    bool requestFallBack;
    // 0x06000132  slot 4  RVA 0x04ECD530
    public virtual void Reset();
    // 0x06000133  slot 5  RVA 0x04ECD4B0
    public virtual string GetName();
    // 0x06000134  slot 6  RVA 0x04ECD598
    public virtual bool IsCreated();
    // 0x06000135  slot 65535  RVA 0x04ECD5F0
    public void IncrementWriteCount();
    // 0x06000136  slot 65535  RVA 0x04ECD650
    public bool NeedsFallBack();
    // 0x06000137  slot 65535  RVA 0x04ECD6C0
    public void .ctor();
  }

  // token 0x02000029
  private class RenderGraphResource`2 : IRenderGraphResource
  {
    // 0x040000AB
    DescType desc;
    // 0x040000AC
    ResType resource;
    // 0x06000138  slot 65535  no body
    protected void .ctor();
    // 0x06000139  slot 4  no body
    public virtual void Reset();
    // 0x0600013A  slot 6  no body
    public virtual bool IsCreated();
  }

  // token 0x0200002A
  private class TextureResource : RenderGraphResource<UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc, UnityEngine.Rendering.RTHandle>
  {
    // 0x0600013B  slot 5  RVA 0x04ECD6F8
    public virtual string GetName();
    // 0x0600013C  slot 65535  RVA 0x04ECD7A0
    public void .ctor();
    // 0x0600013D  slot 65535  RVA 0x04ECD7EC
    public string <>iFixBaseProxy_GetName();
  }

  // token 0x0200002B
  private class ComputeBufferResource : RenderGraphResource<UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc, UnityEngine.ComputeBuffer>
  {
    // 0x0600013E  slot 5  RVA 0x04ECD3D0
    public virtual string GetName();
    // 0x0600013F  slot 65535  RVA 0x04ECD460
    public void .ctor();
    // 0x06000140  slot 65535  RVA 0x04ECD4AC
    public string <>iFixBaseProxy_GetName();
  }

  // token 0x0200002C
  internal sealed struct RendererListResource
  {
    // 0x040000AD
    UnityEngine.Experimental.Rendering.RendererListDesc desc;
    // 0x040000AE
    UnityEngine.Experimental.Rendering.RendererList rendererList;
    // 0x06000141  slot 65535  RVA 0x04ECD6C8
    internal void .ctor(UnityEngine.Experimental.Rendering.RendererListDesc desc);
  }

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000027
  internal class RenderGraphResourceRegistry
  {
    // 0x0400009A
    UnityEngine.Rendering.ShaderTagId s_EmptyName;
    // 0x0400009B
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry m_CurrentRegistry;
    // 0x0400009C
    UnityEngine.Rendering.DynamicArray<IRenderGraphResource>[] m_Resources;
    // 0x0400009D
    UnityEngine.Experimental.Rendering.RenderGraphModule.TexturePool m_TexturePool;
    // 0x0400009E
    int m_TextureCreationIndex;
    // 0x0400009F
    UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferPool m_ComputeBufferPool;
    // 0x040000A0
    UnityEngine.Rendering.DynamicArray<RendererListResource> m_RendererListResources;
    // 0x040000A1
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugParams m_RenderGraphDebug;
    // 0x040000A2
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogger m_Logger;
    // 0x040000A3
    int m_CurrentFrameIndex;
    // 0x040000A4
    UnityEngine.Rendering.RTHandle m_CurrentBackbuffer;
    // 0x06000100  slot 65535  RVA 0x03986788
    internal static UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry get_current();
    // 0x06000101  slot 65535  RVA 0x03986978
    internal static void set_current(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry value);
    // 0x06000102  slot 65535  RVA 0x03986A10
    internal UnityEngine.Rendering.RTHandle GetTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle handle);
    // 0x06000103  slot 65535  RVA 0x03986C30
    internal bool TextureNeedsFallback(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle handle);
    // 0x06000104  slot 65535  RVA 0x03986CC4
    internal UnityEngine.Experimental.Rendering.RendererList GetRendererList(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle handle);
    // 0x06000105  slot 65535  RVA 0x03986EA4
    internal UnityEngine.ComputeBuffer GetComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle handle);
    // 0x06000106  slot 65535  RVA 0x0398707C
    private void .ctor();
    // 0x06000107  slot 65535  RVA 0x039871B8
    internal void .ctor(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugParams renderGraphDebug, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogger logger);
    // 0x06000108  slot 65535  RVA 0x03987364
    internal void BeginRender(int currentFrameIndex, int executionCount);
    // 0x06000109  slot 65535  RVA 0x03987528
    internal void EndRender();
    // 0x0600010A  slot 65535  RVA 0x039875B8
    private void CheckHandleValidity(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x0600010B  slot 65535  RVA 0x03987688
    private void CheckHandleValidity(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType type, int index);
    // 0x0600010C  slot 65535  RVA 0x039877E4
    internal void IncrementWriteCount(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x0600010D  slot 65535  RVA 0x03987930
    internal string GetResourceName(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x0600010E  slot 65535  RVA 0x03987A30
    internal string GetResourceName(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType type, int index);
    // 0x0600010F  slot 65535  RVA 0x03987B18
    internal bool IsResourceImported(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x06000110  slot 65535  RVA 0x03987C1C
    internal bool IsResourceCreated(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x06000111  slot 65535  RVA 0x03987D20
    internal bool IsRendererListCreated(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle res);
    // 0x06000112  slot 65535  RVA 0x03987DCC
    internal bool IsResourceImported(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType type, int index);
    // 0x06000113  slot 65535  RVA 0x03987EB0
    internal int GetResourceTransientIndex(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle res);
    // 0x06000114  slot 65535  RVA 0x03987FA8
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle ImportTexture(UnityEngine.Rendering.RTHandle rt);
    // 0x06000115  slot 65535  RVA 0x039880C4
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle ImportBackbuffer(UnityEngine.Rendering.RenderTargetIdentifier rt);
    // 0x06000116  slot 65535  no body
    private int AddNewResource(UnityEngine.Rendering.DynamicArray<IRenderGraphResource> resourceArray, ResType outRes);
    // 0x06000117  slot 65535  RVA 0x0398826C
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle CreateTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc desc, int transientPassIndex);
    // 0x06000118  slot 65535  RVA 0x039883D0
    internal int GetTextureResourceCount();
    // 0x06000119  slot 65535  RVA 0x03986AEC
    private TextureResource GetTextureResource(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle);
    // 0x0600011A  slot 65535  RVA 0x039884BC
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc GetTextureResourceDesc(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle);
    // 0x0600011B  slot 65535  RVA 0x0398862C
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle CreateRendererList(UnityEngine.Experimental.Rendering.RendererListDesc desc);
    // 0x0600011C  slot 65535  RVA 0x039887A0
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle ImportComputeBuffer(UnityEngine.ComputeBuffer computeBuffer);
    // 0x0600011D  slot 65535  RVA 0x03988890
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle CreateComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc desc, int transientPassIndex);
    // 0x0600011E  slot 65535  RVA 0x03988A00
    internal UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc GetComputeBufferResourceDesc(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle);
    // 0x0600011F  slot 65535  RVA 0x03988B64
    internal int GetComputeBufferResourceCount();
    // 0x06000120  slot 65535  RVA 0x03986F34
    private ComputeBufferResource GetComputeBufferResource(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle);
    // 0x06000121  slot 65535  RVA 0x03988BFC
    internal void CreateAndClearTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext, int index);
    // 0x06000122  slot 65535  RVA 0x03989658
    internal void CreateComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext, int index);
    // 0x06000123  slot 65535  RVA 0x03989AE0
    internal void ReleaseTexture(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext, int index);
    // 0x06000124  slot 65535  RVA 0x03989FC4
    internal void ReleaseComputeBuffer(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext rgContext, int index);
    // 0x06000125  slot 65535  RVA 0x0398837C
    private void ValidateTextureDesc(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc desc);
    // 0x06000126  slot 65535  RVA 0x0398873C
    private void ValidateRendererListDesc(UnityEngine.Experimental.Rendering.RendererListDesc desc);
    // 0x06000127  slot 65535  RVA 0x039889AC
    private void ValidateComputeBufferDesc(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc desc);
    // 0x06000128  slot 65535  RVA 0x0398A340
    internal void CreateRendererLists(System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle> rendererLists);
    // 0x06000129  slot 65535  RVA 0x0398A9E8
    internal void Clear(bool onException);
    // 0x0600012A  slot 65535  RVA 0x0398AD94
    internal void PurgeUnusedResources();
    // 0x0600012B  slot 65535  RVA 0x0398AE0C
    internal void Cleanup();
    // 0x0600012C  slot 65535  RVA 0x039894A8
    private void LogTextureCreation(TextureResource rt);
    // 0x0600012D  slot 65535  RVA 0x03989E58
    private void LogTextureRelease(TextureResource rt);
    // 0x0600012E  slot 65535  RVA 0x03989974
    private void LogComputeBufferCreation(ComputeBufferResource buffer);
    // 0x0600012F  slot 65535  RVA 0x0398A1D4
    private void LogComputeBufferRelease(ComputeBufferResource buffer);
    // 0x06000130  slot 65535  RVA 0x0398AB38
    private void LogResources();
    // 0x06000131  slot 65535  RVA 0x0398AEEC
    private static void .cctor();
    // 0x1700001E
    public T current { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200002D
  internal sealed enum RenderGraphResourceType
  {
    // 0x040000AF
    int value__;
    // 0x040000B0
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType Texture;
    // 0x040000B1
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType ComputeBuffer;
    // 0x040000B2
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType Count;
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200002E
  internal sealed struct ResourceHandle
  {
    // 0x040000B3
    uint kValidityMask;
    // 0x040000B4
    uint kIndexMask;
    // 0x040000B5
    uint m_Value;
    // 0x040000B6
    uint s_CurrentValidBit;
    // 0x040000B7
    UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType <type>k__BackingField;
    // 0x06000142  slot 65535  RVA 0x03987638
    public int get_index();
    // 0x06000143  slot 65535  RVA 0x0398B3F8
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType get_type();
    // 0x06000144  slot 65535  RVA 0x0398B400
    private void set_type(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType value);
    // 0x06000145  slot 65535  RVA 0x039878E0
    public int get_iType();
    // 0x06000146  slot 65535  RVA 0x0398B408
    internal void .ctor(int value, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType type);
    // 0x06000147  slot 65535  RVA 0x03988464
    public static int op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle);
    // 0x06000148  slot 65535  RVA 0x0398B48C
    public bool IsValid();
    // 0x06000149  slot 65535  RVA 0x03987448
    public static void NewFrame(int executionIndex);
    // 0x0600014A  slot 65535  RVA 0x0398B540
    private static void .cctor();
    // 0x1700001F
    public T index { get; set; }
    // 0x17000020
    public T type { get; set; }
    // 0x17000021
    public T iType { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x0200002F
  public sealed struct TextureHandle
  {
    // 0x040000B8
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle s_NullHandle;
    // 0x040000B9
    UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle;
    // 0x0600014B  slot 65535  RVA 0x0398E9E8
    public static UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle get_nullHandle();
    // 0x0600014C  slot 65535  RVA 0x03988090
    internal void .ctor(int handle);
    // 0x0600014D  slot 65535  RVA 0x0398EA78
    public static UnityEngine.Rendering.RTHandle op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x0600014E  slot 65535  RVA 0x0398EB38
    public static UnityEngine.Rendering.RenderTargetIdentifier op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x0600014F  slot 65535  RVA 0x0398EC28
    public static UnityEngine.RenderTexture op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle texture);
    // 0x06000150  slot 65535  RVA 0x03986A9C
    public bool IsValid();
    // 0x06000151  slot 65535  RVA 0x0398ECF0
    private static void .cctor();
    // 0x17000022
    public T nullHandle { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000030
  public sealed struct ComputeBufferHandle
  {
    // 0x040000BA
    UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle s_NullHandle;
    // 0x040000BB
    UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle handle;
    // 0x06000152  slot 65535  RVA 0x042D3A7C
    public static UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle get_nullHandle();
    // 0x06000153  slot 65535  RVA 0x042D3B14
    internal void .ctor(int handle);
    // 0x06000154  slot 65535  RVA 0x042D3B4C
    public static UnityEngine.ComputeBuffer op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle buffer);
    // 0x06000155  slot 65535  RVA 0x042D3C1C
    public bool IsValid();
    // 0x06000156  slot 65535  RVA 0x042D3C78
    private static void .cctor();
    // 0x17000023
    public T nullHandle { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000031
  public sealed struct RendererListHandle
  {
    // 0x040000BC
    bool m_IsValid;
    // 0x040000BD
    int <handle>k__BackingField;
    // 0x06000157  slot 65535  RVA 0x0398B2D8
    internal int get_handle();
    // 0x06000158  slot 65535  RVA 0x0398B2E0
    private void set_handle(int value);
    // 0x06000159  slot 65535  RVA 0x03988790
    internal void .ctor(int handle);
    // 0x0600015A  slot 65535  RVA 0x03986E54
    public static int op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle handle);
    // 0x0600015B  slot 65535  RVA 0x0398B2E8
    public static UnityEngine.Experimental.Rendering.RendererList op_Implicit(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle rendererList);
    // 0x0600015C  slot 65535  RVA 0x03986E04
    public bool IsValid();
    // 0x17000024
    public T handle { get; set; }
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000032
  public sealed enum TextureSizeMode
  {
    // 0x040000BE
    int value__;
    // 0x040000BF
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode Explicit;
    // 0x040000C0
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode Scale;
    // 0x040000C1
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode Functor;
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000033
  public sealed struct FastMemoryDesc
  {
    // 0x040000C2
    bool inFastMemory;
    // 0x040000C3
    UnityEngine.Rendering.FastMemoryFlags flags;
    // 0x040000C4
    float residencyFraction;
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000034
  public sealed struct TextureDesc
  {
    // 0x040000C5
    UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode sizeMode;
    // 0x040000C6
    int width;
    // 0x040000C7
    int height;
    // 0x040000C8
    int slices;
    // 0x040000C9
    UnityEngine.Vector2 scale;
    // 0x040000CA
    UnityEngine.Rendering.ScaleFunc func;
    // 0x040000CB
    UnityEngine.Rendering.DepthBits depthBufferBits;
    // 0x040000CC
    UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat;
    // 0x040000CD
    UnityEngine.FilterMode filterMode;
    // 0x040000CE
    UnityEngine.TextureWrapMode wrapMode;
    // 0x040000CF
    UnityEngine.Rendering.TextureDimension dimension;
    // 0x040000D0
    bool enableRandomWrite;
    // 0x040000D1
    bool useMipMap;
    // 0x040000D2
    bool autoGenerateMips;
    // 0x040000D3
    bool isShadowMap;
    // 0x040000D4
    int anisoLevel;
    // 0x040000D5
    float mipMapBias;
    // 0x040000D6
    bool enableMSAA;
    // 0x040000D7
    UnityEngine.Rendering.MSAASamples msaaSamples;
    // 0x040000D8
    bool bindTextureMS;
    // 0x040000D9
    bool useDynamicScale;
    // 0x040000DA
    UnityEngine.RenderTextureMemoryless memoryless;
    // 0x040000DB
    string name;
    // 0x040000DC
    UnityEngine.Experimental.Rendering.RenderGraphModule.FastMemoryDesc fastMemoryDesc;
    // 0x040000DD
    bool fallBackToBlackTexture;
    // 0x040000DE
    bool clearBuffer;
    // 0x040000DF
    UnityEngine.Color clearColor;
    // 0x0600015D  slot 65535  RVA 0x0398E624
    private void InitDefaultValues(bool dynamicResolution, bool xrReady);
    // 0x0600015E  slot 65535  RVA 0x0398E824
    public void .ctor(int width, int height, bool dynamicResolution, bool xrReady);
    // 0x0600015F  slot 65535  RVA 0x0398E884
    public void .ctor(UnityEngine.Vector2 scale, bool dynamicResolution, bool xrReady);
    // 0x06000160  slot 65535  RVA 0x0398E8F4
    public void .ctor(UnityEngine.Rendering.ScaleFunc func, bool dynamicResolution, bool xrReady);
    // 0x06000161  slot 65535  RVA 0x0398E958
    public void .ctor(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc input);
    // 0x06000162  slot 2  RVA 0x03989338
    public virtual int GetHashCode();
    // 0x06000163  slot 65535  RVA 0x0398E970
    public int <>iFixBaseProxy_GetHashCode();
  }
}

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
  // token 0x02000035
  public sealed struct ComputeBufferDesc
  {
    // 0x040000E0
    int count;
    // 0x040000E1
    int stride;
    // 0x040000E2
    UnityEngine.ComputeBufferType type;
    // 0x040000E3
    string name;
    // 0x06000164  slot 65535  RVA 0x042D3968
    public void .ctor(int count, int stride);
    // 0x06000165  slot 65535  RVA 0x042D397C
    public void .ctor(int count, int stride, UnityEngine.ComputeBufferType type);
    // 0x06000166  slot 2  RVA 0x042D3990
    public virtual int GetHashCode();
    // 0x06000167  slot 65535  RVA 0x042D3A04
    public int <>iFixBaseProxy_GetHashCode();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000036
  public class CameraSwitcher : UnityEngine.MonoBehaviour
  {
    // 0x040000E4
    UnityEngine.Camera[] m_Cameras;
    // 0x040000E5
    int m_CurrentCameraIndex;
    // 0x040000E6
    UnityEngine.Camera m_OriginalCamera;
    // 0x040000E7
    UnityEngine.Vector3 m_OriginalCameraPosition;
    // 0x040000E8
    UnityEngine.Quaternion m_OriginalCameraRotation;
    // 0x040000E9
    UnityEngine.Camera m_CurrentCamera;
    // 0x040000EA
    UnityEngine.GUIContent[] m_CameraNames;
    // 0x040000EB
    int[] m_CameraIndices;
    // 0x040000EC
    EnumField m_DebugEntry;
    // 0x040000ED
    int m_DebugEntryEnumIndex;
    // 0x06000168  slot 65535  RVA 0x042D13BC
    private void OnEnable();
    // 0x06000169  slot 65535  RVA 0x042D1D5C
    private void OnDisable();
    // 0x0600016A  slot 65535  RVA 0x042D197C
    private int GetCameraCount();
    // 0x0600016B  slot 65535  RVA 0x042D1E24
    private UnityEngine.Camera GetNextCamera();
    // 0x0600016C  slot 65535  RVA 0x042D1EB4
    private void SetCameraIndex(int index);
    // 0x0600016D  slot 65535  RVA 0x042D2120
    public void .ctor();
    // 0x0600016E  slot 65535  RVA 0x042D2130
    private int <OnEnable>b__10_0();
    // 0x0600016F  slot 65535  RVA 0x042D2138
    private void <OnEnable>b__10_1(int value);
    // 0x06000170  slot 65535  RVA 0x042D213C
    private int <OnEnable>b__10_2();
    // 0x06000171  slot 65535  RVA 0x042D2144
    private void <OnEnable>b__10_3(int value);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000037
  public class FreeCamera : UnityEngine.MonoBehaviour
  {
    // 0x040000EE
    float m_LookSpeedController;
    // 0x040000EF
    float m_LookSpeedMouse;
    // 0x040000F0
    float m_MoveSpeed;
    // 0x040000F1
    float m_MoveSpeedIncrement;
    // 0x040000F2
    float m_Turbo;
    // 0x040000F3
    string kMouseX;
    // 0x040000F4
    string kMouseY;
    // 0x040000F5
    string kRightStickX;
    // 0x040000F6
    string kRightStickY;
    // 0x040000F7
    string kVertical;
    // 0x040000F8
    string kHorizontal;
    // 0x040000F9
    string kYAxis;
    // 0x040000FA
    string kSpeedAxis;
    // 0x040000FB
    float inputRotateAxisX;
    // 0x040000FC
    float inputRotateAxisY;
    // 0x040000FD
    float inputChangeSpeed;
    // 0x040000FE
    float inputVertical;
    // 0x040000FF
    float inputHorizontal;
    // 0x04000100
    float inputYAxis;
    // 0x04000101
    bool leftShiftBoost;
    // 0x04000102
    bool leftShift;
    // 0x04000103
    bool fire1;
    // 0x06000172  slot 65535  RVA 0x04750A74
    private void OnEnable();
    // 0x06000173  slot 65535  RVA 0x04750ACC
    private void RegisterInputs();
    // 0x06000174  slot 65535  RVA 0x04750B20
    private void UpdateInputs();
    // 0x06000175  slot 65535  RVA 0x04750D60
    private void Update();
    // 0x06000176  slot 65535  RVA 0x04751100
    public void .ctor();
    // 0x06000177  slot 65535  RVA 0x0475111C
    private static void .cctor();
  }
}

  // token 0x02000039
  private sealed class <>c
  {
    // 0x04000105
    <>c <>9;
    // 0x0600017C  slot 65535  RVA 0x03997590
    private static void .cctor();
    // 0x0600017D  slot 65535  RVA 0x039975F0
    public void .ctor();
    // 0x0600017E  slot 65535  RVA 0x039975F8
    internal void <.cctor>b__4_0(UnityEngine.Rendering.CommandBuffer x);
  }

namespace UnityEngine.Rendering
{
  // token 0x02000038
  public sealed interface CommandBufferPool
  {
    // 0x04000104
    UnityEngine.Rendering.ObjectPool<UnityEngine.Rendering.CommandBuffer> s_BufferPool;
    // 0x06000178  slot 65535  RVA 0x042D35C8
    public static UnityEngine.Rendering.CommandBuffer Get();
    // 0x06000179  slot 65535  RVA 0x042D36AC
    public static UnityEngine.Rendering.CommandBuffer Get(string name);
    // 0x0600017A  slot 65535  RVA 0x042D3784
    public static void Release(UnityEngine.Rendering.CommandBuffer buffer);
    // 0x0600017B  slot 65535  RVA 0x042D3844
    private static void .cctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200003A
  public sealed enum ClearFlag
  {
    // 0x04000106
    int value__;
    // 0x04000107
    UnityEngine.Rendering.ClearFlag None;
    // 0x04000108
    UnityEngine.Rendering.ClearFlag Color;
    // 0x04000109
    UnityEngine.Rendering.ClearFlag Depth;
    // 0x0400010A
    UnityEngine.Rendering.ClearFlag All;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200003B
  public sealed interface ComponentSingleton`1
  {
    // 0x0400010B
    TType s_Instance;
    // 0x0600017F  slot 65535  no body
    public static TType get_instance();
    // 0x06000180  slot 65535  no body
    public static void Release();
    // 0x06000181  slot 65535  no body
    private static void .cctor();
    // 0x17000025
    public T instance { get; set; }
  }
}

  // token 0x0200003D
  internal interface ConstantBufferBase
  {
    // 0x0600018D  slot 4  no body
    public virtual void Release();
    // 0x0600018E  slot 65535  RVA 0x0399771C
    protected void .ctor();
  }

  // token 0x0200003E
  private class TypedConstantBuffer`1 : ConstantBufferBase
  {
    // 0x0400010D
    System.Collections.Generic.HashSet<int> m_GlobalBindings;
    // 0x0400010E
    CBType[] m_Data;
    // 0x0400010F
    TypedConstantBuffer<CBType> s_Instance;
    // 0x04000110
    UnityEngine.ComputeBuffer m_GPUConstantBuffer;
    // 0x0600018F  slot 65535  no body
    internal static TypedConstantBuffer<CBType> get_instance();
    // 0x06000190  slot 65535  no body
    internal static void set_instance(TypedConstantBuffer<CBType> value);
    // 0x06000191  slot 65535  no body
    private void .ctor();
    // 0x06000192  slot 65535  no body
    public void UpdateData(UnityEngine.Rendering.CommandBuffer cmd, CBType data);
    // 0x06000193  slot 65535  no body
    public void SetGlobal(UnityEngine.Rendering.CommandBuffer cmd, int shaderId);
    // 0x06000194  slot 65535  no body
    public void Set(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.ComputeShader cs, int shaderId);
    // 0x06000195  slot 65535  no body
    public void Set(UnityEngine.Material mat, int shaderId);
    // 0x06000196  slot 4  no body
    public virtual void Release();
    // 0x06000197  slot 65535  no body
    private static void .cctor();
    // 0x17000026
    public T instance { get; set; }
  }

namespace UnityEngine.Rendering
{
  // token 0x0200003C
  public class ConstantBuffer
  {
    // 0x0400010C
    System.Collections.Generic.List<ConstantBufferBase> m_RegisteredConstantBuffers;
    // 0x06000182  slot 65535  no body
    public static void PushGlobal(UnityEngine.Rendering.CommandBuffer cmd, CBType data, int shaderId);
    // 0x06000183  slot 65535  no body
    public static void Push(UnityEngine.Rendering.CommandBuffer cmd, CBType data, UnityEngine.ComputeShader cs, int shaderId);
    // 0x06000184  slot 65535  no body
    public static void Push(UnityEngine.Rendering.CommandBuffer cmd, CBType data, UnityEngine.Material mat, int shaderId);
    // 0x06000185  slot 65535  no body
    public static void UpdateData(UnityEngine.Rendering.CommandBuffer cmd, CBType data);
    // 0x06000186  slot 65535  no body
    public static void SetGlobal(UnityEngine.Rendering.CommandBuffer cmd, int shaderId);
    // 0x06000187  slot 65535  no body
    public static void Set(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.ComputeShader cs, int shaderId);
    // 0x06000188  slot 65535  no body
    public static void Set(UnityEngine.Material mat, int shaderId);
    // 0x06000189  slot 65535  RVA 0x042D4164
    public static void ReleaseAll();
    // 0x0600018A  slot 65535  RVA 0x042D4320
    internal static void Register(ConstantBufferBase cb);
    // 0x0600018B  slot 65535  RVA 0x042D43E0
    public void .ctor();
    // 0x0600018C  slot 65535  RVA 0x042D43E8
    private static void .cctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200003F
  public class DisplayInfoAttribute : System.Attribute
  {
    // 0x04000111
    string name;
    // 0x04000112
    int order;
    // 0x06000198  slot 65535  RVA 0x0474FC78
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000040
  internal sealed enum CoreProfileId
  {
    // 0x04000113
    int value__;
    // 0x04000114
    UnityEngine.Rendering.CoreProfileId BlitTextureInPotAtlas;
  }
}

  // token 0x02000042
  public sealed struct FixedBufferStringQueue
  {
    // 0x04000115
    byte* m_ReadCursor;
    // 0x04000116
    byte* m_WriteCursor;
    // 0x04000117
    byte* m_BufferEnd;
    // 0x04000118
    byte* m_BufferStart;
    // 0x04000119
    int m_BufferLength;
    // 0x0400011A
    int <Count>k__BackingField;
    // 0x060001A6  slot 65535  RVA 0x03997724
    public int get_Count();
    // 0x060001A7  slot 65535  RVA 0x0399772C
    private void set_Count(int value);
    // 0x060001A8  slot 65535  RVA 0x03997734
    public void .ctor(byte* ptr, int length);
    // 0x060001A9  slot 65535  RVA 0x039977A8
    public bool TryPush(string v);
    // 0x060001AA  slot 65535  RVA 0x03997894
    public bool TryPop(string v);
    // 0x060001AB  slot 65535  RVA 0x03997748
    public void Clear();
    // 0x17000027
    public T Count { get; set; }
  }

  // token 0x02000043
  public interface IKeyGetter`2
  {
    // 0x060001AC  slot 0  no body
    public virtual TKey Get(TValue v);
  }

  // token 0x02000044
  internal sealed struct DefaultKeyGetter`1
  {
    // 0x060001AD  slot 4  no body
    public virtual sealed T Get(T v);
  }

  // token 0x02000045
  internal sealed struct UintKeyGetter
  {
    // 0x060001AE  slot 4  RVA 0x03997940
    public virtual sealed uint Get(uint v);
  }

namespace UnityEngine.Rendering
{
  // token 0x02000041
  public sealed interface CoreUnsafeUtils
  {
    // 0x06000199  slot 65535  no body
    public static void CopyTo(System.Collections.Generic.List<T> list, void* dest, int count);
    // 0x0600019A  slot 65535  no body
    public static void CopyTo(T[] list, void* dest, int count);
    // 0x0600019B  slot 65535  RVA 0x042D4D20
    public static void QuickSort(uint[] arr, int left, int right);
    // 0x0600019C  slot 65535  no body
    public static void QuickSort(int count, void* data);
    // 0x0600019D  slot 65535  no body
    public static void QuickSort(int count, void* data);
    // 0x0600019E  slot 65535  no body
    public static void QuickSort(void* data, int left, int right);
    // 0x0600019F  slot 65535  no body
    public static int IndexOf(void* data, int count, T v);
    // 0x060001A0  slot 65535  no body
    public static int CompareHashes(int oldHashCount, void* oldHashes, int newHashCount, void* newHashes, int* addIndices, int* removeIndices, int addCount, int remCount);
    // 0x060001A1  slot 65535  RVA 0x042D4DDC
    public static int CompareHashes(int oldHashCount, UnityEngine.Hash128* oldHashes, int newHashCount, UnityEngine.Hash128* newHashes, int* addIndices, int* removeIndices, int addCount, int remCount);
    // 0x060001A2  slot 65535  no body
    public static void CombineHashes(int count, void* hashes, UnityEngine.Hash128* outHash);
    // 0x060001A3  slot 65535  RVA 0x042D4E84
    public static void CombineHashes(int count, UnityEngine.Hash128* hashes, UnityEngine.Hash128* outHash);
    // 0x060001A4  slot 65535  no body
    private static int Partition(void* data, int left, int right);
    // 0x060001A5  slot 65535  RVA 0x042D4EE8
    public static bool HaveDuplicates(int[] arr);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000046
  public class DeviceConfigHandler
  {
    // 0x0400011B
    UnityEngine.Rendering.DeviceConfigHandler s_Instance;
    // 0x0400011C
    float m_scale;
    // 0x0400011D
    int m_DeviceMaxHeight;
    // 0x0400011E
    int m_DeviceMaxWidth;
    // 0x060001AF  slot 65535  RVA 0x0474F7F0
    public static UnityEngine.Rendering.DeviceConfigHandler get_instance();
    // 0x060001B0  slot 65535  RVA 0x0474F888
    private void .ctor();
    // 0x060001B1  slot 65535  RVA 0x0474F8B8
    private void Init();
    // 0x060001B2  slot 65535  RVA 0x0474F918
    public UnityEngine.Vector2Int GetDeviceResolution(int width, int height);
    // 0x060001B3  slot 65535  RVA 0x0474FB54
    public float GetOutputSizeClampValue();
    // 0x060001B4  slot 65535  RVA 0x0474FC08
    private static void .cctor();
    // 0x17000028
    public T instance { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000047
  public class DynamicArray`1
  {
    // 0x0400011F
    T[] m_Array;
    // 0x04000120
    int <size>k__BackingField;
    // 0x060001B5  slot 65535  no body
    public int get_size();
    // 0x060001B6  slot 65535  no body
    private void set_size(int value);
    // 0x060001B7  slot 65535  no body
    public int get_capacity();
    // 0x060001B8  slot 65535  no body
    public void .ctor();
    // 0x060001B9  slot 65535  no body
    public void .ctor(int size);
    // 0x060001BA  slot 65535  no body
    public void Clear();
    // 0x060001BB  slot 65535  no body
    public int Add(T value);
    // 0x060001BC  slot 65535  no body
    public void Resize(int newSize, bool keepContent);
    // 0x060001BD  slot 65535  no body
    public T get_Item(int index);
    // 0x17000029
    public T size { get; set; }
    // 0x1700002A
    public T capacity { get; set; }
    // 0x1700002B
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000048
  public sealed class PerformDynamicRes : System.MulticastDelegate
  {
    // 0x060001BE  slot 65535  RVA 0x03CEE1B8
    public void .ctor(object object, System.IntPtr method);
    // 0x060001BF  slot 13  RVA 0x03CEE218
    public virtual float Invoke();
    // 0x060001C0  slot 14  RVA 0x03CEE42C
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060001C1  slot 15  RVA 0x03CEE458
    public virtual float EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000049
  public sealed enum DynamicResScalePolicyType
  {
    // 0x04000121
    int value__;
    // 0x04000122
    UnityEngine.Rendering.DynamicResScalePolicyType ReturnsPercentage;
    // 0x04000123
    UnityEngine.Rendering.DynamicResScalePolicyType ReturnsMinMaxLerpFactor;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200004A
  public class DynamicResolutionHandler
  {
    // 0x04000124
    bool m_Enabled;
    // 0x04000125
    float m_MinScreenFraction;
    // 0x04000126
    float m_MaxScreenFraction;
    // 0x04000127
    float m_CurrentFraction;
    // 0x04000128
    float m_PrevFraction;
    // 0x04000129
    bool m_ForcingRes;
    // 0x0400012A
    bool m_CurrentCameraRequest;
    // 0x0400012B
    bool m_ForceSoftwareFallback;
    // 0x0400012C
    float m_PrevHWScaleWidth;
    // 0x0400012D
    float m_PrevHWScaleHeight;
    // 0x0400012E
    UnityEngine.Vector2Int m_LastScaledSize;
    // 0x0400012F
    UnityEngine.Rendering.DynamicResScalePolicyType m_ScalerType;
    // 0x04000130
    UnityEngine.Vector2Int cachedOriginalSize;
    // 0x04000131
    UnityEngine.Rendering.DynamicResUpscaleFilter <filter>k__BackingField;
    // 0x04000132
    UnityEngine.Vector2Int <finalViewport>k__BackingField;
    // 0x04000133
    UnityEngine.Rendering.DynamicResolutionType type;
    // 0x04000134
    UnityEngine.Rendering.PerformDynamicRes m_DynamicResMethod;
    // 0x04000135
    UnityEngine.Rendering.DynamicResolutionHandler s_Instance;
    // 0x060001C2  slot 65535  RVA 0x0474FC90
    public UnityEngine.Rendering.DynamicResUpscaleFilter get_filter();
    // 0x060001C3  slot 65535  RVA 0x0474FC98
    public void set_filter(UnityEngine.Rendering.DynamicResUpscaleFilter value);
    // 0x060001C4  slot 65535  RVA 0x0474FCA0
    public UnityEngine.Vector2Int get_finalViewport();
    // 0x060001C5  slot 65535  RVA 0x0474FCA8
    public void set_finalViewport(UnityEngine.Vector2Int value);
    // 0x060001C6  slot 65535  RVA 0x0474FCB0
    public static UnityEngine.Rendering.DynamicResolutionHandler get_instance();
    // 0x060001C7  slot 65535  RVA 0x0474FD48
    private void .ctor();
    // 0x060001C8  slot 65535  RVA 0x0474FDF4
    private static float DefaultDynamicResMethod();
    // 0x060001C9  slot 65535  RVA 0x0474FE38
    private void ProcessSettings(UnityEngine.Rendering.GlobalDynamicResolutionSettings settings);
    // 0x060001CA  slot 65535  RVA 0x0474FF8C
    public static void SetDynamicResScaler(UnityEngine.Rendering.PerformDynamicRes scaler, UnityEngine.Rendering.DynamicResScalePolicyType scalerType);
    // 0x060001CB  slot 65535  RVA 0x04750058
    public void SetCurrentCameraRequest(bool cameraRequest);
    // 0x060001CC  slot 65535  RVA 0x047500BC
    public void Update(UnityEngine.Rendering.GlobalDynamicResolutionSettings settings, System.Action OnResolutionChange);
    // 0x060001CD  slot 65535  RVA 0x04750298
    public bool SoftwareDynamicResIsEnabled();
    // 0x060001CE  slot 65535  RVA 0x04750330
    public bool HardwareDynamicResIsEnabled();
    // 0x060001CF  slot 65535  RVA 0x047503B0
    public bool RequestsHardwareDynamicResolution();
    // 0x060001D0  slot 65535  RVA 0x04750420
    public bool DynamicResolutionEnabled();
    // 0x060001D1  slot 65535  RVA 0x0475049C
    public void ForceSoftwareFallback();
    // 0x060001D2  slot 65535  RVA 0x047504F8
    public UnityEngine.Vector2Int GetScaledSize(UnityEngine.Vector2Int size);
    // 0x060001D3  slot 65535  RVA 0x04750618
    public float GetCurrentScale();
    // 0x060001D4  slot 65535  RVA 0x04750684
    public UnityEngine.Vector2Int GetLastScaledSize();
    // 0x060001D5  slot 65535  RVA 0x047506DC
    private static void .cctor();
    // 0x1700002C
    public T filter { get; set; }
    // 0x1700002D
    public T finalViewport { get; set; }
    // 0x1700002E
    public T instance { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200004B
  public sealed enum DynamicResolutionType
  {
    // 0x04000136
    byte value__;
    // 0x04000137
    UnityEngine.Rendering.DynamicResolutionType Software;
    // 0x04000138
    UnityEngine.Rendering.DynamicResolutionType Hardware;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200004C
  public sealed enum DynamicResUpscaleFilter
  {
    // 0x04000139
    byte value__;
    // 0x0400013A
    UnityEngine.Rendering.DynamicResUpscaleFilter Bilinear;
    // 0x0400013B
    UnityEngine.Rendering.DynamicResUpscaleFilter CatmullRom;
    // 0x0400013C
    UnityEngine.Rendering.DynamicResUpscaleFilter Lanczos;
    // 0x0400013D
    UnityEngine.Rendering.DynamicResUpscaleFilter ContrastAdaptiveSharpen;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200004D
  public sealed struct GlobalDynamicResolutionSettings
  {
    // 0x0400013E
    bool enabled;
    // 0x0400013F
    float maxPercentage;
    // 0x04000140
    float minPercentage;
    // 0x04000141
    UnityEngine.Rendering.DynamicResolutionType dynResType;
    // 0x04000142
    UnityEngine.Rendering.DynamicResUpscaleFilter upsampleFilter;
    // 0x04000143
    bool forceResolution;
    // 0x04000144
    float forcedPercentage;
    // 0x060001D6  slot 65535  RVA 0x033D5A04
    public static UnityEngine.Rendering.GlobalDynamicResolutionSettings NewDefault();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200004E
  public interface IVirtualTexturingEnabledRenderPipeline
  {
    // 0x060001D7  slot 0  no body
    public virtual bool get_virtualTexturingEnabled();
    // 0x1700002F
    public T virtualTexturingEnabled { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200004F
  public sealed struct ListBuffer`1
  {
    // 0x04000145
    T* m_BufferPtr;
    // 0x04000146
    int m_Capacity;
    // 0x04000147
    int* m_CountPtr;
    // 0x060001D8  slot 65535  no body
    internal T* get_BufferPtr();
    // 0x060001D9  slot 65535  no body
    public int get_Count();
    // 0x060001DA  slot 65535  no body
    public int get_Capacity();
    // 0x060001DB  slot 65535  no body
    public void .ctor(T* bufferPtr, int* countPtr, int capacity);
    // 0x060001DC  slot 65535  no body
    public T get_Item(int index);
    // 0x060001DD  slot 65535  no body
    public T GetUnchecked(int index);
    // 0x060001DE  slot 65535  no body
    public bool TryAdd(T value);
    // 0x060001DF  slot 65535  no body
    public void CopyTo(T* dstBuffer, int startDstIndex, int copyCount);
    // 0x060001E0  slot 65535  no body
    public bool TryCopyTo(UnityEngine.Rendering.ListBuffer<T> other);
    // 0x060001E1  slot 65535  no body
    public bool TryCopyFrom(T* srcPtr, int count);
    // 0x17000030
    public T BufferPtr { get; set; }
    // 0x17000031
    public T Count { get; set; }
    // 0x17000032
    public T Capacity { get; set; }
    // 0x17000033
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000050
  public sealed interface ListBufferExtensions
  {
    // 0x060001E2  slot 65535  no body
    public static void QuickSort(UnityEngine.Rendering.ListBuffer<T> self);
  }
}

  // token 0x02000052
  public sealed struct PooledObject
  {
    // 0x0400014D
    T m_ToReturn;
    // 0x0400014E
    UnityEngine.Rendering.ObjectPool<T> m_Pool;
    // 0x060001EB  slot 65535  no body
    internal void .ctor(T value, UnityEngine.Rendering.ObjectPool<T> pool);
    // 0x060001EC  slot 4  no body
    private virtual sealed void System.IDisposable.Dispose();
  }

namespace UnityEngine.Rendering
{
  // token 0x02000051
  public class ObjectPool`1
  {
    // 0x04000148
    System.Collections.Generic.Stack<T> m_Stack;
    // 0x04000149
    UnityEngine.Events.UnityAction<T> m_ActionOnGet;
    // 0x0400014A
    UnityEngine.Events.UnityAction<T> m_ActionOnRelease;
    // 0x0400014B
    bool m_CollectionCheck;
    // 0x0400014C
    int <countAll>k__BackingField;
    // 0x060001E3  slot 65535  no body
    public int get_countAll();
    // 0x060001E4  slot 65535  no body
    private void set_countAll(int value);
    // 0x060001E5  slot 65535  no body
    public int get_countActive();
    // 0x060001E6  slot 65535  no body
    public int get_countInactive();
    // 0x060001E7  slot 65535  no body
    public void .ctor(UnityEngine.Events.UnityAction<T> actionOnGet, UnityEngine.Events.UnityAction<T> actionOnRelease, bool collectionCheck);
    // 0x060001E8  slot 65535  no body
    public T Get();
    // 0x060001E9  slot 65535  no body
    public PooledObject<T> Get(T v);
    // 0x060001EA  slot 65535  no body
    public void Release(T element);
    // 0x17000034
    public T countAll { get; set; }
    // 0x17000035
    public T countActive { get; set; }
    // 0x17000036
    public T countInactive { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000053
  public sealed interface GenericPool`1
  {
    // 0x0400014F
    UnityEngine.Rendering.ObjectPool<T> s_Pool;
    // 0x060001ED  slot 65535  no body
    public static T Get();
    // 0x060001EE  slot 65535  no body
    public static PooledObject<T> Get(T value);
    // 0x060001EF  slot 65535  no body
    public static void Release(T toRelease);
    // 0x060001F0  slot 65535  no body
    private static void .cctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000054
  public sealed interface UnsafeGenericPool`1
  {
    // 0x04000150
    UnityEngine.Rendering.ObjectPool<T> s_Pool;
    // 0x060001F1  slot 65535  no body
    public static T Get();
    // 0x060001F2  slot 65535  no body
    public static PooledObject<T> Get(T value);
    // 0x060001F3  slot 65535  no body
    public static void Release(T toRelease);
    // 0x060001F4  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x02000056
  private sealed class <>c
  {
    // 0x04000152
    <T> <>9;
    // 0x060001F9  slot 65535  no body
    private static void .cctor();
    // 0x060001FA  slot 65535  no body
    public void .ctor();
    // 0x060001FB  slot 65535  no body
    internal void <.cctor>b__4_0(System.Collections.Generic.List<T> l);
  }

namespace UnityEngine.Rendering
{
  // token 0x02000055
  public sealed interface ListPool`1
  {
    // 0x04000151
    UnityEngine.Rendering.ObjectPool<System.Collections.Generic.List<T>> s_Pool;
    // 0x060001F5  slot 65535  no body
    public static System.Collections.Generic.List<T> Get();
    // 0x060001F6  slot 65535  no body
    public static PooledObject<System.Collections.Generic.List<T>> Get(System.Collections.Generic.List<T> value);
    // 0x060001F7  slot 65535  no body
    public static void Release(System.Collections.Generic.List<T> toRelease);
    // 0x060001F8  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x02000058
  private sealed class <>c
  {
    // 0x04000154
    <T> <>9;
    // 0x06000200  slot 65535  no body
    private static void .cctor();
    // 0x06000201  slot 65535  no body
    public void .ctor();
    // 0x06000202  slot 65535  no body
    internal void <.cctor>b__4_0(System.Collections.Generic.HashSet<T> l);
  }

namespace UnityEngine.Rendering
{
  // token 0x02000057
  public sealed interface HashSetPool`1
  {
    // 0x04000153
    UnityEngine.Rendering.ObjectPool<System.Collections.Generic.HashSet<T>> s_Pool;
    // 0x060001FC  slot 65535  no body
    public static System.Collections.Generic.HashSet<T> Get();
    // 0x060001FD  slot 65535  no body
    public static PooledObject<System.Collections.Generic.HashSet<T>> Get(System.Collections.Generic.HashSet<T> value);
    // 0x060001FE  slot 65535  no body
    public static void Release(System.Collections.Generic.HashSet<T> toRelease);
    // 0x060001FF  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x0200005A
  private sealed class <>c
  {
    // 0x04000156
    <TKey, TValue> <>9;
    // 0x06000207  slot 65535  no body
    private static void .cctor();
    // 0x06000208  slot 65535  no body
    public void .ctor();
    // 0x06000209  slot 65535  no body
    internal void <.cctor>b__4_0(System.Collections.Generic.Dictionary<TKey, TValue> l);
  }

namespace UnityEngine.Rendering
{
  // token 0x02000059
  public sealed interface DictionaryPool`2
  {
    // 0x04000155
    UnityEngine.Rendering.ObjectPool<System.Collections.Generic.Dictionary<TKey, TValue>> s_Pool;
    // 0x06000203  slot 65535  no body
    public static System.Collections.Generic.Dictionary<TKey, TValue> Get();
    // 0x06000204  slot 65535  no body
    public static PooledObject<System.Collections.Generic.Dictionary<TKey, TValue>> Get(System.Collections.Generic.Dictionary<TKey, TValue> value);
    // 0x06000205  slot 65535  no body
    public static void Release(System.Collections.Generic.Dictionary<TKey, TValue> toRelease);
    // 0x06000206  slot 65535  no body
    private static void .cctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200005B
  public sealed class ListChangedEventArgs`1 : System.EventArgs
  {
    // 0x04000157
    int index;
    // 0x04000158
    T item;
    // 0x0600020A  slot 65535  no body
    public void .ctor(int index, T item);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200005C
  public sealed class ListChangedEventHandler`1 : System.MulticastDelegate
  {
    // 0x0600020B  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600020C  slot 13  no body
    public virtual void Invoke(UnityEngine.Rendering.ObservableList<T> sender, UnityEngine.Rendering.ListChangedEventArgs<T> e);
    // 0x0600020D  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Rendering.ObservableList<T> sender, UnityEngine.Rendering.ListChangedEventArgs<T> e, System.AsyncCallback callback, object object);
    // 0x0600020E  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200005D
  public class ObservableList`1
  {
    // 0x04000159
    System.Collections.Generic.IList<T> m_List;
    // 0x0400015A
    UnityEngine.Rendering.ListChangedEventHandler<T> ItemAdded;
    // 0x0400015B
    UnityEngine.Rendering.ListChangedEventHandler<T> ItemRemoved;
    // 0x0600020F  slot 65535  no body
    public void add_ItemAdded(UnityEngine.Rendering.ListChangedEventHandler<T> value);
    // 0x06000210  slot 65535  no body
    public void remove_ItemAdded(UnityEngine.Rendering.ListChangedEventHandler<T> value);
    // 0x06000211  slot 65535  no body
    public void add_ItemRemoved(UnityEngine.Rendering.ListChangedEventHandler<T> value);
    // 0x06000212  slot 65535  no body
    public void remove_ItemRemoved(UnityEngine.Rendering.ListChangedEventHandler<T> value);
    // 0x06000213  slot 4  no body
    public virtual sealed T get_Item(int index);
    // 0x06000214  slot 5  no body
    public virtual sealed void set_Item(int index, T value);
    // 0x06000215  slot 9  no body
    public virtual sealed int get_Count();
    // 0x06000216  slot 10  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x06000217  slot 65535  no body
    public void .ctor();
    // 0x06000218  slot 65535  no body
    public void .ctor(int capacity);
    // 0x06000219  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<T> collection);
    // 0x0600021A  slot 65535  no body
    private void OnEvent(UnityEngine.Rendering.ListChangedEventHandler<T> e, int index, T item);
    // 0x0600021B  slot 13  no body
    public virtual sealed bool Contains(T item);
    // 0x0600021C  slot 6  no body
    public virtual sealed int IndexOf(T item);
    // 0x0600021D  slot 11  no body
    public virtual sealed void Add(T item);
    // 0x0600021E  slot 65535  no body
    public void Add(T[] items);
    // 0x0600021F  slot 7  no body
    public virtual sealed void Insert(int index, T item);
    // 0x06000220  slot 15  no body
    public virtual sealed bool Remove(T item);
    // 0x06000221  slot 65535  no body
    public int Remove(T[] items);
    // 0x06000222  slot 8  no body
    public virtual sealed void RemoveAt(int index);
    // 0x06000223  slot 12  no body
    public virtual sealed void Clear();
    // 0x06000224  slot 14  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x06000225  slot 16  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x06000226  slot 17  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000037
    public T Item { get; set; }
    // 0x17000038
    public T Count { get; set; }
    // 0x17000039
    public T IsReadOnly { get; set; }
    // 0x14000003
    public event UnityEngine.Rendering.ListChangedEventHandler<T> ItemAdded;
    // 0x14000004
    public event UnityEngine.Rendering.ListChangedEventHandler<T> ItemRemoved;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200005E
  public class SerializedDictionary`2 : System.Collections.Generic.Dictionary<K, V>
  {
    // 0x0400015C
    System.Collections.Generic.List<K> m_Keys;
    // 0x0400015D
    System.Collections.Generic.List<V> m_Values;
    // 0x06000227  slot 39  no body
    public virtual sealed void OnBeforeSerialize();
    // 0x06000228  slot 40  no body
    public virtual sealed void OnAfterDeserialize();
    // 0x06000229  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000060
  public sealed enum StereoRenderingMode
  {
    // 0x0400015E
    int value__;
    // 0x0400015F
    StereoRenderingMode MultiPass;
    // 0x04000160
    StereoRenderingMode SinglePass;
    // 0x04000161
    StereoRenderingMode SinglePassInstanced;
    // 0x04000162
    StereoRenderingMode SinglePassMultiView;
  }

namespace UnityEngine.Rendering
{
  // token 0x0200005F
  public class XRGraphics
  {
    // 0x0600022A  slot 65535  RVA 0x03996A34
    public static float get_eyeTextureResolutionScale();
    // 0x0600022B  slot 65535  RVA 0x03996A70
    public static void set_eyeTextureResolutionScale(float value);
    // 0x0600022C  slot 65535  RVA 0x03996ABC
    public static float get_renderViewportScale();
    // 0x0600022D  slot 65535  RVA 0x03996AF8
    public static bool get_enabled();
    // 0x0600022E  slot 65535  RVA 0x03996B34
    public static bool get_isDeviceActive();
    // 0x0600022F  slot 65535  RVA 0x03996B70
    public static string get_loadedDeviceName();
    // 0x06000230  slot 65535  RVA 0x03996BE0
    public static string[] get_supportedDevices();
    // 0x06000231  slot 65535  RVA 0x03996C54
    public static StereoRenderingMode get_stereoRenderingMode();
    // 0x06000232  slot 65535  RVA 0x03996C90
    public static UnityEngine.RenderTextureDescriptor get_eyeTextureDesc();
    // 0x06000233  slot 65535  RVA 0x03996D28
    public static int get_eyeTextureWidth();
    // 0x06000234  slot 65535  RVA 0x03996D64
    public static int get_eyeTextureHeight();
    // 0x06000235  slot 65535  RVA 0x03996DA0
    public void .ctor();
    // 0x1700003A
    public T eyeTextureResolutionScale { get; set; }
    // 0x1700003B
    public T renderViewportScale { get; set; }
    // 0x1700003C
    public T enabled { get; set; }
    // 0x1700003D
    public T isDeviceActive { get; set; }
    // 0x1700003E
    public T loadedDeviceName { get; set; }
    // 0x1700003F
    public T supportedDevices { get; set; }
    // 0x17000040
    public T stereoRenderingMode { get; set; }
    // 0x17000041
    public T eyeTextureDesc { get; set; }
    // 0x17000042
    public T eyeTextureWidth { get; set; }
    // 0x17000043
    public T eyeTextureHeight { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000061
  internal sealed enum DebugAction
  {
    // 0x04000163
    int value__;
    // 0x04000164
    UnityEngine.Rendering.DebugAction EnableDebugMenu;
    // 0x04000165
    UnityEngine.Rendering.DebugAction PreviousDebugPanel;
    // 0x04000166
    UnityEngine.Rendering.DebugAction NextDebugPanel;
    // 0x04000167
    UnityEngine.Rendering.DebugAction Action;
    // 0x04000168
    UnityEngine.Rendering.DebugAction MakePersistent;
    // 0x04000169
    UnityEngine.Rendering.DebugAction MoveVertical;
    // 0x0400016A
    UnityEngine.Rendering.DebugAction MoveHorizontal;
    // 0x0400016B
    UnityEngine.Rendering.DebugAction Multiplier;
    // 0x0400016C
    UnityEngine.Rendering.DebugAction ResetAll;
    // 0x0400016D
    UnityEngine.Rendering.DebugAction DebugActionCount;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000062
  internal sealed enum DebugActionRepeatMode
  {
    // 0x0400016E
    int value__;
    // 0x0400016F
    UnityEngine.Rendering.DebugActionRepeatMode Never;
    // 0x04000170
    UnityEngine.Rendering.DebugActionRepeatMode Delay;
  }
}

  // token 0x02000064
  private sealed class <>c
  {
    // 0x0400018A
    <>c <>9;
    // 0x0400018B
    System.Action<bool> <>9__52_0;
    // 0x0400018C
    System.Action <>9__52_1;
    // 0x0600025E  slot 65535  RVA 0x03997AE8
    private static void .cctor();
    // 0x0600025F  slot 65535  RVA 0x03997B48
    public void .ctor();
    // 0x06000260  slot 65535  RVA 0x03997B50
    internal void <.ctor>b__52_0(bool <p0>);
    // 0x06000261  slot 65535  RVA 0x03997B54
    internal void <.ctor>b__52_1();
    // 0x06000262  slot 65535  RVA 0x03997B58
    internal UnityEngine.Rendering.DebugManager <.cctor>b__69_0();
  }

namespace UnityEngine.Rendering
{
  // token 0x02000063
  public sealed class DebugManager
  {
    // 0x04000171
    string kEnableDebugBtn1;
    // 0x04000172
    string kEnableDebugBtn2;
    // 0x04000173
    string kDebugPreviousBtn;
    // 0x04000174
    string kDebugNextBtn;
    // 0x04000175
    string kValidateBtn;
    // 0x04000176
    string kPersistentBtn;
    // 0x04000177
    string kDPadVertical;
    // 0x04000178
    string kDPadHorizontal;
    // 0x04000179
    string kMultiplierBtn;
    // 0x0400017A
    string kResetBtn;
    // 0x0400017B
    string kEnableDebug;
    // 0x0400017C
    UnityEngine.Rendering.DebugActionDesc[] m_DebugActions;
    // 0x0400017D
    UnityEngine.Rendering.DebugActionState[] m_DebugActionStates;
    // 0x0400017E
    System.Lazy<UnityEngine.Rendering.DebugManager> s_Instance;
    // 0x0400017F
    System.Collections.ObjectModel.ReadOnlyCollection<Panel> m_ReadOnlyPanels;
    // 0x04000180
    System.Collections.Generic.List<Panel> m_Panels;
    // 0x04000181
    System.Action<bool> onDisplayRuntimeUIChanged;
    // 0x04000182
    System.Action onSetDirty;
    // 0x04000183
    System.Action resetData;
    // 0x04000184
    bool refreshEditorRequested;
    // 0x04000185
    UnityEngine.GameObject m_Root;
    // 0x04000186
    UnityEngine.Rendering.UI.DebugUIHandlerCanvas m_RootUICanvas;
    // 0x04000187
    UnityEngine.GameObject m_PersistentRoot;
    // 0x04000188
    UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas m_RootUIPersistentCanvas;
    // 0x04000189
    bool m_EditorOpen;
    // 0x06000236  slot 65535  RVA 0x042DB428
    private void RegisterActions();
    // 0x06000237  slot 65535  RVA 0x042DBB08
    private void AddAction(UnityEngine.Rendering.DebugAction action, UnityEngine.Rendering.DebugActionDesc desc);
    // 0x06000238  slot 65535  RVA 0x042DBC40
    private void SampleAction(int actionIndex);
    // 0x06000239  slot 65535  RVA 0x042DBEDC
    private void UpdateAction(int actionIndex);
    // 0x0600023A  slot 65535  RVA 0x042DBF98
    internal void UpdateActions();
    // 0x0600023B  slot 65535  RVA 0x042DC028
    internal float GetAction(UnityEngine.Rendering.DebugAction action);
    // 0x0600023C  slot 65535  RVA 0x042DC0B4
    private void RegisterInputs();
    // 0x0600023D  slot 65535  RVA 0x042D19E0
    public static UnityEngine.Rendering.DebugManager get_instance();
    // 0x0600023E  slot 65535  RVA 0x042DC108
    private void UpdateReadOnlyCollection();
    // 0x0600023F  slot 65535  RVA 0x042DC1BC
    public System.Collections.ObjectModel.ReadOnlyCollection<Panel> get_panels();
    // 0x06000240  slot 65535  RVA 0x042DC224
    public void add_onDisplayRuntimeUIChanged(System.Action<bool> value);
    // 0x06000241  slot 65535  RVA 0x042DC2C4
    public void remove_onDisplayRuntimeUIChanged(System.Action<bool> value);
    // 0x06000242  slot 65535  RVA 0x042DC364
    public void add_onSetDirty(System.Action value);
    // 0x06000243  slot 65535  RVA 0x042DC404
    public void remove_onSetDirty(System.Action value);
    // 0x06000244  slot 65535  RVA 0x042DC4A4
    private void add_resetData(System.Action value);
    // 0x06000245  slot 65535  RVA 0x042DC544
    private void remove_resetData(System.Action value);
    // 0x06000246  slot 65535  RVA 0x042DC5E4
    public bool get_displayEditorUI();
    // 0x06000247  slot 65535  RVA 0x042DC63C
    public void ToggleEditorUI(bool open);
    // 0x06000248  slot 65535  RVA 0x042DC6A0
    public bool get_displayRuntimeUI();
    // 0x06000249  slot 65535  RVA 0x042DC768
    public void set_displayRuntimeUI(bool value);
    // 0x0600024A  slot 65535  RVA 0x042DC978
    public bool get_displayPersistentRuntimeUI();
    // 0x0600024B  slot 65535  RVA 0x042DCA40
    public void set_displayPersistentRuntimeUI(bool value);
    // 0x0600024C  slot 65535  RVA 0x042DCCCC
    private void .ctor();
    // 0x0600024D  slot 65535  RVA 0x042DCF00
    public void RefreshEditor();
    // 0x0600024E  slot 65535  RVA 0x042DCF5C
    public void Reset();
    // 0x0600024F  slot 65535  RVA 0x042DCFC4
    public void ReDrawOnScreenDebug();
    // 0x06000250  slot 65535  RVA 0x042DD03C
    public void RegisterData(UnityEngine.Rendering.IDebugData data);
    // 0x06000251  slot 65535  RVA 0x042DD138
    public void UnregisterData(UnityEngine.Rendering.IDebugData data);
    // 0x06000252  slot 65535  RVA 0x042DD234
    public int GetState();
    // 0x06000253  slot 65535  RVA 0x042DD39C
    internal void RegisterRootCanvas(UnityEngine.Rendering.UI.DebugUIHandlerCanvas root);
    // 0x06000254  slot 65535  RVA 0x042DD40C
    internal void ChangeSelection(UnityEngine.Rendering.UI.DebugUIHandlerWidget widget, bool fromNext);
    // 0x06000255  slot 65535  RVA 0x042DCAB4
    private void CheckPersistentCanvas();
    // 0x06000256  slot 65535  RVA 0x042DD490
    internal void TogglePersistent(Widget widget);
    // 0x06000257  slot 65535  RVA 0x042DD5D0
    private void OnPanelDirty(Panel panel);
    // 0x06000258  slot 65535  RVA 0x042D1A94
    public Panel GetPanel(string displayName, bool createIfNull, int groupIndex, bool overrideIfExist);
    // 0x06000259  slot 65535  RVA 0x042DD6F4
    public void RemovePanel(string displayName);
    // 0x0600025A  slot 65535  RVA 0x042DD638
    public void RemovePanel(Panel panel);
    // 0x0600025B  slot 65535  RVA 0x042DD8DC
    public Widget GetItem(string queryPath);
    // 0x0600025C  slot 65535  RVA 0x042DDA54
    private Widget GetItem(string queryPath, IContainer container);
    // 0x0600025D  slot 65535  RVA 0x042DDDE8
    private static void .cctor();
    // 0x17000044
    public T instance { get; set; }
    // 0x17000045
    public T panels { get; set; }
    // 0x17000046
    public ReturnType displayEditorUI { get; set; }
    // 0x17000047
    public FieldType displayRuntimeUI { get; set; }
    // 0x17000048
    public FieldType displayPersistentRuntimeUI { get; set; }
    // 0x14000005
    public event System.Action<bool> onDisplayRuntimeUIChanged;
    // 0x14000006
    public event System.Action onSetDirty;
    // 0x14000007
    public event System.Action resetData;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000065
  internal class DebugActionDesc
  {
    // 0x0400018D
    string axisTrigger;
    // 0x0400018E
    System.Collections.Generic.List<string[]> buttonTriggerList;
    // 0x0400018F
    System.Collections.Generic.List<UnityEngine.KeyCode[]> keyTriggerList;
    // 0x04000190
    UnityEngine.Rendering.DebugActionRepeatMode repeatMode;
    // 0x04000191
    float repeatDelay;
    // 0x06000263  slot 65535  RVA 0x042DAD7C
    public void .ctor();
  }
}

  // token 0x02000067
  private sealed enum DebugActionKeyType
  {
    // 0x0400019A
    int value__;
    // 0x0400019B
    DebugActionKeyType Button;
    // 0x0400019C
    DebugActionKeyType Axis;
    // 0x0400019D
    DebugActionKeyType Key;
  }

namespace UnityEngine.Rendering
{
  // token 0x02000066
  internal class DebugActionState
  {
    // 0x04000192
    DebugActionKeyType m_Type;
    // 0x04000193
    string[] m_PressedButtons;
    // 0x04000194
    string m_PressedAxis;
    // 0x04000195
    UnityEngine.KeyCode[] m_PressedKeys;
    // 0x04000196
    bool[] m_TriggerPressedUp;
    // 0x04000197
    float m_Timer;
    // 0x04000198
    bool <runningAction>k__BackingField;
    // 0x04000199
    float <actionState>k__BackingField;
    // 0x06000264  slot 65535  RVA 0x042DAE50
    internal bool get_runningAction();
    // 0x06000265  slot 65535  RVA 0x042DAE58
    private void set_runningAction(bool value);
    // 0x06000266  slot 65535  RVA 0x042DAE64
    internal float get_actionState();
    // 0x06000267  slot 65535  RVA 0x042DAE6C
    private void set_actionState(float value);
    // 0x06000268  slot 65535  RVA 0x042DAE74
    private void Trigger(int triggerCount, float state);
    // 0x06000269  slot 65535  RVA 0x042DAF74
    public void TriggerWithButton(string[] buttons, float state);
    // 0x0600026A  slot 65535  RVA 0x042DB038
    public void TriggerWithAxis(string axis, float state);
    // 0x0600026B  slot 65535  RVA 0x042DB0C0
    public void TriggerWithKey(UnityEngine.KeyCode[] keys, float state);
    // 0x0600026C  slot 65535  RVA 0x042DB188
    private void Reset();
    // 0x0600026D  slot 65535  RVA 0x042DB1E8
    public void Update(UnityEngine.Rendering.DebugActionDesc desc);
    // 0x0600026E  slot 65535  RVA 0x042DB3D4
    public void .ctor();
    // 0x17000049
    public T runningAction { get; set; }
    // 0x1700004A
    public T actionState { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000068
  public interface IDebugData
  {
    // 0x0600026F  slot 0  no body
    public virtual System.Action GetReset();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000069
  public class DebugShapes
  {
    // 0x0400019E
    UnityEngine.Rendering.DebugShapes s_Instance;
    // 0x0400019F
    UnityEngine.Mesh m_sphereMesh;
    // 0x040001A0
    UnityEngine.Mesh m_boxMesh;
    // 0x040001A1
    UnityEngine.Mesh m_coneMesh;
    // 0x040001A2
    UnityEngine.Mesh m_pyramidMesh;
    // 0x06000270  slot 65535  RVA 0x04741270
    public static UnityEngine.Rendering.DebugShapes get_instance();
    // 0x06000271  slot 65535  RVA 0x0474136C
    private void BuildSphere(UnityEngine.Mesh outputMesh, float radius, uint longSubdiv, uint latSubdiv);
    // 0x06000272  slot 65535  RVA 0x047419DC
    private void BuildBox(UnityEngine.Mesh outputMesh, float length, float width, float height);
    // 0x06000273  slot 65535  RVA 0x047420D8
    private void BuildCone(UnityEngine.Mesh outputMesh, float height, float topRadius, float bottomRadius, int nbSides);
    // 0x06000274  slot 65535  RVA 0x04742AEC
    private void BuildPyramid(UnityEngine.Mesh outputMesh, float width, float height, float depth);
    // 0x06000275  slot 65535  RVA 0x04742E44
    private void BuildShapes();
    // 0x06000276  slot 65535  RVA 0x04742F9C
    private void RebuildResources();
    // 0x06000277  slot 65535  RVA 0x047430F8
    public UnityEngine.Mesh RequestSphereMesh();
    // 0x06000278  slot 65535  RVA 0x04743158
    public UnityEngine.Mesh RequestBoxMesh();
    // 0x06000279  slot 65535  RVA 0x047431B8
    public UnityEngine.Mesh RequestConeMesh();
    // 0x0600027A  slot 65535  RVA 0x04743218
    public UnityEngine.Mesh RequestPyramidMesh();
    // 0x0600027B  slot 65535  RVA 0x04741364
    public void .ctor();
    // 0x0600027C  slot 65535  RVA 0x04743278
    private static void .cctor();
    // 0x1700004B
    public T instance { get; set; }
  }
}

  // token 0x0200006B
  public class Container : Widget
  {
    // 0x040001A3
    UnityEngine.Rendering.ObservableList<Widget> <children>k__BackingField;
    // 0x0600027E  slot 12  RVA 0x039980F4
    public virtual sealed UnityEngine.Rendering.ObservableList<Widget> get_children();
    // 0x0600027F  slot 65535  RVA 0x039980FC
    private void set_children(UnityEngine.Rendering.ObservableList<Widget> value);
    // 0x06000280  slot 4  RVA 0x03998104
    public virtual Panel get_panel();
    // 0x06000281  slot 5  RVA 0x03998154
    internal abstract void set_panel(Panel value);
    // 0x06000282  slot 65535  RVA 0x039983F4
    public void .ctor();
    // 0x06000283  slot 65535  RVA 0x0399855C
    public void .ctor(string displayName, UnityEngine.Rendering.ObservableList<Widget> children);
    // 0x06000284  slot 11  RVA 0x03998670
    internal abstract void GenerateQueryPath();
    // 0x06000285  slot 16  RVA 0x03998900
    protected virtual void OnItemAdded(UnityEngine.Rendering.ObservableList<Widget> sender, UnityEngine.Rendering.ListChangedEventArgs<Widget> e);
    // 0x06000286  slot 17  RVA 0x03998C68
    protected virtual void OnItemRemoved(UnityEngine.Rendering.ObservableList<Widget> sender, UnityEngine.Rendering.ListChangedEventArgs<Widget> e);
    // 0x06000287  slot 2  RVA 0x03998D1C
    public virtual int GetHashCode();
    // 0x06000288  slot 65535  RVA 0x03998FD8
    public Panel <>iFixBaseProxy_get_panel();
    // 0x06000289  slot 65535  RVA 0x03998FE0
    public void <>iFixBaseProxy_set_panel(Panel P0);
    // 0x0600028A  slot 65535  RVA 0x03998FE8
    public void <>iFixBaseProxy_GenerateQueryPath();
    // 0x0600028B  slot 65535  RVA 0x03998FF0
    public int <>iFixBaseProxy_GetHashCode();
    // 0x1700004C
    public T children { get; set; }
    // 0x1700004D
    public T panel { get; set; }
  }

  // token 0x0200006C
  public class Foldout : Container
  {
    // 0x040001A4
    bool opened;
    // 0x040001A5
    string[] <columnLabels>k__BackingField;
    // 0x0600028C  slot 65535  RVA 0x03999918
    public bool get_isReadOnly();
    // 0x0600028D  slot 65535  RVA 0x03999968
    public string[] get_columnLabels();
    // 0x0600028E  slot 65535  RVA 0x03999970
    public void set_columnLabels(string[] value);
    // 0x0600028F  slot 65535  RVA 0x03999978
    public void .ctor();
    // 0x06000290  slot 65535  RVA 0x0399997C
    public void .ctor(string displayName, UnityEngine.Rendering.ObservableList<Widget> children, string[] columnLabels);
    // 0x06000291  slot 65535  RVA 0x039999A4
    public bool GetValue();
    // 0x06000292  slot 18  RVA 0x039999F4
    private virtual sealed object UnityEngine.Rendering.DebugUI.IValueField.GetValue();
    // 0x06000293  slot 19  RVA 0x03999A94
    public virtual sealed void SetValue(object value);
    // 0x06000294  slot 20  RVA 0x03999BA8
    public virtual sealed object ValidateValue(object value);
    // 0x06000295  slot 65535  RVA 0x03999B4C
    public void SetValue(bool value);
    // 0x1700004E
    public T isReadOnly { get; set; }
    // 0x1700004F
    public T columnLabels { get; set; }
  }

  // token 0x0200006D
  public class HBox : Container
  {
    // 0x06000296  slot 65535  RVA 0x03999C00
    public void .ctor();
  }

  // token 0x0200006E
  public class VBox : Container
  {
    // 0x06000297  slot 65535  RVA 0x04ECBA24
    public void .ctor();
  }

  // token 0x02000070
  public class Row : Foldout
  {
    // 0x060002A0  slot 65535  RVA 0x04ECDFC0
    public void .ctor();
  }

  // token 0x0200006F
  public class Table : Container
  {
    // 0x040001A6
    bool isReadOnly;
    // 0x040001A7
    bool[] m_Header;
    // 0x06000298  slot 65535  RVA 0x04ECB390
    public void .ctor();
    // 0x06000299  slot 65535  RVA 0x04ECB3E8
    public void SetColumnVisibility(int index, bool visible);
    // 0x0600029A  slot 65535  RVA 0x04ECB71C
    public bool GetColumnVisibility(int index);
    // 0x0600029B  slot 65535  RVA 0x04ECB494
    public bool[] get_VisibleColumns();
    // 0x0600029C  slot 16  RVA 0x04ECB7C0
    protected virtual void OnItemAdded(UnityEngine.Rendering.ObservableList<Widget> sender, UnityEngine.Rendering.ListChangedEventArgs<Widget> e);
    // 0x0600029D  slot 17  RVA 0x04ECB848
    protected virtual void OnItemRemoved(UnityEngine.Rendering.ObservableList<Widget> sender, UnityEngine.Rendering.ListChangedEventArgs<Widget> e);
    // 0x0600029E  slot 65535  RVA 0x04ECB8D0
    public void <>iFixBaseProxy_OnItemAdded(UnityEngine.Rendering.ObservableList<Widget> P0, UnityEngine.Rendering.ListChangedEventArgs<Widget> P1);
    // 0x0600029F  slot 65535  RVA 0x04ECB8D8
    public void <>iFixBaseProxy_OnItemRemoved(UnityEngine.Rendering.ObservableList<Widget> P0, UnityEngine.Rendering.ListChangedEventArgs<Widget> P1);
    // 0x17000050
    public T VisibleColumns { get; set; }
  }

  // token 0x02000071
  public interface Field`1 : Widget
  {
    // 0x040001A8
    System.Func<T> <getter>k__BackingField;
    // 0x040001A9
    System.Action<T> <setter>k__BackingField;
    // 0x040001AA
    System.Action<Field<T>, T> onValueChanged;
    // 0x060002A1  slot 65535  no body
    public System.Func<T> get_getter();
    // 0x060002A2  slot 65535  no body
    public void set_getter(System.Func<T> value);
    // 0x060002A3  slot 65535  no body
    public System.Action<T> get_setter();
    // 0x060002A4  slot 65535  no body
    public void set_setter(System.Action<T> value);
    // 0x060002A5  slot 14  no body
    private virtual sealed object UnityEngine.Rendering.DebugUI.IValueField.ValidateValue(object value);
    // 0x060002A6  slot 15  no body
    public virtual T ValidateValue(T value);
    // 0x060002A7  slot 12  no body
    private virtual sealed object UnityEngine.Rendering.DebugUI.IValueField.GetValue();
    // 0x060002A8  slot 65535  no body
    public T GetValue();
    // 0x060002A9  slot 13  no body
    public virtual sealed void SetValue(object value);
    // 0x060002AA  slot 65535  no body
    public void SetValue(T value);
    // 0x060002AB  slot 65535  no body
    protected void .ctor();
    // 0x17000051
    public T getter { get; set; }
    // 0x17000052
    public T setter { get; set; }
  }

  // token 0x02000072
  public class BoolField : Field<bool>
  {
    // 0x060002AC  slot 65535  RVA 0x03997F48
    public void .ctor();
  }

  // token 0x02000073
  public class HistoryBoolField : BoolField
  {
    // 0x040001AB
    System.Func<bool>[] <historyGetter>k__BackingField;
    // 0x060002AD  slot 65535  RVA 0x03999C54
    public System.Func<bool>[] get_historyGetter();
    // 0x060002AE  slot 65535  RVA 0x03999C5C
    public void set_historyGetter(System.Func<bool>[] value);
    // 0x060002AF  slot 65535  RVA 0x03999C64
    public int get_historyDepth();
    // 0x060002B0  slot 65535  RVA 0x03999CC4
    public bool GetHistoryValue(int historyIndex);
    // 0x060002B1  slot 65535  RVA 0x03999D7C
    public void .ctor();
    // 0x17000053
    public T historyGetter { get; set; }
    // 0x17000054
    public T historyDepth { get; set; }
  }

  // token 0x02000074
  public class IntField : Field<int>
  {
    // 0x040001AC
    System.Func<int> min;
    // 0x040001AD
    System.Func<int> max;
    // 0x040001AE
    int incStep;
    // 0x040001AF
    int intStepMult;
    // 0x060002B2  slot 15  RVA 0x03999EAC
    public virtual int ValidateValue(int value);
    // 0x060002B3  slot 65535  RVA 0x03999F90
    public void .ctor();
  }

  // token 0x02000075
  public class UIntField : Field<uint>
  {
    // 0x040001B0
    System.Func<uint> min;
    // 0x040001B1
    System.Func<uint> max;
    // 0x040001B2
    uint incStep;
    // 0x040001B3
    uint intStepMult;
    // 0x060002B4  slot 15  RVA 0x04ECB8E0
    public virtual uint ValidateValue(uint value);
    // 0x060002B5  slot 65535  RVA 0x04ECB9CC
    public void .ctor();
  }

  // token 0x02000076
  public class FloatField : Field<float>
  {
    // 0x040001B4
    System.Func<float> min;
    // 0x040001B5
    System.Func<float> max;
    // 0x040001B6
    float incStep;
    // 0x040001B7
    float incStepMult;
    // 0x040001B8
    int decimals;
    // 0x060002B6  slot 15  RVA 0x039997D4
    public virtual float ValidateValue(float value);
    // 0x060002B7  slot 65535  RVA 0x039998B8
    public void .ctor();
  }

  // token 0x02000078
  private sealed class <>c
  {
    // 0x040001BF
    <>c <>9;
    // 0x040001C0
    System.Func<string, UnityEngine.GUIContent> <>9__16_0;
    // 0x040001C1
    System.Func<UnityEngine.GUIContent, string> <>9__17_0;
    // 0x060002C2  slot 65535  RVA 0x04ECDDB8
    private static void .cctor();
    // 0x060002C3  slot 65535  RVA 0x04ECDE18
    public void .ctor();
    // 0x060002C4  slot 65535  RVA 0x04ECDE20
    internal UnityEngine.GUIContent <set_autoEnum>b__16_0(string x);
    // 0x060002C5  slot 65535  RVA 0x04ECDE80
    internal string <InitQuickSeparators>b__17_0(UnityEngine.GUIContent x);
  }

  // token 0x02000077
  public class EnumField : Field<int>
  {
    // 0x040001B9
    UnityEngine.GUIContent[] enumNames;
    // 0x040001BA
    int[] enumValues;
    // 0x040001BB
    int[] quickSeparators;
    // 0x040001BC
    int[] indexes;
    // 0x040001BD
    System.Func<int> <getIndex>k__BackingField;
    // 0x040001BE
    System.Action<int> <setIndex>k__BackingField;
    // 0x060002B8  slot 65535  RVA 0x03998FF8
    public System.Func<int> get_getIndex();
    // 0x060002B9  slot 65535  RVA 0x03999000
    public void set_getIndex(System.Func<int> value);
    // 0x060002BA  slot 65535  RVA 0x03999008
    public System.Action<int> get_setIndex();
    // 0x060002BB  slot 65535  RVA 0x03999010
    public void set_setIndex(System.Action<int> value);
    // 0x060002BC  slot 65535  RVA 0x03999018
    public int get_currentIndex();
    // 0x060002BD  slot 65535  RVA 0x03999098
    public void set_currentIndex(int value);
    // 0x060002BE  slot 65535  RVA 0x03999130
    public void set_autoEnum(System.Type value);
    // 0x060002BF  slot 65535  RVA 0x03999518
    internal void InitQuickSeparators();
    // 0x060002C0  slot 65535  RVA 0x03999414
    internal void InitIndexes();
    // 0x060002C1  slot 65535  RVA 0x03999788
    public void .ctor();
    // 0x17000055
    public T getIndex { get; set; }
    // 0x17000056
    public T setIndex { get; set; }
    // 0x17000057
    public T currentIndex { get; set; }
    // 0x17000058
    public void autoEnum { get; set; }
  }

  // token 0x02000079
  public class HistoryEnumField : EnumField
  {
    // 0x040001C2
    System.Func<int>[] <historyIndexGetter>k__BackingField;
    // 0x060002C6  slot 65535  RVA 0x03999D80
    public System.Func<int>[] get_historyIndexGetter();
    // 0x060002C7  slot 65535  RVA 0x03999D88
    public void set_historyIndexGetter(System.Func<int>[] value);
    // 0x060002C8  slot 65535  RVA 0x03999D90
    public int get_historyDepth();
    // 0x060002C9  slot 65535  RVA 0x03999DF0
    public int GetHistoryValue(int historyIndex);
    // 0x060002CA  slot 65535  RVA 0x03999EA8
    public void .ctor();
    // 0x17000059
    public T historyIndexGetter { get; set; }
    // 0x1700005A
    public T historyDepth { get; set; }
  }

  // token 0x0200007B
  private sealed class <>c
  {
    // 0x040001C6
    <>c <>9;
    // 0x040001C7
    System.Func<string, UnityEngine.GUIContent> <>9__10_0;
    // 0x060002D2  slot 65535  RVA 0x04ECDCF0
    private static void .cctor();
    // 0x060002D3  slot 65535  RVA 0x04ECDD50
    public void .ctor();
    // 0x060002D4  slot 65535  RVA 0x04ECDD58
    internal UnityEngine.GUIContent <set_enumType>b__10_0(string x);
  }

  // token 0x0200007A
  public class BitField : Field<System.Enum>
  {
    // 0x040001C3
    UnityEngine.GUIContent[] <enumNames>k__BackingField;
    // 0x040001C4
    int[] <enumValues>k__BackingField;
    // 0x040001C5
    System.Type m_EnumType;
    // 0x060002CB  slot 65535  RVA 0x03997BB0
    public UnityEngine.GUIContent[] get_enumNames();
    // 0x060002CC  slot 65535  RVA 0x03997BB8
    private void set_enumNames(UnityEngine.GUIContent[] value);
    // 0x060002CD  slot 65535  RVA 0x03997BC0
    public int[] get_enumValues();
    // 0x060002CE  slot 65535  RVA 0x03997BC8
    private void set_enumValues(int[] value);
    // 0x060002CF  slot 65535  RVA 0x03997BD0
    public void set_enumType(System.Type value);
    // 0x060002D0  slot 65535  RVA 0x03997EAC
    public System.Type get_enumType();
    // 0x060002D1  slot 65535  RVA 0x03997EFC
    public void .ctor();
    // 0x1700005B
    public T enumNames { get; set; }
    // 0x1700005C
    public T enumValues { get; set; }
    // 0x1700005D
    public T enumType { get; set; }
  }

  // token 0x0200007C
  public class ColorField : Field<UnityEngine.Color>
  {
    // 0x040001C8
    bool hdr;
    // 0x040001C9
    bool showAlpha;
    // 0x040001CA
    bool showPicker;
    // 0x040001CB
    float incStep;
    // 0x040001CC
    float incStepMult;
    // 0x040001CD
    int decimals;
    // 0x060002D5  slot 15  RVA 0x03997FAC
    public virtual UnityEngine.Color ValidateValue(UnityEngine.Color value);
    // 0x060002D6  slot 65535  RVA 0x0399808C
    public void .ctor();
  }

  // token 0x0200007D
  public class Vector2Field : Field<UnityEngine.Vector2>
  {
    // 0x040001CE
    float incStep;
    // 0x040001CF
    float incStepMult;
    // 0x040001D0
    int decimals;
    // 0x060002D7  slot 65535  RVA 0x04ECBB80
    public void .ctor();
  }

  // token 0x0200007E
  public class Vector3Field : Field<UnityEngine.Vector3>
  {
    // 0x040001D1
    float incStep;
    // 0x040001D2
    float incStepMult;
    // 0x040001D3
    int decimals;
    // 0x060002D8  slot 65535  RVA 0x04ECBBE0
    public void .ctor();
  }

  // token 0x0200007F
  public class Vector4Field : Field<UnityEngine.Vector4>
  {
    // 0x040001D4
    float incStep;
    // 0x040001D5
    float incStepMult;
    // 0x040001D6
    int decimals;
    // 0x060002D9  slot 65535  RVA 0x04ECBC40
    public void .ctor();
  }

  // token 0x02000081
  private sealed class <>c
  {
    // 0x040001DC
    <>c <>9;
    // 0x040001DD
    System.Action<Panel> <>9__29_0;
    // 0x060002F0  slot 65535  RVA 0x04ECDF54
    private static void .cctor();
    // 0x060002F1  slot 65535  RVA 0x04ECDFB4
    public void .ctor();
    // 0x060002F2  slot 65535  RVA 0x04ECDFBC
    internal void <.ctor>b__29_0(Panel <p0>);
  }

  // token 0x02000080
  public class Panel
  {
    // 0x040001D7
    Flags <flags>k__BackingField;
    // 0x040001D8
    string <displayName>k__BackingField;
    // 0x040001D9
    int <groupIndex>k__BackingField;
    // 0x040001DA
    UnityEngine.Rendering.ObservableList<Widget> <children>k__BackingField;
    // 0x040001DB
    System.Action<Panel> onSetDirty;
    // 0x060002DA  slot 65535  RVA 0x03999FE8
    public Flags get_flags();
    // 0x060002DB  slot 65535  RVA 0x03999FF0
    public void set_flags(Flags value);
    // 0x060002DC  slot 5  RVA 0x03999FF8
    public virtual sealed string get_displayName();
    // 0x060002DD  slot 6  RVA 0x0399A000
    public virtual sealed void set_displayName(string value);
    // 0x060002DE  slot 65535  RVA 0x0399A008
    public int get_groupIndex();
    // 0x060002DF  slot 65535  RVA 0x0399A010
    public void set_groupIndex(int value);
    // 0x060002E0  slot 7  RVA 0x0399A018
    public virtual sealed string get_queryPath();
    // 0x060002E1  slot 65535  RVA 0x0399A068
    public bool get_isEditorOnly();
    // 0x060002E2  slot 65535  RVA 0x0399A0BC
    public bool get_isRuntimeOnly();
    // 0x060002E3  slot 65535  RVA 0x0399A110
    public bool get_isInactiveInEditor();
    // 0x060002E4  slot 65535  RVA 0x0399A180
    public bool get_editorForceUpdate();
    // 0x060002E5  slot 4  RVA 0x0399A1D4
    public virtual sealed UnityEngine.Rendering.ObservableList<Widget> get_children();
    // 0x060002E6  slot 65535  RVA 0x0399A1DC
    private void set_children(UnityEngine.Rendering.ObservableList<Widget> value);
    // 0x060002E7  slot 65535  RVA 0x0399A1E4
    public void add_onSetDirty(System.Action<Panel> value);
    // 0x060002E8  slot 65535  RVA 0x0399A284
    public void remove_onSetDirty(System.Action<Panel> value);
    // 0x060002E9  slot 65535  RVA 0x0399A324
    public void .ctor();
    // 0x060002EA  slot 9  RVA 0x0399A534
    protected virtual void OnItemAdded(UnityEngine.Rendering.ObservableList<Widget> sender, UnityEngine.Rendering.ListChangedEventArgs<Widget> e);
    // 0x060002EB  slot 10  RVA 0x0399A5D4
    protected virtual void OnItemRemoved(UnityEngine.Rendering.ObservableList<Widget> sender, UnityEngine.Rendering.ListChangedEventArgs<Widget> e);
    // 0x060002EC  slot 65535  RVA 0x039989B4
    public void SetDirty();
    // 0x060002ED  slot 2  RVA 0x0399A674
    public virtual int GetHashCode();
    // 0x060002EE  slot 8  RVA 0x0399A930
    private virtual sealed int System.IComparable<UnityEngine.Rendering.DebugUI.Panel>.CompareTo(Panel other);
    // 0x060002EF  slot 65535  RVA 0x0399A9B0
    public int <>iFixBaseProxy_GetHashCode();
    // 0x1700005E
    public T flags { get; set; }
    // 0x1700005F
    public T displayName { get; set; }
    // 0x17000060
    public T groupIndex { get; set; }
    // 0x17000061
    public T queryPath { get; set; }
    // 0x17000062
    public T isEditorOnly { get; set; }
    // 0x17000063
    public T isRuntimeOnly { get; set; }
    // 0x17000064
    public T isInactiveInEditor { get; set; }
    // 0x17000065
    public T editorForceUpdate { get; set; }
    // 0x17000066
    public T children { get; set; }
    // 0x14000008
    public event System.Action<Panel> onSetDirty;
  }

  // token 0x02000082
  public sealed enum Flags
  {
    // 0x040001DE
    int value__;
    // 0x040001DF
    Flags None;
    // 0x040001E0
    Flags EditorOnly;
    // 0x040001E1
    Flags RuntimeOnly;
    // 0x040001E2
    Flags EditorForceUpdate;
  }

  // token 0x02000083
  public interface Widget
  {
    // 0x040001E3
    Panel m_Panel;
    // 0x040001E4
    IContainer m_Parent;
    // 0x040001E5
    Flags <flags>k__BackingField;
    // 0x040001E6
    string <displayName>k__BackingField;
    // 0x040001E7
    string <queryPath>k__BackingField;
    // 0x060002F3  slot 4  RVA 0x04ECBCA0
    public virtual Panel get_panel();
    // 0x060002F4  slot 5  RVA 0x04ECBCF8
    internal abstract void set_panel(Panel value);
    // 0x060002F5  slot 6  RVA 0x04ECBD58
    public virtual IContainer get_parent();
    // 0x060002F6  slot 7  RVA 0x04ECBDB0
    internal abstract void set_parent(IContainer value);
    // 0x060002F7  slot 65535  RVA 0x04ECBE10
    public Flags get_flags();
    // 0x060002F8  slot 65535  RVA 0x04ECBE18
    public void set_flags(Flags value);
    // 0x060002F9  slot 8  RVA 0x04ECBE20
    public virtual sealed string get_displayName();
    // 0x060002FA  slot 9  RVA 0x04ECBE28
    public virtual sealed void set_displayName(string value);
    // 0x060002FB  slot 10  RVA 0x04ECBE30
    public virtual sealed string get_queryPath();
    // 0x060002FC  slot 65535  RVA 0x04ECBE38
    private void set_queryPath(string value);
    // 0x060002FD  slot 65535  RVA 0x04ECBE40
    public bool get_isEditorOnly();
    // 0x060002FE  slot 65535  RVA 0x04ECBE9C
    public bool get_isRuntimeOnly();
    // 0x060002FF  slot 65535  RVA 0x04ECBEF8
    public bool get_isInactiveInEditor();
    // 0x06000300  slot 11  RVA 0x04ECBF70
    internal abstract void GenerateQueryPath();
    // 0x06000301  slot 2  RVA 0x04ECC094
    public virtual int GetHashCode();
    // 0x06000302  slot 65535  RVA 0x04ECBAF0
    protected void .ctor();
    // 0x06000303  slot 65535  RVA 0x04ECC0F8
    public int <>iFixBaseProxy_GetHashCode();
    // 0x17000067
    public T panel { get; set; }
    // 0x17000068
    public T parent { get; set; }
    // 0x17000069
    public T flags { get; set; }
    // 0x1700006A
    public T displayName { get; set; }
    // 0x1700006B
    public T queryPath { get; set; }
    // 0x1700006C
    public T isEditorOnly { get; set; }
    // 0x1700006D
    public T isRuntimeOnly { get; set; }
    // 0x1700006E
    public TProcessor isInactiveInEditor { get; set; }
  }

  // token 0x02000084
  public interface IContainer
  {
    // 0x06000304  slot 0  no body
    public virtual UnityEngine.Rendering.ObservableList<Widget> get_children();
    // 0x06000305  slot 1  no body
    public virtual string get_displayName();
    // 0x06000306  slot 2  no body
    public virtual void set_displayName(string value);
    // 0x06000307  slot 3  no body
    public virtual string get_queryPath();
    // 0x1700006F
    public T children { get; set; }
    // 0x17000070
    public T displayName { get; set; }
    // 0x17000071
    public T queryPath { get; set; }
  }

  // token 0x02000085
  public interface IValueField
  {
    // 0x06000308  slot 0  no body
    public virtual object GetValue();
    // 0x06000309  slot 1  no body
    public virtual void SetValue(object value);
    // 0x0600030A  slot 2  no body
    public virtual object ValidateValue(object value);
  }

  // token 0x02000086
  public class Button : Widget
  {
    // 0x040001E8
    System.Action <action>k__BackingField;
    // 0x0600030B  slot 65535  RVA 0x03997F94
    public System.Action get_action();
    // 0x0600030C  slot 65535  RVA 0x03997F9C
    public void set_action(System.Action value);
    // 0x0600030D  slot 65535  RVA 0x03997FA4
    public void .ctor();
    // 0x17000072
    public T action { get; set; }
  }

  // token 0x02000087
  public class Value : Widget
  {
    // 0x040001E9
    System.Func<object> <getter>k__BackingField;
    // 0x040001EA
    float refreshRate;
    // 0x0600030E  slot 65535  RVA 0x04ECBA7C
    public System.Func<object> get_getter();
    // 0x0600030F  slot 65535  RVA 0x04ECBA84
    public void set_getter(System.Func<object> value);
    // 0x06000310  slot 65535  RVA 0x04ECBA8C
    public void .ctor();
    // 0x06000311  slot 65535  RVA 0x04ECBAF8
    public object GetValue();
    // 0x17000073
    public T getter { get; set; }
  }

namespace UnityEngine.Rendering
{
  // token 0x0200006A
  public class DebugUI
  {
    // 0x0600027D  slot 65535  RVA 0x0474327C
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000088
  internal class DebugUpdater : UnityEngine.MonoBehaviour
  {
    // 0x06000312  slot 65535  RVA 0x0474F2CC
    private static void RuntimeInit();
    // 0x06000313  slot 65535  RVA 0x0474F458
    private void Update();
    // 0x06000314  slot 65535  RVA 0x0474F60C
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000089
  public class MousePositionDebug
  {
    // 0x040001EB
    UnityEngine.Rendering.MousePositionDebug s_Instance;
    // 0x06000315  slot 65535  RVA 0x03CECE70
    public static UnityEngine.Rendering.MousePositionDebug get_instance();
    // 0x06000316  slot 65535  RVA 0x03CECF6C
    public void Build();
    // 0x06000317  slot 65535  RVA 0x03CECFC0
    public void Cleanup();
    // 0x06000318  slot 65535  RVA 0x03CED014
    public UnityEngine.Vector2 GetMousePosition(float ScreenHeight, bool sceneView);
    // 0x06000319  slot 65535  RVA 0x03CED088
    private UnityEngine.Vector2 GetInputMousePosition();
    // 0x0600031A  slot 65535  RVA 0x03CED0E0
    public UnityEngine.Vector2 GetMouseClickPosition(float ScreenHeight);
    // 0x0600031B  slot 65535  RVA 0x03CECF64
    public void .ctor();
    // 0x0600031C  slot 65535  RVA 0x03CED14C
    private static void .cctor();
    // 0x17000074
    public T instance { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200008A
  internal class TProfilingSampler`1 : UnityEngine.Rendering.ProfilingSampler
  {
    // 0x040001EC
    System.Collections.Generic.Dictionary<TEnum, UnityEngine.Rendering.TProfilingSampler<TEnum>> samples;
    // 0x0600031D  slot 65535  no body
    private static void .cctor();
    // 0x0600031E  slot 65535  no body
    public void .ctor(string name);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200008B
  public class ProfilingSampler
  {
    // 0x040001ED
    UnityEngine.Profiling.CustomSampler <sampler>k__BackingField;
    // 0x040001EE
    UnityEngine.Profiling.CustomSampler <inlineSampler>k__BackingField;
    // 0x040001EF
    string <name>k__BackingField;
    // 0x040001F0
    UnityEngine.Profiling.Recorder m_Recorder;
    // 0x040001F1
    UnityEngine.Profiling.Recorder m_InlineRecorder;
    // 0x0600031F  slot 65535  no body
    public static UnityEngine.Rendering.ProfilingSampler Get(TEnum marker);
    // 0x06000320  slot 65535  RVA 0x03CEFE50
    public void .ctor(string name);
    // 0x06000321  slot 65535  RVA 0x03CEFF58
    public void Begin(UnityEngine.Rendering.CommandBuffer cmd);
    // 0x06000322  slot 65535  RVA 0x03CEFFFC
    public void End(UnityEngine.Rendering.CommandBuffer cmd);
    // 0x06000323  slot 65535  RVA 0x03CF00A0
    internal bool IsValid();
    // 0x06000324  slot 65535  RVA 0x03CF0110
    internal UnityEngine.Profiling.CustomSampler get_sampler();
    // 0x06000325  slot 65535  RVA 0x03CF0118
    private void set_sampler(UnityEngine.Profiling.CustomSampler value);
    // 0x06000326  slot 65535  RVA 0x03CF0120
    internal UnityEngine.Profiling.CustomSampler get_inlineSampler();
    // 0x06000327  slot 65535  RVA 0x03CF0128
    private void set_inlineSampler(UnityEngine.Profiling.CustomSampler value);
    // 0x06000328  slot 65535  RVA 0x03CF0130
    public string get_name();
    // 0x06000329  slot 65535  RVA 0x03CF0138
    private void set_name(string value);
    // 0x0600032A  slot 65535  RVA 0x03CF0140
    public void set_enableRecording(bool value);
    // 0x0600032B  slot 65535  RVA 0x03CF01C4
    public float get_gpuElapsedTime();
    // 0x0600032C  slot 65535  RVA 0x03CF0250
    public int get_gpuSampleCount();
    // 0x0600032D  slot 65535  RVA 0x03CF02D4
    public float get_cpuElapsedTime();
    // 0x0600032E  slot 65535  RVA 0x03CF0360
    public int get_cpuSampleCount();
    // 0x0600032F  slot 65535  RVA 0x03CF03E4
    public float get_inlineCpuElapsedTime();
    // 0x06000330  slot 65535  RVA 0x03CF0470
    public int get_inlineCpuSampleCount();
    // 0x06000331  slot 65535  RVA 0x03CF04F4
    private void .ctor();
    // 0x17000075
    public T sampler { get; set; }
    // 0x17000076
    public T inlineSampler { get; set; }
    // 0x17000077
    public T name { get; set; }
    // 0x17000078
    public void enableRecording { get; set; }
    // 0x17000079
    public TProcessor gpuElapsedTime { get; set; }
    // 0x1700007A
    public ArrayType gpuSampleCount { get; set; }
    // 0x1700007B
    public FieldType cpuElapsedTime { get; set; }
    // 0x1700007C
    public ReturnType cpuSampleCount { get; set; }
    // 0x1700007D
    public ReturnType inlineCpuElapsedTime { get; set; }
    // 0x1700007E
    public FieldType inlineCpuSampleCount { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200008C
  public sealed struct ProfilingScope
  {
    // 0x06000332  slot 65535  RVA 0x03CEEDB0
    public void .ctor(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.ProfilingSampler sampler);
    // 0x06000333  slot 4  RVA 0x03CEEE48
    public virtual sealed void Dispose();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200008D
  public sealed struct ProfilingSample
  {
    // 0x040001F2
    UnityEngine.Rendering.CommandBuffer m_Cmd;
    // 0x040001F3
    string m_Name;
    // 0x040001F4
    bool m_Disposed;
    // 0x040001F5
    UnityEngine.Profiling.CustomSampler m_Sampler;
    // 0x06000334  slot 65535  RVA 0x03CEFC0C
    public void .ctor(UnityEngine.Rendering.CommandBuffer cmd, string name, UnityEngine.Profiling.CustomSampler sampler);
    // 0x06000335  slot 65535  RVA 0x03CEFCA0
    public void .ctor(UnityEngine.Rendering.CommandBuffer cmd, string format, object arg);
    // 0x06000336  slot 65535  RVA 0x03CEFCE0
    public void .ctor(UnityEngine.Rendering.CommandBuffer cmd, string format, object[] args);
    // 0x06000337  slot 4  RVA 0x03CEFD20
    public virtual sealed void Dispose();
    // 0x06000338  slot 65535  RVA 0x03CEFD7C
    private void Dispose(bool disposing);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200008E
  public class DocumentationInfo
  {
    // 0x040001F6
    string version;
    // 0x06000339  slot 65535  RVA 0x0474FC88
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200008F
  internal class Documentation : UnityEngine.Rendering.DocumentationInfo
  {
    // 0x040001F7
    string baseURL;
    // 0x040001F8
    string subURL;
    // 0x040001F9
    string endURL;
    // 0x040001FA
    string baseURLHDRP;
    // 0x0600033A  slot 65535  RVA 0x0474FC80
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000090
  public sealed enum PackingRules
  {
    // 0x040001FB
    int value__;
    // 0x040001FC
    UnityEngine.Rendering.PackingRules Exact;
    // 0x040001FD
    UnityEngine.Rendering.PackingRules Aggressive;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000091
  public sealed enum FieldPacking
  {
    // 0x040001FE
    int value__;
    // 0x040001FF
    UnityEngine.Rendering.FieldPacking NoPacking;
    // 0x04000200
    UnityEngine.Rendering.FieldPacking R11G11B10;
    // 0x04000201
    UnityEngine.Rendering.FieldPacking PackedFloat;
    // 0x04000202
    UnityEngine.Rendering.FieldPacking PackedUint;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000092
  public sealed enum FieldPrecision
  {
    // 0x04000203
    int value__;
    // 0x04000204
    UnityEngine.Rendering.FieldPrecision Half;
    // 0x04000205
    UnityEngine.Rendering.FieldPrecision Real;
    // 0x04000206
    UnityEngine.Rendering.FieldPrecision Default;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000093
  public class GenerateHLSL : System.Attribute
  {
    // 0x04000207
    UnityEngine.Rendering.PackingRules packingRules;
    // 0x04000208
    bool containsPackedFields;
    // 0x04000209
    bool needAccessors;
    // 0x0400020A
    bool needSetters;
    // 0x0400020B
    bool needParamDebug;
    // 0x0400020C
    int paramDefinesStart;
    // 0x0400020D
    bool omitStructDeclaration;
    // 0x0400020E
    bool generateCBuffer;
    // 0x0400020F
    int constantRegister;
    // 0x0600033B  slot 65535  RVA 0x033D5960
    public void .ctor(UnityEngine.Rendering.PackingRules rules, bool needAccessors, bool needSetters, bool needParamDebug, int paramDefinesStart, bool omitStructDeclaration, bool containsPackedFields, bool generateCBuffer, int constantRegister);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000094
  public class SurfaceDataAttributes : System.Attribute
  {
    // 0x04000210
    string[] displayNames;
    // 0x04000211
    bool isDirection;
    // 0x04000212
    bool sRGBDisplay;
    // 0x04000213
    UnityEngine.Rendering.FieldPrecision precision;
    // 0x04000214
    bool checkIsNormalized;
    // 0x0600033C  slot 65535  RVA 0x0398BB8C
    public void .ctor(string displayName, bool isDirection, bool sRGBDisplay, UnityEngine.Rendering.FieldPrecision precision, bool checkIsNormalized);
    // 0x0600033D  slot 65535  RVA 0x0398BC7C
    public void .ctor(string[] displayNames, bool isDirection, bool sRGBDisplay, bool checkIsNormalized, UnityEngine.Rendering.FieldPrecision precision);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000095
  public class HLSLArray : System.Attribute
  {
    // 0x04000215
    int arraySize;
    // 0x04000216
    System.Type elementType;
    // 0x0600033E  slot 65535  RVA 0x033D5B6C
    public void .ctor(int arraySize, System.Type elementType);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000096
  public class PackingAttribute : System.Attribute
  {
    // 0x04000217
    string[] displayNames;
    // 0x04000218
    float[] range;
    // 0x04000219
    UnityEngine.Rendering.FieldPacking packingScheme;
    // 0x0400021A
    int offsetInSource;
    // 0x0400021B
    int sizeInBits;
    // 0x0400021C
    bool isDirection;
    // 0x0400021D
    bool sRGBDisplay;
    // 0x0400021E
    bool checkIsNormalized;
    // 0x0600033F  slot 65535  RVA 0x03CEDF68
    public void .ctor(string[] displayNames, UnityEngine.Rendering.FieldPacking packingScheme, int bitSize, int offsetInSource, float minValue, float maxValue, bool isDirection, bool sRGBDisplay, bool checkIsNormalized);
    // 0x06000340  slot 65535  RVA 0x03CEE064
    public void .ctor(string displayName, UnityEngine.Rendering.FieldPacking packingScheme, int bitSize, int offsetInSource, float minValue, float maxValue, bool isDirection, bool sRGBDisplay, bool checkIsNormalized);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000097
  public sealed struct ShaderGenUInt4
  {
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000098
  public class BufferedRTHandleSystem
  {
    // 0x0400021F
    System.Collections.Generic.Dictionary<int, UnityEngine.Rendering.RTHandle[]> m_RTHandles;
    // 0x04000220
    UnityEngine.Rendering.RTHandleSystem m_RTHandleSystem;
    // 0x04000221
    bool m_DisposedValue;
    // 0x06000341  slot 65535  RVA 0x042D00F8
    public int get_maxWidth();
    // 0x06000342  slot 65535  RVA 0x042D0158
    public int get_maxHeight();
    // 0x06000343  slot 65535  RVA 0x042D01B8
    public UnityEngine.Rendering.RTHandleProperties get_rtHandleProperties();
    // 0x06000344  slot 65535  RVA 0x042D023C
    public UnityEngine.Rendering.RTHandle GetFrameRT(int bufferId, int frameIndex);
    // 0x06000345  slot 65535  RVA 0x042D0340
    public void AllocBuffer(int bufferId, System.Func<UnityEngine.Rendering.RTHandleSystem, int, UnityEngine.Rendering.RTHandle> allocator, int bufferCount);
    // 0x06000346  slot 65535  RVA 0x042D0524
    public void ReleaseBuffer(int bufferId);
    // 0x06000347  slot 65535  RVA 0x042D0654
    public void SwapAndSetReferenceSize(int width, int height, UnityEngine.Rendering.MSAASamples msaaSamples);
    // 0x06000348  slot 65535  RVA 0x042D09E0
    public void ResetReferenceSize(int width, int height);
    // 0x06000349  slot 65535  RVA 0x042D06EC
    private void Swap();
    // 0x0600034A  slot 65535  RVA 0x042D0A64
    private void Dispose(bool disposing);
    // 0x0600034B  slot 4  RVA 0x042D0CE4
    public virtual sealed void Dispose();
    // 0x0600034C  slot 65535  RVA 0x042D0AF0
    public void ReleaseAll();
    // 0x0600034D  slot 65535  RVA 0x042D0D40
    public void .ctor();
    // 0x1700007F
    public T maxWidth { get; set; }
    // 0x17000080
    public T maxHeight { get; set; }
    // 0x17000081
    public T rtHandleProperties { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x02000099
  public sealed enum DepthBits
  {
    // 0x04000222
    int value__;
    // 0x04000223
    UnityEngine.Rendering.DepthBits None;
    // 0x04000224
    UnityEngine.Rendering.DepthBits Depth8;
    // 0x04000225
    UnityEngine.Rendering.DepthBits Depth16;
    // 0x04000226
    UnityEngine.Rendering.DepthBits Depth24;
    // 0x04000227
    UnityEngine.Rendering.DepthBits Depth32;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200009A
  public sealed enum MSAASamples
  {
    // 0x04000228
    int value__;
    // 0x04000229
    UnityEngine.Rendering.MSAASamples None;
    // 0x0400022A
    UnityEngine.Rendering.MSAASamples MSAA2x;
    // 0x0400022B
    UnityEngine.Rendering.MSAASamples MSAA4x;
    // 0x0400022C
    UnityEngine.Rendering.MSAASamples MSAA8x;
  }
}

  // token 0x0200009C
  private sealed enum BlitType
  {
    // 0x04000230
    int value__;
    // 0x04000231
    BlitType PADDING;
    // 0x04000232
    BlitType PADDING_MULTIPLY;
    // 0x04000233
    BlitType OCTAHEDRAL_PADDING;
    // 0x04000234
    BlitType OCTAHEDRAL_PADDING_MULTIPLY;
  }

namespace UnityEngine.Rendering
{
  // token 0x0200009B
  public class PowerOfTwoTextureAtlas : UnityEngine.Rendering.Texture2DAtlas
  {
    // 0x0400022D
    int m_mipPadding;
    // 0x0400022E
    float k_mipmapFactorApprox;
    // 0x0400022F
    System.Collections.Generic.Dictionary<int, UnityEngine.Vector2Int> m_requestedTexture;
    // 0x0600034E  slot 65535  RVA 0x03CEE484
    public void .ctor(int size, int mippadding, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.FilterMode filterMode, string name, bool useMipMap);
    // 0x0600034F  slot 65535  RVA 0x03CEE584
    public int get_mipPadding();
    // 0x06000350  slot 65535  RVA 0x03CEE5DC
    private int GetTexturePadding();
    // 0x06000351  slot 65535  RVA 0x03CEE65C
    private static int PreviousPowerOfTwo(int size);
    // 0x06000352  slot 65535  RVA 0x03CEE6D8
    private void TextureSizeToPowerOfTwo(UnityEngine.Texture texture, int width, int height);
    // 0x06000353  slot 65535  RVA 0x03CEE770
    private UnityEngine.Vector2 GetPowerOfTwoTextureSize(UnityEngine.Texture texture);
    // 0x06000354  slot 65535  RVA 0x03CEE820
    public UnityEngine.Vector4 GetPayloadScaleOffset(UnityEngine.Texture texture, UnityEngine.Vector4 scaleOffset);
    // 0x06000355  slot 65535  RVA 0x03CEE8D8
    public static UnityEngine.Vector4 GetPayloadScaleOffset(UnityEngine.Vector2 textureSize, UnityEngine.Vector2 paddingSize, UnityEngine.Vector4 scaleOffset);
    // 0x06000356  slot 65535  RVA 0x03CEE9B4
    private void Blit2DTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, UnityEngine.Vector4 sourceScaleOffset, bool blitMips, BlitType blitType);
    // 0x06000357  slot 4  RVA 0x03CEEE9C
    public virtual void BlitTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, UnityEngine.Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID);
    // 0x06000358  slot 65535  RVA 0x03CEF038
    public void BlitTextureMultiply(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, UnityEngine.Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID);
    // 0x06000359  slot 65535  RVA 0x03CEF1D4
    public void BlitOctahedralTextureMultiply(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, UnityEngine.Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID);
    // 0x0600035A  slot 7  RVA 0x03CEF370
    public virtual bool AllocateTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, int width, int height, int overrideInstanceID);
    // 0x0600035B  slot 65535  RVA 0x03CEF688
    public void ResetRequestedTexture();
    // 0x0600035C  slot 65535  RVA 0x03CEF710
    public bool ReserveSpace(UnityEngine.Texture texture);
    // 0x0600035D  slot 65535  RVA 0x03CEF7B0
    public bool ReserveSpace(UnityEngine.Texture texture, int width, int height);
    // 0x0600035E  slot 65535  RVA 0x03CEF998
    public bool ReserveSpace(UnityEngine.Texture textureA, UnityEngine.Texture textureB, int width, int height);
    // 0x0600035F  slot 65535  RVA 0x03CEF848
    private bool ReserveSpace(int id, int width, int height);
    // 0x06000360  slot 65535  RVA 0x03CEFA48
    public static long GetApproxCacheSizeInByte(int nbElement, int resolution, bool hasMipmap, UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x06000361  slot 65535  RVA 0x03CEFB24
    public static int GetMaxCacheSizeForWeightInByte(int weight, bool hasMipmap, UnityEngine.Experimental.Rendering.GraphicsFormat format);
    // 0x06000362  slot 65535  RVA 0x03CEFBF8
    public void <>iFixBaseProxy_BlitTexture(UnityEngine.Rendering.CommandBuffer P0, UnityEngine.Vector4 P1, UnityEngine.Texture P2, UnityEngine.Vector4 P3, bool P4, int P5);
    // 0x06000363  slot 65535  RVA 0x03CEFC04
    public bool <>iFixBaseProxy_AllocateTexture(UnityEngine.Rendering.CommandBuffer P0, UnityEngine.Vector4 P1, UnityEngine.Texture P2, int P3, int P4, int P5);
    // 0x17000082
    public T mipPadding { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200009D
  public class RTHandle
  {
    // 0x04000235
    UnityEngine.Rendering.RTHandleSystem m_Owner;
    // 0x04000236
    UnityEngine.RenderTexture m_RT;
    // 0x04000237
    UnityEngine.Texture m_ExternalTexture;
    // 0x04000238
    UnityEngine.Rendering.RenderTargetIdentifier m_NameID;
    // 0x04000239
    bool m_EnableMSAA;
    // 0x0400023A
    bool m_EnableRandomWrite;
    // 0x0400023B
    bool m_EnableHWDynamicScale;
    // 0x0400023C
    string m_Name;
    // 0x0400023D
    UnityEngine.Vector2 <scaleFactor>k__BackingField;
    // 0x0400023E
    UnityEngine.Rendering.ScaleFunc scaleFunc;
    // 0x0400023F
    bool <useScaling>k__BackingField;
    // 0x04000240
    UnityEngine.Vector2Int <referenceSize>k__BackingField;
    // 0x06000364  slot 65535  RVA 0x03CF04FC
    public UnityEngine.Vector2 get_scaleFactor();
    // 0x06000365  slot 65535  RVA 0x03CF0504
    internal void set_scaleFactor(UnityEngine.Vector2 value);
    // 0x06000366  slot 65535  RVA 0x03CF050C
    public bool get_useScaling();
    // 0x06000367  slot 65535  RVA 0x03CF0514
    internal void set_useScaling(bool value);
    // 0x06000368  slot 65535  RVA 0x03CF0520
    public UnityEngine.Vector2Int get_referenceSize();
    // 0x06000369  slot 65535  RVA 0x03CF0528
    internal void set_referenceSize(UnityEngine.Vector2Int value);
    // 0x0600036A  slot 65535  RVA 0x03CF0530
    public UnityEngine.Rendering.RTHandleProperties get_rtHandleProperties();
    // 0x0600036B  slot 65535  RVA 0x03CF0628
    public UnityEngine.RenderTexture get_rt();
    // 0x0600036C  slot 65535  RVA 0x03CF0680
    public UnityEngine.Rendering.RenderTargetIdentifier get_nameID();
    // 0x0600036D  slot 65535  RVA 0x03CEF630
    public string get_name();
    // 0x0600036E  slot 65535  RVA 0x03CF0700
    public bool get_isMSAAEnabled();
    // 0x0600036F  slot 65535  RVA 0x03CF0758
    internal void .ctor(UnityEngine.Rendering.RTHandleSystem owner);
    // 0x06000370  slot 65535  RVA 0x03CF0784
    public static UnityEngine.RenderTexture op_Implicit(UnityEngine.Rendering.RTHandle handle);
    // 0x06000371  slot 65535  RVA 0x03CF07F0
    public static UnityEngine.Texture op_Implicit(UnityEngine.Rendering.RTHandle handle);
    // 0x06000372  slot 65535  RVA 0x03CEEDB4
    public static UnityEngine.Rendering.RenderTargetIdentifier op_Implicit(UnityEngine.Rendering.RTHandle handle);
    // 0x06000373  slot 65535  RVA 0x03CF08C4
    internal void SetRenderTexture(UnityEngine.RenderTexture rt);
    // 0x06000374  slot 65535  RVA 0x03CF0968
    internal void SetTexture(UnityEngine.Texture tex);
    // 0x06000375  slot 65535  RVA 0x03CF0A0C
    internal void SetTexture(UnityEngine.Rendering.RenderTargetIdentifier tex);
    // 0x06000376  slot 65535  RVA 0x03CF0AA4
    public void Release();
    // 0x06000377  slot 65535  RVA 0x03CF0C4C
    public UnityEngine.Vector2Int GetScaledSize(UnityEngine.Vector2Int refSize);
    // 0x06000378  slot 65535  RVA 0x03CF0D80
    public void SwitchToFastMemory(UnityEngine.Rendering.CommandBuffer cmd, float residencyFraction, UnityEngine.Rendering.FastMemoryFlags flags, bool copyContents);
    // 0x06000379  slot 65535  RVA 0x03CF0E68
    public void CopyToFastMemory(UnityEngine.Rendering.CommandBuffer cmd, float residencyFraction, UnityEngine.Rendering.FastMemoryFlags flags);
    // 0x0600037A  slot 65535  RVA 0x03CF0F00
    public void SwitchOutFastMemory(UnityEngine.Rendering.CommandBuffer cmd, bool copyContents);
    // 0x0600037B  slot 65535  RVA 0x03CF0FB4
    public void ChangeName(string name);
    // 0x17000083
    public T scaleFactor { get; set; }
    // 0x17000084
    public T useScaling { get; set; }
    // 0x17000085
    public T referenceSize { get; set; }
    // 0x17000086
    public T rtHandleProperties { get; set; }
    // 0x17000087
    public T rt { get; set; }
    // 0x17000088
    public T nameID { get; set; }
    // 0x17000089
    public T name { get; set; }
    // 0x1700008A
    public T isMSAAEnabled { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200009E
  public sealed class ScaleFunc : System.MulticastDelegate
  {
    // 0x0600037C  slot 65535  RVA 0x0398B590
    public void .ctor(object object, System.IntPtr method);
    // 0x0600037D  slot 13  RVA 0x0398B5F0
    public virtual UnityEngine.Vector2Int Invoke(UnityEngine.Vector2Int size);
    // 0x0600037E  slot 14  RVA 0x0398B844
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Vector2Int size, System.AsyncCallback callback, object object);
    // 0x0600037F  slot 15  RVA 0x0398B8CC
    public virtual UnityEngine.Vector2Int EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x0200009F
  public sealed struct RTHandleProperties
  {
    // 0x04000241
    UnityEngine.Vector2Int previousViewportSize;
    // 0x04000242
    UnityEngine.Vector2Int previousRenderTargetSize;
    // 0x04000243
    UnityEngine.Vector2Int currentViewportSize;
    // 0x04000244
    UnityEngine.Vector2Int currentRenderTargetSize;
    // 0x04000245
    UnityEngine.Vector4 rtHandleScale;
  }
}

  // token 0x020000A1
  internal sealed enum ResizeMode
  {
    // 0x0400024F
    int value__;
    // 0x04000250
    ResizeMode Auto;
    // 0x04000251
    ResizeMode OnDemand;
  }

namespace UnityEngine.Rendering
{
  // token 0x020000A0
  public class RTHandleSystem
  {
    // 0x04000246
    bool m_HardwareDynamicResRequested;
    // 0x04000247
    bool m_ScaledRTSupportsMSAA;
    // 0x04000248
    UnityEngine.Rendering.MSAASamples m_ScaledRTCurrentMSAASamples;
    // 0x04000249
    System.Collections.Generic.HashSet<UnityEngine.Rendering.RTHandle> m_AutoSizedRTs;
    // 0x0400024A
    UnityEngine.Rendering.RTHandle[] m_AutoSizedRTsArray;
    // 0x0400024B
    System.Collections.Generic.HashSet<UnityEngine.Rendering.RTHandle> m_ResizeOnDemandRTs;
    // 0x0400024C
    UnityEngine.Rendering.RTHandleProperties m_RTHandleProperties;
    // 0x0400024D
    int m_MaxWidths;
    // 0x0400024E
    int m_MaxHeights;
    // 0x06000380  slot 65535  RVA 0x03CF05B0
    public UnityEngine.Rendering.RTHandleProperties get_rtHandleProperties();
    // 0x06000381  slot 65535  RVA 0x03CF1010
    public void .ctor();
    // 0x06000382  slot 4  RVA 0x03CF10BC
    public virtual sealed void Dispose();
    // 0x06000383  slot 65535  RVA 0x03CF1318
    public void Initialize(int width, int height, bool scaledRTsupportsMSAA, UnityEngine.Rendering.MSAASamples scaledRTMSAASamples);
    // 0x06000384  slot 65535  RVA 0x03CF1698
    public void Release(UnityEngine.Rendering.RTHandle rth);
    // 0x06000385  slot 65535  RVA 0x03CF0BAC
    internal void Remove(UnityEngine.Rendering.RTHandle rth);
    // 0x06000386  slot 65535  RVA 0x03CF1708
    public void ResetReferenceSize(int width, int height);
    // 0x06000387  slot 65535  RVA 0x03CF1AE4
    public void SetReferenceSize(int width, int height, UnityEngine.Rendering.MSAASamples msaaSamples);
    // 0x06000388  slot 65535  RVA 0x03CF179C
    public void SetReferenceSize(int width, int height, UnityEngine.Rendering.MSAASamples msaaSamples, bool reset);
    // 0x06000389  slot 65535  RVA 0x03CF1FD8
    public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes);
    // 0x0600038A  slot 65535  RVA 0x03CF21B8
    internal void SwitchResizeMode(UnityEngine.Rendering.RTHandle rth, ResizeMode mode);
    // 0x0600038B  slot 65535  RVA 0x03CF2310
    private void DemandResize(UnityEngine.Rendering.RTHandle rth);
    // 0x0600038C  slot 65535  RVA 0x03CF1B70
    public int GetMaxWidth();
    // 0x0600038D  slot 65535  RVA 0x03CF1BC8
    public int GetMaxHeight();
    // 0x0600038E  slot 65535  RVA 0x03CF25E8
    public int GetMaxWidth(float scaleFactor);
    // 0x0600038F  slot 65535  RVA 0x03CF26C8
    public int GetMaxHeight(float scaleFactor);
    // 0x06000390  slot 65535  RVA 0x03CF15C4
    private void SetMaxResolution(int width, int height);
    // 0x06000391  slot 65535  RVA 0x03CF1118
    private void Dispose(bool disposing);
    // 0x06000392  slot 65535  RVA 0x03CF1C20
    private void Resize(int width, int height, UnityEngine.Rendering.MSAASamples msaaSamples, bool sizeChanged, bool msaaSampleChanged);
    // 0x06000393  slot 65535  RVA 0x03CF27A8
    public UnityEngine.Rendering.RTHandle Alloc(int width, int height, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, UnityEngine.Rendering.MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x06000394  slot 65535  RVA 0x03CF2D28
    public UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Vector2 scaleFactor, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, bool enableMSAA, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x06000395  slot 65535  RVA 0x03CF34F0
    public UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.ScaleFunc scaleFunc, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, bool enableMSAA, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x06000396  slot 65535  RVA 0x03CF2EFC
    private UnityEngine.Rendering.RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, bool enableMSAA, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x06000397  slot 65535  RVA 0x03CF3710
    public UnityEngine.Rendering.RTHandle Alloc(UnityEngine.RenderTexture texture);
    // 0x06000398  slot 65535  RVA 0x03CF37EC
    public UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Texture texture);
    // 0x06000399  slot 65535  RVA 0x03CF38C8
    public UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.RenderTargetIdentifier texture);
    // 0x0600039A  slot 65535  RVA 0x03CF3998
    public UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.RenderTargetIdentifier texture, string name);
    // 0x0600039B  slot 65535  RVA 0x03CF3AB0
    private static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.RTHandle tex);
    // 0x0600039C  slot 65535  RVA 0x03CF3B68
    internal string DumpRTInfo();
    // 0x1700008B
    public T rtHandleProperties { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000A2
  public sealed interface RTHandles
  {
    // 0x04000252
    UnityEngine.Rendering.RTHandleSystem s_DefaultInstance;
    // 0x04000253
    float screenScale;
    // 0x0600039D  slot 65535  RVA 0x03CF3EBC
    private static int GetMaxWidth(float scaleFactor);
    // 0x0600039E  slot 65535  RVA 0x03CF3F70
    private static int GetMaxHeight(float scaleFactor);
    // 0x0600039F  slot 65535  RVA 0x03CF4024
    public static UnityEngine.Vector2Int GetResolution(float scaleFactor, bool forceFullscreen);
    // 0x060003A0  slot 65535  RVA 0x03CF412C
    public static UnityEngine.Vector2Int GetResolution(UnityEngine.Vector2 scale, bool forceFullscreen);
    // 0x060003A1  slot 65535  RVA 0x03CF423C
    public static UnityEngine.Rendering.RTHandleProperties get_rtHandleProperties();
    // 0x060003A2  slot 65535  RVA 0x03CF42FC
    public static UnityEngine.Rendering.RTHandle Alloc(int width, int height, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, UnityEngine.Rendering.MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x060003A3  slot 65535  RVA 0x03CF44C4
    public static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Vector2 scaleFactor, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, bool enableMSAA, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x060003A4  slot 65535  RVA 0x03CF46A8
    public static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.ScaleFunc scaleFunc, int slices, UnityEngine.Rendering.DepthBits depthBufferBits, UnityEngine.Experimental.Rendering.GraphicsFormat colorFormat, UnityEngine.FilterMode filterMode, UnityEngine.TextureWrapMode wrapMode, UnityEngine.Rendering.TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, bool enableMSAA, bool bindTextureMS, bool useDynamicScale, UnityEngine.RenderTextureMemoryless memoryless, string name);
    // 0x060003A5  slot 65535  RVA 0x03CF4878
    public static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Texture tex);
    // 0x060003A6  slot 65535  RVA 0x03CF4920
    public static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.RenderTexture tex);
    // 0x060003A7  slot 65535  RVA 0x03CF49C8
    public static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.RenderTargetIdentifier tex);
    // 0x060003A8  slot 65535  RVA 0x03CF4AB8
    public static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.RenderTargetIdentifier tex, string name);
    // 0x060003A9  slot 65535  RVA 0x03CF4BBC
    private static UnityEngine.Rendering.RTHandle Alloc(UnityEngine.Rendering.RTHandle tex);
    // 0x060003AA  slot 65535  RVA 0x03CF4C74
    public static void Initialize(int width, int height, bool scaledRTsupportsMSAA, UnityEngine.Rendering.MSAASamples scaledRTMSAASamples);
    // 0x060003AB  slot 65535  RVA 0x03CF4D58
    public static void Release(UnityEngine.Rendering.RTHandle rth);
    // 0x060003AC  slot 65535  RVA 0x03CF4E00
    public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested);
    // 0x060003AD  slot 65535  RVA 0x03CF4EA8
    public static void SetReferenceSize(int width, int height, UnityEngine.Rendering.MSAASamples msaaSamples);
    // 0x060003AE  slot 65535  RVA 0x03CF4F74
    public static void ResetReferenceSize(int width, int height);
    // 0x060003AF  slot 65535  RVA 0x03CF5034
    public static void ResetPipelineScale(float scaleFactor);
    // 0x060003B0  slot 65535  RVA 0x03CF5180
    private static void .cctor();
    // 0x1700008C
    public T rtHandleProperties { get; set; }
  }
}

  // token 0x020000A4
  private class AtlasNode
  {
    // 0x04000258
    AtlasNode _rightChild;
    // 0x04000259
    AtlasNode _bottomChild;
    // 0x0400025A
    UnityEngine.Vector4 _rect;
    // 0x060003B4  slot 65535  RVA 0x0399709C
    public AtlasNode Allocate(int width, int height, bool powerOfTwoPadding);
    // 0x060003B5  slot 65535  RVA 0x03997388
    public void Release();
    // 0x060003B6  slot 65535  RVA 0x03997330
    public void .ctor();
  }

namespace UnityEngine.Rendering
{
  // token 0x020000A3
  internal class AtlasAllocator
  {
    // 0x04000254
    AtlasNode m_root;
    // 0x04000255
    int m_width;
    // 0x04000256
    int m_height;
    // 0x04000257
    bool m_powerOfTwoPadding;
    // 0x060003B1  slot 65535  RVA 0x042C93C0
    public void .ctor(int width, int height, bool potPadding);
    // 0x060003B2  slot 65535  RVA 0x042C9474
    public bool Allocate(UnityEngine.Vector4 result, int width, int height);
    // 0x060003B3  slot 65535  RVA 0x042C952C
    public void Reset();
  }
}

  // token 0x020000A6
  private sealed enum BlitType
  {
    // 0x04000267
    int value__;
    // 0x04000268
    BlitType DEFAULT;
    // 0x04000269
    BlitType CUBE_TO_2D_OCTAHEDRAL;
    // 0x0400026A
    BlitType CUBE_TO_2D_OCTAHEDRAL_MULTIPLY;
  }

namespace UnityEngine.Rendering
{
  // token 0x020000A5
  public class Texture2DAtlas
  {
    // 0x0400025B
    UnityEngine.Rendering.RTHandle m_atlasTexture;
    // 0x0400025C
    bool m_isAtlasTextureOwner;
    // 0x0400025D
    int m_width;
    // 0x0400025E
    int m_height;
    // 0x0400025F
    bool m_useMipMaps;
    // 0x04000260
    UnityEngine.Experimental.Rendering.GraphicsFormat m_format;
    // 0x04000261
    UnityEngine.Rendering.AtlasAllocator m_atlasAllocator;
    // 0x04000262
    System.Collections.Generic.Dictionary<int, System.ValueTuple<UnityEngine.Vector4, UnityEngine.Vector2Int>> m_allocationCache;
    // 0x04000263
    System.Collections.Generic.Dictionary<int, int> m_isGPUTextureUpToDate;
    // 0x04000264
    System.Collections.Generic.Dictionary<int, int> m_textureHashes;
    // 0x04000265
    UnityEngine.Vector4 fullScaleOffset;
    // 0x04000266
    int s_maxMipLevelPadding;
    // 0x060003B7  slot 65535  RVA 0x0398BCE4
    public UnityEngine.Rendering.RTHandle get_AtlasTexture();
    // 0x060003B8  slot 65535  RVA 0x0398BD34
    public void .ctor(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.FilterMode filterMode, bool powerOfTwoPadding, string name, bool useMipMap);
    // 0x060003B9  slot 65535  RVA 0x0398BFB4
    protected int GetTextureMipmapCount(int width, int height);
    // 0x060003BA  slot 65535  RVA 0x0398C058
    public void ResetAllocator();
    // 0x060003BB  slot 65535  RVA 0x0398C10C
    public void Release();
    // 0x060003BC  slot 65535  RVA 0x0398C1C0
    public void ClearTarget(UnityEngine.Rendering.CommandBuffer cmd);
    // 0x060003BD  slot 65535  RVA 0x0398C3C8
    protected bool Is2D(UnityEngine.Texture texture);
    // 0x060003BE  slot 65535  RVA 0x0398C4D0
    private void Blit2DTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, UnityEngine.Vector4 sourceScaleOffset, bool blitMips, BlitType blitType);
    // 0x060003BF  slot 65535  RVA 0x0398C7F8
    protected void MarkGPUTextureValid(int instanceId, bool mipAreValid);
    // 0x060003C0  slot 65535  RVA 0x0398C8A4
    protected void MarkGPUTextureInvalid(int instanceId);
    // 0x060003C1  slot 4  RVA 0x0398C940
    public virtual void BlitTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, UnityEngine.Vector4 sourceScaleOffset, bool blitMips, int overrideInstanceID);
    // 0x060003C2  slot 5  RVA 0x0398CD08
    public virtual void BlitCubeTexture2D(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, bool blitMips, int overrideInstanceID);
    // 0x060003C3  slot 6  RVA 0x0398CE3C
    public virtual void BlitCubeTexture2DMultiply(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, bool blitMips, int overrideInstanceID);
    // 0x060003C4  slot 7  RVA 0x0398CF70
    public virtual bool AllocateTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture, int width, int height, int overrideInstanceID);
    // 0x060003C5  slot 8  RVA 0x0398D17C
    public virtual bool AllocateCubeTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Vector4 scaleOffset, UnityEngine.Texture cookie, UnityEngine.Texture ies, int width, int height, int overrideInstanceID);
    // 0x060003C6  slot 65535  RVA 0x0398D440
    public bool AllocateTextureWithoutBlit(UnityEngine.Texture texture, int width, int height, UnityEngine.Vector4 scaleOffset);
    // 0x060003C7  slot 9  RVA 0x0398D4F0
    public virtual bool AllocateTextureWithoutBlit(int instanceID, int width, int height, UnityEngine.Vector4 scaleOffset);
    // 0x060003C8  slot 65535  RVA 0x0398CB78
    protected int GetTextureHash(UnityEngine.Texture texture);
    // 0x060003C9  slot 65535  RVA 0x0398D3B4
    protected int GetTextureHash(UnityEngine.Texture textureA, UnityEngine.Texture textureB);
    // 0x060003CA  slot 65535  RVA 0x0398CB18
    public int GetTextureID(UnityEngine.Texture texture);
    // 0x060003CB  slot 65535  RVA 0x0398D328
    public int GetTextureID(UnityEngine.Texture textureA, UnityEngine.Texture textureB);
    // 0x060003CC  slot 65535  RVA 0x0398D6C4
    public bool IsCached(UnityEngine.Vector4 scaleOffset, UnityEngine.Texture textureA, UnityEngine.Texture textureB);
    // 0x060003CD  slot 65535  RVA 0x0398D80C
    public bool IsCached(UnityEngine.Vector4 scaleOffset, UnityEngine.Texture texture);
    // 0x060003CE  slot 65535  RVA 0x0398D750
    public bool IsCached(UnityEngine.Vector4 scaleOffset, int id);
    // 0x060003CF  slot 65535  RVA 0x0398D88C
    public UnityEngine.Vector2Int GetCachedTextureSize(int id);
    // 0x060003D0  slot 65535  RVA 0x0398D938
    private static void .cctor();
    // 0x1700008D
    public T AtlasTexture { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000A7
  public sealed interface TextureXR
  {
    // 0x0400026B
    int m_MaxViews;
    // 0x0400026C
    UnityEngine.Texture m_BlackUIntTexture2DArray;
    // 0x0400026D
    UnityEngine.Texture m_BlackUIntTexture;
    // 0x0400026E
    UnityEngine.Rendering.RTHandle m_BlackUIntTexture2DArrayRTH;
    // 0x0400026F
    UnityEngine.Rendering.RTHandle m_BlackUIntTextureRTH;
    // 0x04000270
    UnityEngine.Texture2DArray m_ClearTexture2DArray;
    // 0x04000271
    UnityEngine.Texture2D m_ClearTexture;
    // 0x04000272
    UnityEngine.Rendering.RTHandle m_ClearTexture2DArrayRTH;
    // 0x04000273
    UnityEngine.Rendering.RTHandle m_ClearTextureRTH;
    // 0x04000274
    UnityEngine.Texture2DArray m_MagentaTexture2DArray;
    // 0x04000275
    UnityEngine.Texture2D m_MagentaTexture;
    // 0x04000276
    UnityEngine.Rendering.RTHandle m_MagentaTexture2DArrayRTH;
    // 0x04000277
    UnityEngine.Rendering.RTHandle m_MagentaTextureRTH;
    // 0x04000278
    UnityEngine.Texture3D m_BlackTexture3D;
    // 0x04000279
    UnityEngine.Texture2DArray m_BlackTexture2DArray;
    // 0x0400027A
    UnityEngine.Rendering.RTHandle m_BlackTexture2DArrayRTH;
    // 0x0400027B
    UnityEngine.Rendering.RTHandle m_BlackTextureRTH;
    // 0x0400027C
    UnityEngine.Rendering.RTHandle m_BlackTexture3DRTH;
    // 0x0400027D
    UnityEngine.Texture2DArray m_WhiteTexture2DArray;
    // 0x0400027E
    UnityEngine.Rendering.RTHandle m_WhiteTexture2DArrayRTH;
    // 0x0400027F
    UnityEngine.Rendering.RTHandle m_WhiteTextureRTH;
    // 0x060003D1  slot 65535  RVA 0x0398F198
    public static void set_maxViews(int value);
    // 0x060003D2  slot 65535  RVA 0x0398E6FC
    public static int get_slices();
    // 0x060003D3  slot 65535  RVA 0x0398F230
    public static bool get_useTexArray();
    // 0x060003D4  slot 65535  RVA 0x0398E78C
    public static UnityEngine.Rendering.TextureDimension get_dimension();
    // 0x060003D5  slot 65535  RVA 0x0398F2B0
    public static UnityEngine.Rendering.RTHandle GetBlackUIntTexture();
    // 0x060003D6  slot 65535  RVA 0x0398F388
    public static UnityEngine.Rendering.RTHandle GetClearTexture();
    // 0x060003D7  slot 65535  RVA 0x0398F460
    public static UnityEngine.Rendering.RTHandle GetMagentaTexture();
    // 0x060003D8  slot 65535  RVA 0x0398F538
    public static UnityEngine.Rendering.RTHandle GetBlackTexture();
    // 0x060003D9  slot 65535  RVA 0x0398F610
    public static UnityEngine.Rendering.RTHandle GetBlackTextureArray();
    // 0x060003DA  slot 65535  RVA 0x0398F6A0
    public static UnityEngine.Rendering.RTHandle GetBlackTexture3D();
    // 0x060003DB  slot 65535  RVA 0x0398F730
    public static UnityEngine.Rendering.RTHandle GetWhiteTexture();
    // 0x060003DC  slot 65535  RVA 0x0398F808
    public static void Initialize(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.ComputeShader clearR32_UIntShader);
    // 0x060003DD  slot 65535  RVA 0x039901F0
    private static UnityEngine.Texture2DArray CreateTexture2DArrayFromTexture2D(UnityEngine.Texture2D source, string name);
    // 0x060003DE  slot 65535  RVA 0x0398FD98
    private static UnityEngine.Texture CreateBlackUIntTextureArray(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.ComputeShader clearR32_UIntShader);
    // 0x060003DF  slot 65535  RVA 0x0398FFC4
    private static UnityEngine.Texture CreateBlackUintTexture(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.ComputeShader clearR32_UIntShader);
    // 0x060003E0  slot 65535  RVA 0x039903C4
    private static UnityEngine.Texture3D CreateBlackTexture3D(string name);
    // 0x060003E1  slot 65535  RVA 0x039904AC
    private static void .cctor();
    // 0x1700008E
    public void maxViews { get; set; }
    // 0x1700008F
    public T slices { get; set; }
    // 0x17000090
    public T useTexArray { get; set; }
    // 0x17000091
    public T dimension { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000A8
  public interface IBitArray
  {
    // 0x060003E2  slot 0  no body
    public virtual uint get_capacity();
    // 0x060003E3  slot 1  no body
    public virtual bool get_allFalse();
    // 0x060003E4  slot 2  no body
    public virtual bool get_allTrue();
    // 0x060003E5  slot 3  no body
    public virtual bool get_Item(uint index);
    // 0x060003E6  slot 4  no body
    public virtual void set_Item(uint index, bool value);
    // 0x060003E7  slot 5  no body
    public virtual string get_humanizedData();
    // 0x060003E8  slot 6  no body
    public virtual UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x060003E9  slot 7  no body
    public virtual UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x060003EA  slot 8  no body
    public virtual UnityEngine.Rendering.IBitArray BitNot();
    // 0x17000092
    public T capacity { get; set; }
    // 0x17000093
    public T allFalse { get; set; }
    // 0x17000094
    public T allTrue { get; set; }
    // 0x17000095
    public T Item { get; set; }
    // 0x17000096
    public T humanizedData { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000A9
  public sealed struct BitArray8
  {
    // 0x04000280
    byte data;
    // 0x060003EB  slot 4  RVA 0x042CDB94
    public virtual sealed uint get_capacity();
    // 0x060003EC  slot 5  RVA 0x042CDBEC
    public virtual sealed bool get_allFalse();
    // 0x060003ED  slot 6  RVA 0x042CDC4C
    public virtual sealed bool get_allTrue();
    // 0x060003EE  slot 9  RVA 0x042CDCAC
    public virtual sealed string get_humanizedData();
    // 0x060003EF  slot 7  RVA 0x042CDDE0
    public virtual sealed bool get_Item(uint index);
    // 0x060003F0  slot 8  RVA 0x042CDEB4
    public virtual sealed void set_Item(uint index, bool value);
    // 0x060003F1  slot 65535  RVA 0x042CDFC0
    public void .ctor(byte initValue);
    // 0x060003F2  slot 65535  RVA 0x042CDFC8
    public void .ctor(System.Collections.Generic.IEnumerable<uint> bitIndexTrue);
    // 0x060003F3  slot 65535  RVA 0x042CE090
    public static UnityEngine.Rendering.BitArray8 op_OnesComplement(UnityEngine.Rendering.BitArray8 a);
    // 0x060003F4  slot 65535  RVA 0x042CE0E8
    public static UnityEngine.Rendering.BitArray8 op_BitwiseOr(UnityEngine.Rendering.BitArray8 a, UnityEngine.Rendering.BitArray8 b);
    // 0x060003F5  slot 65535  RVA 0x042CE148
    public static UnityEngine.Rendering.BitArray8 op_BitwiseAnd(UnityEngine.Rendering.BitArray8 a, UnityEngine.Rendering.BitArray8 b);
    // 0x060003F6  slot 10  RVA 0x042CE1A8
    public virtual sealed UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x060003F7  slot 11  RVA 0x042CE288
    public virtual sealed UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x060003F8  slot 12  RVA 0x042CE368
    public virtual sealed UnityEngine.Rendering.IBitArray BitNot();
    // 0x060003F9  slot 65535  RVA 0x042CE40C
    public static bool op_Equality(UnityEngine.Rendering.BitArray8 a, UnityEngine.Rendering.BitArray8 b);
    // 0x060003FA  slot 65535  RVA 0x042CE474
    public static bool op_Inequality(UnityEngine.Rendering.BitArray8 a, UnityEngine.Rendering.BitArray8 b);
    // 0x060003FB  slot 0  RVA 0x042CE4DC
    public virtual bool Equals(object obj);
    // 0x060003FC  slot 2  RVA 0x042CE5A0
    public virtual int GetHashCode();
    // 0x060003FD  slot 65535  RVA 0x042CE60C
    public bool <>iFixBaseProxy_Equals(object P0);
    // 0x060003FE  slot 65535  RVA 0x042CE688
    public int <>iFixBaseProxy_GetHashCode();
    // 0x17000097
    public T capacity { get; set; }
    // 0x17000098
    public T allFalse { get; set; }
    // 0x17000099
    public T allTrue { get; set; }
    // 0x1700009A
    public T humanizedData { get; set; }
    // 0x1700009B
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000AA
  public sealed struct BitArray16
  {
    // 0x04000281
    ushort data;
    // 0x060003FF  slot 4  RVA 0x042CA424
    public virtual sealed uint get_capacity();
    // 0x06000400  slot 5  RVA 0x042CA47C
    public virtual sealed bool get_allFalse();
    // 0x06000401  slot 6  RVA 0x042CA4DC
    public virtual sealed bool get_allTrue();
    // 0x06000402  slot 9  RVA 0x042CA53C
    public virtual sealed string get_humanizedData();
    // 0x06000403  slot 7  RVA 0x042CA73C
    public virtual sealed bool get_Item(uint index);
    // 0x06000404  slot 8  RVA 0x042CA810
    public virtual sealed void set_Item(uint index, bool value);
    // 0x06000405  slot 65535  RVA 0x042CA91C
    public void .ctor(ushort initValue);
    // 0x06000406  slot 65535  RVA 0x042CA924
    public void .ctor(System.Collections.Generic.IEnumerable<uint> bitIndexTrue);
    // 0x06000407  slot 65535  RVA 0x042CA9EC
    public static UnityEngine.Rendering.BitArray16 op_OnesComplement(UnityEngine.Rendering.BitArray16 a);
    // 0x06000408  slot 65535  RVA 0x042CAA44
    public static UnityEngine.Rendering.BitArray16 op_BitwiseOr(UnityEngine.Rendering.BitArray16 a, UnityEngine.Rendering.BitArray16 b);
    // 0x06000409  slot 65535  RVA 0x042CAAA4
    public static UnityEngine.Rendering.BitArray16 op_BitwiseAnd(UnityEngine.Rendering.BitArray16 a, UnityEngine.Rendering.BitArray16 b);
    // 0x0600040A  slot 10  RVA 0x042CAB04
    public virtual sealed UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x0600040B  slot 11  RVA 0x042CABE4
    public virtual sealed UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x0600040C  slot 12  RVA 0x042CACC4
    public virtual sealed UnityEngine.Rendering.IBitArray BitNot();
    // 0x0600040D  slot 65535  RVA 0x042CAD68
    public static bool op_Equality(UnityEngine.Rendering.BitArray16 a, UnityEngine.Rendering.BitArray16 b);
    // 0x0600040E  slot 65535  RVA 0x042CADD0
    public static bool op_Inequality(UnityEngine.Rendering.BitArray16 a, UnityEngine.Rendering.BitArray16 b);
    // 0x0600040F  slot 0  RVA 0x042CAE38
    public virtual bool Equals(object obj);
    // 0x06000410  slot 2  RVA 0x042CAEFC
    public virtual int GetHashCode();
    // 0x06000411  slot 65535  RVA 0x042CAF68
    public bool <>iFixBaseProxy_Equals(object P0);
    // 0x06000412  slot 65535  RVA 0x042CAFE4
    public int <>iFixBaseProxy_GetHashCode();
    // 0x1700009C
    public T capacity { get; set; }
    // 0x1700009D
    public T allFalse { get; set; }
    // 0x1700009E
    public T allTrue { get; set; }
    // 0x1700009F
    public T humanizedData { get; set; }
    // 0x170000A0
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000AB
  public sealed struct BitArray32
  {
    // 0x04000282
    uint data;
    // 0x06000413  slot 4  RVA 0x042CC2A8
    public virtual sealed uint get_capacity();
    // 0x06000414  slot 5  RVA 0x042CC300
    public virtual sealed bool get_allFalse();
    // 0x06000415  slot 6  RVA 0x042CC360
    public virtual sealed bool get_allTrue();
    // 0x06000416  slot 65535  RVA 0x042CC3C0
    private string get_humanizedVersion();
    // 0x06000417  slot 9  RVA 0x042CC464
    public virtual sealed string get_humanizedData();
    // 0x06000418  slot 7  RVA 0x042CC664
    public virtual sealed bool get_Item(uint index);
    // 0x06000419  slot 8  RVA 0x042CC734
    public virtual sealed void set_Item(uint index, bool value);
    // 0x0600041A  slot 65535  RVA 0x042CC840
    public void .ctor(uint initValue);
    // 0x0600041B  slot 65535  RVA 0x042CC848
    public void .ctor(System.Collections.Generic.IEnumerable<uint> bitIndexTrue);
    // 0x0600041C  slot 10  RVA 0x042CC910
    public virtual sealed UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x0600041D  slot 11  RVA 0x042CCA50
    public virtual sealed UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x0600041E  slot 12  RVA 0x042CCB90
    public virtual sealed UnityEngine.Rendering.IBitArray BitNot();
    // 0x0600041F  slot 65535  RVA 0x042CCC34
    public static UnityEngine.Rendering.BitArray32 op_OnesComplement(UnityEngine.Rendering.BitArray32 a);
    // 0x06000420  slot 65535  RVA 0x042CCB30
    public static UnityEngine.Rendering.BitArray32 op_BitwiseOr(UnityEngine.Rendering.BitArray32 a, UnityEngine.Rendering.BitArray32 b);
    // 0x06000421  slot 65535  RVA 0x042CC9F0
    public static UnityEngine.Rendering.BitArray32 op_BitwiseAnd(UnityEngine.Rendering.BitArray32 a, UnityEngine.Rendering.BitArray32 b);
    // 0x06000422  slot 65535  RVA 0x042CCC8C
    public static bool op_Equality(UnityEngine.Rendering.BitArray32 a, UnityEngine.Rendering.BitArray32 b);
    // 0x06000423  slot 65535  RVA 0x042CCCF0
    public static bool op_Inequality(UnityEngine.Rendering.BitArray32 a, UnityEngine.Rendering.BitArray32 b);
    // 0x06000424  slot 0  RVA 0x042CCD54
    public virtual bool Equals(object obj);
    // 0x06000425  slot 2  RVA 0x042CCE18
    public virtual int GetHashCode();
    // 0x06000426  slot 65535  RVA 0x042CCE84
    public bool <>iFixBaseProxy_Equals(object P0);
    // 0x06000427  slot 65535  RVA 0x042CCF00
    public int <>iFixBaseProxy_GetHashCode();
    // 0x170000A1
    public T capacity { get; set; }
    // 0x170000A2
    public T allFalse { get; set; }
    // 0x170000A3
    public T allTrue { get; set; }
    // 0x170000A4
    public T humanizedVersion { get; set; }
    // 0x170000A5
    public T humanizedData { get; set; }
    // 0x170000A6
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000AC
  public sealed struct BitArray64
  {
    // 0x04000283
    ulong data;
    // 0x06000428  slot 4  RVA 0x042CCF70
    public virtual sealed uint get_capacity();
    // 0x06000429  slot 5  RVA 0x042CCFC8
    public virtual sealed bool get_allFalse();
    // 0x0600042A  slot 6  RVA 0x042CD028
    public virtual sealed bool get_allTrue();
    // 0x0600042B  slot 9  RVA 0x042CD088
    public virtual sealed string get_humanizedData();
    // 0x0600042C  slot 7  RVA 0x042CD288
    public virtual sealed bool get_Item(uint index);
    // 0x0600042D  slot 8  RVA 0x042CD358
    public virtual sealed void set_Item(uint index, bool value);
    // 0x0600042E  slot 65535  RVA 0x042CD464
    public void .ctor(ulong initValue);
    // 0x0600042F  slot 65535  RVA 0x042CD46C
    public void .ctor(System.Collections.Generic.IEnumerable<uint> bitIndexTrue);
    // 0x06000430  slot 65535  RVA 0x042CD534
    public static UnityEngine.Rendering.BitArray64 op_OnesComplement(UnityEngine.Rendering.BitArray64 a);
    // 0x06000431  slot 65535  RVA 0x042CD58C
    public static UnityEngine.Rendering.BitArray64 op_BitwiseOr(UnityEngine.Rendering.BitArray64 a, UnityEngine.Rendering.BitArray64 b);
    // 0x06000432  slot 65535  RVA 0x042CD5EC
    public static UnityEngine.Rendering.BitArray64 op_BitwiseAnd(UnityEngine.Rendering.BitArray64 a, UnityEngine.Rendering.BitArray64 b);
    // 0x06000433  slot 10  RVA 0x042CD64C
    public virtual sealed UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x06000434  slot 11  RVA 0x042CD72C
    public virtual sealed UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x06000435  slot 12  RVA 0x042CD80C
    public virtual sealed UnityEngine.Rendering.IBitArray BitNot();
    // 0x06000436  slot 65535  RVA 0x042CD8B0
    public static bool op_Equality(UnityEngine.Rendering.BitArray64 a, UnityEngine.Rendering.BitArray64 b);
    // 0x06000437  slot 65535  RVA 0x042CD914
    public static bool op_Inequality(UnityEngine.Rendering.BitArray64 a, UnityEngine.Rendering.BitArray64 b);
    // 0x06000438  slot 0  RVA 0x042CD978
    public virtual bool Equals(object obj);
    // 0x06000439  slot 2  RVA 0x042CDA3C
    public virtual int GetHashCode();
    // 0x0600043A  slot 65535  RVA 0x042CDAA8
    public bool <>iFixBaseProxy_Equals(object P0);
    // 0x0600043B  slot 65535  RVA 0x042CDB24
    public int <>iFixBaseProxy_GetHashCode();
    // 0x170000A7
    public T capacity { get; set; }
    // 0x170000A8
    public T allFalse { get; set; }
    // 0x170000A9
    public T allTrue { get; set; }
    // 0x170000AA
    public T humanizedData { get; set; }
    // 0x170000AB
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000AD
  public sealed struct BitArray128
  {
    // 0x04000284
    ulong data1;
    // 0x04000285
    ulong data2;
    // 0x0600043C  slot 4  RVA 0x042C95B4
    public virtual sealed uint get_capacity();
    // 0x0600043D  slot 5  RVA 0x042C960C
    public virtual sealed bool get_allFalse();
    // 0x0600043E  slot 6  RVA 0x042C967C
    public virtual sealed bool get_allTrue();
    // 0x0600043F  slot 9  RVA 0x042C96F0
    public virtual sealed string get_humanizedData();
    // 0x06000440  slot 7  RVA 0x042C9988
    public virtual sealed bool get_Item(uint index);
    // 0x06000441  slot 8  RVA 0x042C9A7C
    public virtual sealed void set_Item(uint index, bool value);
    // 0x06000442  slot 65535  RVA 0x042C9BC0
    public void .ctor(ulong initValue1, ulong initValue2);
    // 0x06000443  slot 65535  RVA 0x042C9BC8
    public void .ctor(System.Collections.Generic.IEnumerable<uint> bitIndexTrue);
    // 0x06000444  slot 65535  RVA 0x042C9CB0
    public static UnityEngine.Rendering.BitArray128 op_OnesComplement(UnityEngine.Rendering.BitArray128 a);
    // 0x06000445  slot 65535  RVA 0x042C9D10
    public static UnityEngine.Rendering.BitArray128 op_BitwiseOr(UnityEngine.Rendering.BitArray128 a, UnityEngine.Rendering.BitArray128 b);
    // 0x06000446  slot 65535  RVA 0x042C9D88
    public static UnityEngine.Rendering.BitArray128 op_BitwiseAnd(UnityEngine.Rendering.BitArray128 a, UnityEngine.Rendering.BitArray128 b);
    // 0x06000447  slot 10  RVA 0x042C9E00
    public virtual sealed UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x06000448  slot 11  RVA 0x042C9EF0
    public virtual sealed UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x06000449  slot 12  RVA 0x042C9FE0
    public virtual sealed UnityEngine.Rendering.IBitArray BitNot();
    // 0x0600044A  slot 65535  RVA 0x042CA084
    public static bool op_Equality(UnityEngine.Rendering.BitArray128 a, UnityEngine.Rendering.BitArray128 b);
    // 0x0600044B  slot 65535  RVA 0x042CA110
    public static bool op_Inequality(UnityEngine.Rendering.BitArray128 a, UnityEngine.Rendering.BitArray128 b);
    // 0x0600044C  slot 0  RVA 0x042CA19C
    public virtual bool Equals(object obj);
    // 0x0600044D  slot 2  RVA 0x042CA2A8
    public virtual int GetHashCode();
    // 0x0600044E  slot 65535  RVA 0x042CA330
    public bool <>iFixBaseProxy_Equals(object P0);
    // 0x0600044F  slot 65535  RVA 0x042CA3B4
    public int <>iFixBaseProxy_GetHashCode();
    // 0x170000AC
    public T capacity { get; set; }
    // 0x170000AD
    public T allFalse { get; set; }
    // 0x170000AE
    public T allTrue { get; set; }
    // 0x170000AF
    public T humanizedData { get; set; }
    // 0x170000B0
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000AE
  public sealed struct BitArray256
  {
    // 0x04000286
    ulong data1;
    // 0x04000287
    ulong data2;
    // 0x04000288
    ulong data3;
    // 0x04000289
    ulong data4;
    // 0x06000450  slot 4  RVA 0x042CB054
    public virtual sealed uint get_capacity();
    // 0x06000451  slot 5  RVA 0x042CB0AC
    public virtual sealed bool get_allFalse();
    // 0x06000452  slot 6  RVA 0x042CB12C
    public virtual sealed bool get_allTrue();
    // 0x06000453  slot 9  RVA 0x042CB1B8
    public virtual sealed string get_humanizedData();
    // 0x06000454  slot 7  RVA 0x042CB554
    public virtual sealed bool get_Item(uint index);
    // 0x06000455  slot 8  RVA 0x042CB68C
    public virtual sealed void set_Item(uint index, bool value);
    // 0x06000456  slot 65535  RVA 0x042CB84C
    public void .ctor(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4);
    // 0x06000457  slot 65535  RVA 0x042CB858
    public void .ctor(System.Collections.Generic.IEnumerable<uint> bitIndexTrue);
    // 0x06000458  slot 65535  RVA 0x042CB96C
    public static UnityEngine.Rendering.BitArray256 op_OnesComplement(UnityEngine.Rendering.BitArray256 a);
    // 0x06000459  slot 65535  RVA 0x042CB9F0
    public static UnityEngine.Rendering.BitArray256 op_BitwiseOr(UnityEngine.Rendering.BitArray256 a, UnityEngine.Rendering.BitArray256 b);
    // 0x0600045A  slot 65535  RVA 0x042CBA98
    public static UnityEngine.Rendering.BitArray256 op_BitwiseAnd(UnityEngine.Rendering.BitArray256 a, UnityEngine.Rendering.BitArray256 b);
    // 0x0600045B  slot 10  RVA 0x042CBB40
    public virtual sealed UnityEngine.Rendering.IBitArray BitAnd(UnityEngine.Rendering.IBitArray other);
    // 0x0600045C  slot 11  RVA 0x042CBC38
    public virtual sealed UnityEngine.Rendering.IBitArray BitOr(UnityEngine.Rendering.IBitArray other);
    // 0x0600045D  slot 12  RVA 0x042CBD30
    public virtual sealed UnityEngine.Rendering.IBitArray BitNot();
    // 0x0600045E  slot 65535  RVA 0x042CBDE0
    public static bool op_Equality(UnityEngine.Rendering.BitArray256 a, UnityEngine.Rendering.BitArray256 b);
    // 0x0600045F  slot 65535  RVA 0x042CBEAC
    public static bool op_Inequality(UnityEngine.Rendering.BitArray256 a, UnityEngine.Rendering.BitArray256 b);
    // 0x06000460  slot 0  RVA 0x042CBF78
    public virtual bool Equals(object obj);
    // 0x06000461  slot 2  RVA 0x042CC0F4
    public virtual int GetHashCode();
    // 0x06000462  slot 65535  RVA 0x042CC1B4
    public bool <>iFixBaseProxy_Equals(object P0);
    // 0x06000463  slot 65535  RVA 0x042CC238
    public int <>iFixBaseProxy_GetHashCode();
    // 0x170000B1
    public T capacity { get; set; }
    // 0x170000B2
    public T allFalse { get; set; }
    // 0x170000B3
    public T allTrue { get; set; }
    // 0x170000B4
    public T humanizedData { get; set; }
    // 0x170000B5
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000AF
  public sealed interface BitArrayUtilities
  {
    // 0x06000464  slot 65535  RVA 0x042CDE44
    public static bool Get8(uint index, byte data);
    // 0x06000465  slot 65535  RVA 0x042CA7A0
    public static bool Get16(uint index, ushort data);
    // 0x06000466  slot 65535  RVA 0x042CC6C8
    public static bool Get32(uint index, uint data);
    // 0x06000467  slot 65535  RVA 0x042CD2EC
    public static bool Get64(uint index, ulong data);
    // 0x06000468  slot 65535  RVA 0x042C99EC
    public static bool Get128(uint index, ulong data1, ulong data2);
    // 0x06000469  slot 65535  RVA 0x042CB5BC
    public static bool Get256(uint index, ulong data1, ulong data2, ulong data3, ulong data4);
    // 0x0600046A  slot 65535  RVA 0x042CDF30
    public static void Set8(uint index, byte data, bool value);
    // 0x0600046B  slot 65535  RVA 0x042CA88C
    public static void Set16(uint index, ushort data, bool value);
    // 0x0600046C  slot 65535  RVA 0x042CC7B0
    public static void Set32(uint index, uint data, bool value);
    // 0x0600046D  slot 65535  RVA 0x042CD3D4
    public static void Set64(uint index, ulong data, bool value);
    // 0x0600046E  slot 65535  RVA 0x042C9AFC
    public static void Set128(uint index, ulong data1, ulong data2, bool value);
    // 0x0600046F  slot 65535  RVA 0x042CB714
    public static void Set256(uint index, ulong data1, ulong data2, ulong data3, ulong data4, bool value);
  }
}

  // token 0x020000B1
  private sealed interface BlitShaderIDs
  {
    // 0x0400028F
    int _blitTexture;
    // 0x04000290
    int _blitCubeTexture;
    // 0x04000291
    int _blitScaleBias;
    // 0x04000292
    int _blitScaleBiasRt;
    // 0x04000293
    int _blitMipLevel;
    // 0x04000294
    int _blitTextureSize;
    // 0x04000295
    int _blitPaddingSize;
    // 0x04000296
    int _inputDepth;
    // 0x0600047C  slot 65535  RVA 0x039973F0
    private static void .cctor();
  }

namespace UnityEngine.Rendering
{
  // token 0x020000B0
  public class Blitter
  {
    // 0x0400028A
    UnityEngine.Material s_blit;
    // 0x0400028B
    UnityEngine.Material s_blitTexArray;
    // 0x0400028C
    UnityEngine.Material s_blitTexArraySingleSlice;
    // 0x0400028D
    UnityEngine.Material s_blitColorAndDepth;
    // 0x0400028E
    UnityEngine.MaterialPropertyBlock s_propertyBlock;
    // 0x06000470  slot 65535  RVA 0x042CE6F8
    public static void Initialize(UnityEngine.Shader blitPS, UnityEngine.Shader blitColorAndDepthPS);
    // 0x06000471  slot 65535  RVA 0x042CE92C
    public static void Cleanup();
    // 0x06000472  slot 65535  RVA 0x042CEAEC
    public static UnityEngine.Material GetBlitMaterial(UnityEngine.Rendering.TextureDimension dimension, bool singleSlice);
    // 0x06000473  slot 65535  RVA 0x042CEBEC
    public static void BlitQuad(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector4 scaleBiasTex, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear);
    // 0x06000474  slot 65535  RVA 0x042CEEA0
    public static void BlitQuadWithPadding(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector2 textureSize, UnityEngine.Vector4 scaleBiasTex, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels);
    // 0x06000475  slot 65535  RVA 0x042CF1B4
    public static void BlitQuadWithPaddingMultiply(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector2 textureSize, UnityEngine.Vector4 scaleBiasTex, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels);
    // 0x06000476  slot 65535  RVA 0x042CF4C8
    public static void BlitOctahedralWithPadding(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector2 textureSize, UnityEngine.Vector4 scaleBiasTex, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels);
    // 0x06000477  slot 65535  RVA 0x042CF7DC
    public static void BlitOctahedralWithPaddingMultiply(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector2 textureSize, UnityEngine.Vector4 scaleBiasTex, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels);
    // 0x06000478  slot 65535  RVA 0x042CFAF0
    public static void BlitCubeToOctahedral2DQuad(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex);
    // 0x06000479  slot 65535  RVA 0x042CFD84
    public static void BlitCubeToOctahedral2DQuadMultiply(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Texture source, UnityEngine.Vector4 scaleBiasRT, int mipLevelTex);
    // 0x0600047A  slot 65535  RVA 0x042D0018
    public void .ctor();
    // 0x0600047B  slot 65535  RVA 0x042D0020
    private static void .cctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000B2
  public sealed interface CameraCaptureBridge
  {
    // 0x04000297
    System.Collections.Generic.Dictionary<UnityEngine.Camera, System.Collections.Generic.HashSet<System.Action<UnityEngine.Rendering.RenderTargetIdentifier, UnityEngine.Rendering.CommandBuffer>>> actionDict;
    // 0x04000298
    bool _enabled;
    // 0x0600047D  slot 65535  RVA 0x042D0DE4
    public static bool get_enabled();
    // 0x0600047E  slot 65535  RVA 0x042D0E7C
    public static void set_enabled(bool value);
    // 0x0600047F  slot 65535  RVA 0x042D0F20
    public static System.Collections.Generic.IEnumerator<System.Action<UnityEngine.Rendering.RenderTargetIdentifier, UnityEngine.Rendering.CommandBuffer>> GetCaptureActions(UnityEngine.Camera camera);
    // 0x06000480  slot 65535  RVA 0x042D1054
    public static void AddCaptureAction(UnityEngine.Camera camera, System.Action<UnityEngine.Rendering.RenderTargetIdentifier, UnityEngine.Rendering.CommandBuffer> action);
    // 0x06000481  slot 65535  RVA 0x042D11F0
    public static void RemoveCaptureAction(UnityEngine.Camera camera, System.Action<UnityEngine.Rendering.RenderTargetIdentifier, UnityEngine.Rendering.CommandBuffer> action);
    // 0x06000482  slot 65535  RVA 0x042D1334
    private static void .cctor();
    // 0x170000B6
    public T enabled { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000B3
  public sealed interface ColorUtils
  {
    // 0x04000299
    float s_LightMeterCalibrationConstant;
    // 0x0400029A
    float s_LensAttenuation;
    // 0x06000483  slot 65535  RVA 0x042D25E8
    public static float get_lensImperfectionExposureScale();
    // 0x06000484  slot 65535  RVA 0x042D2698
    public static float StandardIlluminantY(float x);
    // 0x06000485  slot 65535  RVA 0x042D2714
    public static UnityEngine.Vector3 CIExyToLMS(float x, float y);
    // 0x06000486  slot 65535  RVA 0x042D27F8
    public static UnityEngine.Vector3 ColorBalanceToLMSCoeffs(float temperature, float tint);
    // 0x06000487  slot 65535  RVA 0x042D2910
    public static System.ValueTuple<UnityEngine.Vector4, UnityEngine.Vector4, UnityEngine.Vector4> PrepareShadowsMidtonesHighlights(UnityEngine.Vector4 inShadows, UnityEngine.Vector4 inMidtones, UnityEngine.Vector4 inHighlights);
    // 0x06000488  slot 65535  RVA 0x042D2BD8
    public static System.ValueTuple<UnityEngine.Vector4, UnityEngine.Vector4, UnityEngine.Vector4> PrepareLiftGammaGain(UnityEngine.Vector4 inLift, UnityEngine.Vector4 inGamma, UnityEngine.Vector4 inGain);
    // 0x06000489  slot 65535  RVA 0x042D2F7C
    public static System.ValueTuple<UnityEngine.Vector4, UnityEngine.Vector4> PrepareSplitToning(UnityEngine.Vector4 inShadows, UnityEngine.Vector4 inHighlights, float balance);
    // 0x0600048A  slot 65535  RVA 0x042D2EF4
    public static float Luminance(UnityEngine.Color color);
    // 0x0600048B  slot 65535  RVA 0x042D3070
    public static float ComputeEV100(float aperture, float shutterSpeed, float ISO);
    // 0x0600048C  slot 65535  RVA 0x042D3100
    public static float ConvertEV100ToExposure(float EV100);
    // 0x0600048D  slot 65535  RVA 0x042D31BC
    public static float ConvertExposureToEV100(float exposure);
    // 0x0600048E  slot 65535  RVA 0x042D3274
    public static float ComputeEV100FromAvgLuminance(float avgLuminance);
    // 0x0600048F  slot 65535  RVA 0x042D3338
    public static float ComputeISO(float aperture, float shutterSpeed, float targetEV100);
    // 0x06000490  slot 65535  RVA 0x042D33C8
    public static uint ToHex(UnityEngine.Color c);
    // 0x06000491  slot 65535  RVA 0x042D34A4
    public static UnityEngine.Color ToRGBA(uint hex);
    // 0x06000492  slot 65535  RVA 0x042D3564
    private static void .cctor();
    // 0x170000B7
    public T lensImperfectionExposureScale { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000B4
  public sealed interface CoreMatrixUtils
  {
    // 0x06000493  slot 65535  RVA 0x042D4470
    public static void MatrixTimesTranslation(UnityEngine.Matrix4x4 inOutMatrix, UnityEngine.Vector3 translation);
    // 0x06000494  slot 65535  RVA 0x042D4544
    public static void TranslationTimesMatrix(UnityEngine.Matrix4x4 inOutMatrix, UnityEngine.Vector3 translation);
    // 0x06000495  slot 65535  RVA 0x042D464C
    public static UnityEngine.Matrix4x4 MultiplyPerspectiveMatrix(UnityEngine.Matrix4x4 perspective, UnityEngine.Matrix4x4 rhs);
    // 0x06000496  slot 65535  RVA 0x042D47B0
    private static UnityEngine.Matrix4x4 MultiplyOrthoMatrixCentered(UnityEngine.Matrix4x4 ortho, UnityEngine.Matrix4x4 rhs);
    // 0x06000497  slot 65535  RVA 0x042D4904
    private static UnityEngine.Matrix4x4 MultiplyGenericOrthoMatrix(UnityEngine.Matrix4x4 ortho, UnityEngine.Matrix4x4 rhs);
    // 0x06000498  slot 65535  RVA 0x042D4AA0
    public static UnityEngine.Matrix4x4 MultiplyOrthoMatrix(UnityEngine.Matrix4x4 ortho, UnityEngine.Matrix4x4 rhs, bool centered);
    // 0x06000499  slot 65535  RVA 0x042D4BE0
    public static UnityEngine.Matrix4x4 MultiplyProjectionMatrix(UnityEngine.Matrix4x4 projMatrix, UnityEngine.Matrix4x4 rhs, bool orthoCentered);
  }
}

  // token 0x020000B6
  private sealed class <>c
  {
    // 0x040002AC
    <>c <>9;
    // 0x040002AD
    System.Func<System.Reflection.Assembly, System.Collections.Generic.IEnumerable<System.Type>> <>9__83_0;
    // 0x060004E1  slot 65535  RVA 0x03997998
    private static void .cctor();
    // 0x060004E2  slot 65535  RVA 0x039979F8
    public void .ctor();
    // 0x060004E3  slot 65535  RVA 0x03997A00
    internal System.Collections.Generic.IEnumerable<System.Type> <GetAllAssemblyTypes>b__83_0(System.Reflection.Assembly t);
  }

  // token 0x020000B7
  private sealed class <>c__84`1
  {
    // 0x040002AE
    <T> <>9;
    // 0x040002AF
    System.Func<System.Type, bool> <>9__84_0;
    // 0x060004E4  slot 65535  no body
    private static void .cctor();
    // 0x060004E5  slot 65535  no body
    public void .ctor();
    // 0x060004E6  slot 65535  no body
    internal bool <GetAllTypesDerivedFrom>b__84_0(System.Type t);
  }

namespace UnityEngine.Rendering
{
  // token 0x020000B5
  public sealed interface CoreUtils
  {
    // 0x0400029B
    UnityEngine.Vector3[] lookAtList;
    // 0x0400029C
    UnityEngine.Vector3[] upVectorList;
    // 0x0400029D
    int editMenuPriority1;
    // 0x0400029E
    int editMenuPriority2;
    // 0x0400029F
    int editMenuPriority3;
    // 0x040002A0
    int editMenuPriority4;
    // 0x040002A1
    int assetCreateMenuPriority1;
    // 0x040002A2
    int assetCreateMenuPriority2;
    // 0x040002A3
    int assetCreateMenuPriority3;
    // 0x040002A4
    int gameObjectMenuPriority;
    // 0x040002A5
    UnityEngine.Cubemap m_BlackCubeTexture;
    // 0x040002A6
    UnityEngine.Cubemap m_MagentaCubeTexture;
    // 0x040002A7
    UnityEngine.CubemapArray m_MagentaCubeTextureArray;
    // 0x040002A8
    UnityEngine.Cubemap m_WhiteCubeTexture;
    // 0x040002A9
    UnityEngine.RenderTexture m_EmptyUAV;
    // 0x040002AA
    UnityEngine.Texture3D m_BlackVolumeTexture;
    // 0x040002AB
    System.Collections.Generic.IEnumerable<System.Type> m_AssemblyTypes;
    // 0x0600049A  slot 65535  RVA 0x042D5060
    public static UnityEngine.Cubemap get_blackCubeTexture();
    // 0x0600049B  slot 65535  RVA 0x042D5250
    public static UnityEngine.Cubemap get_magentaCubeTexture();
    // 0x0600049C  slot 65535  RVA 0x042D5440
    public static UnityEngine.CubemapArray get_magentaCubeTextureArray();
    // 0x0600049D  slot 65535  RVA 0x042D5670
    public static UnityEngine.Cubemap get_whiteCubeTexture();
    // 0x0600049E  slot 65535  RVA 0x042D5860
    public static UnityEngine.RenderTexture get_emptyUAV();
    // 0x0600049F  slot 65535  RVA 0x042D59E8
    public static UnityEngine.Texture3D get_blackVolumeTexture();
    // 0x060004A0  slot 65535  RVA 0x042D5BD4
    public static void ClearRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004A1  slot 65535  RVA 0x042D5CA4
    private static int FixupDepthSlice(int depthSlice, UnityEngine.Rendering.RTHandle buffer);
    // 0x060004A2  slot 65535  RVA 0x042D5D38
    private static int FixupDepthSlice(int depthSlice, UnityEngine.CubemapFace cubemapFace);
    // 0x060004A3  slot 65535  RVA 0x042D5DAC
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier buffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004A4  slot 65535  RVA 0x042D5F3C
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier buffer, UnityEngine.Rendering.ClearFlag clearFlag, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004A5  slot 65535  RVA 0x042D60A8
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004A6  slot 65535  RVA 0x042D643C
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004A7  slot 65535  RVA 0x042D6258
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004A8  slot 65535  RVA 0x042D65FC
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer);
    // 0x060004A9  slot 65535  RVA 0x042D68A8
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004AA  slot 65535  RVA 0x042D6A04
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004AB  slot 65535  RVA 0x042D6B10
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004AC  slot 65535  RVA 0x042D6738
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004AD  slot 65535  RVA 0x042D6C24
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier buffer, UnityEngine.Rendering.RenderBufferLoadAction loadAction, UnityEngine.Rendering.RenderBufferStoreAction storeAction, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004AE  slot 65535  RVA 0x042D6D94
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier buffer, UnityEngine.Rendering.RenderBufferLoadAction loadAction, UnityEngine.Rendering.RenderBufferStoreAction storeAction, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004AF  slot 65535  RVA 0x042D6EEC
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004B0  slot 65535  RVA 0x042D7084
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004B1  slot 65535  RVA 0x042D7204
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004B2  slot 65535  RVA 0x042D73E8
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, UnityEngine.Rendering.RenderTargetIdentifier depthBuffer, UnityEngine.Rendering.RenderBufferLoadAction depthLoadAction, UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004B3  slot 65535  RVA 0x042D75B4
    private static void SetViewportAndClear(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle buffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004B4  slot 65535  RVA 0x042D7790
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle buffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004B5  slot 65535  RVA 0x042D7938
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle buffer, UnityEngine.Rendering.ClearFlag clearFlag, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004B6  slot 65535  RVA 0x042D7A70
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle colorBuffer, UnityEngine.Rendering.RTHandle depthBuffer, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004B7  slot 65535  RVA 0x042D7E64
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle colorBuffer, UnityEngine.Rendering.RTHandle depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004B8  slot 65535  RVA 0x042D7C24
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle colorBuffer, UnityEngine.Rendering.RTHandle depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor, int miplevel, UnityEngine.CubemapFace cubemapFace, int depthSlice);
    // 0x060004B9  slot 65535  RVA 0x042D8030
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RTHandle depthBuffer);
    // 0x060004BA  slot 65535  RVA 0x042D818C
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RTHandle depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004BB  slot 65535  RVA 0x042D82C4
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RTHandle depthBuffer, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004BC  slot 65535  RVA 0x042D8444
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetBinding binding, UnityEngine.Rendering.ClearFlag clearFlag);
    // 0x060004BD  slot 65535  RVA 0x042D859C
    public static void SetRenderTarget(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RenderTargetBinding binding, UnityEngine.Rendering.ClearFlag clearFlag, UnityEngine.Color clearColor);
    // 0x060004BE  slot 65535  RVA 0x042D76C0
    public static void SetViewport(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Rendering.RTHandle target);
    // 0x060004BF  slot 65535  RVA 0x042D86FC
    public static string GetRenderTargetAutoName(int width, int height, int depth, UnityEngine.RenderTextureFormat format, string name, bool mips, bool enableMSAA, UnityEngine.Rendering.MSAASamples msaaSamples);
    // 0x060004C0  slot 65535  RVA 0x042D8B34
    public static string GetRenderTargetAutoName(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, string name, bool mips, bool enableMSAA, UnityEngine.Rendering.MSAASamples msaaSamples);
    // 0x060004C1  slot 65535  RVA 0x042D8C9C
    public static string GetRenderTargetAutoName(int width, int height, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Rendering.TextureDimension dim, string name, bool mips, bool enableMSAA, UnityEngine.Rendering.MSAASamples msaaSamples, bool dynamicRes);
    // 0x060004C2  slot 65535  RVA 0x042D8864
    private static string GetRenderTargetAutoName(int width, int height, int depth, string format, UnityEngine.Rendering.TextureDimension dim, string name, bool mips, bool enableMSAA, UnityEngine.Rendering.MSAASamples msaaSamples, bool dynamicRes);
    // 0x060004C3  slot 65535  RVA 0x042D8E24
    public static string GetTextureAutoName(int width, int height, UnityEngine.TextureFormat format, UnityEngine.Rendering.TextureDimension dim, string name, bool mips, int depth);
    // 0x060004C4  slot 65535  RVA 0x042D93BC
    public static string GetTextureAutoName(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Rendering.TextureDimension dim, string name, bool mips, int depth);
    // 0x060004C5  slot 65535  RVA 0x042D8F70
    private static string GetTextureAutoName(int width, int height, string format, UnityEngine.Rendering.TextureDimension dim, string name, bool mips, int depth);
    // 0x060004C6  slot 65535  RVA 0x042D9508
    public static void ClearCubemap(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.RenderTexture renderTexture, UnityEngine.Color clearColor, bool clearMips);
    // 0x060004C7  slot 65535  RVA 0x042D96EC
    public static void DrawFullScreen(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Material material, UnityEngine.MaterialPropertyBlock properties, int shaderPassId);
    // 0x060004C8  slot 65535  RVA 0x042D97D4
    public static void DrawFullScreen(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Material material, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.MaterialPropertyBlock properties, int shaderPassId);
    // 0x060004C9  slot 65535  RVA 0x042D98F4
    public static void DrawFullScreen(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Material material, UnityEngine.Rendering.RenderTargetIdentifier colorBuffer, UnityEngine.Rendering.RenderTargetIdentifier depthStencilBuffer, UnityEngine.MaterialPropertyBlock properties, int shaderPassId);
    // 0x060004CA  slot 65535  RVA 0x042D9A74
    public static void DrawFullScreen(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Material material, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.Rendering.RenderTargetIdentifier depthStencilBuffer, UnityEngine.MaterialPropertyBlock properties, int shaderPassId);
    // 0x060004CB  slot 65535  RVA 0x042D9BB4
    public static void DrawFullScreen(UnityEngine.Rendering.CommandBuffer commandBuffer, UnityEngine.Material material, UnityEngine.Rendering.RenderTargetIdentifier[] colorBuffers, UnityEngine.MaterialPropertyBlock properties, int shaderPassId);
    // 0x060004CC  slot 65535  RVA 0x042D9CE0
    public static UnityEngine.Color ConvertSRGBToActiveColorSpace(UnityEngine.Color color);
    // 0x060004CD  slot 65535  RVA 0x042D9D9C
    public static UnityEngine.Color ConvertLinearToActiveColorSpace(UnityEngine.Color color);
    // 0x060004CE  slot 65535  RVA 0x042D9E58
    public static UnityEngine.Material CreateEngineMaterial(string shaderPath);
    // 0x060004CF  slot 65535  RVA 0x042CE7EC
    public static UnityEngine.Material CreateEngineMaterial(UnityEngine.Shader shader);
    // 0x060004D0  slot 65535  no body
    public static bool HasFlag(T mask, T flag);
    // 0x060004D1  slot 65535  no body
    public static void Swap(T a, T b);
    // 0x060004D2  slot 65535  RVA 0x042D9FDC
    public static void SetKeyword(UnityEngine.Rendering.CommandBuffer cmd, string keyword, bool state);
    // 0x060004D3  slot 65535  RVA 0x042DA070
    public static void SetKeyword(UnityEngine.Material material, string keyword, bool state);
    // 0x060004D4  slot 65535  RVA 0x042DA104
    public static void SetKeyword(UnityEngine.ComputeShader cs, string keyword, bool state);
    // 0x060004D5  slot 65535  RVA 0x042CEA18
    public static void Destroy(UnityEngine.Object obj);
    // 0x060004D6  slot 65535  RVA 0x042DA198
    public static System.Collections.Generic.IEnumerable<System.Type> GetAllAssemblyTypes();
    // 0x060004D7  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<System.Type> GetAllTypesDerivedFrom();
    // 0x060004D8  slot 65535  RVA 0x042DA3A4
    public static void SafeRelease(UnityEngine.ComputeBuffer buffer);
    // 0x060004D9  slot 65535  RVA 0x042DA410
    public static UnityEngine.Mesh CreateCubeMesh(UnityEngine.Vector3 min, UnityEngine.Vector3 max);
    // 0x060004DA  slot 65535  RVA 0x042DA814
    public static bool ArePostProcessesEnabled(UnityEngine.Camera camera);
    // 0x060004DB  slot 65535  RVA 0x042DA86C
    public static bool AreAnimatedMaterialsEnabled(UnityEngine.Camera camera);
    // 0x060004DC  slot 65535  RVA 0x042DA8C4
    public static bool IsSceneLightingDisabled(UnityEngine.Camera camera);
    // 0x060004DD  slot 65535  RVA 0x042DA91C
    public static bool IsLightOverlapDebugEnabled(UnityEngine.Camera camera);
    // 0x060004DE  slot 65535  RVA 0x042DA974
    public static bool IsSceneViewFogEnabled(UnityEngine.Camera camera);
    // 0x060004DF  slot 65535  RVA 0x042DA9CC
    public static void DrawRendererList(UnityEngine.Rendering.ScriptableRenderContext renderContext, UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Experimental.Rendering.RendererList rendererList);
    // 0x060004E0  slot 65535  RVA 0x042DAB84
    private static void .cctor();
    // 0x170000B8
    public T blackCubeTexture { get; set; }
    // 0x170000B9
    public T magentaCubeTexture { get; set; }
    // 0x170000BA
    public T magentaCubeTextureArray { get; set; }
    // 0x170000BB
    public T whiteCubeTexture { get; set; }
    // 0x170000BC
    public T emptyUAV { get; set; }
    // 0x170000BD
    public T blackVolumeTexture { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000B8
  public sealed interface DelegateUtility
  {
    // 0x060004E7  slot 65535  RVA 0x0474F614
    public static System.Delegate Cast(System.Delegate source, System.Type type);
  }
}

  // token 0x020000BA
  public class Segment
  {
    // 0x040002B6
    float offsetX;
    // 0x040002B7
    float offsetY;
    // 0x040002B8
    float scaleX;
    // 0x040002B9
    float scaleY;
    // 0x040002BA
    float lnA;
    // 0x040002BB
    float B;
    // 0x060004F7  slot 65535  RVA 0x04ECC58C
    public float Eval(float x);
    // 0x060004F8  slot 65535  RVA 0x04ECC638
    public void .ctor();
  }

  // token 0x020000BB
  private sealed struct DirectParams
  {
    // 0x040002BC
    float x0;
    // 0x040002BD
    float y0;
    // 0x040002BE
    float x1;
    // 0x040002BF
    float y1;
    // 0x040002C0
    float W;
    // 0x040002C1
    float overshootX;
    // 0x040002C2
    float overshootY;
    // 0x040002C3
    float gamma;
  }

  // token 0x020000BC
  public class Uniforms
  {
    // 0x040002C4
    UnityEngine.Rendering.HableCurve parent;
    // 0x060004F9  slot 65535  RVA 0x04ECC640
    internal void .ctor(UnityEngine.Rendering.HableCurve parent);
    // 0x060004FA  slot 65535  RVA 0x04ECC66C
    public UnityEngine.Vector4 get_curve();
    // 0x060004FB  slot 65535  RVA 0x04ECC6F8
    public UnityEngine.Vector4 get_toeSegmentA();
    // 0x060004FC  slot 65535  RVA 0x04ECC7A4
    public UnityEngine.Vector4 get_toeSegmentB();
    // 0x060004FD  slot 65535  RVA 0x04ECC854
    public UnityEngine.Vector4 get_midSegmentA();
    // 0x060004FE  slot 65535  RVA 0x04ECC904
    public UnityEngine.Vector4 get_midSegmentB();
    // 0x060004FF  slot 65535  RVA 0x04ECC9B8
    public UnityEngine.Vector4 get_shoSegmentA();
    // 0x06000500  slot 65535  RVA 0x04ECCA68
    public UnityEngine.Vector4 get_shoSegmentB();
    // 0x170000C2
    public T curve { get; set; }
    // 0x170000C3
    public T toeSegmentA { get; set; }
    // 0x170000C4
    public T toeSegmentB { get; set; }
    // 0x170000C5
    public T midSegmentA { get; set; }
    // 0x170000C6
    public T midSegmentB { get; set; }
    // 0x170000C7
    public T shoSegmentA { get; set; }
    // 0x170000C8
    public T shoSegmentB { get; set; }
  }

namespace UnityEngine.Rendering
{
  // token 0x020000B9
  public class HableCurve
  {
    // 0x040002B0
    float <whitePoint>k__BackingField;
    // 0x040002B1
    float <inverseWhitePoint>k__BackingField;
    // 0x040002B2
    float <x0>k__BackingField;
    // 0x040002B3
    float <x1>k__BackingField;
    // 0x040002B4
    Segment[] segments;
    // 0x040002B5
    Uniforms uniforms;
    // 0x060004E8  slot 65535  RVA 0x033D5BA8
    public float get_whitePoint();
    // 0x060004E9  slot 65535  RVA 0x033D5BB0
    private void set_whitePoint(float value);
    // 0x060004EA  slot 65535  RVA 0x033D5BB8
    public float get_inverseWhitePoint();
    // 0x060004EB  slot 65535  RVA 0x033D5BC0
    private void set_inverseWhitePoint(float value);
    // 0x060004EC  slot 65535  RVA 0x033D5BC8
    public float get_x0();
    // 0x060004ED  slot 65535  RVA 0x033D5BD0
    private void set_x0(float value);
    // 0x060004EE  slot 65535  RVA 0x033D5BD8
    public float get_x1();
    // 0x060004EF  slot 65535  RVA 0x033D5BE0
    private void set_x1(float value);
    // 0x060004F0  slot 65535  RVA 0x033D5BE8
    public void .ctor();
    // 0x060004F1  slot 65535  RVA 0x033D5D10
    public float Eval(float x);
    // 0x060004F2  slot 65535  RVA 0x033D5EA8
    public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma);
    // 0x060004F3  slot 65535  RVA 0x033D619C
    private void InitSegments(DirectParams srcParams);
    // 0x060004F4  slot 65535  RVA 0x033D67C8
    private void SolveAB(float lnA, float B, float x0, float y0, float m);
    // 0x060004F5  slot 65535  RVA 0x033D6658
    private void AsSlopeIntercept(float m, float b, float x0, float x1, float y0, float y1);
    // 0x060004F6  slot 65535  RVA 0x033D6724
    private float EvalDerivativeLinearGamma(float m, float b, float g, float x);
    // 0x170000BE
    public T whitePoint { get; set; }
    // 0x170000BF
    public T inverseWhitePoint { get; set; }
    // 0x170000C0
    public T x0 { get; set; }
    // 0x170000C1
    public T x1 { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000BD
  public sealed interface HaltonSequence
  {
    // 0x06000501  slot 65535  RVA 0x033D6C98
    public static float Get(int index, int radix);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000BE
  public sealed enum MaterialQuality
  {
    // 0x040002C5
    int value__;
    // 0x040002C6
    UnityEngine.Rendering.MaterialQuality Low;
    // 0x040002C7
    UnityEngine.Rendering.MaterialQuality Medium;
    // 0x040002C8
    UnityEngine.Rendering.MaterialQuality High;
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000BF
  public sealed interface MaterialQualityUtilities
  {
    // 0x040002C9
    string[] KeywordNames;
    // 0x040002CA
    string[] EnumNames;
    // 0x040002CB
    UnityEngine.Rendering.ShaderKeyword[] Keywords;
    // 0x06000502  slot 65535  RVA 0x03CEC0E4
    public static UnityEngine.Rendering.MaterialQuality GetHighestQuality(UnityEngine.Rendering.MaterialQuality levels);
    // 0x06000503  slot 65535  RVA 0x03CEC1B0
    public static UnityEngine.Rendering.MaterialQuality GetClosestQuality(UnityEngine.Rendering.MaterialQuality availableLevels, UnityEngine.Rendering.MaterialQuality requestedLevel);
    // 0x06000504  slot 65535  RVA 0x03CEC49C
    public static void SetGlobalShaderKeywords(UnityEngine.Rendering.MaterialQuality level);
    // 0x06000505  slot 65535  RVA 0x03CEC600
    public static void SetGlobalShaderKeywords(UnityEngine.Rendering.MaterialQuality level, UnityEngine.Rendering.CommandBuffer cmd);
    // 0x06000506  slot 65535  RVA 0x03CEC360
    public static int ToFirstIndex(UnityEngine.Rendering.MaterialQuality level);
    // 0x06000507  slot 65535  RVA 0x03CEC440
    public static UnityEngine.Rendering.MaterialQuality FromIndex(int index);
    // 0x06000508  slot 65535  RVA 0x03CEC788
    private static void .cctor();
  }
}

  // token 0x020000C1
  public sealed enum Package
  {
    // 0x040002CC
    int value__;
    // 0x040002CD
    Package Builtin;
    // 0x040002CE
    Package Root;
  }

namespace UnityEngine.Rendering
{
  // token 0x020000C0
  public sealed class ReloadAttribute : System.Attribute
  {
    // 0x06000509  slot 65535  RVA 0x03CF5200
    public void .ctor(string[] paths, Package package);
    // 0x0600050A  slot 65535  RVA 0x03CF5208
    public void .ctor(string path, Package package);
    // 0x0600050B  slot 65535  RVA 0x03CF52B4
    public void .ctor(string pathFormat, int rangeMin, int rangeMax, Package package);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C2
  public sealed class ReloadGroupAttribute : System.Attribute
  {
    // 0x0600050C  slot 65535  RVA 0x03CF52BC
    public void .ctor();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C3
  public class TextureCurve
  {
    // 0x040002CF
    int k_Precision;
    // 0x040002D0
    float k_Step;
    // 0x040002D1
    int <length>k__BackingField;
    // 0x040002D2
    bool m_Loop;
    // 0x040002D3
    float m_ZeroValue;
    // 0x040002D4
    float m_Range;
    // 0x040002D5
    UnityEngine.AnimationCurve m_Curve;
    // 0x040002D6
    UnityEngine.AnimationCurve m_LoopingCurve;
    // 0x040002D7
    UnityEngine.Texture2D m_Texture;
    // 0x040002D8
    bool m_IsCurveDirty;
    // 0x040002D9
    bool m_IsTextureDirty;
    // 0x0600050D  slot 65535  RVA 0x0398D9C0
    public int get_length();
    // 0x0600050E  slot 65535  RVA 0x0398D9C8
    private void set_length(int value);
    // 0x0600050F  slot 65535  RVA 0x0398D9D0
    public UnityEngine.Keyframe get_Item(int index);
    // 0x06000510  slot 65535  RVA 0x0398DA60
    public void .ctor(UnityEngine.AnimationCurve baseCurve, float zeroValue, bool loop, UnityEngine.Vector2 bounds);
    // 0x06000511  slot 65535  RVA 0x0398DAC0
    public void .ctor(UnityEngine.Keyframe[] keys, float zeroValue, bool loop, UnityEngine.Vector2 bounds);
    // 0x06000512  slot 1  RVA 0x0398DBC0
    protected virtual void Finalize();
    // 0x06000513  slot 4  RVA 0x0398DBC8
    public virtual sealed void Dispose();
    // 0x06000514  slot 65535  RVA 0x0398DC14
    public void Release();
    // 0x06000515  slot 65535  RVA 0x0398DCB4
    public void SetDirty();
    // 0x06000516  slot 65535  RVA 0x0398DD08
    private static UnityEngine.TextureFormat GetTextureFormat();
    // 0x06000517  slot 65535  RVA 0x0398DD80
    public UnityEngine.Texture2D GetTexture();
    // 0x06000518  slot 65535  RVA 0x0398DFC4
    public float Evaluate(float time);
    // 0x06000519  slot 65535  RVA 0x0398E21C
    public int AddKey(float time, float value);
    // 0x0600051A  slot 65535  RVA 0x0398E2E4
    public int MoveKey(int index, UnityEngine.Keyframe key);
    // 0x0600051B  slot 65535  RVA 0x0398E3C8
    public void RemoveKey(int index);
    // 0x0600051C  slot 65535  RVA 0x0398E464
    public void SmoothTangents(int index, float weight);
    // 0x170000C9
    public T length { get; set; }
    // 0x170000CA
    public T Item { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C4
  public class TextureCurveParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Rendering.TextureCurve>
  {
    // 0x0600051D  slot 65535  RVA 0x0398E51C
    public void .ctor(UnityEngine.Rendering.TextureCurve value, bool overrideState);
    // 0x0600051E  slot 10  RVA 0x0398E580
    public virtual void Release();
    // 0x0600051F  slot 65535  RVA 0x0398E5D4
    public void <>iFixBaseProxy_Release();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C5
  public sealed interface TileLayoutUtils
  {
    // 0x06000520  slot 65535  RVA 0x039904FC
    public static bool TryLayoutByTiles(UnityEngine.RectInt src, uint tileSize, UnityEngine.RectInt main, UnityEngine.RectInt topRow, UnityEngine.RectInt rightCol, UnityEngine.RectInt topRight);
    // 0x06000521  slot 65535  RVA 0x03990868
    public static bool TryLayoutByRow(UnityEngine.RectInt src, uint tileSize, UnityEngine.RectInt main, UnityEngine.RectInt other);
    // 0x06000522  slot 65535  RVA 0x03990A64
    public static bool TryLayoutByCol(UnityEngine.RectInt src, uint tileSize, UnityEngine.RectInt main, UnityEngine.RectInt other);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C6
  public sealed interface XRUtils
  {
    // 0x06000523  slot 65535  RVA 0x03996FC4
    public static void DrawOcclusionMesh(UnityEngine.Rendering.CommandBuffer cmd, UnityEngine.Camera camera, bool stereoEnabled);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C7
  public class Volume : UnityEngine.MonoBehaviour
  {
    // 0x040002DA
    bool isGlobal;
    // 0x040002DB
    float priority;
    // 0x040002DC
    float blendDistance;
    // 0x040002DD
    float weight;
    // 0x040002DE
    UnityEngine.Rendering.VolumeProfile sharedProfile;
    // 0x040002DF
    int m_PreviousLayer;
    // 0x040002E0
    float m_PreviousPriority;
    // 0x040002E1
    UnityEngine.Rendering.VolumeProfile m_InternalProfile;
    // 0x040002E2
    bool <EffectMergeLut>k__BackingField;
    // 0x06000524  slot 65535  RVA 0x039914A4
    public UnityEngine.Rendering.VolumeProfile get_profile();
    // 0x06000525  slot 65535  RVA 0x03991700
    public void set_profile(UnityEngine.Rendering.VolumeProfile value);
    // 0x06000526  slot 65535  RVA 0x03991758
    internal UnityEngine.Rendering.VolumeProfile get_profileRef();
    // 0x06000527  slot 65535  RVA 0x03991808
    public bool HasInstantiatedProfile();
    // 0x06000528  slot 65535  RVA 0x039918A4
    public bool get_EffectMergeLut();
    // 0x06000529  slot 65535  RVA 0x039918AC
    private void set_EffectMergeLut(bool value);
    // 0x0600052A  slot 65535  RVA 0x039918B8
    private void Start();
    // 0x0600052B  slot 65535  RVA 0x03991A68
    private void OnEnable();
    // 0x0600052C  slot 65535  RVA 0x03991DD0
    private void OnDisable();
    // 0x0600052D  slot 65535  RVA 0x03992044
    private void Update();
    // 0x0600052E  slot 65535  RVA 0x03992120
    internal void UpdateLayer();
    // 0x0600052F  slot 65535  RVA 0x0399240C
    public void .ctor();
    // 0x170000CB
    public T profile { get; set; }
    // 0x170000CC
    public T profileRef { get; set; }
    // 0x170000CD
    public T EffectMergeLut { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C8
  public sealed class VolumeComponentMenu : System.Attribute
  {
    // 0x040002E3
    string menu;
    // 0x06000530  slot 65535  RVA 0x039937C8
    public void .ctor(string menu);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000C9
  public sealed class VolumeComponentDeprecated : System.Attribute
  {
    // 0x06000531  slot 65535  RVA 0x039937C0
    public void .ctor();
  }
}

  // token 0x020000CB
  private sealed class <>c
  {
    // 0x040002E8
    <>c <>9;
    // 0x040002E9
    System.Func<System.Reflection.FieldInfo, bool> <>9__11_0;
    // 0x040002EA
    System.Func<System.Reflection.FieldInfo, int> <>9__11_1;
    // 0x06000542  slot 65535  RVA 0x04ECD8F8
    private static void .cctor();
    // 0x06000543  slot 65535  RVA 0x04ECD958
    public void .ctor();
    // 0x06000544  slot 65535  RVA 0x04ECD960
    internal bool <OnEnable>b__11_0(System.Reflection.FieldInfo t);
    // 0x06000545  slot 65535  RVA 0x04ECDA1C
    internal int <OnEnable>b__11_1(System.Reflection.FieldInfo t);
  }

namespace UnityEngine.Rendering
{
  // token 0x020000CA
  public class VolumeComponent : UnityEngine.ScriptableObject
  {
    // 0x040002E4
    bool active;
    // 0x040002E5
    string <displayName>k__BackingField;
    // 0x040002E6
    System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rendering.VolumeParameter> <parameters>k__BackingField;
    // 0x040002E7
    bool m_AdvancedMode;
    // 0x06000532  slot 65535  RVA 0x03992424
    public string get_displayName();
    // 0x06000533  slot 65535  RVA 0x0399242C
    protected void set_displayName(string value);
    // 0x06000534  slot 65535  RVA 0x03992434
    public System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rendering.VolumeParameter> get_parameters();
    // 0x06000535  slot 65535  RVA 0x0399243C
    private void set_parameters(System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rendering.VolumeParameter> value);
    // 0x06000536  slot 4  RVA 0x03992444
    public virtual bool EffectMergeLut();
    // 0x06000537  slot 5  RVA 0x03992494
    protected virtual void OnEnable();
    // 0x06000538  slot 6  RVA 0x03992A8C
    protected virtual void OnDisable();
    // 0x06000539  slot 7  RVA 0x03992D0C
    public virtual void Override(UnityEngine.Rendering.VolumeComponent state, float interpFactor);
    // 0x0600053A  slot 65535  RVA 0x03992E90
    public void SetAllOverridesTo(bool state);
    // 0x0600053B  slot 65535  RVA 0x03992EF0
    private void SetAllOverridesTo(System.Collections.Generic.IEnumerable<UnityEngine.Rendering.VolumeParameter> enumerable, bool state);
    // 0x0600053C  slot 2  RVA 0x03993470
    public virtual int GetHashCode();
    // 0x0600053D  slot 8  RVA 0x03993570
    protected virtual void OnDestroy();
    // 0x0600053E  slot 65535  RVA 0x039935C0
    public void Release();
    // 0x0600053F  slot 65535  RVA 0x039936B8
    public void .ctor();
    // 0x06000540  slot 65535  RVA 0x03993714
    private UnityEngine.Rendering.VolumeParameter <OnEnable>b__11_2(System.Reflection.FieldInfo t);
    // 0x06000541  slot 65535  RVA 0x039937B8
    public int <>iFixBaseProxy_GetHashCode();
    // 0x170000CE
    public T displayName { get; set; }
    // 0x170000CF
    public T parameters { get; set; }
  }
}

  // token 0x020000CD
  private class WeightedVolume
  {
    // 0x040002F6
    UnityEngine.Rendering.Volume volume;
    // 0x040002F7
    float weight;
    // 0x06000563  slot 65535  RVA 0x04ECDB2C
    public void .ctor(UnityEngine.Rendering.Volume v, float w);
  }

  // token 0x020000CE
  private sealed class <>c
  {
    // 0x040002F8
    <>c <>9;
    // 0x040002F9
    System.Func<System.Type, bool> <>9__29_0;
    // 0x06000564  slot 65535  RVA 0x04ECDA40
    private static void .cctor();
    // 0x06000565  slot 65535  RVA 0x04ECDAA0
    public void .ctor();
    // 0x06000566  slot 65535  RVA 0x04ECDAA8
    internal bool <ReloadBaseTypes>b__29_0(System.Type t);
    // 0x06000567  slot 65535  RVA 0x04ECDAD4
    internal UnityEngine.Rendering.VolumeManager <.cctor>b__45_0();
  }

namespace UnityEngine.Rendering
{
  // token 0x020000CC
  public sealed class VolumeManager
  {
    // 0x040002EB
    System.Lazy<UnityEngine.Rendering.VolumeManager> s_Instance;
    // 0x040002EC
    UnityEngine.Rendering.VolumeStack <stack>k__BackingField;
    // 0x040002ED
    System.Type[] <baseComponentTypeArray>k__BackingField;
    // 0x040002EE
    bool <UpdateMergeLut>k__BackingField;
    // 0x040002EF
    System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<WeightedVolume>> preAllVolumes;
    // 0x040002F0
    int k_MaxLayerCount;
    // 0x040002F1
    System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<UnityEngine.Rendering.Volume>> m_SortedVolumes;
    // 0x040002F2
    System.Collections.Generic.List<UnityEngine.Rendering.Volume> m_Volumes;
    // 0x040002F3
    System.Collections.Generic.Dictionary<int, bool> m_SortNeeded;
    // 0x040002F4
    System.Collections.Generic.List<UnityEngine.Rendering.VolumeComponent> m_ComponentsDefaultState;
    // 0x040002F5
    System.Collections.Generic.List<UnityEngine.Collider> m_TempColliders;
    // 0x06000546  slot 65535  RVA 0x03991B20
    public static UnityEngine.Rendering.VolumeManager get_instance();
    // 0x06000547  slot 65535  RVA 0x03993844
    public UnityEngine.Rendering.VolumeStack get_stack();
    // 0x06000548  slot 65535  RVA 0x0399384C
    private void set_stack(UnityEngine.Rendering.VolumeStack value);
    // 0x06000549  slot 65535  RVA 0x03993854
    public System.Collections.Generic.IEnumerable<System.Type> get_baseComponentTypes();
    // 0x0600054A  slot 65535  RVA 0x039938A4
    private void set_baseComponentTypes(System.Collections.Generic.IEnumerable<System.Type> value);
    // 0x0600054B  slot 65535  RVA 0x0399393C
    public System.Type[] get_baseComponentTypeArray();
    // 0x0600054C  slot 65535  RVA 0x03993944
    private void set_baseComponentTypeArray(System.Type[] value);
    // 0x0600054D  slot 65535  RVA 0x0399394C
    public bool get_UpdateMergeLut();
    // 0x0600054E  slot 65535  RVA 0x03993954
    public void set_UpdateMergeLut(bool value);
    // 0x0600054F  slot 65535  RVA 0x03993960
    private void .ctor();
    // 0x06000550  slot 65535  RVA 0x03993DF0
    public UnityEngine.Rendering.VolumeStack CreateStack();
    // 0x06000551  slot 65535  RVA 0x03994054
    public void DestroyStack(UnityEngine.Rendering.VolumeStack stack);
    // 0x06000552  slot 65535  RVA 0x03993B34
    private void ReloadBaseTypes();
    // 0x06000553  slot 65535  RVA 0x03991BCC
    public void Register(UnityEngine.Rendering.Volume volume, int layer);
    // 0x06000554  slot 65535  RVA 0x03991E8C
    public void Unregister(UnityEngine.Rendering.Volume volume, int layer);
    // 0x06000555  slot 65535  no body
    public bool IsComponentActiveInMask(UnityEngine.LayerMask layerMask);
    // 0x06000556  slot 65535  RVA 0x039921F0
    internal void SetLayerDirty(int layer);
    // 0x06000557  slot 65535  RVA 0x03992380
    internal void UpdateVolumeLayer(UnityEngine.Rendering.Volume volume, int prevLayer, int newLayer);
    // 0x06000558  slot 65535  RVA 0x03994254
    private void OverrideData(UnityEngine.Rendering.VolumeStack stack, System.Collections.Generic.List<UnityEngine.Rendering.VolumeComponent> components, float interpFactor);
    // 0x06000559  slot 65535  RVA 0x039944A0
    private void ReplaceData(UnityEngine.Rendering.VolumeStack stack, System.Collections.Generic.List<UnityEngine.Rendering.VolumeComponent> components);
    // 0x0600055A  slot 65535  RVA 0x03994774
    public void CheckBaseTypes();
    // 0x0600055B  slot 65535  RVA 0x03994858
    public void CheckStack(UnityEngine.Rendering.VolumeStack stack);
    // 0x0600055C  slot 65535  RVA 0x03994A70
    public void Update(UnityEngine.Transform trigger, UnityEngine.LayerMask layerMask);
    // 0x0600055D  slot 65535  RVA 0x03994AE8
    public void Update(UnityEngine.Rendering.VolumeStack stack, UnityEngine.Transform trigger, UnityEngine.LayerMask layerMask);
    // 0x0600055E  slot 65535  RVA 0x03995844
    public UnityEngine.Rendering.Volume[] GetVolumes(UnityEngine.LayerMask layerMask);
    // 0x0600055F  slot 65535  RVA 0x03995488
    private System.Collections.Generic.List<UnityEngine.Rendering.Volume> GrabVolumes(UnityEngine.LayerMask mask);
    // 0x06000560  slot 65535  RVA 0x039958E0
    private static void SortByPriority(System.Collections.Generic.List<UnityEngine.Rendering.Volume> volumes);
    // 0x06000561  slot 65535  RVA 0x03995A6C
    private static bool IsVolumeRenderedByCamera(UnityEngine.Rendering.Volume volume, UnityEngine.Camera camera);
    // 0x06000562  slot 65535  RVA 0x03995AC4
    private static void .cctor();
    // 0x170000D0
    public T instance { get; set; }
    // 0x170000D1
    public T stack { get; set; }
    // 0x170000D2
    public T baseComponentTypes { get; set; }
    // 0x170000D3
    public T baseComponentTypeArray { get; set; }
    // 0x170000D4
    public T UpdateMergeLut { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000CF
  public sealed struct VolumeIsolationScope
  {
    // 0x06000568  slot 65535  RVA 0x039937F4
    public void .ctor(bool unused);
    // 0x06000569  slot 4  RVA 0x039937F8
    private virtual sealed void System.IDisposable.Dispose();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D0
  public interface VolumeParameter
  {
    // 0x040002FA
    string k_DebuggerDisplay;
    // 0x040002FB
    bool m_OverrideState;
    // 0x0600056A  slot 4  RVA 0x03995BE0
    public virtual bool get_overrideState();
    // 0x0600056B  slot 5  RVA 0x03995C30
    public virtual void set_overrideState(bool value);
    // 0x0600056C  slot 6  no body
    internal abstract void Interp(UnityEngine.Rendering.VolumeParameter from, UnityEngine.Rendering.VolumeParameter to, float t);
    // 0x0600056D  slot 65535  no body
    public T GetValue();
    // 0x0600056E  slot 7  no body
    public virtual void SetValue(UnityEngine.Rendering.VolumeParameter parameter);
    // 0x0600056F  slot 8  RVA 0x03995C8C
    protected internal virtual void OnEnable();
    // 0x06000570  slot 9  RVA 0x03995CD8
    protected internal virtual void OnDisable();
    // 0x06000571  slot 65535  RVA 0x039932E8
    public static bool IsObjectParameter(System.Type type);
    // 0x06000572  slot 10  RVA 0x0398E5D8
    public virtual void Release();
    // 0x06000573  slot 65535  RVA 0x03995D24
    protected void .ctor();
    // 0x170000D5
    public T overrideState { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D1
  public class VolumeParameter`1 : UnityEngine.Rendering.VolumeParameter
  {
    // 0x040002FC
    T m_Value;
    // 0x06000574  slot 12  no body
    public virtual T get_value();
    // 0x06000575  slot 13  no body
    public virtual void set_value(T value);
    // 0x06000576  slot 65535  no body
    public void .ctor();
    // 0x06000577  slot 65535  no body
    protected void .ctor(T value, bool overrideState);
    // 0x06000578  slot 6  no body
    internal abstract void Interp(UnityEngine.Rendering.VolumeParameter from, UnityEngine.Rendering.VolumeParameter to, float t);
    // 0x06000579  slot 14  no body
    public virtual void Interp(T from, T to, float t);
    // 0x0600057A  slot 65535  no body
    public void Override(T x);
    // 0x0600057B  slot 7  no body
    public virtual void SetValue(UnityEngine.Rendering.VolumeParameter parameter);
    // 0x0600057C  slot 2  no body
    public virtual int GetHashCode();
    // 0x0600057D  slot 3  no body
    public virtual string ToString();
    // 0x0600057E  slot 65535  no body
    public static bool op_Equality(UnityEngine.Rendering.VolumeParameter<T> lhs, T rhs);
    // 0x0600057F  slot 65535  no body
    public static bool op_Inequality(UnityEngine.Rendering.VolumeParameter<T> lhs, T rhs);
    // 0x06000580  slot 11  no body
    public virtual sealed bool Equals(UnityEngine.Rendering.VolumeParameter<T> other);
    // 0x06000581  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000582  slot 65535  no body
    public static T op_Explicit(UnityEngine.Rendering.VolumeParameter<T> prop);
    // 0x170000D6
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D2
  public class BoolParameter : UnityEngine.Rendering.VolumeParameter<bool>
  {
    // 0x06000583  slot 65535  RVA 0x042D0094
    public void .ctor(bool value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D3
  public class LayerMaskParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.LayerMask>
  {
    // 0x06000584  slot 65535  RVA 0x03CEC080
    public void .ctor(UnityEngine.LayerMask value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D4
  public class IntParameter : UnityEngine.Rendering.VolumeParameter<int>
  {
    // 0x06000585  slot 65535  RVA 0x03CEBF54
    public void .ctor(int value, bool overrideState);
    // 0x06000586  slot 14  RVA 0x03CEBFB8
    public virtual sealed void Interp(int from, int to, float t);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D5
  public class NoInterpIntParameter : UnityEngine.Rendering.VolumeParameter<int>
  {
    // 0x06000587  slot 65535  RVA 0x03CED7A0
    public void .ctor(int value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D6
  public class MinIntParameter : UnityEngine.Rendering.IntParameter
  {
    // 0x040002FD
    int min;
    // 0x06000588  slot 12  RVA 0x03CECD7C
    public virtual int get_value();
    // 0x06000589  slot 13  RVA 0x03CECDD4
    public virtual void set_value(int value);
    // 0x0600058A  slot 65535  RVA 0x03CECE44
    public void .ctor(int value, int min, bool overrideState);
    // 0x170000D7
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D7
  public class NoInterpMinIntParameter : UnityEngine.Rendering.VolumeParameter<int>
  {
    // 0x040002FE
    int min;
    // 0x0600058B  slot 12  RVA 0x03CEDBDC
    public virtual int get_value();
    // 0x0600058C  slot 13  RVA 0x03CEDC34
    public virtual void set_value(int value);
    // 0x0600058D  slot 65535  RVA 0x03CEDCA4
    public void .ctor(int value, int min, bool overrideState);
    // 0x170000D8
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D8
  public class MaxIntParameter : UnityEngine.Rendering.IntParameter
  {
    // 0x040002FF
    int max;
    // 0x0600058E  slot 12  RVA 0x03CECB7C
    public virtual int get_value();
    // 0x0600058F  slot 13  RVA 0x03CECBD4
    public virtual void set_value(int value);
    // 0x06000590  slot 65535  RVA 0x03CECC44
    public void .ctor(int value, int max, bool overrideState);
    // 0x170000D9
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000D9
  public class NoInterpMaxIntParameter : UnityEngine.Rendering.VolumeParameter<int>
  {
    // 0x04000300
    int max;
    // 0x06000591  slot 12  RVA 0x03CED950
    public virtual int get_value();
    // 0x06000592  slot 13  RVA 0x03CED9A8
    public virtual void set_value(int value);
    // 0x06000593  slot 65535  RVA 0x03CEDA18
    public void .ctor(int value, int max, bool overrideState);
    // 0x170000DA
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000DA
  public class ClampedIntParameter : UnityEngine.Rendering.IntParameter
  {
    // 0x04000301
    int min;
    // 0x04000302
    int max;
    // 0x06000594  slot 12  RVA 0x042D225C
    public virtual int get_value();
    // 0x06000595  slot 13  RVA 0x042D22B4
    public virtual void set_value(int value);
    // 0x06000596  slot 65535  RVA 0x042D2324
    public void .ctor(int value, int min, int max, bool overrideState);
    // 0x170000DB
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000DB
  public class NoInterpClampedIntParameter : UnityEngine.Rendering.VolumeParameter<int>
  {
    // 0x04000303
    int min;
    // 0x04000304
    int max;
    // 0x06000597  slot 12  RVA 0x03CED2A8
    public virtual int get_value();
    // 0x06000598  slot 13  RVA 0x03CED300
    public virtual void set_value(int value);
    // 0x06000599  slot 65535  RVA 0x03CED370
    public void .ctor(int value, int min, int max, bool overrideState);
    // 0x170000DC
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000DC
  public class FloatParameter : UnityEngine.Rendering.VolumeParameter<float>
  {
    // 0x0600059A  slot 65535  RVA 0x04750740
    public void .ctor(float value, bool overrideState);
    // 0x0600059B  slot 14  RVA 0x047507AC
    public virtual sealed void Interp(float from, float to, float t);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000DD
  public class NoInterpFloatParameter : UnityEngine.Rendering.VolumeParameter<float>
  {
    // 0x0600059C  slot 65535  RVA 0x03CED5BC
    public void .ctor(float value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000DE
  public class MinFloatParameter : UnityEngine.Rendering.FloatParameter
  {
    // 0x04000305
    float min;
    // 0x0600059D  slot 12  RVA 0x03CECC70
    public virtual float get_value();
    // 0x0600059E  slot 13  RVA 0x03CECCC8
    public virtual void set_value(float value);
    // 0x0600059F  slot 65535  RVA 0x03CECD44
    public void .ctor(float value, float min, bool overrideState);
    // 0x170000DD
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000DF
  public class NoInterpMinFloatParameter : UnityEngine.Rendering.VolumeParameter<float>
  {
    // 0x04000306
    float min;
    // 0x060005A0  slot 12  RVA 0x03CEDA90
    public virtual float get_value();
    // 0x060005A1  slot 13  RVA 0x03CEDAE8
    public virtual void set_value(float value);
    // 0x060005A2  slot 65535  RVA 0x03CEDB64
    public void .ctor(float value, float min, bool overrideState);
    // 0x170000DE
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E0
  public class MaxFloatParameter : UnityEngine.Rendering.FloatParameter
  {
    // 0x04000307
    float max;
    // 0x060005A3  slot 12  RVA 0x03CECA70
    public virtual float get_value();
    // 0x060005A4  slot 13  RVA 0x03CECAC8
    public virtual void set_value(float value);
    // 0x060005A5  slot 65535  RVA 0x03CECB44
    public void .ctor(float value, float max, bool overrideState);
    // 0x170000DF
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E1
  public class NoInterpMaxFloatParameter : UnityEngine.Rendering.VolumeParameter<float>
  {
    // 0x04000308
    float max;
    // 0x060005A6  slot 12  RVA 0x03CED804
    public virtual float get_value();
    // 0x060005A7  slot 13  RVA 0x03CED85C
    public virtual void set_value(float value);
    // 0x060005A8  slot 65535  RVA 0x03CED8D8
    public void .ctor(float value, float max, bool overrideState);
    // 0x170000E0
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E2
  public class ClampedFloatParameter : UnityEngine.Rendering.FloatParameter
  {
    // 0x04000309
    float min;
    // 0x0400030A
    float max;
    // 0x060005A9  slot 12  RVA 0x042D214C
    public virtual float get_value();
    // 0x060005AA  slot 13  RVA 0x042D21A4
    public virtual void set_value(float value);
    // 0x060005AB  slot 65535  RVA 0x042D2220
    public void .ctor(float value, float min, float max, bool overrideState);
    // 0x170000E1
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E3
  public class NoInterpClampedFloatParameter : UnityEngine.Rendering.VolumeParameter<float>
  {
    // 0x0400030B
    float min;
    // 0x0400030C
    float max;
    // 0x060005AC  slot 12  RVA 0x03CED150
    public virtual float get_value();
    // 0x060005AD  slot 13  RVA 0x03CED1A8
    public virtual void set_value(float value);
    // 0x060005AE  slot 65535  RVA 0x03CED224
    public void .ctor(float value, float min, float max, bool overrideState);
    // 0x170000E2
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E4
  public class FloatRangeParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector2>
  {
    // 0x0400030D
    float min;
    // 0x0400030E
    float max;
    // 0x060005AF  slot 12  RVA 0x04750840
    public virtual UnityEngine.Vector2 get_value();
    // 0x060005B0  slot 13  RVA 0x04750894
    public virtual void set_value(UnityEngine.Vector2 value);
    // 0x060005B1  slot 65535  RVA 0x0475092C
    public void .ctor(UnityEngine.Vector2 value, float min, float max, bool overrideState);
    // 0x060005B2  slot 14  RVA 0x047509B8
    public virtual void Interp(UnityEngine.Vector2 from, UnityEngine.Vector2 to, float t);
    // 0x170000E3
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E5
  public class NoInterpFloatRangeParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector2>
  {
    // 0x0400030F
    float min;
    // 0x04000310
    float max;
    // 0x060005B3  slot 12  RVA 0x03CED628
    public virtual UnityEngine.Vector2 get_value();
    // 0x060005B4  slot 13  RVA 0x03CED67C
    public virtual void set_value(UnityEngine.Vector2 value);
    // 0x060005B5  slot 65535  RVA 0x03CED714
    public void .ctor(UnityEngine.Vector2 value, float min, float max, bool overrideState);
    // 0x170000E4
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E6
  public class ColorParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Color>
  {
    // 0x04000311
    bool hdr;
    // 0x04000312
    bool showAlpha;
    // 0x04000313
    bool showEyeDropper;
    // 0x060005B6  slot 65535  RVA 0x042D2360
    public void .ctor(UnityEngine.Color value, bool overrideState);
    // 0x060005B7  slot 65535  RVA 0x042D23F4
    public void .ctor(UnityEngine.Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState);
    // 0x060005B8  slot 14  RVA 0x042D24CC
    public virtual void Interp(UnityEngine.Color from, UnityEngine.Color to, float t);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E7
  public class NoInterpColorParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Color>
  {
    // 0x04000314
    bool hdr;
    // 0x04000315
    bool showAlpha;
    // 0x04000316
    bool showEyeDropper;
    // 0x060005B9  slot 65535  RVA 0x03CED3EC
    public void .ctor(UnityEngine.Color value, bool overrideState);
    // 0x060005BA  slot 65535  RVA 0x03CED480
    public void .ctor(UnityEngine.Color value, bool hdr, bool showAlpha, bool showEyeDropper, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E8
  public class Vector2Parameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector2>
  {
    // 0x060005BB  slot 65535  RVA 0x03991078
    public void .ctor(UnityEngine.Vector2 value, bool overrideState);
    // 0x060005BC  slot 14  RVA 0x039910EC
    public virtual void Interp(UnityEngine.Vector2 from, UnityEngine.Vector2 to, float t);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000E9
  public class NoInterpVector2Parameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector2>
  {
    // 0x060005BD  slot 65535  RVA 0x03CEDDE4
    public void .ctor(UnityEngine.Vector2 value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000EA
  public class Vector3Parameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector3>
  {
    // 0x060005BE  slot 65535  RVA 0x039911A0
    public void .ctor(UnityEngine.Vector3 value, bool overrideState);
    // 0x060005BF  slot 14  RVA 0x03991224
    public virtual void Interp(UnityEngine.Vector3 from, UnityEngine.Vector3 to, float t);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000EB
  public class NoInterpVector3Parameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector3>
  {
    // 0x060005C0  slot 65535  RVA 0x03CEDE58
    public void .ctor(UnityEngine.Vector3 value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000EC
  public class Vector4Parameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector4>
  {
    // 0x060005C1  slot 65535  RVA 0x03991304
    public void .ctor(UnityEngine.Vector4 value, bool overrideState);
    // 0x060005C2  slot 14  RVA 0x03991390
    public virtual void Interp(UnityEngine.Vector4 from, UnityEngine.Vector4 to, float t);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000ED
  public class NoInterpVector4Parameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Vector4>
  {
    // 0x060005C3  slot 65535  RVA 0x03CEDEDC
    public void .ctor(UnityEngine.Vector4 value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000EE
  public class TextureParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Texture>
  {
    // 0x060005C4  slot 65535  RVA 0x0398ECF4
    public void .ctor(UnityEngine.Texture value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000EF
  public class NoInterpTextureParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Texture>
  {
    // 0x060005C5  slot 65535  RVA 0x03CEDD80
    public void .ctor(UnityEngine.Texture value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000F0
  public class RenderTextureParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.RenderTexture>
  {
    // 0x060005C6  slot 65535  RVA 0x0398AF64
    public void .ctor(UnityEngine.RenderTexture value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000F1
  public class NoInterpRenderTextureParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.RenderTexture>
  {
    // 0x060005C7  slot 65535  RVA 0x03CEDD1C
    public void .ctor(UnityEngine.RenderTexture value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000F2
  public class CubemapParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Cubemap>
  {
    // 0x060005C8  slot 65535  RVA 0x042DAD18
    public void .ctor(UnityEngine.Cubemap value, bool overrideState);
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000F3
  public class NoInterpCubemapParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.Cubemap>
  {
    // 0x060005C9  slot 65535  RVA 0x03CED558
    public void .ctor(UnityEngine.Cubemap value, bool overrideState);
  }
}

  // token 0x020000F5
  private sealed class <>c
  {
    // 0x04000318
    <T> <>9;
    // 0x04000319
    System.Func<System.Reflection.FieldInfo, bool> <>9__9_0;
    // 0x0400031A
    System.Func<System.Reflection.FieldInfo, int> <>9__9_1;
    // 0x060005D3  slot 65535  no body
    private static void .cctor();
    // 0x060005D4  slot 65535  no body
    public void .ctor();
    // 0x060005D5  slot 65535  no body
    internal bool <set_value>b__9_0(System.Reflection.FieldInfo t);
    // 0x060005D6  slot 65535  no body
    internal int <set_value>b__9_1(System.Reflection.FieldInfo t);
  }

namespace UnityEngine.Rendering
{
  // token 0x020000F4
  public class ObjectParameter`1 : UnityEngine.Rendering.VolumeParameter<T>
  {
    // 0x04000317
    System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rendering.VolumeParameter> <parameters>k__BackingField;
    // 0x060005CA  slot 65535  no body
    internal System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rendering.VolumeParameter> get_parameters();
    // 0x060005CB  slot 65535  no body
    private void set_parameters(System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.Rendering.VolumeParameter> value);
    // 0x060005CC  slot 4  no body
    public virtual sealed bool get_overrideState();
    // 0x060005CD  slot 5  no body
    public virtual sealed void set_overrideState(bool value);
    // 0x060005CE  slot 12  no body
    public virtual sealed T get_value();
    // 0x060005CF  slot 13  no body
    public virtual sealed void set_value(T value);
    // 0x060005D0  slot 65535  no body
    public void .ctor(T value);
    // 0x060005D1  slot 6  no body
    internal abstract void Interp(UnityEngine.Rendering.VolumeParameter from, UnityEngine.Rendering.VolumeParameter to, float t);
    // 0x060005D2  slot 65535  no body
    private UnityEngine.Rendering.VolumeParameter <set_value>b__9_2(System.Reflection.FieldInfo t);
    // 0x170000E5
    public T parameters { get; set; }
    // 0x170000E6
    public T overrideState { get; set; }
    // 0x170000E7
    public T value { get; set; }
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000F6
  public class AnimationCurveParameter : UnityEngine.Rendering.VolumeParameter<UnityEngine.AnimationCurve>
  {
    // 0x060005D7  slot 65535  RVA 0x042C935C
    public void .ctor(UnityEngine.AnimationCurve value, bool overrideState);
  }
}

  // token 0x020000F8
  private sealed class <>c
  {
    // 0x0400031D
    <>c <>9;
    // 0x0400031E
    System.Predicate<UnityEngine.Rendering.VolumeComponent> <>9__2_0;
    // 0x060005E9  slot 65535  RVA 0x04ECDB68
    private static void .cctor();
    // 0x060005EA  slot 65535  RVA 0x04ECDBC8
    public void .ctor();
    // 0x060005EB  slot 65535  RVA 0x04ECDBD0
    internal bool <OnEnable>b__2_0(UnityEngine.Rendering.VolumeComponent x);
  }

namespace UnityEngine.Rendering
{
  // token 0x020000F7
  public sealed class VolumeProfile : UnityEngine.ScriptableObject
  {
    // 0x0400031B
    System.Collections.Generic.List<UnityEngine.Rendering.VolumeComponent> components;
    // 0x0400031C
    bool isDirty;
    // 0x060005D8  slot 65535  RVA 0x03995D2C
    private void OnEnable();
    // 0x060005D9  slot 65535  RVA 0x03995E80
    public void Reset();
    // 0x060005DA  slot 65535  no body
    public T Add(bool overrides);
    // 0x060005DB  slot 65535  RVA 0x03995ED4
    public UnityEngine.Rendering.VolumeComponent Add(System.Type type, bool overrides);
    // 0x060005DC  slot 65535  no body
    public void Remove();
    // 0x060005DD  slot 65535  RVA 0x03996208
    public void Remove(System.Type type);
    // 0x060005DE  slot 65535  no body
    public bool Has();
    // 0x060005DF  slot 65535  RVA 0x03996044
    public bool Has(System.Type type);
    // 0x060005E0  slot 65535  RVA 0x0399636C
    public bool HasSubclassOf(System.Type type);
    // 0x060005E1  slot 65535  no body
    public bool TryGet(T component);
    // 0x060005E2  slot 65535  no body
    public bool TryGet(System.Type type, T component);
    // 0x060005E3  slot 65535  no body
    public bool TryGetSubclassOf(System.Type type, T component);
    // 0x060005E4  slot 65535  no body
    public bool TryGetAllSubclassOf(System.Type type, System.Collections.Generic.List<T> result);
    // 0x060005E5  slot 2  RVA 0x0399650C
    public virtual int GetHashCode();
    // 0x060005E6  slot 65535  RVA 0x039965FC
    internal int GetComponentListHashCode();
    // 0x060005E7  slot 65535  RVA 0x039966F8
    public void .ctor();
    // 0x060005E8  slot 65535  RVA 0x03996778
    public int <>iFixBaseProxy_GetHashCode();
  }
}

namespace UnityEngine.Rendering
{
  // token 0x020000F9
  public sealed class VolumeStack
  {
    // 0x0400031F
    System.Collections.Generic.Dictionary<System.Type, UnityEngine.Rendering.VolumeComponent> components;
    // 0x060005EC  slot 65535  RVA 0x03993E8C
    internal void .ctor();
    // 0x060005ED  slot 65535  RVA 0x03993E94
    internal void Reload(System.Type[] baseTypes);
    // 0x060005EE  slot 65535  no body
    public T GetComponent();
    // 0x060005EF  slot 65535  RVA 0x03994400
    public UnityEngine.Rendering.VolumeComponent GetComponent(System.Type type);
    // 0x060005F0  slot 4  RVA 0x039940B0
    public virtual sealed void Dispose();
  }
}

  // token 0x020000FB
  private sealed class <>c
  {
    // 0x04000322
    <>c <>9;
    // 0x04000323
    System.Predicate<string> <>9__1_0;
    // 0x060005F4  slot 65535  RVA 0x04ECDC38
    private static void .cctor();
    // 0x060005F5  slot 65535  RVA 0x04ECDC98
    public void .ctor();
    // 0x060005F6  slot 65535  RVA 0x04ECDCA0
    internal bool <get_activatedFromCommandLine>b__1_0(string arg);
  }

namespace UnityEngine.Rendering
{
  // token 0x020000FA
  public sealed interface XRGraphicsAutomatedTests
  {
    // 0x04000320
    bool <enabled>k__BackingField;
    // 0x04000321
    bool running;
    // 0x060005F1  slot 65535  RVA 0x03996DA8
    private static bool get_activatedFromCommandLine();
    // 0x060005F2  slot 65535  RVA 0x03996F00
    public static bool get_enabled();
    // 0x060005F3  slot 65535  RVA 0x03996F64
    private static void .cctor();
    // 0x170000E8
    public T activatedFromCommandLine { get; set; }
    // 0x170000E9
    public T enabled { get; set; }
  }
}

namespace UnityEngine.Rendering.LookDev
{
  // token 0x020000FC
  public interface IDataProvider
  {
    // 0x060005F7  slot 0  no body
    public virtual void FirstInitScene(UnityEngine.Rendering.LookDev.StageRuntimeInterface stage);
    // 0x060005F8  slot 1  no body
    public virtual void UpdateSky(UnityEngine.Camera camera, UnityEngine.Rendering.LookDev.Sky sky, UnityEngine.Rendering.LookDev.StageRuntimeInterface stage);
    // 0x060005F9  slot 2  no body
    public virtual System.Collections.Generic.IEnumerable<string> get_supportedDebugModes();
    // 0x060005FA  slot 3  no body
    public virtual void UpdateDebugMode(int debugIndex);
    // 0x060005FB  slot 4  no body
    public virtual void GetShadowMask(UnityEngine.RenderTexture output, UnityEngine.Rendering.LookDev.StageRuntimeInterface stage);
    // 0x060005FC  slot 5  no body
    public virtual void OnBeginRendering(UnityEngine.Rendering.LookDev.StageRuntimeInterface stage);
    // 0x060005FD  slot 6  no body
    public virtual void OnEndRendering(UnityEngine.Rendering.LookDev.StageRuntimeInterface stage);
    // 0x060005FE  slot 7  no body
    public virtual void Cleanup(UnityEngine.Rendering.LookDev.StageRuntimeInterface SRI);
    // 0x170000EA
    public T supportedDebugModes { get; set; }
  }
}

namespace UnityEngine.Rendering.LookDev
{
  // token 0x020000FD
  public sealed struct Sky
  {
    // 0x04000324
    UnityEngine.Cubemap cubemap;
    // 0x04000325
    float longitudeOffset;
    // 0x04000326
    float exposure;
  }
}

namespace UnityEngine.Rendering.LookDev
{
  // token 0x020000FE
  public class StageRuntimeInterface
  {
    // 0x04000327
    System.Func<bool, UnityEngine.GameObject> m_AddGameObject;
    // 0x04000328
    System.Func<UnityEngine.Camera> m_GetCamera;
    // 0x04000329
    System.Func<UnityEngine.Light> m_GetSunLight;
    // 0x0400032A
    object SRPData;
    // 0x060005FF  slot 65535  RVA 0x0398B9A8
    public void .ctor(System.Func<bool, UnityEngine.GameObject> AddGameObject, System.Func<UnityEngine.Camera> GetCamera, System.Func<UnityEngine.Light> GetSunLight);
    // 0x06000600  slot 65535  RVA 0x0398B9E8
    public UnityEngine.GameObject AddGameObject(bool persistent);
    // 0x06000601  slot 65535  RVA 0x0398BA84
    public UnityEngine.Camera get_camera();
    // 0x06000602  slot 65535  RVA 0x0398BB08
    public UnityEngine.Light get_sunLight();
    // 0x170000EB
    public T camera { get; set; }
    // 0x170000EC
    public T sunLight { get; set; }
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x020000FF
  public class DebugUIHandlerBitField : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400032B
    UnityEngine.UI.Text nameLabel;
    // 0x0400032C
    UnityEngine.Rendering.UI.UIFoldout valueToggle;
    // 0x0400032D
    System.Collections.Generic.List<UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle> toggles;
    // 0x0400032E
    BitField m_Field;
    // 0x0400032F
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x06000603  slot 5  RVA 0x04743284
    internal abstract void SetWidget(Widget widget);
    // 0x06000604  slot 65535  RVA 0x047436E8
    private bool GetValue(int index);
    // 0x06000605  slot 65535  RVA 0x047437E8
    private void SetValue(int index, bool value);
    // 0x06000606  slot 6  RVA 0x04743BE0
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000607  slot 7  RVA 0x04743F24
    public virtual void OnDeselection();
    // 0x06000608  slot 9  RVA 0x04743F94
    public virtual void OnIncrement(bool fast);
    // 0x06000609  slot 10  RVA 0x04744000
    public virtual void OnDecrement(bool fast);
    // 0x0600060A  slot 8  RVA 0x0474406C
    public virtual void OnAction();
    // 0x0600060B  slot 12  RVA 0x047440D8
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x0600060C  slot 65535  RVA 0x04744418
    public void .ctor();
    // 0x0600060D  slot 65535  RVA 0x047444B4
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600060E  slot 65535  RVA 0x047444B8
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600060F  slot 65535  RVA 0x04744534
    public void <>iFixBaseProxy_OnDeselection();
    // 0x06000610  slot 65535  RVA 0x0474458C
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x06000611  slot 65535  RVA 0x047445F0
    public void <>iFixBaseProxy_OnDecrement(bool P0);
    // 0x06000612  slot 65535  RVA 0x04744654
    public void <>iFixBaseProxy_OnAction();
    // 0x06000613  slot 65535  RVA 0x047446AC
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000100
  public class DebugUIHandlerButton : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000330
    UnityEngine.UI.Text nameLabel;
    // 0x04000331
    Button m_Field;
    // 0x06000614  slot 5  RVA 0x047446B0
    internal abstract void SetWidget(Widget widget);
    // 0x06000615  slot 6  RVA 0x0474477C
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000616  slot 7  RVA 0x04744810
    public virtual void OnDeselection();
    // 0x06000617  slot 8  RVA 0x04744880
    public virtual void OnAction();
    // 0x06000618  slot 65535  RVA 0x047448F4
    public void .ctor();
    // 0x06000619  slot 65535  RVA 0x047448F8
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600061A  slot 65535  RVA 0x047448FC
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600061B  slot 65535  RVA 0x04744904
    public void <>iFixBaseProxy_OnDeselection();
    // 0x0600061C  slot 65535  RVA 0x04744908
    public void <>iFixBaseProxy_OnAction();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000101
  public class DebugUIPrefabBundle
  {
    // 0x04000332
    string type;
    // 0x04000333
    UnityEngine.RectTransform prefab;
    // 0x0600061D  slot 65535  RVA 0x0474F2C4
    public void .ctor();
  }
}

  // token 0x02000103
  private sealed class <>c
  {
    // 0x0400033C
    <>c <>9;
    // 0x0400033D
    System.Func<Widget, bool> <>9__11_0;
    // 0x0400033E
    System.Action<UnityEngine.Rendering.UI.DebugUIHandlerPanel> <>9__14_0;
    // 0x0600062D  slot 65535  RVA 0x04ECC100
    private static void .cctor();
    // 0x0600062E  slot 65535  RVA 0x04ECC160
    public void .ctor();
    // 0x0600062F  slot 65535  RVA 0x04ECC168
    internal bool <Rebuild>b__11_0(Widget x);
    // 0x06000630  slot 65535  RVA 0x04ECC190
    internal void <ActivatePanel>b__14_0(UnityEngine.Rendering.UI.DebugUIHandlerPanel p);
  }

  // token 0x02000104
  private sealed class <>c__DisplayClass13_0
  {
    // 0x0400033F
    string queryPath;
    // 0x06000631  slot 65535  RVA 0x04ECC1C0
    public void .ctor();
    // 0x06000632  slot 65535  RVA 0x04ECC1C8
    internal bool <GetWidgetFromPath>b__0(UnityEngine.Rendering.UI.DebugUIHandlerWidget w);
  }

namespace UnityEngine.Rendering.UI
{
  // token 0x02000102
  public class DebugUIHandlerCanvas : UnityEngine.MonoBehaviour
  {
    // 0x04000334
    int m_DebugTreeState;
    // 0x04000335
    System.Collections.Generic.Dictionary<System.Type, UnityEngine.Transform> m_PrefabsMap;
    // 0x04000336
    UnityEngine.Transform panelPrefab;
    // 0x04000337
    System.Collections.Generic.List<UnityEngine.Rendering.UI.DebugUIPrefabBundle> prefabs;
    // 0x04000338
    System.Collections.Generic.List<UnityEngine.Rendering.UI.DebugUIHandlerPanel> m_UIPanels;
    // 0x04000339
    int m_SelectedPanel;
    // 0x0400033A
    UnityEngine.Rendering.UI.DebugUIHandlerWidget m_SelectedWidget;
    // 0x0400033B
    string m_CurrentQueryPath;
    // 0x0600061E  slot 65535  RVA 0x0474490C
    private void OnEnable();
    // 0x0600061F  slot 65535  RVA 0x04744A8C
    private void Update();
    // 0x06000620  slot 65535  RVA 0x04744C2C
    internal void ResetAllHierarchy();
    // 0x06000621  slot 65535  RVA 0x0474543C
    private void Rebuild();
    // 0x06000622  slot 65535  RVA 0x04745CD8
    private void Traverse(IContainer container, UnityEngine.Transform parentTransform, UnityEngine.Rendering.UI.DebugUIHandlerWidget parentUIHandler);
    // 0x06000623  slot 65535  RVA 0x047465AC
    private UnityEngine.Rendering.UI.DebugUIHandlerWidget GetWidgetFromPath(string queryPath);
    // 0x06000624  slot 65535  RVA 0x04746224
    private void ActivatePanel(int index, bool tryAndKeepSelection);
    // 0x06000625  slot 65535  RVA 0x047467D8
    internal void ChangeSelection(UnityEngine.Rendering.UI.DebugUIHandlerWidget widget, bool fromNext);
    // 0x06000626  slot 65535  RVA 0x04746AD8
    private void SelectPreviousItem();
    // 0x06000627  slot 65535  RVA 0x047469BC
    private void SelectNextItem();
    // 0x06000628  slot 65535  RVA 0x04746C4C
    private void ChangeSelectionValue(float multiplier);
    // 0x06000629  slot 65535  RVA 0x04746D88
    private void ActivateSelection();
    // 0x0600062A  slot 65535  RVA 0x04744F40
    private void HandleInput();
    // 0x0600062B  slot 65535  RVA 0x04746E50
    public void .ctor();
    // 0x0600062C  slot 65535  RVA 0x04746E58
    private bool <ActivatePanel>b__14_1(UnityEngine.Rendering.UI.DebugUIHandlerWidget w);
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000105
  public class DebugUIHandlerColor : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000340
    UnityEngine.UI.Text nameLabel;
    // 0x04000341
    UnityEngine.Rendering.UI.UIFoldout valueToggle;
    // 0x04000342
    UnityEngine.UI.Image colorImage;
    // 0x04000343
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldR;
    // 0x04000344
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldG;
    // 0x04000345
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldB;
    // 0x04000346
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldA;
    // 0x04000347
    ColorField m_Field;
    // 0x04000348
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x06000633  slot 5  RVA 0x04746E94
    internal abstract void SetWidget(Widget widget);
    // 0x06000634  slot 65535  RVA 0x047474F4
    private void SetValue(float x, bool r, bool g, bool b, bool a);
    // 0x06000635  slot 65535  RVA 0x047472A8
    private void SetupSettings(UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField field);
    // 0x06000636  slot 6  RVA 0x0474766C
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000637  slot 7  RVA 0x0474779C
    public virtual void OnDeselection();
    // 0x06000638  slot 9  RVA 0x0474780C
    public virtual void OnIncrement(bool fast);
    // 0x06000639  slot 10  RVA 0x04747878
    public virtual void OnDecrement(bool fast);
    // 0x0600063A  slot 8  RVA 0x047478E4
    public virtual void OnAction();
    // 0x0600063B  slot 65535  RVA 0x04747400
    internal void UpdateColor();
    // 0x0600063C  slot 12  RVA 0x04747950
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x0600063D  slot 65535  RVA 0x04747A70
    public void .ctor();
    // 0x0600063E  slot 65535  RVA 0x04747A74
    private float <SetWidget>b__9_0();
    // 0x0600063F  slot 65535  RVA 0x04747AC8
    private void <SetWidget>b__9_1(float x);
    // 0x06000640  slot 65535  RVA 0x04747ADC
    private float <SetWidget>b__9_2();
    // 0x06000641  slot 65535  RVA 0x04747B38
    private void <SetWidget>b__9_3(float x);
    // 0x06000642  slot 65535  RVA 0x04747B4C
    private float <SetWidget>b__9_4();
    // 0x06000643  slot 65535  RVA 0x04747BA8
    private void <SetWidget>b__9_5(float x);
    // 0x06000644  slot 65535  RVA 0x04747BBC
    private float <SetWidget>b__9_6();
    // 0x06000645  slot 65535  RVA 0x04747C18
    private void <SetWidget>b__9_7(float x);
    // 0x06000646  slot 65535  RVA 0x04747C2C
    private float <SetupSettings>b__11_0();
    // 0x06000647  slot 65535  RVA 0x04747C48
    private float <SetupSettings>b__11_1();
    // 0x06000648  slot 65535  RVA 0x04747C64
    private float <SetupSettings>b__11_2();
    // 0x06000649  slot 65535  RVA 0x04747C84
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600064A  slot 65535  RVA 0x04747C88
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600064B  slot 65535  RVA 0x04747C90
    public void <>iFixBaseProxy_OnDeselection();
    // 0x0600064C  slot 65535  RVA 0x04747C94
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x0600064D  slot 65535  RVA 0x04747C9C
    public void <>iFixBaseProxy_OnDecrement(bool P0);
    // 0x0600064E  slot 65535  RVA 0x04747CA4
    public void <>iFixBaseProxy_OnAction();
    // 0x0600064F  slot 65535  RVA 0x04747CA8
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

  // token 0x02000107
  private sealed class <>c__DisplayClass3_0
  {
    // 0x0400034A
    UnityEngine.Rendering.UI.DebugUIHandlerWidget widget;
    // 0x06000655  slot 65535  RVA 0x04ECC208
    public void .ctor();
    // 0x06000656  slot 65535  RVA 0x04ECC210
    internal bool <IsDirectChild>b__0(UnityEngine.Rendering.UI.DebugUIHandlerWidget x);
  }

namespace UnityEngine.Rendering.UI
{
  // token 0x02000106
  public class DebugUIHandlerContainer : UnityEngine.MonoBehaviour
  {
    // 0x04000349
    UnityEngine.RectTransform contentHolder;
    // 0x06000650  slot 65535  RVA 0x04744360
    internal UnityEngine.Rendering.UI.DebugUIHandlerWidget GetFirstItem();
    // 0x06000651  slot 65535  RVA 0x04743E64
    internal UnityEngine.Rendering.UI.DebugUIHandlerWidget GetLastItem();
    // 0x06000652  slot 65535  RVA 0x04743D10
    internal bool IsDirectChild(UnityEngine.Rendering.UI.DebugUIHandlerWidget widget);
    // 0x06000653  slot 65535  RVA 0x04747CAC
    private System.Collections.Generic.List<UnityEngine.Rendering.UI.DebugUIHandlerWidget> GetActiveChildren();
    // 0x06000654  slot 65535  RVA 0x04748090
    public void .ctor();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000108
  public class DebugUIHandlerEnumField : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400034B
    UnityEngine.UI.Text nameLabel;
    // 0x0400034C
    UnityEngine.UI.Text valueLabel;
    // 0x0400034D
    EnumField m_Field;
    // 0x06000657  slot 5  RVA 0x04748098
    internal abstract void SetWidget(Widget widget);
    // 0x06000658  slot 6  RVA 0x04748178
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000659  slot 7  RVA 0x0474822C
    public virtual void OnDeselection();
    // 0x0600065A  slot 8  RVA 0x047482BC
    public virtual void OnAction();
    // 0x0600065B  slot 9  RVA 0x04748320
    public virtual void OnIncrement(bool fast);
    // 0x0600065C  slot 10  RVA 0x047484D8
    public virtual void OnDecrement(bool fast);
    // 0x0600065D  slot 13  RVA 0x047486B4
    protected virtual void UpdateValueLabel();
    // 0x0600065E  slot 65535  RVA 0x047487C8
    public void .ctor();
    // 0x0600065F  slot 65535  RVA 0x047487CC
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x06000660  slot 65535  RVA 0x047487D0
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x06000661  slot 65535  RVA 0x047487D8
    public void <>iFixBaseProxy_OnDeselection();
    // 0x06000662  slot 65535  RVA 0x047487DC
    public void <>iFixBaseProxy_OnAction();
    // 0x06000663  slot 65535  RVA 0x047487E0
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x06000664  slot 65535  RVA 0x047487E8
    public void <>iFixBaseProxy_OnDecrement(bool P0);
  }
}

  // token 0x0200010A
  private sealed class <RefreshAfterSanitization>d__4
  {
    // 0x04000350
    int <>1__state;
    // 0x04000351
    object <>2__current;
    // 0x04000352
    UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory <>4__this;
    // 0x0600066B  slot 65535  RVA 0x04ECC288
    public void .ctor(int <>1__state);
    // 0x0600066C  slot 5  RVA 0x04ECC2B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600066D  slot 6  RVA 0x04ECC2B8
    private virtual sealed bool MoveNext();
    // 0x0600066E  slot 4  RVA 0x04ECC3C0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600066F  slot 8  RVA 0x04ECC3C8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000670  slot 7  RVA 0x04ECC408
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000ED
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000EE
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.Rendering.UI
{
  // token 0x02000109
  public class DebugUIHandlerEnumHistory : UnityEngine.Rendering.UI.DebugUIHandlerEnumField
  {
    // 0x0400034E
    UnityEngine.UI.Text[] historyValues;
    // 0x0400034F
    float xDecal;
    // 0x06000665  slot 5  RVA 0x047487F0
    internal abstract void SetWidget(Widget widget);
    // 0x06000666  slot 13  RVA 0x04748AC8
    protected virtual void UpdateValueLabel();
    // 0x06000667  slot 65535  RVA 0x04748D44
    private System.Collections.IEnumerator RefreshAfterSanitization();
    // 0x06000668  slot 65535  RVA 0x04748DE4
    public void .ctor();
    // 0x06000669  slot 65535  RVA 0x04748DE8
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600066A  slot 65535  RVA 0x04748DEC
    public void <>iFixBaseProxy_UpdateValueLabel();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200010B
  public class DebugUIHandlerFloatField : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000353
    UnityEngine.UI.Text nameLabel;
    // 0x04000354
    UnityEngine.UI.Text valueLabel;
    // 0x04000355
    FloatField m_Field;
    // 0x06000671  slot 5  RVA 0x04748DF0
    internal abstract void SetWidget(Widget widget);
    // 0x06000672  slot 6  RVA 0x04748FC8
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000673  slot 7  RVA 0x0474907C
    public virtual void OnDeselection();
    // 0x06000674  slot 9  RVA 0x0474910C
    public virtual void OnIncrement(bool fast);
    // 0x06000675  slot 10  RVA 0x04749270
    public virtual void OnDecrement(bool fast);
    // 0x06000676  slot 65535  RVA 0x04749174
    private void ChangeValue(bool fast, float multiplier);
    // 0x06000677  slot 65535  RVA 0x04748EC4
    private void UpdateValueLabel();
    // 0x06000678  slot 65535  RVA 0x047492D8
    public void .ctor();
    // 0x06000679  slot 65535  RVA 0x047492DC
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600067A  slot 65535  RVA 0x047492E0
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600067B  slot 65535  RVA 0x047492E8
    public void <>iFixBaseProxy_OnDeselection();
    // 0x0600067C  slot 65535  RVA 0x047492EC
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x0600067D  slot 65535  RVA 0x047492F4
    public void <>iFixBaseProxy_OnDecrement(bool P0);
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200010C
  public class DebugUIHandlerFoldout : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000356
    UnityEngine.UI.Text nameLabel;
    // 0x04000357
    UnityEngine.Rendering.UI.UIFoldout valueToggle;
    // 0x04000358
    Foldout m_Field;
    // 0x04000359
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x0400035A
    float xDecal;
    // 0x0400035B
    float xDecalInit;
    // 0x0600067E  slot 5  RVA 0x047492FC
    internal abstract void SetWidget(Widget widget);
    // 0x0600067F  slot 6  RVA 0x04749750
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000680  slot 7  RVA 0x04749880
    public virtual void OnDeselection();
    // 0x06000681  slot 9  RVA 0x047498F0
    public virtual void OnIncrement(bool fast);
    // 0x06000682  slot 10  RVA 0x04749964
    public virtual void OnDecrement(bool fast);
    // 0x06000683  slot 8  RVA 0x047499D8
    public virtual void OnAction();
    // 0x06000684  slot 65535  RVA 0x047496D8
    private void UpdateValue();
    // 0x06000685  slot 12  RVA 0x04749A5C
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x06000686  slot 65535  RVA 0x04749B80
    public void .ctor();
    // 0x06000687  slot 65535  RVA 0x04749B84
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x06000688  slot 65535  RVA 0x04749B88
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x06000689  slot 65535  RVA 0x04749B90
    public void <>iFixBaseProxy_OnDeselection();
    // 0x0600068A  slot 65535  RVA 0x04749B94
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x0600068B  slot 65535  RVA 0x04749B9C
    public void <>iFixBaseProxy_OnDecrement(bool P0);
    // 0x0600068C  slot 65535  RVA 0x04749BA4
    public void <>iFixBaseProxy_OnAction();
    // 0x0600068D  slot 65535  RVA 0x04749BA8
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200010D
  public class DebugUIHandlerGroup : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400035C
    UnityEngine.UI.Text nameLabel;
    // 0x0400035D
    UnityEngine.Transform header;
    // 0x0400035E
    Container m_Field;
    // 0x0400035F
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x0600068E  slot 5  RVA 0x04749BAC
    internal abstract void SetWidget(Widget widget);
    // 0x0600068F  slot 6  RVA 0x04749CE0
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000690  slot 12  RVA 0x04749DE4
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x06000691  slot 65535  RVA 0x04749EF4
    public void .ctor();
    // 0x06000692  slot 65535  RVA 0x04749EF8
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x06000693  slot 65535  RVA 0x04749EFC
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x06000694  slot 65535  RVA 0x04749F04
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200010E
  public class DebugUIHandlerHBox : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000360
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x06000695  slot 5  RVA 0x04749F08
    internal abstract void SetWidget(Widget widget);
    // 0x06000696  slot 6  RVA 0x04749FB4
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000697  slot 12  RVA 0x0474A0B8
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x06000698  slot 65535  RVA 0x0474A1C8
    public void .ctor();
    // 0x06000699  slot 65535  RVA 0x0474A1CC
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600069A  slot 65535  RVA 0x0474A1D0
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600069B  slot 65535  RVA 0x0474A1D8
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200010F
  public class DebugUIHandlerIndirectFloatField : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000361
    UnityEngine.UI.Text nameLabel;
    // 0x04000362
    UnityEngine.UI.Text valueLabel;
    // 0x04000363
    System.Func<float> getter;
    // 0x04000364
    System.Action<float> setter;
    // 0x04000365
    System.Func<float> incStepGetter;
    // 0x04000366
    System.Func<float> incStepMultGetter;
    // 0x04000367
    System.Func<float> decimalsGetter;
    // 0x0600069C  slot 65535  RVA 0x04747614
    public void Init();
    // 0x0600069D  slot 6  RVA 0x0474A330
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x0600069E  slot 7  RVA 0x0474A3E4
    public virtual void OnDeselection();
    // 0x0600069F  slot 9  RVA 0x0474A474
    public virtual void OnIncrement(bool fast);
    // 0x060006A0  slot 10  RVA 0x0474A604
    public virtual void OnDecrement(bool fast);
    // 0x060006A1  slot 65535  RVA 0x0474A4DC
    private void ChangeValue(bool fast, float multiplier);
    // 0x060006A2  slot 65535  RVA 0x0474A1DC
    private void UpdateValueLabel();
    // 0x060006A3  slot 65535  RVA 0x0474A66C
    public void .ctor();
    // 0x060006A4  slot 65535  RVA 0x0474A670
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x060006A5  slot 65535  RVA 0x0474A678
    public void <>iFixBaseProxy_OnDeselection();
    // 0x060006A6  slot 65535  RVA 0x0474A67C
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x060006A7  slot 65535  RVA 0x0474A684
    public void <>iFixBaseProxy_OnDecrement(bool P0);
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000110
  public class DebugUIHandlerIndirectToggle : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000368
    UnityEngine.UI.Text nameLabel;
    // 0x04000369
    UnityEngine.UI.Toggle valueToggle;
    // 0x0400036A
    UnityEngine.UI.Image checkmarkImage;
    // 0x0400036B
    System.Func<int, bool> getter;
    // 0x0400036C
    System.Action<int, bool> setter;
    // 0x0400036D
    int index;
    // 0x060006A8  slot 65535  RVA 0x04743690
    public void Init();
    // 0x060006A9  slot 6  RVA 0x0474A68C
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x060006AA  slot 7  RVA 0x0474A740
    public virtual void OnDeselection();
    // 0x060006AB  slot 8  RVA 0x0474A7D0
    public virtual void OnAction();
    // 0x060006AC  slot 65535  RVA 0x04743AEC
    internal void UpdateValueLabel();
    // 0x060006AD  slot 65535  RVA 0x0474A898
    public void .ctor();
    // 0x060006AE  slot 65535  RVA 0x0474A89C
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x060006AF  slot 65535  RVA 0x0474A8A4
    public void <>iFixBaseProxy_OnDeselection();
    // 0x060006B0  slot 65535  RVA 0x0474A8A8
    public void <>iFixBaseProxy_OnAction();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000111
  public class DebugUIHandlerIntField : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400036E
    UnityEngine.UI.Text nameLabel;
    // 0x0400036F
    UnityEngine.UI.Text valueLabel;
    // 0x04000370
    IntField m_Field;
    // 0x060006B1  slot 5  RVA 0x0474A8AC
    internal abstract void SetWidget(Widget widget);
    // 0x060006B2  slot 6  RVA 0x0474AAA0
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x060006B3  slot 7  RVA 0x0474AB54
    public virtual void OnDeselection();
    // 0x060006B4  slot 9  RVA 0x0474ABE4
    public virtual void OnIncrement(bool fast);
    // 0x060006B5  slot 10  RVA 0x0474AD3C
    public virtual void OnDecrement(bool fast);
    // 0x060006B6  slot 65535  RVA 0x0474AC4C
    private void ChangeValue(bool fast, int multiplier);
    // 0x060006B7  slot 65535  RVA 0x0474A980
    private void UpdateValueLabel();
    // 0x060006B8  slot 65535  RVA 0x0474ADA4
    public void .ctor();
    // 0x060006B9  slot 65535  RVA 0x0474ADA8
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x060006BA  slot 65535  RVA 0x0474ADAC
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x060006BB  slot 65535  RVA 0x0474ADB4
    public void <>iFixBaseProxy_OnDeselection();
    // 0x060006BC  slot 65535  RVA 0x0474ADB8
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x060006BD  slot 65535  RVA 0x0474ADC0
    public void <>iFixBaseProxy_OnDecrement(bool P0);
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000112
  public class DebugUIHandlerPanel : UnityEngine.MonoBehaviour
  {
    // 0x04000371
    UnityEngine.UI.Text nameLabel;
    // 0x04000372
    UnityEngine.UI.ScrollRect scrollRect;
    // 0x04000373
    UnityEngine.RectTransform viewport;
    // 0x04000374
    UnityEngine.RectTransform m_ScrollTransform;
    // 0x04000375
    UnityEngine.RectTransform m_ContentTransform;
    // 0x04000376
    UnityEngine.RectTransform m_MaskTransform;
    // 0x04000377
    Panel m_Panel;
    // 0x060006BE  slot 65535  RVA 0x0474ADC8
    private void OnEnable();
    // 0x060006BF  slot 65535  RVA 0x04745BFC
    internal void SetPanel(Panel panel);
    // 0x060006C0  slot 65535  RVA 0x0474AEB8
    internal Panel GetPanel();
    // 0x060006C1  slot 65535  RVA 0x0474526C
    internal void ScrollTo(UnityEngine.Rendering.UI.DebugUIHandlerWidget target);
    // 0x060006C2  slot 65535  RVA 0x0474AF10
    private float GetYPosInScroll(UnityEngine.RectTransform target);
    // 0x060006C3  slot 65535  RVA 0x0474674C
    internal UnityEngine.Rendering.UI.DebugUIHandlerWidget GetFirstItem();
    // 0x060006C4  slot 65535  RVA 0x0474B068
    public void .ctor();
  }
}

  // token 0x02000114
  private sealed class <>c__DisplayClass3_0
  {
    // 0x0400037B
    Value widget;
    // 0x060006C8  slot 65535  RVA 0x04ECC410
    public void .ctor();
    // 0x060006C9  slot 65535  RVA 0x04ECC418
    internal bool <Toggle>b__0(UnityEngine.Rendering.UI.DebugUIHandlerValue x);
  }

namespace UnityEngine.Rendering.UI
{
  // token 0x02000113
  internal class DebugUIHandlerPersistentCanvas : UnityEngine.MonoBehaviour
  {
    // 0x04000378
    UnityEngine.RectTransform panel;
    // 0x04000379
    UnityEngine.RectTransform valuePrefab;
    // 0x0400037A
    System.Collections.Generic.List<UnityEngine.Rendering.UI.DebugUIHandlerValue> m_Items;
    // 0x060006C5  slot 65535  RVA 0x0474B070
    internal void Toggle(Value widget);
    // 0x060006C6  slot 65535  RVA 0x0474B33C
    internal void Clear();
    // 0x060006C7  slot 65535  RVA 0x0474B4EC
    public void .ctor();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000115
  public class DebugUIHandlerRow : UnityEngine.Rendering.UI.DebugUIHandlerFoldout
  {
    // 0x0400037C
    float m_Timer;
    // 0x060006CA  slot 4  RVA 0x0474B564
    protected virtual void OnEnable();
    // 0x060006CB  slot 65535  RVA 0x0474B5BC
    protected void Update();
    // 0x060006CC  slot 65535  RVA 0x0474B96C
    public void .ctor();
    // 0x060006CD  slot 65535  RVA 0x0474B970
    public void <>iFixBaseProxy_OnEnable();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000116
  public class DebugUIHandlerToggle : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400037D
    UnityEngine.UI.Text nameLabel;
    // 0x0400037E
    UnityEngine.UI.Toggle valueToggle;
    // 0x0400037F
    UnityEngine.UI.Image checkmarkImage;
    // 0x04000380
    BoolField m_Field;
    // 0x060006CE  slot 5  RVA 0x0474B9C8
    internal abstract void SetWidget(Widget widget);
    // 0x060006CF  slot 6  RVA 0x0474BAA8
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x060006D0  slot 7  RVA 0x0474BB5C
    public virtual void OnDeselection();
    // 0x060006D1  slot 8  RVA 0x0474BBEC
    public virtual void OnAction();
    // 0x060006D2  slot 13  RVA 0x0474BCB8
    protected internal virtual void UpdateValueLabel();
    // 0x060006D3  slot 65535  RVA 0x0474BDA8
    public void .ctor();
    // 0x060006D4  slot 65535  RVA 0x0474BDAC
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x060006D5  slot 65535  RVA 0x0474BDB0
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x060006D6  slot 65535  RVA 0x0474BDB8
    public void <>iFixBaseProxy_OnDeselection();
    // 0x060006D7  slot 65535  RVA 0x0474BDBC
    public void <>iFixBaseProxy_OnAction();
  }
}

  // token 0x02000118
  private sealed class <RefreshAfterSanitization>d__4
  {
    // 0x04000383
    int <>1__state;
    // 0x04000384
    object <>2__current;
    // 0x04000385
    UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory <>4__this;
    // 0x060006DE  slot 65535  RVA 0x04ECC454
    public void .ctor(int <>1__state);
    // 0x060006DF  slot 5  RVA 0x04ECC480
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060006E0  slot 6  RVA 0x04ECC484
    private virtual sealed bool MoveNext();
    // 0x060006E1  slot 4  RVA 0x04ECC53C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060006E2  slot 8  RVA 0x04ECC544
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060006E3  slot 7  RVA 0x04ECC584
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000EF
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000F0
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.Rendering.UI
{
  // token 0x02000117
  public class DebugUIHandlerToggleHistory : UnityEngine.Rendering.UI.DebugUIHandlerToggle
  {
    // 0x04000381
    UnityEngine.UI.Toggle[] historyToggles;
    // 0x04000382
    float xDecal;
    // 0x060006D8  slot 5  RVA 0x0474BDC0
    internal abstract void SetWidget(Widget widget);
    // 0x060006D9  slot 13  RVA 0x0474C1D8
    protected internal virtual void UpdateValueLabel();
    // 0x060006DA  slot 65535  RVA 0x0474C3B8
    private System.Collections.IEnumerator RefreshAfterSanitization();
    // 0x060006DB  slot 65535  RVA 0x0474C458
    public void .ctor();
    // 0x060006DC  slot 65535  RVA 0x0474C45C
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x060006DD  slot 65535  RVA 0x0474C460
    public void <>iFixBaseProxy_UpdateValueLabel();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000119
  public class DebugUIHandlerUIntField : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000386
    UnityEngine.UI.Text nameLabel;
    // 0x04000387
    UnityEngine.UI.Text valueLabel;
    // 0x04000388
    UIntField m_Field;
    // 0x060006E4  slot 5  RVA 0x0474C464
    internal abstract void SetWidget(Widget widget);
    // 0x060006E5  slot 6  RVA 0x0474C658
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x060006E6  slot 7  RVA 0x0474C70C
    public virtual void OnDeselection();
    // 0x060006E7  slot 9  RVA 0x0474C79C
    public virtual void OnIncrement(bool fast);
    // 0x060006E8  slot 10  RVA 0x0474C90C
    public virtual void OnDecrement(bool fast);
    // 0x060006E9  slot 65535  RVA 0x0474C804
    private void ChangeValue(bool fast, int multiplier);
    // 0x060006EA  slot 65535  RVA 0x0474C538
    private void UpdateValueLabel();
    // 0x060006EB  slot 65535  RVA 0x0474C974
    public void .ctor();
    // 0x060006EC  slot 65535  RVA 0x0474C978
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x060006ED  slot 65535  RVA 0x0474C97C
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x060006EE  slot 65535  RVA 0x0474C984
    public void <>iFixBaseProxy_OnDeselection();
    // 0x060006EF  slot 65535  RVA 0x0474C988
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x060006F0  slot 65535  RVA 0x0474C990
    public void <>iFixBaseProxy_OnDecrement(bool P0);
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200011A
  public class DebugUIHandlerVBox : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000389
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x060006F1  slot 5  RVA 0x0474C998
    internal abstract void SetWidget(Widget widget);
    // 0x060006F2  slot 6  RVA 0x0474CA44
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x060006F3  slot 12  RVA 0x0474CB48
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x060006F4  slot 65535  RVA 0x0474CC58
    public void .ctor();
    // 0x060006F5  slot 65535  RVA 0x0474CC5C
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x060006F6  slot 65535  RVA 0x0474CC60
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x060006F7  slot 65535  RVA 0x0474CC68
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200011B
  public class DebugUIHandlerValue : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400038A
    UnityEngine.UI.Text nameLabel;
    // 0x0400038B
    UnityEngine.UI.Text valueLabel;
    // 0x0400038C
    Value m_Field;
    // 0x0400038D
    float m_Timer;
    // 0x060006F8  slot 4  RVA 0x0474CC6C
    protected virtual void OnEnable();
    // 0x060006F9  slot 5  RVA 0x0474CCC4
    internal abstract void SetWidget(Widget widget);
    // 0x060006FA  slot 6  RVA 0x0474CD90
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x060006FB  slot 7  RVA 0x0474CE44
    public virtual void OnDeselection();
    // 0x060006FC  slot 65535  RVA 0x0474CED4
    private void Update();
    // 0x060006FD  slot 65535  RVA 0x0474CFAC
    public void .ctor();
    // 0x060006FE  slot 65535  RVA 0x0474CFB0
    public void <>iFixBaseProxy_OnEnable();
    // 0x060006FF  slot 65535  RVA 0x0474CFB4
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x06000700  slot 65535  RVA 0x0474CFB8
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x06000701  slot 65535  RVA 0x0474CFC0
    public void <>iFixBaseProxy_OnDeselection();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200011C
  public class DebugUIHandlerVector2 : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400038E
    UnityEngine.UI.Text nameLabel;
    // 0x0400038F
    UnityEngine.Rendering.UI.UIFoldout valueToggle;
    // 0x04000390
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldX;
    // 0x04000391
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldY;
    // 0x04000392
    Vector2Field m_Field;
    // 0x04000393
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x06000702  slot 5  RVA 0x0474CFC4
    internal abstract void SetWidget(Widget widget);
    // 0x06000703  slot 65535  RVA 0x0474D39C
    private void SetValue(float v, bool x, bool y);
    // 0x06000704  slot 65535  RVA 0x0474D244
    private void SetupSettings(UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField field);
    // 0x06000705  slot 6  RVA 0x0474D488
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000706  slot 7  RVA 0x0474D5B8
    public virtual void OnDeselection();
    // 0x06000707  slot 9  RVA 0x0474D628
    public virtual void OnIncrement(bool fast);
    // 0x06000708  slot 10  RVA 0x0474D694
    public virtual void OnDecrement(bool fast);
    // 0x06000709  slot 8  RVA 0x0474D700
    public virtual void OnAction();
    // 0x0600070A  slot 12  RVA 0x0474D76C
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x0600070B  slot 65535  RVA 0x0474D88C
    public void .ctor();
    // 0x0600070C  slot 65535  RVA 0x0474D890
    private float <SetWidget>b__6_0();
    // 0x0600070D  slot 65535  RVA 0x0474D8E4
    private void <SetWidget>b__6_1(float x);
    // 0x0600070E  slot 65535  RVA 0x0474D8F0
    private float <SetWidget>b__6_2();
    // 0x0600070F  slot 65535  RVA 0x0474D94C
    private void <SetWidget>b__6_3(float x);
    // 0x06000710  slot 65535  RVA 0x0474D958
    private float <SetupSettings>b__8_0();
    // 0x06000711  slot 65535  RVA 0x0474D974
    private float <SetupSettings>b__8_1();
    // 0x06000712  slot 65535  RVA 0x0474D990
    private float <SetupSettings>b__8_2();
    // 0x06000713  slot 65535  RVA 0x0474D9B0
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x06000714  slot 65535  RVA 0x0474D9B4
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x06000715  slot 65535  RVA 0x0474D9BC
    public void <>iFixBaseProxy_OnDeselection();
    // 0x06000716  slot 65535  RVA 0x0474D9C0
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x06000717  slot 65535  RVA 0x0474D9C8
    public void <>iFixBaseProxy_OnDecrement(bool P0);
    // 0x06000718  slot 65535  RVA 0x0474D9D0
    public void <>iFixBaseProxy_OnAction();
    // 0x06000719  slot 65535  RVA 0x0474D9D4
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200011D
  public class DebugUIHandlerVector3 : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x04000394
    UnityEngine.UI.Text nameLabel;
    // 0x04000395
    UnityEngine.Rendering.UI.UIFoldout valueToggle;
    // 0x04000396
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldX;
    // 0x04000397
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldY;
    // 0x04000398
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldZ;
    // 0x04000399
    Vector3Field m_Field;
    // 0x0400039A
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x0600071A  slot 5  RVA 0x0474D9D8
    internal abstract void SetWidget(Widget widget);
    // 0x0600071B  slot 65535  RVA 0x0474DE54
    private void SetValue(float v, bool x, bool y, bool z);
    // 0x0600071C  slot 65535  RVA 0x0474DCFC
    private void SetupSettings(UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField field);
    // 0x0600071D  slot 6  RVA 0x0474DF5C
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x0600071E  slot 7  RVA 0x0474E08C
    public virtual void OnDeselection();
    // 0x0600071F  slot 9  RVA 0x0474E0FC
    public virtual void OnIncrement(bool fast);
    // 0x06000720  slot 10  RVA 0x0474E168
    public virtual void OnDecrement(bool fast);
    // 0x06000721  slot 8  RVA 0x0474E1D4
    public virtual void OnAction();
    // 0x06000722  slot 12  RVA 0x0474E240
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x06000723  slot 65535  RVA 0x0474E360
    public void .ctor();
    // 0x06000724  slot 65535  RVA 0x0474E364
    private float <SetWidget>b__7_0();
    // 0x06000725  slot 65535  RVA 0x0474E3B8
    private void <SetWidget>b__7_1(float v);
    // 0x06000726  slot 65535  RVA 0x0474E3C8
    private float <SetWidget>b__7_2();
    // 0x06000727  slot 65535  RVA 0x0474E424
    private void <SetWidget>b__7_3(float v);
    // 0x06000728  slot 65535  RVA 0x0474E434
    private float <SetWidget>b__7_4();
    // 0x06000729  slot 65535  RVA 0x0474E490
    private void <SetWidget>b__7_5(float v);
    // 0x0600072A  slot 65535  RVA 0x0474E4A0
    private float <SetupSettings>b__9_0();
    // 0x0600072B  slot 65535  RVA 0x0474E4BC
    private float <SetupSettings>b__9_1();
    // 0x0600072C  slot 65535  RVA 0x0474E4D8
    private float <SetupSettings>b__9_2();
    // 0x0600072D  slot 65535  RVA 0x0474E4F8
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600072E  slot 65535  RVA 0x0474E4FC
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600072F  slot 65535  RVA 0x0474E504
    public void <>iFixBaseProxy_OnDeselection();
    // 0x06000730  slot 65535  RVA 0x0474E508
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x06000731  slot 65535  RVA 0x0474E510
    public void <>iFixBaseProxy_OnDecrement(bool P0);
    // 0x06000732  slot 65535  RVA 0x0474E518
    public void <>iFixBaseProxy_OnAction();
    // 0x06000733  slot 65535  RVA 0x0474E51C
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200011E
  public class DebugUIHandlerVector4 : UnityEngine.Rendering.UI.DebugUIHandlerWidget
  {
    // 0x0400039B
    UnityEngine.UI.Text nameLabel;
    // 0x0400039C
    UnityEngine.Rendering.UI.UIFoldout valueToggle;
    // 0x0400039D
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldX;
    // 0x0400039E
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldY;
    // 0x0400039F
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldZ;
    // 0x040003A0
    UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField fieldW;
    // 0x040003A1
    Vector4Field m_Field;
    // 0x040003A2
    UnityEngine.Rendering.UI.DebugUIHandlerContainer m_Container;
    // 0x06000734  slot 5  RVA 0x0474E520
    internal abstract void SetWidget(Widget widget);
    // 0x06000735  slot 65535  RVA 0x0474EA40
    private void SetValue(float v, bool x, bool y, bool z, bool w);
    // 0x06000736  slot 65535  RVA 0x0474E8E8
    private void SetupSettings(UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField field);
    // 0x06000737  slot 6  RVA 0x0474EB58
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x06000738  slot 7  RVA 0x0474EC88
    public virtual void OnDeselection();
    // 0x06000739  slot 9  RVA 0x0474ECF8
    public virtual void OnIncrement(bool fast);
    // 0x0600073A  slot 10  RVA 0x0474ED64
    public virtual void OnDecrement(bool fast);
    // 0x0600073B  slot 8  RVA 0x0474EDD0
    public virtual void OnAction();
    // 0x0600073C  slot 12  RVA 0x0474EE3C
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x0600073D  slot 65535  RVA 0x0474EF5C
    public void .ctor();
    // 0x0600073E  slot 65535  RVA 0x0474EF60
    private float <SetWidget>b__8_0();
    // 0x0600073F  slot 65535  RVA 0x0474EFB4
    private void <SetWidget>b__8_1(float x);
    // 0x06000740  slot 65535  RVA 0x0474EFC8
    private float <SetWidget>b__8_2();
    // 0x06000741  slot 65535  RVA 0x0474F024
    private void <SetWidget>b__8_3(float x);
    // 0x06000742  slot 65535  RVA 0x0474F038
    private float <SetWidget>b__8_4();
    // 0x06000743  slot 65535  RVA 0x0474F094
    private void <SetWidget>b__8_5(float x);
    // 0x06000744  slot 65535  RVA 0x0474F0A8
    private float <SetWidget>b__8_6();
    // 0x06000745  slot 65535  RVA 0x0474F104
    private void <SetWidget>b__8_7(float x);
    // 0x06000746  slot 65535  RVA 0x0474F118
    private float <SetupSettings>b__10_0();
    // 0x06000747  slot 65535  RVA 0x0474F134
    private float <SetupSettings>b__10_1();
    // 0x06000748  slot 65535  RVA 0x0474F150
    private float <SetupSettings>b__10_2();
    // 0x06000749  slot 65535  RVA 0x0474F170
    public void <>iFixBaseProxy_SetWidget(Widget P0);
    // 0x0600074A  slot 65535  RVA 0x0474F174
    public bool <>iFixBaseProxy_OnSelection(bool P0, UnityEngine.Rendering.UI.DebugUIHandlerWidget P1);
    // 0x0600074B  slot 65535  RVA 0x0474F17C
    public void <>iFixBaseProxy_OnDeselection();
    // 0x0600074C  slot 65535  RVA 0x0474F180
    public void <>iFixBaseProxy_OnIncrement(bool P0);
    // 0x0600074D  slot 65535  RVA 0x0474F188
    public void <>iFixBaseProxy_OnDecrement(bool P0);
    // 0x0600074E  slot 65535  RVA 0x0474F190
    public void <>iFixBaseProxy_OnAction();
    // 0x0600074F  slot 65535  RVA 0x0474F194
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget <>iFixBaseProxy_Next();
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x0200011F
  public class DebugUIHandlerWidget : UnityEngine.MonoBehaviour
  {
    // 0x040003A3
    UnityEngine.Color colorDefault;
    // 0x040003A4
    UnityEngine.Color colorSelected;
    // 0x040003A5
    UnityEngine.Rendering.UI.DebugUIHandlerWidget <parentUIHandler>k__BackingField;
    // 0x040003A6
    UnityEngine.Rendering.UI.DebugUIHandlerWidget <previousUIHandler>k__BackingField;
    // 0x040003A7
    UnityEngine.Rendering.UI.DebugUIHandlerWidget <nextUIHandler>k__BackingField;
    // 0x040003A8
    Widget m_Widget;
    // 0x06000750  slot 65535  RVA 0x0474F198
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget get_parentUIHandler();
    // 0x06000751  slot 65535  RVA 0x0474F1A0
    public void set_parentUIHandler(UnityEngine.Rendering.UI.DebugUIHandlerWidget value);
    // 0x06000752  slot 65535  RVA 0x0474F1A8
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget get_previousUIHandler();
    // 0x06000753  slot 65535  RVA 0x0474F1B0
    public void set_previousUIHandler(UnityEngine.Rendering.UI.DebugUIHandlerWidget value);
    // 0x06000754  slot 65535  RVA 0x0474F1B8
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget get_nextUIHandler();
    // 0x06000755  slot 65535  RVA 0x0474F1C0
    public void set_nextUIHandler(UnityEngine.Rendering.UI.DebugUIHandlerWidget value);
    // 0x06000756  slot 4  RVA 0x0474B974
    protected virtual void OnEnable();
    // 0x06000757  slot 5  RVA 0x04743630
    internal abstract void SetWidget(Widget widget);
    // 0x06000758  slot 65535  RVA 0x04746BF4
    internal Widget GetWidget();
    // 0x06000759  slot 65535  no body
    protected T CastWidget();
    // 0x0600075A  slot 6  RVA 0x047444C0
    public virtual bool OnSelection(bool fromNext, UnityEngine.Rendering.UI.DebugUIHandlerWidget previous);
    // 0x0600075B  slot 7  RVA 0x04744538
    public virtual void OnDeselection();
    // 0x0600075C  slot 8  RVA 0x04744658
    public virtual void OnAction();
    // 0x0600075D  slot 9  RVA 0x04744594
    public virtual void OnIncrement(bool fast);
    // 0x0600075E  slot 10  RVA 0x047445F8
    public virtual void OnDecrement(bool fast);
    // 0x0600075F  slot 11  RVA 0x0474F1C8
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Previous();
    // 0x06000760  slot 12  RVA 0x047441F8
    public virtual UnityEngine.Rendering.UI.DebugUIHandlerWidget Next();
    // 0x06000761  slot 65535  RVA 0x0474441C
    public void .ctor();
    // 0x170000F1
    public T parentUIHandler { get; set; }
    // 0x170000F2
    public T previousUIHandler { get; set; }
    // 0x170000F3
    public T nextUIHandler { get; set; }
  }
}

namespace UnityEngine.Rendering.UI
{
  // token 0x02000120
  public class UIFoldout : UnityEngine.UI.Toggle
  {
    // 0x040003A9
    UnityEngine.GameObject content;
    // 0x040003AA
    UnityEngine.GameObject arrowOpened;
    // 0x040003AB
    UnityEngine.GameObject arrowClosed;
    // 0x06000762  slot 6  RVA 0x03990C60
    protected virtual void Start();
    // 0x06000763  slot 65535  RVA 0x03990DC4
    private void OnValidate();
    // 0x06000764  slot 65535  RVA 0x03990D64
    public void SetState(bool state);
    // 0x06000765  slot 65535  RVA 0x03990E1C
    public void SetState(bool state, bool rebuildLayout);
    // 0x06000766  slot 65535  RVA 0x03991068
    public void .ctor();
    // 0x06000767  slot 65535  RVA 0x03991070
    public void <>iFixBaseProxy_Start();
  }
}

  // token 0x02000122
  private sealed struct __StaticArrayInitTypeSize=144
  {
  }

  // token 0x02000121
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x040003AC
    __StaticArrayInitTypeSize=144 BDFF4BF48DBC7214A392CF884F7F2A6073CCDB77CA3EB11BEBB93DA8ED8B2158;
  }

namespace IFix
{
  // token 0x02000123
  public class ILFixDynamicMethodWrapper
  {
    // 0x040003AD
    IFix.Core.VirtualMachine virtualMachine;
    // 0x040003AE
    int methodId;
    // 0x040003AF
    object anonObj;
    // 0x040003B0
    IFix.ILFixDynamicMethodWrapper[] wrapperArray;
    // 0x06000768  slot 65535  RVA 0x033D6E04
    public void .ctor(IFix.Core.VirtualMachine virtualMachine, int methodId, object anonObj);
    // 0x06000769  slot 65535  RVA 0x033D6E48
    public void __Gen_Wrap_0(object P0);
    // 0x0600076A  slot 65535  RVA 0x033D6EF0
    public bool __Gen_Wrap_1(UnityEngine.Experimental.Rendering.RendererListDesc P0);
    // 0x0600076B  slot 65535  RVA 0x033D704C
    public UnityEngine.Experimental.Rendering.RendererList __Gen_Wrap_2(UnityEngine.Experimental.Rendering.RendererListDesc P0);
    // 0x0600076C  slot 65535  RVA 0x033D7190
    public bool __Gen_Wrap_3();
    // 0x0600076D  slot 65535  RVA 0x033D7234
    public void __Gen_Wrap_4(bool P0);
    // 0x0600076E  slot 65535  RVA 0x033D72DC
    public void __Gen_Wrap_5();
    // 0x0600076F  slot 65535  RVA 0x033D736C
    public UnityEngine.Rendering.DebugManager __Gen_Wrap_6();
    // 0x06000770  slot 65535  RVA 0x033D7434
    public void __Gen_Wrap_7(object P0, object P1);
    // 0x06000771  slot 65535  RVA 0x033D74F8
    public Panel __Gen_Wrap_8(object P0, object P1, bool P2, int P3, bool P4);
    // 0x06000772  slot 65535  RVA 0x033D7640
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDefaultResources __Gen_Wrap_9(object P0);
    // 0x06000773  slot 65535  RVA 0x033D7728
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData __Gen_Wrap_10(object P0);
    // 0x06000774  slot 65535  RVA 0x033D7810
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_11(object P0, object P1);
    // 0x06000775  slot 65535  RVA 0x033D790C
    public void __Gen_Wrap_12(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1);
    // 0x06000776  slot 65535  RVA 0x033D7A10
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_13(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, object P2);
    // 0x06000777  slot 65535  RVA 0x033D7B54
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_14(UnityEngine.Rendering.RenderTargetIdentifier P0, object P1);
    // 0x06000778  slot 65535  RVA 0x033D7C7C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_15(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1);
    // 0x06000779  slot 65535  RVA 0x033D7DA4
    public void __Gen_Wrap_16(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P1);
    // 0x0600077A  slot 65535  RVA 0x033D7ED0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_17(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P1, int P2);
    // 0x0600077B  slot 65535  RVA 0x033D8034
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_18(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P1);
    // 0x0600077C  slot 65535  RVA 0x033D8184
    public int __Gen_Wrap_19(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P0);
    // 0x0600077D  slot 65535  RVA 0x033D82B8
    public int __Gen_Wrap_20(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P0);
    // 0x0600077E  slot 65535  RVA 0x033D83B0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc __Gen_Wrap_21(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x0600077F  slot 65535  RVA 0x033D8510
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_22(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1);
    // 0x06000780  slot 65535  RVA 0x033D8630
    public bool __Gen_Wrap_23(UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P0);
    // 0x06000781  slot 65535  RVA 0x033D8768
    public bool __Gen_Wrap_24(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P0);
    // 0x06000782  slot 65535  RVA 0x033D88A0
    public void __Gen_Wrap_25(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P1, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P2);
    // 0x06000783  slot 65535  RVA 0x033D8A34
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc __Gen_Wrap_26(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1);
    // 0x06000784  slot 65535  RVA 0x033D8B80
    public void __Gen_Wrap_27(object P0, UnityEngine.Experimental.Rendering.RendererListDesc P1);
    // 0x06000785  slot 65535  RVA 0x033D8C9C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle __Gen_Wrap_28(object P0, UnityEngine.Experimental.Rendering.RendererListDesc P1);
    // 0x06000786  slot 65535  RVA 0x033D8DDC
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_29(object P0, object P1);
    // 0x06000787  slot 65535  RVA 0x033D8ED8
    public void __Gen_Wrap_30(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc P1);
    // 0x06000788  slot 65535  RVA 0x033D8FEC
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_31(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc P1, int P2);
    // 0x06000789  slot 65535  RVA 0x033D9140
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_32(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc P1);
    // 0x0600078A  slot 65535  RVA 0x033D9278
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc __Gen_Wrap_33(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x0600078B  slot 65535  RVA 0x033D93CC
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_34(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle P1);
    // 0x0600078C  slot 65535  RVA 0x033D9500
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc __Gen_Wrap_35(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle P1);
    // 0x0600078D  slot 65535  RVA 0x033D9654
    public void __Gen_Wrap_36(int P0);
    // 0x0600078E  slot 65535  RVA 0x033D96FC
    public void __Gen_Wrap_37(object P0, int P1, int P2);
    // 0x0600078F  slot 65535  RVA 0x033D97D4
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_38();
    // 0x06000790  slot 65535  RVA 0x033D989C
    public void __Gen_Wrap_39(object P0, object P1, object P2);
    // 0x06000791  slot 65535  RVA 0x033D9974
    public void __Gen_Wrap_40(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphParameters P1);
    // 0x06000792  slot 65535  RVA 0x033D9A88
    public int __Gen_Wrap_41(object P0);
    // 0x06000793  slot 65535  RVA 0x033D9B40
    public void __Gen_Wrap_42(CompiledResourceInfo P0);
    // 0x06000794  slot 65535  RVA 0x033D9C84
    public void __Gen_Wrap_43(object P0, object P1, int P2);
    // 0x06000795  slot 65535  RVA 0x033D9D5C
    public void __Gen_Wrap_44(CompiledPassInfo P0, object P1);
    // 0x06000796  slot 65535  RVA 0x033D9EBC
    public void __Gen_Wrap_45(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType P1, int P2);
    // 0x06000797  slot 65535  RVA 0x033D9F94
    public void __Gen_Wrap_46(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x06000798  slot 65535  RVA 0x033DA0A4
    public bool __Gen_Wrap_47(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x06000799  slot 65535  RVA 0x033DA1C8
    public bool __Gen_Wrap_48(CompiledPassInfo P0);
    // 0x0600079A  slot 65535  RVA 0x033DA328
    public void __Gen_Wrap_49(object P0, int P1);
    // 0x0600079B  slot 65535  RVA 0x033DA3EC
    public void __Gen_Wrap_50(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogIndent P0, bool P1);
    // 0x0600079C  slot 65535  RVA 0x033DA544
    public void __Gen_Wrap_51(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphLogIndent P0);
    // 0x0600079D  slot 65535  RVA 0x033DA688
    public int __Gen_Wrap_52(object P0, int P1, CompiledResourceInfo P2);
    // 0x0600079E  slot 65535  RVA 0x033DA7C8
    public void __Gen_Wrap_53(object P0, CompiledPassInfo P1, CompiledPassInfo P2, int P3, int P4, int P5);
    // 0x0600079F  slot 65535  RVA 0x033DAA18
    public void __Gen_Wrap_54(object P0, int P1, int P2, int P3, CompiledResourceInfo P4);
    // 0x060007A0  slot 65535  RVA 0x033DABC0
    public int __Gen_Wrap_55(object P0, CompiledResourceInfo P1);
    // 0x060007A1  slot 65535  RVA 0x033DACE4
    public int __Gen_Wrap_56(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P0);
    // 0x060007A2  slot 65535  RVA 0x033DADDC
    public void __Gen_Wrap_57(object P0, CompiledPassInfo P1);
    // 0x060007A3  slot 65535  RVA 0x033DAEF4
    public int __Gen_Wrap_58(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P0);
    // 0x060007A4  slot 65535  RVA 0x033DB050
    public string __Gen_Wrap_59(int P0, int P1, int P2, object P3, UnityEngine.Rendering.TextureDimension P4, object P5, bool P6, bool P7, UnityEngine.Rendering.MSAASamples P8, bool P9);
    // 0x060007A5  slot 65535  RVA 0x033DB208
    public string __Gen_Wrap_60(int P0, int P1, int P2, UnityEngine.RenderTextureFormat P3, object P4, bool P5, bool P6, UnityEngine.Rendering.MSAASamples P7);
    // 0x060007A6  slot 65535  RVA 0x033DB394
    public string __Gen_Wrap_61(int P0, int P1, int P2, UnityEngine.Experimental.Rendering.GraphicsFormat P3, UnityEngine.Rendering.TextureDimension P4, object P5, bool P6, bool P7, UnityEngine.Rendering.MSAASamples P8, bool P9);
    // 0x060007A7  slot 65535  RVA 0x033DB54C
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_62(object P0, int P1, int P2, int P3, UnityEngine.Rendering.DepthBits P4, UnityEngine.Experimental.Rendering.GraphicsFormat P5, UnityEngine.FilterMode P6, UnityEngine.TextureWrapMode P7, UnityEngine.Rendering.TextureDimension P8, bool P9, bool P10, bool P11, bool P12, int P13, float P14, UnityEngine.Rendering.MSAASamples P15, bool P16, bool P17, UnityEngine.RenderTextureMemoryless P18, object P19);
    // 0x060007A8  slot 65535  RVA 0x033DB804
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_63(int P0, int P1, int P2, UnityEngine.Rendering.DepthBits P3, UnityEngine.Experimental.Rendering.GraphicsFormat P4, UnityEngine.FilterMode P5, UnityEngine.TextureWrapMode P6, UnityEngine.Rendering.TextureDimension P7, bool P8, bool P9, bool P10, bool P11, int P12, float P13, UnityEngine.Rendering.MSAASamples P14, bool P15, bool P16, UnityEngine.RenderTextureMemoryless P17, object P18);
    // 0x060007A9  slot 65535  RVA 0x033DBAA4
    public int __Gen_Wrap_64(object P0, float P1);
    // 0x060007AA  slot 65535  RVA 0x033DBB78
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_65(object P0, int P1, int P2, int P3, UnityEngine.Rendering.DepthBits P4, UnityEngine.Experimental.Rendering.GraphicsFormat P5, UnityEngine.FilterMode P6, UnityEngine.TextureWrapMode P7, UnityEngine.Rendering.TextureDimension P8, bool P9, bool P10, bool P11, bool P12, int P13, float P14, bool P15, bool P16, bool P17, UnityEngine.RenderTextureMemoryless P18, object P19);
    // 0x060007AB  slot 65535  RVA 0x033DBE34
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_66(object P0, UnityEngine.Vector2 P1, int P2, UnityEngine.Rendering.DepthBits P3, UnityEngine.Experimental.Rendering.GraphicsFormat P4, UnityEngine.FilterMode P5, UnityEngine.TextureWrapMode P6, UnityEngine.Rendering.TextureDimension P7, bool P8, bool P9, bool P10, bool P11, int P12, float P13, bool P14, bool P15, bool P16, UnityEngine.RenderTextureMemoryless P17, object P18);
    // 0x060007AC  slot 65535  RVA 0x033DC0F4
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_67(UnityEngine.Vector2 P0, int P1, UnityEngine.Rendering.DepthBits P2, UnityEngine.Experimental.Rendering.GraphicsFormat P3, UnityEngine.FilterMode P4, UnityEngine.TextureWrapMode P5, UnityEngine.Rendering.TextureDimension P6, bool P7, bool P8, bool P9, bool P10, int P11, float P12, bool P13, bool P14, bool P15, UnityEngine.RenderTextureMemoryless P16, object P17);
    // 0x060007AD  slot 65535  RVA 0x033DC3A8
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_68(object P0, object P1, int P2, UnityEngine.Rendering.DepthBits P3, UnityEngine.Experimental.Rendering.GraphicsFormat P4, UnityEngine.FilterMode P5, UnityEngine.TextureWrapMode P6, UnityEngine.Rendering.TextureDimension P7, bool P8, bool P9, bool P10, bool P11, int P12, float P13, bool P14, bool P15, bool P16, UnityEngine.RenderTextureMemoryless P17, object P18);
    // 0x060007AE  slot 65535  RVA 0x033DC64C
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_69(object P0, int P1, UnityEngine.Rendering.DepthBits P2, UnityEngine.Experimental.Rendering.GraphicsFormat P3, UnityEngine.FilterMode P4, UnityEngine.TextureWrapMode P5, UnityEngine.Rendering.TextureDimension P6, bool P7, bool P8, bool P9, bool P10, int P11, float P12, bool P13, bool P14, bool P15, UnityEngine.RenderTextureMemoryless P16, object P17);
    // 0x060007AF  slot 65535  RVA 0x033DC8D4
    public void __Gen_Wrap_70(object P0, object P1, float P2, UnityEngine.Rendering.FastMemoryFlags P3, bool P4);
    // 0x060007B0  slot 65535  RVA 0x033DC9E4
    public UnityEngine.RenderTexture __Gen_Wrap_71(object P0);
    // 0x060007B1  slot 65535  RVA 0x033DCACC
    public int __Gen_Wrap_72(int P0, object P1);
    // 0x060007B2  slot 65535  RVA 0x033DCBA0
    public UnityEngine.Rendering.RenderTargetIdentifier __Gen_Wrap_73(object P0);
    // 0x060007B3  slot 65535  RVA 0x033DCCA4
    public UnityEngine.Rendering.RTHandleProperties __Gen_Wrap_74(object P0);
    // 0x060007B4  slot 65535  RVA 0x033DCDA0
    public UnityEngine.Vector2Int __Gen_Wrap_75(object P0, UnityEngine.Vector2Int P1);
    // 0x060007B5  slot 65535  RVA 0x033DCEC0
    public void __Gen_Wrap_76(object P0, UnityEngine.Rendering.ClearFlag P1, UnityEngine.Color P2);
    // 0x060007B6  slot 65535  RVA 0x033DCFF4
    public void __Gen_Wrap_77(object P0, object P1, UnityEngine.Rendering.ClearFlag P2, UnityEngine.Color P3);
    // 0x060007B7  slot 65535  RVA 0x033DD144
    public void __Gen_Wrap_78(object P0, object P1, UnityEngine.Rendering.ClearFlag P2, UnityEngine.Color P3, int P4, UnityEngine.CubemapFace P5, int P6);
    // 0x060007B8  slot 65535  RVA 0x033DD2D8
    public void __Gen_Wrap_79(UnityEngine.Rendering.ProfilingScope P0);
    // 0x060007B9  slot 65535  RVA 0x033DD3FC
    public int __Gen_Wrap_80(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc P0);
    // 0x060007BA  slot 65535  RVA 0x033DD550
    public TextureResource __Gen_Wrap_81(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x060007BB  slot 65535  RVA 0x033DD684
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_82(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1);
    // 0x060007BC  slot 65535  RVA 0x033DD7B8
    public void __Gen_Wrap_83(object P0, object P1, UnityEngine.Rendering.RenderTargetIdentifier P2, UnityEngine.Rendering.ClearFlag P3, UnityEngine.Color P4);
    // 0x060007BD  slot 65535  RVA 0x033DD948
    public int __Gen_Wrap_84(int P0, UnityEngine.CubemapFace P1);
    // 0x060007BE  slot 65535  RVA 0x033DDA1C
    public void __Gen_Wrap_85(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderTargetIdentifier P2, UnityEngine.Rendering.ClearFlag P3, UnityEngine.Color P4, int P5, UnityEngine.CubemapFace P6, int P7);
    // 0x060007BF  slot 65535  RVA 0x033DDC14
    public void __Gen_Wrap_86(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderTargetIdentifier P2, int P3, UnityEngine.CubemapFace P4, int P5);
    // 0x060007C0  slot 65535  RVA 0x033DDD94
    public void __Gen_Wrap_87(object P0, object P1, object P2, UnityEngine.Rendering.ClearFlag P3, UnityEngine.Color P4, int P5, UnityEngine.CubemapFace P6, int P7);
    // 0x060007C1  slot 65535  RVA 0x033DDF44
    public void __Gen_Wrap_88(object P0, object P1, object P2, int P3, UnityEngine.CubemapFace P4, int P5);
    // 0x060007C2  slot 65535  RVA 0x033DE068
    public void __Gen_Wrap_89(object P0, object P1, UnityEngine.Rendering.ClearFlag P2, int P3, UnityEngine.CubemapFace P4, int P5);
    // 0x060007C3  slot 65535  RVA 0x033DE18C
    public void __Gen_Wrap_90(object P0, CompiledPassInfo P1, object P2);
    // 0x060007C4  slot 65535  RVA 0x033DE2C0
    public UnityEngine.Rendering.CommandBuffer __Gen_Wrap_91(object P0);
    // 0x060007C5  slot 65535  RVA 0x033DE3A8
    public void __Gen_Wrap_92(object P0, CompiledPassInfo P1, object P2);
    // 0x060007C6  slot 65535  RVA 0x033DE524
    public void __Gen_Wrap_93(object P0, CompiledPassInfo P1, int P2);
    // 0x060007C7  slot 65535  RVA 0x033DE6A0
    public string __Gen_Wrap_94(object P0);
    // 0x060007C8  slot 65535  RVA 0x033DE788
    public string __Gen_Wrap_95(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType P1, int P2);
    // 0x060007C9  slot 65535  RVA 0x033DE8A0
    public bool __Gen_Wrap_96(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceType P1, int P2);
    // 0x060007CA  slot 65535  RVA 0x033DE98C
    public void __Gen_Wrap_97(object P0, ResourceDebugData P1, object P2);
    // 0x060007CB  slot 65535  RVA 0x033DEB04
    public void __Gen_Wrap_98(object P0, bool P1);
    // 0x060007CC  slot 65535  RVA 0x033DEBC8
    public void __Gen_Wrap_99(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, bool P1);
    // 0x060007CD  slot 65535  RVA 0x033DED0C
    public void __Gen_Wrap_100(ProfilingScopePassData P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphContext P1);
    // 0x060007CE  slot 65535  RVA 0x033DEDD0
    public bool __Gen_Wrap_101(object P0);
    // 0x060007CF  slot 65535  RVA 0x033DEE8C
    public bool __Gen_Wrap_102(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P1);
    // 0x060007D0  slot 65535  RVA 0x033DEFB0
    public CompiledPassInfo __Gen_Wrap_103(object P0, object P1);
    // 0x060007D1  slot 65535  RVA 0x033DF0AC
    public void __Gen_Wrap_104(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0);
    // 0x060007D2  slot 65535  RVA 0x033DF1DC
    public System.Collections.Generic.List<UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph> __Gen_Wrap_105();
    // 0x060007D3  slot 65535  RVA 0x033DF2A4
    public UnityEngine.Rendering.DynamicArray<CompiledPassInfo> __Gen_Wrap_106(object P0);
    // 0x060007D4  slot 65535  RVA 0x033DF38C
    public UnityEngine.Rendering.ProfilingSampler __Gen_Wrap_107(object P0, object P1);
    // 0x060007D5  slot 65535  RVA 0x033DF488
    public void __Gen_Wrap_108(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphProfilingScope P0, bool P1);
    // 0x060007D6  slot 65535  RVA 0x033DF5E0
    public void __Gen_Wrap_109(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphProfilingScope P0);
    // 0x060007D7  slot 65535  RVA 0x033DF724
    public void __Gen_Wrap_110(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x060007D8  slot 65535  RVA 0x033DF8A0
    public void __Gen_Wrap_111(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1, int P2);
    // 0x060007D9  slot 65535  RVA 0x033DF9B8
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_112(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1, int P2);
    // 0x060007DA  slot 65535  RVA 0x033DFB74
    public void __Gen_Wrap_113(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1, UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess P2);
    // 0x060007DB  slot 65535  RVA 0x033DFC8C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_114(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1, UnityEngine.Experimental.Rendering.RenderGraphModule.DepthAccess P2);
    // 0x060007DC  slot 65535  RVA 0x033DFE48
    public bool __Gen_Wrap_115(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1);
    // 0x060007DD  slot 65535  RVA 0x033DFF6C
    public UnityEngine.Rendering.TextureDimension __Gen_Wrap_116();
    // 0x060007DE  slot 65535  RVA 0x033E000C
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_117(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P1);
    // 0x060007DF  slot 65535  RVA 0x033E01AC
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_118(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P1);
    // 0x060007E0  slot 65535  RVA 0x033E035C
    public void __Gen_Wrap_119(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P1);
    // 0x060007E1  slot 65535  RVA 0x033E0458
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle __Gen_Wrap_120(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P1);
    // 0x060007E2  slot 65535  RVA 0x033E05F8
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_121(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle P1);
    // 0x060007E3  slot 65535  RVA 0x033E0798
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_122(UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphBuilder P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferDesc P1);
    // 0x060007E4  slot 65535  RVA 0x033E0940
    public UnityEngine.MaterialPropertyBlock __Gen_Wrap_123(object P0);
    // 0x060007E5  slot 65535  RVA 0x033E0A28
    public UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle __Gen_Wrap_124();
    // 0x060007E6  slot 65535  RVA 0x033E0AF0
    public string __Gen_Wrap_125(object P0, object P1);
    // 0x060007E7  slot 65535  RVA 0x033E0BEC
    public long __Gen_Wrap_126(object P0, object P1);
    // 0x060007E8  slot 65535  RVA 0x033E0CC0
    public bool __Gen_Wrap_127(System.ValueTuple<UnityEngine.Rendering.RTHandle, int> P0);
    // 0x060007E9  slot 65535  RVA 0x033E0DC0
    public bool __Gen_Wrap_128(System.ValueTuple<UnityEngine.ComputeBuffer, int> P0);
    // 0x060007EA  slot 65535  RVA 0x033E0EC0
    public UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourceRegistry __Gen_Wrap_129();
    // 0x060007EB  slot 65535  RVA 0x033E0F88
    public bool __Gen_Wrap_130(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P0);
    // 0x060007EC  slot 65535  RVA 0x033E10C0
    public UnityEngine.Experimental.Rendering.RendererList __Gen_Wrap_131(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P1);
    // 0x060007ED  slot 65535  RVA 0x033E1210
    public bool __Gen_Wrap_132(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle P0);
    // 0x060007EE  slot 65535  RVA 0x033E1348
    public ComputeBufferResource __Gen_Wrap_133(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x060007EF  slot 65535  RVA 0x033E147C
    public UnityEngine.ComputeBuffer __Gen_Wrap_134(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle P1);
    // 0x060007F0  slot 65535  RVA 0x033E15B0
    public string __Gen_Wrap_135(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x060007F1  slot 65535  RVA 0x033E16E4
    public int __Gen_Wrap_136(object P0, UnityEngine.Experimental.Rendering.RenderGraphModule.ResourceHandle P1);
    // 0x060007F2  slot 65535  RVA 0x033E1804
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_137(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P0);
    // 0x060007F3  slot 65535  RVA 0x033E1910
    public UnityEngine.Rendering.RenderTargetIdentifier __Gen_Wrap_138(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P0);
    // 0x060007F4  slot 65535  RVA 0x033E1A38
    public UnityEngine.RenderTexture __Gen_Wrap_139(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureHandle P0);
    // 0x060007F5  slot 65535  RVA 0x033E1B44
    public UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle __Gen_Wrap_140();
    // 0x060007F6  slot 65535  RVA 0x033E1C0C
    public UnityEngine.ComputeBuffer __Gen_Wrap_141(UnityEngine.Experimental.Rendering.RenderGraphModule.ComputeBufferHandle P0);
    // 0x060007F7  slot 65535  RVA 0x033E1D18
    public UnityEngine.Experimental.Rendering.RendererList __Gen_Wrap_142(UnityEngine.Experimental.Rendering.RenderGraphModule.RendererListHandle P0);
    // 0x060007F8  slot 65535  RVA 0x033E1E40
    public int __Gen_Wrap_143();
    // 0x060007F9  slot 65535  RVA 0x033E1EE0
    public void __Gen_Wrap_144(UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc P0, bool P1, bool P2);
    // 0x060007FA  slot 65535  RVA 0x033E205C
    public UnityEngine.Camera __Gen_Wrap_145(object P0);
    // 0x060007FB  slot 65535  RVA 0x033E2144
    public Panel __Gen_Wrap_146(object P0);
    // 0x060007FC  slot 65535  RVA 0x033E222C
    public UnityEngine.Rendering.CommandBuffer __Gen_Wrap_147();
    // 0x060007FD  slot 65535  RVA 0x033E22F4
    public bool __Gen_Wrap_148(FixedBufferStringQueue P0, object P1);
    // 0x060007FE  slot 65535  RVA 0x033E2464
    public bool __Gen_Wrap_149(FixedBufferStringQueue P0, string P1);
    // 0x060007FF  slot 65535  RVA 0x033E260C
    public void __Gen_Wrap_150(FixedBufferStringQueue P0);
    // 0x06000800  slot 65535  RVA 0x033E2754
    public uint __Gen_Wrap_151(UintKeyGetter P0, uint P1);
    // 0x06000801  slot 65535  RVA 0x033E28C0
    public UnityEngine.Rendering.DeviceConfigHandler __Gen_Wrap_152();
    // 0x06000802  slot 65535  RVA 0x033E2988
    public UnityEngine.Vector2Int __Gen_Wrap_153(object P0, int P1, int P2);
    // 0x06000803  slot 65535  RVA 0x033E2AA0
    public float __Gen_Wrap_154(object P0);
    // 0x06000804  slot 65535  RVA 0x033E2B58
    public UnityEngine.Rendering.DynamicResolutionHandler __Gen_Wrap_155();
    // 0x06000805  slot 65535  RVA 0x033E2C20
    public float __Gen_Wrap_156();
    // 0x06000806  slot 65535  RVA 0x033E2CC0
    public void __Gen_Wrap_157(object P0, UnityEngine.Rendering.GlobalDynamicResolutionSettings P1);
    // 0x06000807  slot 65535  RVA 0x033E2DC4
    public void __Gen_Wrap_158(object P0, UnityEngine.Rendering.DynamicResScalePolicyType P1);
    // 0x06000808  slot 65535  RVA 0x033E2E88
    public void __Gen_Wrap_159(object P0, UnityEngine.Rendering.GlobalDynamicResolutionSettings P1, object P2);
    // 0x06000809  slot 65535  RVA 0x033E2FA8
    public UnityEngine.Vector2Int __Gen_Wrap_160(object P0);
    // 0x0600080A  slot 65535  RVA 0x033D5A84
    public UnityEngine.Rendering.GlobalDynamicResolutionSettings __Gen_Wrap_161();
    // 0x0600080B  slot 65535  RVA 0x033E3090
    public void __Gen_Wrap_162(float P0);
    // 0x0600080C  slot 65535  RVA 0x033E3140
    public string __Gen_Wrap_163();
    // 0x0600080D  slot 65535  RVA 0x033E3208
    public string[] __Gen_Wrap_164();
    // 0x0600080E  slot 65535  RVA 0x033E32D0
    public StereoRenderingMode __Gen_Wrap_165();
    // 0x0600080F  slot 65535  RVA 0x033E3370
    public UnityEngine.RenderTextureDescriptor __Gen_Wrap_166();
    // 0x06000810  slot 65535  RVA 0x033E3464
    public void __Gen_Wrap_167(object P0, UnityEngine.Rendering.DebugAction P1, object P2);
    // 0x06000811  slot 65535  RVA 0x033E353C
    public void __Gen_Wrap_168(object P0, int P1, float P2);
    // 0x06000812  slot 65535  RVA 0x033E361C
    public void __Gen_Wrap_169(object P0, object P1, float P2);
    // 0x06000813  slot 65535  RVA 0x033E36FC
    public float __Gen_Wrap_170(object P0, UnityEngine.Rendering.DebugAction P1);
    // 0x06000814  slot 65535  RVA 0x033E37D0
    public System.Collections.ObjectModel.ReadOnlyCollection<Panel> __Gen_Wrap_171(object P0);
    // 0x06000815  slot 65535  RVA 0x033E38B8
    public bool __Gen_Wrap_172(Widget P0);
    // 0x06000816  slot 65535  RVA 0x033E3974
    public void __Gen_Wrap_173(object P0, object P1, object P2, object P3);
    // 0x06000817  slot 65535  RVA 0x033E3A68
    public void __Gen_Wrap_174(UnityEngine.Rendering.UI.DebugUIHandlerPanel P0);
    // 0x06000818  slot 65535  RVA 0x033E3B10
    public Widget __Gen_Wrap_175(object P0);
    // 0x06000819  slot 65535  RVA 0x033E3BF8
    public bool __Gen_Wrap_176(UnityEngine.Rendering.UI.DebugUIHandlerWidget P0);
    // 0x0600081A  slot 65535  RVA 0x033E3CB4
    public System.Collections.Generic.List<UnityEngine.Rendering.UI.DebugUIHandlerWidget> __Gen_Wrap_177(object P0);
    // 0x0600081B  slot 65535  RVA 0x033E3D9C
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget __Gen_Wrap_178(object P0);
    // 0x0600081C  slot 65535  RVA 0x033E3E84
    public bool __Gen_Wrap_179(object P0, bool P1, object P2);
    // 0x0600081D  slot 65535  RVA 0x033E3F70
    public void __Gen_Wrap_180(object P0, object P1, bool P2);
    // 0x0600081E  slot 65535  RVA 0x033E4048
    public void __Gen_Wrap_181(object P0, int P1, bool P2);
    // 0x0600081F  slot 65535  RVA 0x033E4120
    public bool __Gen_Wrap_182(UnityEngine.Rendering.UI.DebugUIHandlerValue P0);
    // 0x06000820  slot 65535  RVA 0x033E41DC
    public Widget __Gen_Wrap_183(object P0, object P1, object P2);
    // 0x06000821  slot 65535  RVA 0x033E42F4
    public Widget __Gen_Wrap_184(object P0, object P1);
    // 0x06000822  slot 65535  RVA 0x033E43F0
    public UnityEngine.Rendering.DebugShapes __Gen_Wrap_185();
    // 0x06000823  slot 65535  RVA 0x033E44B8
    public void __Gen_Wrap_186(object P0, UnityEngine.Mesh P1, float P2, uint P3, uint P4);
    // 0x06000824  slot 65535  RVA 0x033E4614
    public void __Gen_Wrap_187(object P0, UnityEngine.Mesh P1, float P2, float P3, float P4);
    // 0x06000825  slot 65535  RVA 0x033E4770
    public void __Gen_Wrap_188(object P0, UnityEngine.Mesh P1, float P2, float P3, float P4, int P5);
    // 0x06000826  slot 65535  RVA 0x033E48E8
    public UnityEngine.Mesh __Gen_Wrap_189(object P0);
    // 0x06000827  slot 65535  RVA 0x033E49D0
    public object __Gen_Wrap_190(object P0);
    // 0x06000828  slot 65535  RVA 0x033E4AB8
    public object __Gen_Wrap_191(object P0, object P1);
    // 0x06000829  slot 65535  RVA 0x033E4BB4
    public bool[] __Gen_Wrap_192(object P0);
    // 0x0600082A  slot 65535  RVA 0x033E4C9C
    public bool __Gen_Wrap_193(object P0, int P1);
    // 0x0600082B  slot 65535  RVA 0x033E4D74
    public int __Gen_Wrap_194(object P0, int P1);
    // 0x0600082C  slot 65535  RVA 0x033E4E48
    public uint __Gen_Wrap_195(object P0, uint P1);
    // 0x0600082D  slot 65535  RVA 0x033D5DD4
    public float __Gen_Wrap_196(object P0, float P1);
    // 0x0600082E  slot 65535  RVA 0x033E4F1C
    public UnityEngine.GUIContent __Gen_Wrap_197(string P0);
    // 0x0600082F  slot 65535  RVA 0x033E5004
    public string __Gen_Wrap_198(UnityEngine.GUIContent P0);
    // 0x06000830  slot 65535  RVA 0x033E50EC
    public System.Type __Gen_Wrap_199(object P0);
    // 0x06000831  slot 65535  RVA 0x033E51D4
    public UnityEngine.Color __Gen_Wrap_200(object P0, UnityEngine.Color P1);
    // 0x06000832  slot 65535  RVA 0x033E5318
    public int __Gen_Wrap_201(object P0, object P1);
    // 0x06000833  slot 65535  RVA 0x033E53EC
    public IContainer __Gen_Wrap_202(object P0);
    // 0x06000834  slot 65535  RVA 0x033E54D4
    public UnityEngine.Rendering.MousePositionDebug __Gen_Wrap_203();
    // 0x06000835  slot 65535  RVA 0x033E559C
    public UnityEngine.Vector2 __Gen_Wrap_204(object P0);
    // 0x06000836  slot 65535  RVA 0x033E5684
    public UnityEngine.Vector2 __Gen_Wrap_205(object P0, float P1, bool P2);
    // 0x06000837  slot 65535  RVA 0x033E579C
    public UnityEngine.Vector2 __Gen_Wrap_206(object P0, float P1);
    // 0x06000838  slot 65535  RVA 0x033E58A0
    public void __Gen_Wrap_207(UnityEngine.Rendering.ProfilingSample P0, bool P1);
    // 0x06000839  slot 65535  RVA 0x033E59E4
    public void __Gen_Wrap_208(UnityEngine.Rendering.ProfilingSample P0);
    // 0x0600083A  slot 65535  RVA 0x033E5B14
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_209(object P0, int P1, int P2);
    // 0x0600083B  slot 65535  RVA 0x033E5C2C
    public void __Gen_Wrap_210(object P0, object P1, ResizeMode P2);
    // 0x0600083C  slot 65535  RVA 0x033E5D04
    public void __Gen_Wrap_211(object P0, int P1, object P2, int P3);
    // 0x0600083D  slot 65535  RVA 0x033E5DF8
    public void __Gen_Wrap_212(object P0, int P1, int P2, UnityEngine.Rendering.MSAASamples P3, bool P4, bool P5);
    // 0x0600083E  slot 65535  RVA 0x033E5F1C
    public void __Gen_Wrap_213(object P0, int P1, int P2, UnityEngine.Rendering.MSAASamples P3, bool P4);
    // 0x0600083F  slot 65535  RVA 0x033E6024
    public void __Gen_Wrap_214(object P0, int P1, int P2, UnityEngine.Rendering.MSAASamples P3);
    // 0x06000840  slot 65535  RVA 0x033E6118
    public int __Gen_Wrap_215(int P0);
    // 0x06000841  slot 65535  RVA 0x033E61D0
    public void __Gen_Wrap_216(object P0, object P1, int P2, int P3);
    // 0x06000842  slot 65535  RVA 0x033E630C
    public UnityEngine.Vector2 __Gen_Wrap_217(object P0, object P1);
    // 0x06000843  slot 65535  RVA 0x033E6408
    public UnityEngine.Vector4 __Gen_Wrap_218(UnityEngine.Vector2 P0, UnityEngine.Vector2 P1, UnityEngine.Vector4 P2);
    // 0x06000844  slot 65535  RVA 0x033E65B0
    public UnityEngine.Vector4 __Gen_Wrap_219(object P0, object P1, UnityEngine.Vector4 P2);
    // 0x06000845  slot 65535  RVA 0x033E66FC
    public int __Gen_Wrap_220(object P0, int P1, int P2);
    // 0x06000846  slot 65535  RVA 0x033E67E4
    public UnityEngine.Material __Gen_Wrap_221(UnityEngine.Rendering.TextureDimension P0, bool P1);
    // 0x06000847  slot 65535  RVA 0x033E68E0
    public void __Gen_Wrap_222(object P0, object P1, UnityEngine.Vector2 P2, UnityEngine.Vector4 P3, UnityEngine.Vector4 P4, int P5, bool P6, int P7);
    // 0x06000848  slot 65535  RVA 0x033E6ADC
    public void __Gen_Wrap_223(object P0, object P1, UnityEngine.Vector4 P2, object P3, UnityEngine.Vector4 P4, bool P5, BlitType P6);
    // 0x06000849  slot 65535  RVA 0x033E6CA0
    public bool __Gen_Wrap_224(object P0, object P1);
    // 0x0600084A  slot 65535  RVA 0x033E6D78
    public void __Gen_Wrap_225(object P0, object P1, UnityEngine.Vector4 P2, object P3, UnityEngine.Vector4 P4, bool P5, int P6);
    // 0x0600084B  slot 65535  RVA 0x033E6F3C
    public AtlasNode __Gen_Wrap_226(object P0, int P1, int P2, bool P3);
    // 0x0600084C  slot 65535  RVA 0x033E7068
    public bool __Gen_Wrap_227(object P0, UnityEngine.Vector4 P1, int P2, int P3);
    // 0x0600084D  slot 65535  RVA 0x033E71E4
    public bool __Gen_Wrap_228(object P0, int P1, int P2, int P3, UnityEngine.Vector4 P4);
    // 0x0600084E  slot 65535  RVA 0x033E737C
    public void __Gen_Wrap_229(object P0, object P1, UnityEngine.Vector4 P2, UnityEngine.Vector4 P3, int P4, bool P5);
    // 0x0600084F  slot 65535  RVA 0x033E7524
    public void __Gen_Wrap_230(object P0, object P1, UnityEngine.Vector4 P2, int P3);
    // 0x06000850  slot 65535  RVA 0x033E7674
    public void __Gen_Wrap_231(object P0, object P1, UnityEngine.Vector4 P2, object P3, UnityEngine.Vector4 P4, bool P5, BlitType P6);
    // 0x06000851  slot 65535  RVA 0x033E7838
    public void __Gen_Wrap_232(object P0, object P1, UnityEngine.Vector4 P2, object P3, bool P4, int P5);
    // 0x06000852  slot 65535  RVA 0x033E79B8
    public bool __Gen_Wrap_233(object P0, object P1, UnityEngine.Vector4 P2, object P3, int P4, int P5, int P6);
    // 0x06000853  slot 65535  RVA 0x033E7B80
    public UnityEngine.Vector2Int __Gen_Wrap_234(object P0, int P1);
    // 0x06000854  slot 65535  RVA 0x033E7C7C
    public bool __Gen_Wrap_235(object P0, UnityEngine.Vector4 P1, int P2);
    // 0x06000855  slot 65535  RVA 0x033E7DC0
    public bool __Gen_Wrap_236(object P0, int P1, int P2, int P3);
    // 0x06000856  slot 65535  RVA 0x033E7EC8
    public bool __Gen_Wrap_237(object P0, object P1, int P2, int P3);
    // 0x06000857  slot 65535  RVA 0x033E7FD0
    public int __Gen_Wrap_238(object P0, object P1, object P2);
    // 0x06000858  slot 65535  RVA 0x033E80B8
    public bool __Gen_Wrap_239(object P0, object P1, object P2, int P3, int P4);
    // 0x06000859  slot 65535  RVA 0x033E81D4
    public long __Gen_Wrap_240(int P0, int P1, bool P2, UnityEngine.Experimental.Rendering.GraphicsFormat P3);
    // 0x0600085A  slot 65535  RVA 0x033E82D8
    public int __Gen_Wrap_241(int P0, bool P1, UnityEngine.Experimental.Rendering.GraphicsFormat P2);
    // 0x0600085B  slot 65535  RVA 0x033E83C0
    public UnityEngine.Texture __Gen_Wrap_242(object P0);
    // 0x0600085C  slot 65535  RVA 0x033E84A8
    public void __Gen_Wrap_243(object P0, object P1, float P2, UnityEngine.Rendering.FastMemoryFlags P3);
    // 0x0600085D  slot 65535  RVA 0x033E859C
    public void __Gen_Wrap_244(object P0, int P1, int P2, bool P3, UnityEngine.Rendering.MSAASamples P4);
    // 0x0600085E  slot 65535  RVA 0x033E86A4
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_245(object P0, object P1);
    // 0x0600085F  slot 65535  RVA 0x033E87A0
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_246(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1);
    // 0x06000860  slot 65535  RVA 0x033E88C8
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_247(object P0);
    // 0x06000861  slot 65535  RVA 0x033E89B0
    public int __Gen_Wrap_248(float P0);
    // 0x06000862  slot 65535  RVA 0x033E8A70
    public UnityEngine.Vector2Int __Gen_Wrap_249(float P0, bool P1);
    // 0x06000863  slot 65535  RVA 0x033E8B74
    public UnityEngine.Vector2Int __Gen_Wrap_250(UnityEngine.Vector2 P0, bool P1);
    // 0x06000864  slot 65535  RVA 0x033E8CA0
    public UnityEngine.Rendering.RTHandleProperties __Gen_Wrap_251();
    // 0x06000865  slot 65535  RVA 0x033E8D84
    public UnityEngine.Rendering.RTHandle __Gen_Wrap_252(UnityEngine.Rendering.RenderTargetIdentifier P0);
    // 0x06000866  slot 65535  RVA 0x033E8E98
    public void __Gen_Wrap_253(int P0, int P1, bool P2, UnityEngine.Rendering.MSAASamples P3);
    // 0x06000867  slot 65535  RVA 0x033E8F8C
    public void __Gen_Wrap_254(int P0, int P1, UnityEngine.Rendering.MSAASamples P2);
    // 0x06000868  slot 65535  RVA 0x033E9064
    public void __Gen_Wrap_255(int P0, int P1);
    // 0x06000869  slot 65535  RVA 0x033E9128
    public bool __Gen_Wrap_256(object P0, object P1, UnityEngine.Vector4 P2, object P3, object P4, int P5, int P6, int P7);
    // 0x0600086A  slot 65535  RVA 0x033E9304
    public bool __Gen_Wrap_257(object P0, object P1, int P2, int P3, UnityEngine.Vector4 P4);
    // 0x0600086B  slot 65535  RVA 0x033E949C
    public bool __Gen_Wrap_258(object P0, UnityEngine.Vector4 P1, object P2, object P3);
    // 0x0600086C  slot 65535  RVA 0x033E95F4
    public bool __Gen_Wrap_259(object P0, UnityEngine.Vector4 P1, object P2);
    // 0x0600086D  slot 65535  RVA 0x033E9738
    public UnityEngine.Texture __Gen_Wrap_260(object P0, object P1);
    // 0x0600086E  slot 65535  RVA 0x033E9834
    public UnityEngine.Texture2DArray __Gen_Wrap_261(object P0, object P1);
    // 0x0600086F  slot 65535  RVA 0x033E9930
    public UnityEngine.Texture3D __Gen_Wrap_262(object P0);
    // 0x06000870  slot 65535  RVA 0x033E9A18
    public uint __Gen_Wrap_263(UnityEngine.Rendering.BitArray8 P0);
    // 0x06000871  slot 65535  RVA 0x033E9B4C
    public bool __Gen_Wrap_264(UnityEngine.Rendering.BitArray8 P0);
    // 0x06000872  slot 65535  RVA 0x033E9C84
    public string __Gen_Wrap_265(UnityEngine.Rendering.BitArray8 P0);
    // 0x06000873  slot 65535  RVA 0x033E9DCC
    public bool __Gen_Wrap_266(uint P0, byte P1);
    // 0x06000874  slot 65535  RVA 0x033E9EA4
    public bool __Gen_Wrap_267(UnityEngine.Rendering.BitArray8 P0, uint P1);
    // 0x06000875  slot 65535  RVA 0x033E9FF0
    public void __Gen_Wrap_268(uint P0, byte P1, bool P2);
    // 0x06000876  slot 65535  RVA 0x033EA0EC
    public void __Gen_Wrap_269(UnityEngine.Rendering.BitArray8 P0, uint P1, bool P2);
    // 0x06000877  slot 65535  RVA 0x033EA240
    public UnityEngine.Rendering.BitArray8 __Gen_Wrap_270(UnityEngine.Rendering.BitArray8 P0);
    // 0x06000878  slot 65535  RVA 0x033EA350
    public UnityEngine.Rendering.BitArray8 __Gen_Wrap_271(UnityEngine.Rendering.BitArray8 P0, UnityEngine.Rendering.BitArray8 P1);
    // 0x06000879  slot 65535  RVA 0x033EA484
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_272(UnityEngine.Rendering.BitArray8 P0, object P1);
    // 0x0600087A  slot 65535  RVA 0x033EA5E0
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_273(UnityEngine.Rendering.BitArray8 P0);
    // 0x0600087B  slot 65535  RVA 0x033EA728
    public bool __Gen_Wrap_274(UnityEngine.Rendering.BitArray8 P0, UnityEngine.Rendering.BitArray8 P1);
    // 0x0600087C  slot 65535  RVA 0x033EA848
    public bool __Gen_Wrap_275(UnityEngine.Rendering.BitArray8 P0, object P1);
    // 0x0600087D  slot 65535  RVA 0x033EA994
    public int __Gen_Wrap_276(UnityEngine.Rendering.BitArray8 P0);
    // 0x0600087E  slot 65535  RVA 0x033EAAC8
    public uint __Gen_Wrap_277(UnityEngine.Rendering.BitArray16 P0);
    // 0x0600087F  slot 65535  RVA 0x033EABFC
    public bool __Gen_Wrap_278(UnityEngine.Rendering.BitArray16 P0);
    // 0x06000880  slot 65535  RVA 0x033EAD34
    public string __Gen_Wrap_279(UnityEngine.Rendering.BitArray16 P0);
    // 0x06000881  slot 65535  RVA 0x033EAE7C
    public bool __Gen_Wrap_280(uint P0, ushort P1);
    // 0x06000882  slot 65535  RVA 0x033EAF54
    public bool __Gen_Wrap_281(UnityEngine.Rendering.BitArray16 P0, uint P1);
    // 0x06000883  slot 65535  RVA 0x033EB0A0
    public void __Gen_Wrap_282(uint P0, ushort P1, bool P2);
    // 0x06000884  slot 65535  RVA 0x033EB19C
    public void __Gen_Wrap_283(UnityEngine.Rendering.BitArray16 P0, uint P1, bool P2);
    // 0x06000885  slot 65535  RVA 0x033EB2F0
    public UnityEngine.Rendering.BitArray16 __Gen_Wrap_284(UnityEngine.Rendering.BitArray16 P0);
    // 0x06000886  slot 65535  RVA 0x033EB400
    public UnityEngine.Rendering.BitArray16 __Gen_Wrap_285(UnityEngine.Rendering.BitArray16 P0, UnityEngine.Rendering.BitArray16 P1);
    // 0x06000887  slot 65535  RVA 0x033EB534
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_286(UnityEngine.Rendering.BitArray16 P0, object P1);
    // 0x06000888  slot 65535  RVA 0x033EB690
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_287(UnityEngine.Rendering.BitArray16 P0);
    // 0x06000889  slot 65535  RVA 0x033EB7D8
    public bool __Gen_Wrap_288(UnityEngine.Rendering.BitArray16 P0, UnityEngine.Rendering.BitArray16 P1);
    // 0x0600088A  slot 65535  RVA 0x033EB8F8
    public bool __Gen_Wrap_289(UnityEngine.Rendering.BitArray16 P0, object P1);
    // 0x0600088B  slot 65535  RVA 0x033EBA44
    public int __Gen_Wrap_290(UnityEngine.Rendering.BitArray16 P0);
    // 0x0600088C  slot 65535  RVA 0x033EBB78
    public uint __Gen_Wrap_291(UnityEngine.Rendering.BitArray32 P0);
    // 0x0600088D  slot 65535  RVA 0x033EBCAC
    public bool __Gen_Wrap_292(UnityEngine.Rendering.BitArray32 P0);
    // 0x0600088E  slot 65535  RVA 0x033EBDE4
    public string __Gen_Wrap_293(UnityEngine.Rendering.BitArray32 P0);
    // 0x0600088F  slot 65535  RVA 0x033EBF2C
    public bool __Gen_Wrap_294(uint P0, uint P1);
    // 0x06000890  slot 65535  RVA 0x033EC004
    public bool __Gen_Wrap_295(UnityEngine.Rendering.BitArray32 P0, uint P1);
    // 0x06000891  slot 65535  RVA 0x033EC150
    public void __Gen_Wrap_296(uint P0, uint P1, bool P2);
    // 0x06000892  slot 65535  RVA 0x033EC24C
    public void __Gen_Wrap_297(UnityEngine.Rendering.BitArray32 P0, uint P1, bool P2);
    // 0x06000893  slot 65535  RVA 0x033EC3A0
    public UnityEngine.Rendering.BitArray32 __Gen_Wrap_298(UnityEngine.Rendering.BitArray32 P0, UnityEngine.Rendering.BitArray32 P1);
    // 0x06000894  slot 65535  RVA 0x033EC4D4
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_299(UnityEngine.Rendering.BitArray32 P0, object P1);
    // 0x06000895  slot 65535  RVA 0x033EC630
    public UnityEngine.Rendering.BitArray32 __Gen_Wrap_300(UnityEngine.Rendering.BitArray32 P0);
    // 0x06000896  slot 65535  RVA 0x033EC740
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_301(UnityEngine.Rendering.BitArray32 P0);
    // 0x06000897  slot 65535  RVA 0x033EC888
    public bool __Gen_Wrap_302(UnityEngine.Rendering.BitArray32 P0, UnityEngine.Rendering.BitArray32 P1);
    // 0x06000898  slot 65535  RVA 0x033EC9A8
    public bool __Gen_Wrap_303(UnityEngine.Rendering.BitArray32 P0, object P1);
    // 0x06000899  slot 65535  RVA 0x033ECAF4
    public int __Gen_Wrap_304(UnityEngine.Rendering.BitArray32 P0);
    // 0x0600089A  slot 65535  RVA 0x033ECC28
    public uint __Gen_Wrap_305(UnityEngine.Rendering.BitArray64 P0);
    // 0x0600089B  slot 65535  RVA 0x033ECD5C
    public bool __Gen_Wrap_306(UnityEngine.Rendering.BitArray64 P0);
    // 0x0600089C  slot 65535  RVA 0x033ECE94
    public string __Gen_Wrap_307(UnityEngine.Rendering.BitArray64 P0);
    // 0x0600089D  slot 65535  RVA 0x033ECFDC
    public bool __Gen_Wrap_308(uint P0, ulong P1);
    // 0x0600089E  slot 65535  RVA 0x033ED0B4
    public bool __Gen_Wrap_309(UnityEngine.Rendering.BitArray64 P0, uint P1);
    // 0x0600089F  slot 65535  RVA 0x033ED200
    public void __Gen_Wrap_310(uint P0, ulong P1, bool P2);
    // 0x060008A0  slot 65535  RVA 0x033ED2FC
    public void __Gen_Wrap_311(UnityEngine.Rendering.BitArray64 P0, uint P1, bool P2);
    // 0x060008A1  slot 65535  RVA 0x033ED450
    public UnityEngine.Rendering.BitArray64 __Gen_Wrap_312(UnityEngine.Rendering.BitArray64 P0);
    // 0x060008A2  slot 65535  RVA 0x033ED55C
    public UnityEngine.Rendering.BitArray64 __Gen_Wrap_313(UnityEngine.Rendering.BitArray64 P0, UnityEngine.Rendering.BitArray64 P1);
    // 0x060008A3  slot 65535  RVA 0x033ED68C
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_314(UnityEngine.Rendering.BitArray64 P0, object P1);
    // 0x060008A4  slot 65535  RVA 0x033ED7E8
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_315(UnityEngine.Rendering.BitArray64 P0);
    // 0x060008A5  slot 65535  RVA 0x033ED930
    public bool __Gen_Wrap_316(UnityEngine.Rendering.BitArray64 P0, UnityEngine.Rendering.BitArray64 P1);
    // 0x060008A6  slot 65535  RVA 0x033EDA50
    public bool __Gen_Wrap_317(UnityEngine.Rendering.BitArray64 P0, object P1);
    // 0x060008A7  slot 65535  RVA 0x033EDB9C
    public int __Gen_Wrap_318(UnityEngine.Rendering.BitArray64 P0);
    // 0x060008A8  slot 65535  RVA 0x033EDCD0
    public uint __Gen_Wrap_319(UnityEngine.Rendering.BitArray128 P0);
    // 0x060008A9  slot 65535  RVA 0x033EDE00
    public bool __Gen_Wrap_320(UnityEngine.Rendering.BitArray128 P0);
    // 0x060008AA  slot 65535  RVA 0x033EDF34
    public string __Gen_Wrap_321(UnityEngine.Rendering.BitArray128 P0);
    // 0x060008AB  slot 65535  RVA 0x033EE078
    public bool __Gen_Wrap_322(uint P0, ulong P1, ulong P2);
    // 0x060008AC  slot 65535  RVA 0x033EE164
    public bool __Gen_Wrap_323(UnityEngine.Rendering.BitArray128 P0, uint P1);
    // 0x060008AD  slot 65535  RVA 0x033EE2AC
    public void __Gen_Wrap_324(uint P0, ulong P1, ulong P2, bool P3);
    // 0x060008AE  slot 65535  RVA 0x033EE3E8
    public void __Gen_Wrap_325(UnityEngine.Rendering.BitArray128 P0, uint P1, bool P2);
    // 0x060008AF  slot 65535  RVA 0x033EE538
    public UnityEngine.Rendering.BitArray128 __Gen_Wrap_326(UnityEngine.Rendering.BitArray128 P0);
    // 0x060008B0  slot 65535  RVA 0x033EE648
    public UnityEngine.Rendering.BitArray128 __Gen_Wrap_327(UnityEngine.Rendering.BitArray128 P0, UnityEngine.Rendering.BitArray128 P1);
    // 0x060008B1  slot 65535  RVA 0x033EE788
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_328(UnityEngine.Rendering.BitArray128 P0, object P1);
    // 0x060008B2  slot 65535  RVA 0x033EE8E0
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_329(UnityEngine.Rendering.BitArray128 P0);
    // 0x060008B3  slot 65535  RVA 0x033EEA24
    public bool __Gen_Wrap_330(UnityEngine.Rendering.BitArray128 P0, UnityEngine.Rendering.BitArray128 P1);
    // 0x060008B4  slot 65535  RVA 0x033EEB54
    public bool __Gen_Wrap_331(UnityEngine.Rendering.BitArray128 P0, object P1);
    // 0x060008B5  slot 65535  RVA 0x033EEC9C
    public int __Gen_Wrap_332(UnityEngine.Rendering.BitArray128 P0);
    // 0x060008B6  slot 65535  RVA 0x033EEDCC
    public uint __Gen_Wrap_333(UnityEngine.Rendering.BitArray256 P0);
    // 0x060008B7  slot 65535  RVA 0x033EEF0C
    public bool __Gen_Wrap_334(UnityEngine.Rendering.BitArray256 P0);
    // 0x060008B8  slot 65535  RVA 0x033EF050
    public string __Gen_Wrap_335(UnityEngine.Rendering.BitArray256 P0);
    // 0x060008B9  slot 65535  RVA 0x033EF1A4
    public bool __Gen_Wrap_336(uint P0, ulong P1, ulong P2, ulong P3, ulong P4);
    // 0x060008BA  slot 65535  RVA 0x033EF2C0
    public bool __Gen_Wrap_337(UnityEngine.Rendering.BitArray256 P0, uint P1);
    // 0x060008BB  slot 65535  RVA 0x033EF418
    public void __Gen_Wrap_338(uint P0, ulong P1, ulong P2, ulong P3, ulong P4, bool P5);
    // 0x060008BC  slot 65535  RVA 0x033EF5CC
    public void __Gen_Wrap_339(UnityEngine.Rendering.BitArray256 P0, uint P1, bool P2);
    // 0x060008BD  slot 65535  RVA 0x033EF72C
    public UnityEngine.Rendering.BitArray256 __Gen_Wrap_340(UnityEngine.Rendering.BitArray256 P0);
    // 0x060008BE  slot 65535  RVA 0x033EF848
    public UnityEngine.Rendering.BitArray256 __Gen_Wrap_341(UnityEngine.Rendering.BitArray256 P0, UnityEngine.Rendering.BitArray256 P1);
    // 0x060008BF  slot 65535  RVA 0x033EF994
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_342(UnityEngine.Rendering.BitArray256 P0, object P1);
    // 0x060008C0  slot 65535  RVA 0x033EFAFC
    public UnityEngine.Rendering.IBitArray __Gen_Wrap_343(UnityEngine.Rendering.BitArray256 P0);
    // 0x060008C1  slot 65535  RVA 0x033EFC50
    public bool __Gen_Wrap_344(UnityEngine.Rendering.BitArray256 P0, UnityEngine.Rendering.BitArray256 P1);
    // 0x060008C2  slot 65535  RVA 0x033EFD74
    public bool __Gen_Wrap_345(UnityEngine.Rendering.BitArray256 P0, object P1);
    // 0x060008C3  slot 65535  RVA 0x033EFECC
    public int __Gen_Wrap_346(UnityEngine.Rendering.BitArray256 P0);
    // 0x060008C4  slot 65535  RVA 0x033F000C
    public UnityEngine.Material __Gen_Wrap_347(object P0);
    // 0x060008C5  slot 65535  RVA 0x033F00F4
    public System.Collections.Generic.IEnumerator<System.Action<UnityEngine.Rendering.RenderTargetIdentifier, UnityEngine.Rendering.CommandBuffer>> __Gen_Wrap_348(object P0);
    // 0x060008C6  slot 65535  RVA 0x033F01DC
    public float __Gen_Wrap_349(float P0);
    // 0x060008C7  slot 65535  RVA 0x033F029C
    public UnityEngine.Vector3 __Gen_Wrap_350(float P0, float P1);
    // 0x060008C8  slot 65535  RVA 0x033F0398
    public System.ValueTuple<UnityEngine.Vector4, UnityEngine.Vector4, UnityEngine.Vector4> __Gen_Wrap_351(UnityEngine.Vector4 P0, UnityEngine.Vector4 P1, UnityEngine.Vector4 P2);
    // 0x060008C9  slot 65535  RVA 0x033F0544
    public float __Gen_Wrap_352(UnityEngine.Color P0);
    // 0x060008CA  slot 65535  RVA 0x033F064C
    public System.ValueTuple<UnityEngine.Vector4, UnityEngine.Vector4> __Gen_Wrap_353(UnityEngine.Vector4 P0, UnityEngine.Vector4 P1, float P2);
    // 0x060008CB  slot 65535  RVA 0x033F07D4
    public float __Gen_Wrap_354(float P0, float P1, float P2);
    // 0x060008CC  slot 65535  RVA 0x033F08C4
    public uint __Gen_Wrap_355(UnityEngine.Color P0);
    // 0x060008CD  slot 65535  RVA 0x033F09D8
    public UnityEngine.Color __Gen_Wrap_356(uint P0);
    // 0x060008CE  slot 65535  RVA 0x033F0AC0
    public void __Gen_Wrap_357(UnityEngine.Matrix4x4 P0, UnityEngine.Vector3 P1);
    // 0x060008CF  slot 65535  RVA 0x033F0C5C
    public UnityEngine.Matrix4x4 __Gen_Wrap_358(UnityEngine.Matrix4x4 P0, UnityEngine.Matrix4x4 P1);
    // 0x060008D0  slot 65535  RVA 0x033F0DC0
    public UnityEngine.Matrix4x4 __Gen_Wrap_359(UnityEngine.Matrix4x4 P0, UnityEngine.Matrix4x4 P1, bool P2);
    // 0x060008D1  slot 65535  RVA 0x033F0F38
    public UnityEngine.Cubemap __Gen_Wrap_360();
    // 0x060008D2  slot 65535  RVA 0x033F1000
    public UnityEngine.CubemapArray __Gen_Wrap_361();
    // 0x060008D3  slot 65535  RVA 0x033F10C8
    public UnityEngine.RenderTexture __Gen_Wrap_362();
    // 0x060008D4  slot 65535  RVA 0x033F1190
    public UnityEngine.Texture3D __Gen_Wrap_363();
    // 0x060008D5  slot 65535  RVA 0x033F1258
    public void __Gen_Wrap_364(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.ClearFlag P2, UnityEngine.Color P3, int P4, UnityEngine.CubemapFace P5, int P6);
    // 0x060008D6  slot 65535  RVA 0x033F1418
    public void __Gen_Wrap_365(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.ClearFlag P2, int P3, UnityEngine.CubemapFace P4, int P5);
    // 0x060008D7  slot 65535  RVA 0x033F157C
    public void __Gen_Wrap_366(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderTargetIdentifier P2, UnityEngine.Rendering.ClearFlag P3, int P4, UnityEngine.CubemapFace P5, int P6);
    // 0x060008D8  slot 65535  RVA 0x033F1718
    public void __Gen_Wrap_367(object P0, object P1, UnityEngine.Rendering.RenderTargetIdentifier P2);
    // 0x060008D9  slot 65535  RVA 0x033F1838
    public void __Gen_Wrap_368(object P0, object P1, UnityEngine.Rendering.RenderTargetIdentifier P2, UnityEngine.Rendering.ClearFlag P3);
    // 0x060008DA  slot 65535  RVA 0x033F196C
    public void __Gen_Wrap_369(object P0, object P1, UnityEngine.Rendering.ClearFlag P2);
    // 0x060008DB  slot 65535  RVA 0x033F1A44
    public void __Gen_Wrap_370(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderBufferLoadAction P2, UnityEngine.Rendering.RenderBufferStoreAction P3, UnityEngine.Rendering.ClearFlag P4, UnityEngine.Color P5);
    // 0x060008DC  slot 65535  RVA 0x033F1BF0
    public void __Gen_Wrap_371(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderBufferLoadAction P2, UnityEngine.Rendering.RenderBufferStoreAction P3, UnityEngine.Rendering.ClearFlag P4);
    // 0x060008DD  slot 65535  RVA 0x033F1D40
    public void __Gen_Wrap_372(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderBufferLoadAction P2, UnityEngine.Rendering.RenderBufferStoreAction P3, UnityEngine.Rendering.RenderBufferLoadAction P4, UnityEngine.Rendering.RenderBufferStoreAction P5, UnityEngine.Rendering.ClearFlag P6, UnityEngine.Color P7);
    // 0x060008DE  slot 65535  RVA 0x033F1F1C
    public void __Gen_Wrap_373(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderBufferLoadAction P2, UnityEngine.Rendering.RenderBufferStoreAction P3, UnityEngine.Rendering.RenderBufferLoadAction P4, UnityEngine.Rendering.RenderBufferStoreAction P5, UnityEngine.Rendering.ClearFlag P6);
    // 0x060008DF  slot 65535  RVA 0x033F209C
    public void __Gen_Wrap_374(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderBufferLoadAction P2, UnityEngine.Rendering.RenderBufferStoreAction P3, UnityEngine.Rendering.RenderTargetIdentifier P4, UnityEngine.Rendering.RenderBufferLoadAction P5, UnityEngine.Rendering.RenderBufferStoreAction P6, UnityEngine.Rendering.ClearFlag P7, UnityEngine.Color P8);
    // 0x060008E0  slot 65535  RVA 0x033F22A8
    public void __Gen_Wrap_375(object P0, UnityEngine.Rendering.RenderTargetIdentifier P1, UnityEngine.Rendering.RenderBufferLoadAction P2, UnityEngine.Rendering.RenderBufferStoreAction P3, UnityEngine.Rendering.RenderTargetIdentifier P4, UnityEngine.Rendering.RenderBufferLoadAction P5, UnityEngine.Rendering.RenderBufferStoreAction P6, UnityEngine.Rendering.ClearFlag P7);
    // 0x060008E1  slot 65535  RVA 0x033F2458
    public void __Gen_Wrap_376(object P0, object P1, object P2, UnityEngine.Rendering.ClearFlag P3, int P4, UnityEngine.CubemapFace P5, int P6);
    // 0x060008E2  slot 65535  RVA 0x033F2590
    public void __Gen_Wrap_377(object P0, object P1, object P2, UnityEngine.Rendering.ClearFlag P3);
    // 0x060008E3  slot 65535  RVA 0x033F2684
    public void __Gen_Wrap_378(object P0, object P1, object P2, UnityEngine.Rendering.ClearFlag P3, UnityEngine.Color P4);
    // 0x060008E4  slot 65535  RVA 0x033F27E8
    public void __Gen_Wrap_379(object P0, UnityEngine.Rendering.RenderTargetBinding P1, UnityEngine.Rendering.ClearFlag P2);
    // 0x060008E5  slot 65535  RVA 0x033F2908
    public void __Gen_Wrap_380(object P0, UnityEngine.Rendering.RenderTargetBinding P1, UnityEngine.Rendering.ClearFlag P2, UnityEngine.Color P3);
    // 0x060008E6  slot 65535  RVA 0x033F2A84
    public string __Gen_Wrap_381(int P0, int P1, int P2, UnityEngine.Experimental.Rendering.GraphicsFormat P3, object P4, bool P5, bool P6, UnityEngine.Rendering.MSAASamples P7);
    // 0x060008E7  slot 65535  RVA 0x033F2C10
    public string __Gen_Wrap_382(int P0, int P1, object P2, UnityEngine.Rendering.TextureDimension P3, object P4, bool P5, int P6);
    // 0x060008E8  slot 65535  RVA 0x033F2D88
    public string __Gen_Wrap_383(int P0, int P1, UnityEngine.TextureFormat P2, UnityEngine.Rendering.TextureDimension P3, object P4, bool P5, int P6);
    // 0x060008E9  slot 65535  RVA 0x033F2F00
    public string __Gen_Wrap_384(int P0, int P1, UnityEngine.Experimental.Rendering.GraphicsFormat P2, UnityEngine.Rendering.TextureDimension P3, object P4, bool P5, int P6);
    // 0x060008EA  slot 65535  RVA 0x033F3078
    public void __Gen_Wrap_385(object P0, object P1, UnityEngine.Color P2, bool P3);
    // 0x060008EB  slot 65535  RVA 0x033F31C8
    public void __Gen_Wrap_386(object P0, object P1, object P2, int P3);
    // 0x060008EC  slot 65535  RVA 0x033F32BC
    public void __Gen_Wrap_387(object P0, object P1, UnityEngine.Rendering.RenderTargetIdentifier P2, object P3, int P4);
    // 0x060008ED  slot 65535  RVA 0x033F340C
    public void __Gen_Wrap_388(object P0, object P1, UnityEngine.Rendering.RenderTargetIdentifier P2, UnityEngine.Rendering.RenderTargetIdentifier P3, object P4, int P5);
    // 0x060008EE  slot 65535  RVA 0x033F358C
    public void __Gen_Wrap_389(object P0, object P1, object P2, UnityEngine.Rendering.RenderTargetIdentifier P3, object P4, int P5);
    // 0x060008EF  slot 65535  RVA 0x033F36F0
    public void __Gen_Wrap_390(object P0, object P1, object P2, object P3, int P4);
    // 0x060008F0  slot 65535  RVA 0x033F37F8
    public UnityEngine.Color __Gen_Wrap_391(UnityEngine.Color P0);
    // 0x060008F1  slot 65535  RVA 0x033F3920
    public System.Collections.Generic.IEnumerable<System.Type> __Gen_Wrap_392(System.Reflection.Assembly P0);
    // 0x060008F2  slot 65535  RVA 0x033F3A08
    public System.Collections.Generic.IEnumerable<System.Type> __Gen_Wrap_393();
    // 0x060008F3  slot 65535  RVA 0x033F3AD0
    public UnityEngine.Mesh __Gen_Wrap_394(UnityEngine.Vector3 P0, UnityEngine.Vector3 P1);
    // 0x060008F4  slot 65535  RVA 0x033F3C28
    public void __Gen_Wrap_395(UnityEngine.Rendering.ScriptableRenderContext P0, object P1, UnityEngine.Experimental.Rendering.RendererList P2);
    // 0x060008F5  slot 65535  RVA 0x033F3D7C
    public System.Delegate __Gen_Wrap_396(object P0, object P1);
    // 0x060008F6  slot 65535  RVA 0x033D6A00
    public void __Gen_Wrap_397(object P0, float P1, float P2, float P3, float P4, float P5, float P6);
    // 0x060008F7  slot 65535  RVA 0x033D6B80
    public float __Gen_Wrap_398(object P0, float P1, float P2, float P3, float P4);
    // 0x060008F8  slot 65535  RVA 0x033D6894
    public void __Gen_Wrap_399(object P0, float P1, float P2, float P3, float P4, float P5);
    // 0x060008F9  slot 65535  RVA 0x033D655C
    public void __Gen_Wrap_400(object P0, DirectParams P1);
    // 0x060008FA  slot 65535  RVA 0x033D6064
    public void __Gen_Wrap_401(object P0, float P1, float P2, float P3, float P4, float P5, float P6);
    // 0x060008FB  slot 65535  RVA 0x033F3E78
    public UnityEngine.Vector4 __Gen_Wrap_402(object P0);
    // 0x060008FC  slot 65535  RVA 0x033D6D30
    public float __Gen_Wrap_403(int P0, int P1);
    // 0x060008FD  slot 65535  RVA 0x033F3F60
    public UnityEngine.Rendering.MaterialQuality __Gen_Wrap_404(UnityEngine.Rendering.MaterialQuality P0);
    // 0x060008FE  slot 65535  RVA 0x033F4018
    public int __Gen_Wrap_405(UnityEngine.Rendering.MaterialQuality P0);
    // 0x060008FF  slot 65535  RVA 0x033F40D0
    public UnityEngine.Rendering.MaterialQuality __Gen_Wrap_406(int P0);
    // 0x06000900  slot 65535  RVA 0x033F4188
    public UnityEngine.Rendering.MaterialQuality __Gen_Wrap_407(UnityEngine.Rendering.MaterialQuality P0, UnityEngine.Rendering.MaterialQuality P1);
    // 0x06000901  slot 65535  RVA 0x033F425C
    public void __Gen_Wrap_408(UnityEngine.Rendering.MaterialQuality P0);
    // 0x06000902  slot 65535  RVA 0x033F4304
    public void __Gen_Wrap_409(UnityEngine.Rendering.MaterialQuality P0, object P1);
    // 0x06000903  slot 65535  RVA 0x033F43C8
    public UnityEngine.Keyframe __Gen_Wrap_410(object P0, int P1);
    // 0x06000904  slot 65535  RVA 0x033F44E4
    public UnityEngine.TextureFormat __Gen_Wrap_411();
    // 0x06000905  slot 65535  RVA 0x033F4584
    public UnityEngine.Texture2D __Gen_Wrap_412(object P0);
    // 0x06000906  slot 65535  RVA 0x033F466C
    public int __Gen_Wrap_413(object P0, float P1, float P2);
    // 0x06000907  slot 65535  RVA 0x033F4754
    public int __Gen_Wrap_414(object P0, int P1, UnityEngine.Keyframe P2);
    // 0x06000908  slot 65535  RVA 0x033F4894
    public bool __Gen_Wrap_415(UnityEngine.RectInt P0, uint P1, UnityEngine.RectInt P2, UnityEngine.RectInt P3, UnityEngine.RectInt P4, UnityEngine.RectInt P5);
    // 0x06000909  slot 65535  RVA 0x033F4AB4
    public bool __Gen_Wrap_416(UnityEngine.RectInt P0, uint P1, UnityEngine.RectInt P2, UnityEngine.RectInt P3);
    // 0x0600090A  slot 65535  RVA 0x033F4C5C
    public UnityEngine.Rendering.VolumeProfile __Gen_Wrap_417(object P0);
    // 0x0600090B  slot 65535  RVA 0x033F4D44
    public UnityEngine.Rendering.VolumeManager __Gen_Wrap_418();
    // 0x0600090C  slot 65535  RVA 0x033F4E0C
    public void __Gen_Wrap_419(object P0, object P1, int P2, int P3);
    // 0x0600090D  slot 65535  RVA 0x033F4F00
    public bool __Gen_Wrap_420(System.Reflection.FieldInfo P0);
    // 0x0600090E  slot 65535  RVA 0x033F4FBC
    public int __Gen_Wrap_421(System.Reflection.FieldInfo P0);
    // 0x0600090F  slot 65535  RVA 0x033F5074
    public UnityEngine.Rendering.VolumeParameter __Gen_Wrap_422(System.Reflection.FieldInfo P0);
    // 0x06000910  slot 65535  RVA 0x033F515C
    public System.Collections.Generic.IEnumerable<System.Type> __Gen_Wrap_423(object P0);
    // 0x06000911  slot 65535  RVA 0x033F5244
    public UnityEngine.Rendering.VolumeStack __Gen_Wrap_424(object P0);
    // 0x06000912  slot 65535  RVA 0x033F532C
    public bool __Gen_Wrap_425(System.Type P0);
    // 0x06000913  slot 65535  RVA 0x033F53E8
    public UnityEngine.Rendering.VolumeComponent __Gen_Wrap_426(object P0, object P1);
    // 0x06000914  slot 65535  RVA 0x033F54E4
    public void __Gen_Wrap_427(object P0, object P1, object P2, float P3);
    // 0x06000915  slot 65535  RVA 0x033F55D8
    public System.Collections.Generic.List<UnityEngine.Rendering.Volume> __Gen_Wrap_428(object P0, UnityEngine.LayerMask P1);
    // 0x06000916  slot 65535  RVA 0x033F56F8
    public void __Gen_Wrap_429(object P0, object P1, object P2, UnityEngine.LayerMask P3);
    // 0x06000917  slot 65535  RVA 0x033F5824
    public void __Gen_Wrap_430(object P0, object P1, UnityEngine.LayerMask P2);
    // 0x06000918  slot 65535  RVA 0x033F593C
    public UnityEngine.Rendering.Volume[] __Gen_Wrap_431(object P0, UnityEngine.LayerMask P1);
    // 0x06000919  slot 65535  RVA 0x033F5A5C
    public void __Gen_Wrap_432(UnityEngine.Rendering.VolumeIsolationScope P0);
    // 0x0600091A  slot 65535  RVA 0x033F5B80
    public void __Gen_Wrap_433(object P0, int P1, int P2, float P3);
    // 0x0600091B  slot 65535  RVA 0x033F5C74
    public void __Gen_Wrap_434(object P0, float P1, float P2, float P3);
    // 0x0600091C  slot 65535  RVA 0x033F5D68
    public void __Gen_Wrap_435(object P0, float P1);
    // 0x0600091D  slot 65535  RVA 0x033F5E2C
    public void __Gen_Wrap_436(object P0, UnityEngine.Vector2 P1);
    // 0x0600091E  slot 65535  RVA 0x033F5F34
    public void __Gen_Wrap_437(object P0, UnityEngine.Vector2 P1, UnityEngine.Vector2 P2, float P3);
    // 0x0600091F  slot 65535  RVA 0x033F6088
    public void __Gen_Wrap_438(object P0, UnityEngine.Color P1, UnityEngine.Color P2, float P3);
    // 0x06000920  slot 65535  RVA 0x033F6204
    public void __Gen_Wrap_439(object P0, UnityEngine.Vector3 P1, UnityEngine.Vector3 P2, float P3);
    // 0x06000921  slot 65535  RVA 0x033F6370
    public void __Gen_Wrap_440(object P0, UnityEngine.Vector4 P1, UnityEngine.Vector4 P2, float P3);
    // 0x06000922  slot 65535  RVA 0x033F64EC
    public bool __Gen_Wrap_441(UnityEngine.Rendering.VolumeComponent P0);
    // 0x06000923  slot 65535  RVA 0x033F65A8
    public UnityEngine.Rendering.VolumeComponent __Gen_Wrap_442(object P0, object P1, bool P2);
    // 0x06000924  slot 65535  RVA 0x033F66C0
    public bool __Gen_Wrap_443(string P0);
    // 0x06000925  slot 65535  RVA 0x033F677C
    public UnityEngine.GameObject __Gen_Wrap_444(object P0, bool P1);
    // 0x06000926  slot 65535  RVA 0x033F6878
    public UnityEngine.Light __Gen_Wrap_445(object P0);
    // 0x06000927  slot 65535  RVA 0x033F6960
    public float __Gen_Wrap_446(object P0, object P1);
    // 0x06000928  slot 65535  RVA 0x033F6A34
    public UnityEngine.Rendering.UI.DebugUIHandlerWidget __Gen_Wrap_447(object P0, object P1);
    // 0x06000929  slot 65535  RVA 0x033F6B30
    public void __Gen_Wrap_448(object P0, float P1, bool P2, bool P3, bool P4, bool P5);
    // 0x0600092A  slot 65535  RVA 0x033F6C54
    public System.Collections.IEnumerator __Gen_Wrap_449(object P0);
    // 0x0600092B  slot 65535  RVA 0x033F6D3C
    public void __Gen_Wrap_450(object P0, bool P1, float P2);
    // 0x0600092C  slot 65535  RVA 0x033F6E1C
    public void __Gen_Wrap_451(object P0, bool P1, int P2);
    // 0x0600092D  slot 65535  RVA 0x033F6EF4
    public void __Gen_Wrap_452(object P0, float P1, bool P2, bool P3);
    // 0x0600092E  slot 65535  RVA 0x033F6FE8
    public void __Gen_Wrap_453(object P0, float P1, bool P2, bool P3, bool P4);
    // 0x0600092F  slot 65535  RVA 0x033F70F8
    public void __Gen_Wrap_454(object P0, bool P1, bool P2);
    // 0x06000930  slot 65535  RVA 0x033F71D0
    private static void .cctor();
  }
}

namespace IFix
{
  // token 0x02000124
  public class ILFixInterfaceBridge : IFix.Core.AnonymousStorey
  {
    // 0x040003B1
    int methodId_0;
    // 0x040003B2
    int methodId_1;
    // 0x040003B3
    int methodId_2;
    // 0x040003B4
    int methodId_3;
    // 0x040003B5
    int methodId_4;
    // 0x06000931  slot 4  RVA 0x03CEBB4C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000932  slot 5  RVA 0x03CEBBD0
    private virtual sealed bool MoveNext();
    // 0x06000933  slot 8  RVA 0x03CEBC68
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000934  slot 7  RVA 0x03CEBD24
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000935  slot 6  RVA 0x03CEBDA8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000936  slot 65535  RVA 0x03CEBE64
    public void .ctor(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] methodIdArray, IFix.Core.VirtualMachine virtualMachine);
    // 0x06000937  slot 65535  RVA 0x03CEBF50
    public void RefAsyncBuilderStartMethod();
    // 0x170000F4
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000F5
    public T System.Collections.IEnumerator.Current { get; set; }
  }
}

namespace IFix
{
  // token 0x02000125
  public class WrappersManagerImpl
  {
    // 0x040003B6
    IFix.Core.VirtualMachine virtualMachine;
    // 0x06000938  slot 65535  RVA 0x03996780
    public void .ctor(IFix.Core.VirtualMachine virtualMachine);
    // 0x06000939  slot 65535  RVA 0x039868E8
    public static IFix.ILFixDynamicMethodWrapper GetPatch(int id);
    // 0x0600093A  slot 65535  RVA 0x03986818
    public static bool IsPatched(int id);
    // 0x0600093B  slot 4  RVA 0x039967AC
    public virtual sealed System.Delegate CreateDelegate(System.Type type, int id, object anon);
    // 0x0600093C  slot 6  RVA 0x03996880
    public virtual sealed object CreateWrapper(int id);
    // 0x0600093D  slot 7  RVA 0x039968F8
    public virtual sealed object InitWrapperArray(int len);
    // 0x0600093E  slot 5  RVA 0x03996994
    public virtual sealed IFix.Core.AnonymousStorey CreateBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] slots, IFix.Core.VirtualMachine virtualMachine);
  }
}

namespace IFix
{
  // token 0x02000126
  public sealed enum IDMAP0
  {
    // 0x040003B7
    int value__;
    // 0x040003B8
    IFix.IDMAP0 SceneRenderPipeline-OnEnable0;
    // 0x040003B9
    IFix.IDMAP0 SceneRenderPipeline-OnValidate0;
    // 0x040003BA
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RendererListDesc-IsValid0;
    // 0x040003BB
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RendererList-Create0;
    // 0x040003BC
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-get_instance0;
    // 0x040003BD
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-OnPanelDirty0;
    // 0x040003BE
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-UpdateReadOnlyCollection0;
    // 0x040003BF
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RemovePanel0;
    // 0x040003C0
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-GetPanel0;
    // 0x040003C1
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphDebugParams-RegisterDebug0;
    // 0x040003C2
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RemovePanel1;
    // 0x040003C3
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphDebugParams-UnRegisterDebug0;
    // 0x040003C4
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphDebugData-Clear0;
    // 0x040003C5
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-get_defaultResources0;
    // 0x040003C6
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Remove0;
    // 0x040003C7
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-Destroy0;
    // 0x040003C8
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-Release0;
    // 0x040003C9
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Release0;
    // 0x040003CA
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Release0;
    // 0x040003CB
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-Cleanup0;
    // 0x040003CC
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphDefaultResources-Cleanup0;
    // 0x040003CD
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-Cleanup0;
    // 0x040003CE
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetDebugData0;
    // 0x040003CF
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-PurgeUnusedResources0;
    // 0x040003D0
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-EndFrame0;
    // 0x040003D1
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ImportTexture0;
    // 0x040003D2
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ImportTexture0;
    // 0x040003D3
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-SetTexture0;
    // 0x040003D4
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc0;
    // 0x040003D5
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc0;
    // 0x040003D6
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ImportBackbuffer0;
    // 0x040003D7
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ImportBackbuffer0;
    // 0x040003D8
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ValidateTextureDesc0;
    // 0x040003D9
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CreateTexture0;
    // 0x040003DA
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CreateTexture0;
    // 0x040003DB
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ResourceHandle-get_index0;
    // 0x040003DC
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ResourceHandle-op_Implicit0;
    // 0x040003DD
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetTextureResourceDesc0;
    // 0x040003DE
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CreateTexture1;
    // 0x040003DF
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ResourceHandle-IsValid0;
    // 0x040003E0
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureHandle-IsValid0;
    // 0x040003E1
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CreateTextureIfInvalid0;
    // 0x040003E2
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetTextureDesc0;
    // 0x040003E3
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ValidateRendererListDesc0;
    // 0x040003E4
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CreateRendererList0;
    // 0x040003E5
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CreateRendererList0;
    // 0x040003E6
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ImportComputeBuffer0;
    // 0x040003E7
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ImportComputeBuffer0;
    // 0x040003E8
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ValidateComputeBufferDesc0;
    // 0x040003E9
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CreateComputeBuffer0;
    // 0x040003EA
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CreateComputeBuffer0;
    // 0x040003EB
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetComputeBufferResourceDesc0;
    // 0x040003EC
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CreateComputeBuffer1;
    // 0x040003ED
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetComputeBufferDesc0;
    // 0x040003EE
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogger-Initialize0;
    // 0x040003EF
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ResourceHandle-NewFrame0;
    // 0x040003F0
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-set_current0;
    // 0x040003F1
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-BeginRender0;
    // 0x040003F2
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-get_useTexArray0;
    // 0x040003F3
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetClearTexture0;
    // 0x040003F4
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetMagentaTexture0;
    // 0x040003F5
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetBlackTexture0;
    // 0x040003F6
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetBlackTextureArray0;
    // 0x040003F7
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetBlackUIntTexture0;
    // 0x040003F8
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetBlackTexture3D0;
    // 0x040003F9
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-GetWhiteTexture0;
    // 0x040003FA
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphDefaultResources-InitializeForRendering0;
    // 0x040003FB
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogger-LogLine0;
    // 0x040003FC
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-LogFrameInformation0;
    // 0x040003FD
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-Begin0;
    // 0x040003FE
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetTextureResourceCount0;
    // 0x040003FF
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CompiledResourceInfo-Reset0;
    // 0x04000400
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-InitResourceInfosData0;
    // 0x04000401
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetComputeBufferResourceCount0;
    // 0x04000402
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CompiledPassInfo-Reset0;
    // 0x04000403
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-InitializeCompilationData0;
    // 0x04000404
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CheckHandleValidity0;
    // 0x04000405
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CheckHandleValidity1;
    // 0x04000406
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ResourceHandle-get_iType0;
    // 0x04000407
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IsResourceImported0;
    // 0x04000408
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CountReferences0;
    // 0x04000409
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CompiledPassInfo-get_allowPassCulling0;
    // 0x0400040A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogger-DecrementIndentation0;
    // 0x0400040B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogIndent-Dispose0;
    // 0x0400040C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogIndent-Dispose1;
    // 0x0400040D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-LogCulledPasses0;
    // 0x0400040E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CullUnusedPasses0;
    // 0x0400040F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetLatestProducerIndex0;
    // 0x04000410
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-UpdatePassSynchronization0;
    // 0x04000411
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-UpdateResourceSynchronization0;
    // 0x04000412
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetFirstValidWriteIndex0;
    // 0x04000413
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetLatestValidReadIndex0;
    // 0x04000414
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetLatestValidWriteIndex0;
    // 0x04000415
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RendererListHandle-op_Implicit0;
    // 0x04000416
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CreateRendererLists0;
    // 0x04000417
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-UpdateResourceAllocationAndSynchronization0;
    // 0x04000418
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-LogRendererListsCreation0;
    // 0x04000419
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CompileRenderGraph0;
    // 0x0400041A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-LogRenderPassBegin0;
    // 0x0400041B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureDesc-GetHashCode0;
    // 0x0400041C
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetRenderTargetAutoName0;
    // 0x0400041D
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetRenderTargetAutoName1;
    // 0x0400041E
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetRenderTargetAutoName2;
    // 0x0400041F
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-SetRenderTexture0;
    // 0x04000420
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc1;
    // 0x04000421
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc1;
    // 0x04000422
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-GetMaxWidth0;
    // 0x04000423
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-GetMaxHeight0;
    // 0x04000424
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-AllocAutoSizedRenderTexture0;
    // 0x04000425
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc2;
    // 0x04000426
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc2;
    // 0x04000427
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-GetMaxWidth1;
    // 0x04000428
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-GetMaxHeight1;
    // 0x04000429
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc3;
    // 0x0400042A
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc3;
    // 0x0400042B
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-SwitchToFastMemory0;
    // 0x0400042C
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-get_rt0;
    // 0x0400042D
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-FixupDepthSlice0;
    // 0x0400042E
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-get_nameID0;
    // 0x0400042F
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-op_Implicit0;
    // 0x04000430
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-get_rtHandleProperties0;
    // 0x04000431
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-get_rtHandleProperties0;
    // 0x04000432
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-GetScaledSize0;
    // 0x04000433
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetViewport0;
    // 0x04000434
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-ClearRenderTarget0;
    // 0x04000435
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetViewportAndClear0;
    // 0x04000436
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget0;
    // 0x04000437
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingScope-Dispose0;
    // 0x04000438
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-LogTextureCreation0;
    // 0x04000439
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CreateAndClearTexture0;
    // 0x0400043A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferDesc-GetHashCode0;
    // 0x0400043B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-LogComputeBufferCreation0;
    // 0x0400043C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-CreateComputeBuffer1;
    // 0x0400043D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetTextureResource0;
    // 0x0400043E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetTexture0;
    // 0x0400043F
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget1;
    // 0x04000440
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget2;
    // 0x04000441
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-FixupDepthSlice1;
    // 0x04000442
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget3;
    // 0x04000443
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget4;
    // 0x04000444
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget5;
    // 0x04000445
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget6;
    // 0x04000446
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget7;
    // 0x04000447
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-PreRenderPassSetRenderTargets0;
    // 0x04000448
    IFix.IDMAP0 UnityEngine-Rendering-CommandBufferPool-Get0;
    // 0x04000449
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-PreRenderPassExecute0;
    // 0x0400044A
    IFix.IDMAP0 UnityEngine-Rendering-CommandBufferPool-Release0;
    // 0x0400044B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphObjectPool-ReleaseAllTempAlloc0;
    // 0x0400044C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-LogTextureRelease0;
    // 0x0400044D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ReleaseTexture0;
    // 0x0400044E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-LogComputeBufferRelease0;
    // 0x0400044F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ReleaseComputeBuffer0;
    // 0x04000450
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-PostRenderPassExecute0;
    // 0x04000451
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ExecuteCompiledPass0;
    // 0x04000452
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ExecuteRenderGraph0;
    // 0x04000453
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IRenderGraphResource-GetName0;
    // 0x04000454
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetResourceName0;
    // 0x04000455
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IsResourceImported1;
    // 0x04000456
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-UpdateImportedResourceLifeTime0;
    // 0x04000457
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GenerateDebugData0;
    // 0x04000458
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ReleaseImmediateModeResources0;
    // 0x04000459
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ClearRenderPasses0;
    // 0x0400045A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-LogResources0;
    // 0x0400045B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-Clear0;
    // 0x0400045C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ClearCompiledGraph0;
    // 0x0400045D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogger-GetLog0;
    // 0x0400045E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-EndRender0;
    // 0x0400045F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-InvalidateContext0;
    // 0x04000460
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-Execute0;
    // 0x04000461
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-AllowPassCulling0;
    // 0x04000462
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-AllowPassCulling0;
    // 0x04000463
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-GenerateDebugData0;
    // 0x04000464
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-GenerateDebugData0;
    // 0x04000465
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-Begin0;
    // 0x04000466
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-End0;
    // 0x04000467
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IRenderGraphResource-IsCreated0;
    // 0x04000468
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IsResourceCreated0;
    // 0x04000469
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IsRendererListCreated0;
    // 0x0400046A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CompilePassImmediatly0;
    // 0x0400046B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-ExecutePassImmediatly0;
    // 0x0400046C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-OnPassAdded0;
    // 0x0400046D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-Dispose0;
    // 0x0400046E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-Dispose1;
    // 0x0400046F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-BeginProfilingSampler0;
    // 0x04000470
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-EndProfilingSampler0;
    // 0x04000471
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetRegisteredRenderGraphs0;
    // 0x04000472
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetCompiledPassInfos0;
    // 0x04000473
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-CullOutputlessPasses0;
    // 0x04000474
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraph-GetDefaultProfilingSampler0;
    // 0x04000475
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphProfilingScope-Dispose0;
    // 0x04000476
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphProfilingScope-Dispose1;
    // 0x04000477
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-CheckResource0;
    // 0x04000478
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IRenderGraphResource-IncrementWriteCount0;
    // 0x04000479
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IncrementWriteCount0;
    // 0x0400047A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-AddResourceWrite0;
    // 0x0400047B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-SetColorBuffer0;
    // 0x0400047C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-UseColorBuffer0;
    // 0x0400047D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-AddResourceRead0;
    // 0x0400047E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-SetDepthBuffer0;
    // 0x0400047F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-UseDepthBuffer0;
    // 0x04000480
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IRenderGraphResource-NeedsFallBack0;
    // 0x04000481
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-TextureNeedsFallback0;
    // 0x04000482
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-get_dimension0;
    // 0x04000483
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-ReadTexture0;
    // 0x04000484
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-WriteTexture0;
    // 0x04000485
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-ReadWriteTexture0;
    // 0x04000486
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-AddTransientResource0;
    // 0x04000487
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-CreateTransientTexture0;
    // 0x04000488
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-CreateTransientTexture1;
    // 0x04000489
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-UseRendererList0;
    // 0x0400048A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-UseRendererList0;
    // 0x0400048B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-ReadComputeBuffer0;
    // 0x0400048C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-WriteComputeBuffer0;
    // 0x0400048D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-CreateTransientComputeBuffer0;
    // 0x0400048E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-CreateTransientComputeBuffer1;
    // 0x0400048F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-EnableAsyncCompute0;
    // 0x04000490
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphBuilder-EnableAsyncCompute0;
    // 0x04000491
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphLogger-IncrementIndentation0;
    // 0x04000492
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphObjectPool-GetTempMaterialPropertyBlock0;
    // 0x04000493
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureHandle-get_nullHandle0;
    // 0x04000494
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphPass-Clear0;
    // 0x04000495
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TexturePool-ReleaseInternalResource0;
    // 0x04000496
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TexturePool-GetResourceName0;
    // 0x04000497
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TexturePool-GetResourceSize0;
    // 0x04000498
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TexturePool-GetResourceTypeName0;
    // 0x04000499
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TexturePool-PurgeUnusedResources0;
    // 0x0400049A
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferPool-ReleaseInternalResource0;
    // 0x0400049B
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferPool-GetResourceName0;
    // 0x0400049C
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferPool-GetResourceSize0;
    // 0x0400049D
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferPool-GetResourceTypeName0;
    // 0x0400049E
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferPool-PurgeUnusedResources0;
    // 0x0400049F
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-get_current0;
    // 0x040004A0
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RendererListHandle-IsValid0;
    // 0x040004A1
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetRendererList0;
    // 0x040004A2
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferHandle-IsValid0;
    // 0x040004A3
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetComputeBufferResource0;
    // 0x040004A4
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetComputeBuffer0;
    // 0x040004A5
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetResourceName1;
    // 0x040004A6
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-GetResourceTransientIndex0;
    // 0x040004A7
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-IRenderGraphResource-Reset0;
    // 0x040004A8
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-get_name0;
    // 0x040004A9
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-TextureResource-GetName0;
    // 0x040004AA
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RenderGraphResourceRegistry-ComputeBufferResource-GetName0;
    // 0x040004AB
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureHandle-op_Implicit0;
    // 0x040004AC
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureHandle-op_Implicit1;
    // 0x040004AD
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-op_Implicit1;
    // 0x040004AE
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureHandle-op_Implicit2;
    // 0x040004AF
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferHandle-get_nullHandle0;
    // 0x040004B0
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-ComputeBufferHandle-op_Implicit0;
    // 0x040004B1
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-RendererListHandle-op_Implicit1;
    // 0x040004B2
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-get_slices0;
    // 0x040004B3
    IFix.IDMAP0 UnityEngine-Experimental-Rendering-RenderGraphModule-TextureDesc-InitDefaultValues0;
    // 0x040004B4
    IFix.IDMAP0 UnityEngine-Rendering-CameraSwitcher-GetCameraCount0;
    // 0x040004B5
    IFix.IDMAP0 UnityEngine-Rendering-CameraSwitcher-GetNextCamera0;
    // 0x040004B6
    IFix.IDMAP0 UnityEngine-Rendering-CameraSwitcher-SetCameraIndex0;
    // 0x040004B7
    IFix.IDMAP0 UnityEngine-Rendering-CameraSwitcher-OnEnable0;
    // 0x040004B8
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-get_panel0;
    // 0x040004B9
    IFix.IDMAP0 UnityEngine-Rendering-CameraSwitcher-OnDisable0;
    // 0x040004BA
    IFix.IDMAP0 UnityEngine-Rendering-FreeCamera-RegisterInputs0;
    // 0x040004BB
    IFix.IDMAP0 UnityEngine-Rendering-FreeCamera-OnEnable0;
    // 0x040004BC
    IFix.IDMAP0 UnityEngine-Rendering-FreeCamera-UpdateInputs0;
    // 0x040004BD
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-get_displayRuntimeUI0;
    // 0x040004BE
    IFix.IDMAP0 UnityEngine-Rendering-FreeCamera-Update0;
    // 0x040004BF
    IFix.IDMAP0 UnityEngine-Rendering-CommandBufferPool-Get1;
    // 0x040004C0
    IFix.IDMAP0 UnityEngine-Rendering-ConstantBuffer-ReleaseAll0;
    // 0x040004C1
    IFix.IDMAP0 UnityEngine-Rendering-ConstantBuffer-Register0;
    // 0x040004C2
    IFix.IDMAP0 UnityEngine-Rendering-CoreUnsafeUtils-QuickSort0;
    // 0x040004C3
    IFix.IDMAP0 UnityEngine-Rendering-CoreUnsafeUtils-HaveDuplicates0;
    // 0x040004C4
    IFix.IDMAP0 UnityEngine-Rendering-CoreUnsafeUtils-FixedBufferStringQueue-TryPush0;
    // 0x040004C5
    IFix.IDMAP0 UnityEngine-Rendering-CoreUnsafeUtils-FixedBufferStringQueue-TryPop0;
    // 0x040004C6
    IFix.IDMAP0 UnityEngine-Rendering-CoreUnsafeUtils-FixedBufferStringQueue-Clear0;
    // 0x040004C7
    IFix.IDMAP0 UnityEngine-Rendering-CoreUnsafeUtils-UintKeyGetter-Get0;
    // 0x040004C8
    IFix.IDMAP0 UnityEngine-Rendering-DeviceConfigHandler-get_instance0;
    // 0x040004C9
    IFix.IDMAP0 UnityEngine-Rendering-DeviceConfigHandler-Init0;
    // 0x040004CA
    IFix.IDMAP0 UnityEngine-Rendering-DeviceConfigHandler-GetDeviceResolution0;
    // 0x040004CB
    IFix.IDMAP0 UnityEngine-Rendering-DeviceConfigHandler-GetOutputSizeClampValue0;
    // 0x040004CC
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-get_instance0;
    // 0x040004CD
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-DefaultDynamicResMethod0;
    // 0x040004CE
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-ProcessSettings0;
    // 0x040004CF
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-SetDynamicResScaler0;
    // 0x040004D0
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-SetCurrentCameraRequest0;
    // 0x040004D1
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-Update0;
    // 0x040004D2
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-SoftwareDynamicResIsEnabled0;
    // 0x040004D3
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-HardwareDynamicResIsEnabled0;
    // 0x040004D4
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-RequestsHardwareDynamicResolution0;
    // 0x040004D5
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-DynamicResolutionEnabled0;
    // 0x040004D6
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-ForceSoftwareFallback0;
    // 0x040004D7
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-GetScaledSize0;
    // 0x040004D8
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-GetCurrentScale0;
    // 0x040004D9
    IFix.IDMAP0 UnityEngine-Rendering-DynamicResolutionHandler-GetLastScaledSize0;
    // 0x040004DA
    IFix.IDMAP0 UnityEngine-Rendering-GlobalDynamicResolutionSettings-NewDefault0;
    // 0x040004DB
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_eyeTextureResolutionScale0;
    // 0x040004DC
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-set_eyeTextureResolutionScale0;
    // 0x040004DD
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_renderViewportScale0;
    // 0x040004DE
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_enabled0;
    // 0x040004DF
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_isDeviceActive0;
    // 0x040004E0
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_loadedDeviceName0;
    // 0x040004E1
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_supportedDevices0;
    // 0x040004E2
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_stereoRenderingMode0;
    // 0x040004E3
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_eyeTextureDesc0;
    // 0x040004E4
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_eyeTextureWidth0;
    // 0x040004E5
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphics-get_eyeTextureHeight0;
    // 0x040004E6
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-AddAction0;
    // 0x040004E7
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RegisterActions0;
    // 0x040004E8
    IFix.IDMAP0 UnityEngine-Rendering-DebugActionState-Trigger0;
    // 0x040004E9
    IFix.IDMAP0 UnityEngine-Rendering-DebugActionState-TriggerWithButton0;
    // 0x040004EA
    IFix.IDMAP0 UnityEngine-Rendering-DebugActionState-TriggerWithAxis0;
    // 0x040004EB
    IFix.IDMAP0 UnityEngine-Rendering-DebugActionState-TriggerWithKey0;
    // 0x040004EC
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-SampleAction0;
    // 0x040004ED
    IFix.IDMAP0 UnityEngine-Rendering-DebugActionState-Reset0;
    // 0x040004EE
    IFix.IDMAP0 UnityEngine-Rendering-DebugActionState-Update0;
    // 0x040004EF
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-UpdateAction0;
    // 0x040004F0
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-UpdateActions0;
    // 0x040004F1
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-GetAction0;
    // 0x040004F2
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RegisterInputs0;
    // 0x040004F3
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-get_panels0;
    // 0x040004F4
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-get_displayEditorUI0;
    // 0x040004F5
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-ToggleEditorUI0;
    // 0x040004F6
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-set_displayRuntimeUI0;
    // 0x040004F7
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-get_displayPersistentRuntimeUI0;
    // 0x040004F8
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-CheckPersistentCanvas0;
    // 0x040004F9
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-set_displayPersistentRuntimeUI0;
    // 0x040004FA
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RefreshEditor0;
    // 0x040004FB
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-GetState0;
    // 0x040004FC
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-get_isEditorOnly0;
    // 0x040004FD
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-get_isEditorOnly0;
    // 0x040004FE
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPanel-SetPanel0;
    // 0x040004FF
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-SetWidget0;
    // 0x04000500
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-Traverse0;
    // 0x04000501
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-GetWidget0;
    // 0x04000502
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerContainer-GetActiveChildren0;
    // 0x04000503
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerContainer-GetFirstItem0;
    // 0x04000504
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPanel-GetFirstItem0;
    // 0x04000505
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-OnDeselection0;
    // 0x04000506
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-OnSelection0;
    // 0x04000507
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-Next0;
    // 0x04000508
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-SelectNextItem0;
    // 0x04000509
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-Previous0;
    // 0x0400050A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-SelectPreviousItem0;
    // 0x0400050B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-ChangeSelection0;
    // 0x0400050C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-ActivatePanel0;
    // 0x0400050D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-Rebuild0;
    // 0x0400050E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-ResetAllHierarchy0;
    // 0x0400050F
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-ReDrawOnScreenDebug0;
    // 0x04000510
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-Reset0;
    // 0x04000511
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RegisterData0;
    // 0x04000512
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-UnregisterData0;
    // 0x04000513
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-RegisterRootCanvas0;
    // 0x04000514
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-ChangeSelection0;
    // 0x04000515
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPersistentCanvas-Toggle0;
    // 0x04000516
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-TogglePersistent0;
    // 0x04000517
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-GetItem0;
    // 0x04000518
    IFix.IDMAP0 UnityEngine-Rendering-DebugManager-GetItem1;
    // 0x04000519
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-get_instance0;
    // 0x0400051A
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-BuildSphere0;
    // 0x0400051B
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-BuildBox0;
    // 0x0400051C
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-BuildCone0;
    // 0x0400051D
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-BuildPyramid0;
    // 0x0400051E
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-BuildShapes0;
    // 0x0400051F
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-RebuildResources0;
    // 0x04000520
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-RequestSphereMesh0;
    // 0x04000521
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-RequestBoxMesh0;
    // 0x04000522
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-RequestConeMesh0;
    // 0x04000523
    IFix.IDMAP0 UnityEngine-Rendering-DebugShapes-RequestPyramidMesh0;
    // 0x04000524
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Container-get_panel0;
    // 0x04000525
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-set_panel0;
    // 0x04000526
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Container-set_panel0;
    // 0x04000527
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-GenerateQueryPath0;
    // 0x04000528
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Container-GenerateQueryPath0;
    // 0x04000529
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-set_parent0;
    // 0x0400052A
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-SetDirty0;
    // 0x0400052B
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Container-OnItemAdded0;
    // 0x0400052C
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Container-OnItemRemoved0;
    // 0x0400052D
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Container-GetHashCode0;
    // 0x0400052E
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Foldout-get_isReadOnly0;
    // 0x0400052F
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Foldout-GetValue0;
    // 0x04000530
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Foldout-UnityEngine.Rendering.DebugUI.IValueField.GetValue0;
    // 0x04000531
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Foldout-SetValue0;
    // 0x04000532
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Foldout-SetValue1;
    // 0x04000533
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Foldout-ValidateValue0;
    // 0x04000534
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Table-get_VisibleColumns0;
    // 0x04000535
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Table-SetColumnVisibility0;
    // 0x04000536
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Table-GetColumnVisibility0;
    // 0x04000537
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Table-OnItemAdded0;
    // 0x04000538
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Table-OnItemRemoved0;
    // 0x04000539
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-HistoryBoolField-get_historyDepth0;
    // 0x0400053A
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-HistoryBoolField-GetHistoryValue0;
    // 0x0400053B
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-IntField-ValidateValue0;
    // 0x0400053C
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-UIntField-ValidateValue0;
    // 0x0400053D
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-FloatField-ValidateValue0;
    // 0x0400053E
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-EnumField-get_currentIndex0;
    // 0x0400053F
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-EnumField-set_currentIndex0;
    // 0x04000540
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-EnumField-InitIndexes0;
    // 0x04000541
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-EnumField-InitQuickSeparators0;
    // 0x04000542
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-EnumField-set_autoEnum0;
    // 0x04000543
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-HistoryEnumField-get_historyDepth0;
    // 0x04000544
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-HistoryEnumField-GetHistoryValue0;
    // 0x04000545
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-BitField-set_enumType0;
    // 0x04000546
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-BitField-get_enumType0;
    // 0x04000547
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-ColorField-ValidateValue0;
    // 0x04000548
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-get_queryPath0;
    // 0x04000549
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-get_isRuntimeOnly0;
    // 0x0400054A
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-get_isInactiveInEditor0;
    // 0x0400054B
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-get_editorForceUpdate0;
    // 0x0400054C
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-OnItemAdded0;
    // 0x0400054D
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-OnItemRemoved0;
    // 0x0400054E
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-GetHashCode0;
    // 0x0400054F
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Panel-System.IComparable<UnityEngine.Rendering.DebugUI.Panel>.CompareTo0;
    // 0x04000550
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-get_parent0;
    // 0x04000551
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-get_isRuntimeOnly0;
    // 0x04000552
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-get_isInactiveInEditor0;
    // 0x04000553
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Widget-GetHashCode0;
    // 0x04000554
    IFix.IDMAP0 UnityEngine-Rendering-DebugUI-Value-GetValue0;
    // 0x04000555
    IFix.IDMAP0 UnityEngine-Rendering-DebugUpdater-RuntimeInit0;
    // 0x04000556
    IFix.IDMAP0 UnityEngine-Rendering-DebugUpdater-Update0;
    // 0x04000557
    IFix.IDMAP0 UnityEngine-Rendering-MousePositionDebug-get_instance0;
    // 0x04000558
    IFix.IDMAP0 UnityEngine-Rendering-MousePositionDebug-Build0;
    // 0x04000559
    IFix.IDMAP0 UnityEngine-Rendering-MousePositionDebug-Cleanup0;
    // 0x0400055A
    IFix.IDMAP0 UnityEngine-Rendering-MousePositionDebug-GetInputMousePosition0;
    // 0x0400055B
    IFix.IDMAP0 UnityEngine-Rendering-MousePositionDebug-GetMousePosition0;
    // 0x0400055C
    IFix.IDMAP0 UnityEngine-Rendering-MousePositionDebug-GetMouseClickPosition0;
    // 0x0400055D
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-IsValid0;
    // 0x0400055E
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-set_enableRecording0;
    // 0x0400055F
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-get_gpuElapsedTime0;
    // 0x04000560
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-get_gpuSampleCount0;
    // 0x04000561
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-get_cpuElapsedTime0;
    // 0x04000562
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-get_cpuSampleCount0;
    // 0x04000563
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-get_inlineCpuElapsedTime0;
    // 0x04000564
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSampler-get_inlineCpuSampleCount0;
    // 0x04000565
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSample-Dispose0;
    // 0x04000566
    IFix.IDMAP0 UnityEngine-Rendering-ProfilingSample-Dispose1;
    // 0x04000567
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-get_maxWidth0;
    // 0x04000568
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-get_maxHeight0;
    // 0x04000569
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-get_rtHandleProperties0;
    // 0x0400056A
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-GetFrameRT0;
    // 0x0400056B
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-DemandResize0;
    // 0x0400056C
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-SwitchResizeMode0;
    // 0x0400056D
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-AllocBuffer0;
    // 0x0400056E
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-ReleaseBuffer0;
    // 0x0400056F
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-Swap0;
    // 0x04000570
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Resize0;
    // 0x04000571
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-SetReferenceSize0;
    // 0x04000572
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-SetReferenceSize1;
    // 0x04000573
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-SwapAndSetReferenceSize0;
    // 0x04000574
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-SetMaxResolution0;
    // 0x04000575
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-ResetReferenceSize0;
    // 0x04000576
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-ResetReferenceSize0;
    // 0x04000577
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-ReleaseAll0;
    // 0x04000578
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Dispose0;
    // 0x04000579
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Dispose1;
    // 0x0400057A
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-Dispose0;
    // 0x0400057B
    IFix.IDMAP0 UnityEngine-Rendering-BufferedRTHandleSystem-Dispose1;
    // 0x0400057C
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-get_mipPadding0;
    // 0x0400057D
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-GetTexturePadding0;
    // 0x0400057E
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-PreviousPowerOfTwo0;
    // 0x0400057F
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-TextureSizeToPowerOfTwo0;
    // 0x04000580
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-GetPowerOfTwoTextureSize0;
    // 0x04000581
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-GetPayloadScaleOffset0;
    // 0x04000582
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-GetPayloadScaleOffset1;
    // 0x04000583
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-GetTextureMipmapCount0;
    // 0x04000584
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-GetBlitMaterial0;
    // 0x04000585
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitQuadWithPadding0;
    // 0x04000586
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitQuadWithPaddingMultiply0;
    // 0x04000587
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitOctahedralWithPadding0;
    // 0x04000588
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitOctahedralWithPaddingMultiply0;
    // 0x04000589
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-Blit2DTexture0;
    // 0x0400058A
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-Is2D0;
    // 0x0400058B
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-MarkGPUTextureValid0;
    // 0x0400058C
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-BlitTexture0;
    // 0x0400058D
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-BlitTextureMultiply0;
    // 0x0400058E
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-BlitOctahedralTextureMultiply0;
    // 0x0400058F
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-GetTextureID0;
    // 0x04000590
    IFix.IDMAP0 UnityEngine-Rendering-AtlasAllocator-AtlasNode-Allocate0;
    // 0x04000591
    IFix.IDMAP0 UnityEngine-Rendering-AtlasAllocator-Allocate0;
    // 0x04000592
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-MarkGPUTextureInvalid0;
    // 0x04000593
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-AllocateTextureWithoutBlit0;
    // 0x04000594
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitQuad0;
    // 0x04000595
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitCubeToOctahedral2DQuad0;
    // 0x04000596
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-BlitCubeToOctahedral2DQuadMultiply0;
    // 0x04000597
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-Blit2DTexture0;
    // 0x04000598
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-GetTextureHash0;
    // 0x04000599
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-BlitTexture0;
    // 0x0400059A
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-BlitCubeTexture2D0;
    // 0x0400059B
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-AllocateTexture0;
    // 0x0400059C
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-AllocateTexture0;
    // 0x0400059D
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-ResetRequestedTexture0;
    // 0x0400059E
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-GetCachedTextureSize0;
    // 0x0400059F
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-IsCached0;
    // 0x040005A0
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-ReserveSpace0;
    // 0x040005A1
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-ReserveSpace1;
    // 0x040005A2
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-ReserveSpace2;
    // 0x040005A3
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-GetTextureID1;
    // 0x040005A4
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-ReserveSpace3;
    // 0x040005A5
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-GetApproxCacheSizeInByte0;
    // 0x040005A6
    IFix.IDMAP0 UnityEngine-Rendering-PowerOfTwoTextureAtlas-GetMaxCacheSizeForWeightInByte0;
    // 0x040005A7
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-get_isMSAAEnabled0;
    // 0x040005A8
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-op_Implicit2;
    // 0x040005A9
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-SetTexture1;
    // 0x040005AA
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-CopyToFastMemory0;
    // 0x040005AB
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-SwitchOutFastMemory0;
    // 0x040005AC
    IFix.IDMAP0 UnityEngine-Rendering-RTHandle-ChangeName0;
    // 0x040005AD
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Initialize0;
    // 0x040005AE
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-SetHardwareDynamicResolutionState0;
    // 0x040005AF
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc4;
    // 0x040005B0
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc5;
    // 0x040005B1
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc6;
    // 0x040005B2
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-Alloc7;
    // 0x040005B3
    IFix.IDMAP0 UnityEngine-Rendering-RTHandleSystem-DumpRTInfo0;
    // 0x040005B4
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-GetMaxWidth0;
    // 0x040005B5
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-GetMaxHeight0;
    // 0x040005B6
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-GetResolution0;
    // 0x040005B7
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-GetResolution1;
    // 0x040005B8
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-get_rtHandleProperties0;
    // 0x040005B9
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc4;
    // 0x040005BA
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc5;
    // 0x040005BB
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc6;
    // 0x040005BC
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Alloc7;
    // 0x040005BD
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-Initialize0;
    // 0x040005BE
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-SetHardwareDynamicResolutionState0;
    // 0x040005BF
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-SetReferenceSize0;
    // 0x040005C0
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-ResetReferenceSize0;
    // 0x040005C1
    IFix.IDMAP0 UnityEngine-Rendering-RTHandles-ResetPipelineScale0;
    // 0x040005C2
    IFix.IDMAP0 UnityEngine-Rendering-AtlasAllocator-AtlasNode-Release0;
    // 0x040005C3
    IFix.IDMAP0 UnityEngine-Rendering-AtlasAllocator-Reset0;
    // 0x040005C4
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-get_AtlasTexture0;
    // 0x040005C5
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-ResetAllocator0;
    // 0x040005C6
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-Release0;
    // 0x040005C7
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-ClearTarget0;
    // 0x040005C8
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-BlitCubeTexture2DMultiply0;
    // 0x040005C9
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-GetTextureHash1;
    // 0x040005CA
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-AllocateCubeTexture0;
    // 0x040005CB
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-AllocateTextureWithoutBlit1;
    // 0x040005CC
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-IsCached1;
    // 0x040005CD
    IFix.IDMAP0 UnityEngine-Rendering-Texture2DAtlas-IsCached2;
    // 0x040005CE
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-set_maxViews0;
    // 0x040005CF
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-CreateBlackUIntTextureArray0;
    // 0x040005D0
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-CreateBlackUintTexture0;
    // 0x040005D1
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-CreateTexture2DArrayFromTexture2D0;
    // 0x040005D2
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-CreateBlackTexture3D0;
    // 0x040005D3
    IFix.IDMAP0 UnityEngine-Rendering-TextureXR-Initialize0;
    // 0x040005D4
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-get_capacity0;
    // 0x040005D5
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-get_allFalse0;
    // 0x040005D6
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-get_allTrue0;
    // 0x040005D7
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-get_humanizedData0;
    // 0x040005D8
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Get80;
    // 0x040005D9
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-get_Item0;
    // 0x040005DA
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Set80;
    // 0x040005DB
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-set_Item0;
    // 0x040005DC
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-op_OnesComplement0;
    // 0x040005DD
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-op_BitwiseOr0;
    // 0x040005DE
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-op_BitwiseAnd0;
    // 0x040005DF
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-BitAnd0;
    // 0x040005E0
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-BitOr0;
    // 0x040005E1
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-BitNot0;
    // 0x040005E2
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-op_Equality0;
    // 0x040005E3
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-op_Inequality0;
    // 0x040005E4
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-Equals0;
    // 0x040005E5
    IFix.IDMAP0 UnityEngine-Rendering-BitArray8-GetHashCode0;
    // 0x040005E6
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-get_capacity0;
    // 0x040005E7
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-get_allFalse0;
    // 0x040005E8
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-get_allTrue0;
    // 0x040005E9
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-get_humanizedData0;
    // 0x040005EA
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Get160;
    // 0x040005EB
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-get_Item0;
    // 0x040005EC
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Set160;
    // 0x040005ED
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-set_Item0;
    // 0x040005EE
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-op_OnesComplement0;
    // 0x040005EF
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-op_BitwiseOr0;
    // 0x040005F0
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-op_BitwiseAnd0;
    // 0x040005F1
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-BitAnd0;
    // 0x040005F2
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-BitOr0;
    // 0x040005F3
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-BitNot0;
    // 0x040005F4
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-op_Equality0;
    // 0x040005F5
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-op_Inequality0;
    // 0x040005F6
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-Equals0;
    // 0x040005F7
    IFix.IDMAP0 UnityEngine-Rendering-BitArray16-GetHashCode0;
    // 0x040005F8
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-get_capacity0;
    // 0x040005F9
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-get_allFalse0;
    // 0x040005FA
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-get_allTrue0;
    // 0x040005FB
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-get_humanizedVersion0;
    // 0x040005FC
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-get_humanizedData0;
    // 0x040005FD
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Get320;
    // 0x040005FE
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-get_Item0;
    // 0x040005FF
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Set320;
    // 0x04000600
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-set_Item0;
    // 0x04000601
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-op_BitwiseAnd0;
    // 0x04000602
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-BitAnd0;
    // 0x04000603
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-op_BitwiseOr0;
    // 0x04000604
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-BitOr0;
    // 0x04000605
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-op_OnesComplement0;
    // 0x04000606
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-BitNot0;
    // 0x04000607
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-op_Equality0;
    // 0x04000608
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-op_Inequality0;
    // 0x04000609
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-Equals0;
    // 0x0400060A
    IFix.IDMAP0 UnityEngine-Rendering-BitArray32-GetHashCode0;
    // 0x0400060B
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-get_capacity0;
    // 0x0400060C
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-get_allFalse0;
    // 0x0400060D
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-get_allTrue0;
    // 0x0400060E
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-get_humanizedData0;
    // 0x0400060F
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Get640;
    // 0x04000610
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-get_Item0;
    // 0x04000611
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Set640;
    // 0x04000612
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-set_Item0;
    // 0x04000613
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-op_OnesComplement0;
    // 0x04000614
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-op_BitwiseOr0;
    // 0x04000615
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-op_BitwiseAnd0;
    // 0x04000616
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-BitAnd0;
    // 0x04000617
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-BitOr0;
    // 0x04000618
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-BitNot0;
    // 0x04000619
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-op_Equality0;
    // 0x0400061A
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-op_Inequality0;
    // 0x0400061B
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-Equals0;
    // 0x0400061C
    IFix.IDMAP0 UnityEngine-Rendering-BitArray64-GetHashCode0;
    // 0x0400061D
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-get_capacity0;
    // 0x0400061E
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-get_allFalse0;
    // 0x0400061F
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-get_allTrue0;
    // 0x04000620
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-get_humanizedData0;
    // 0x04000621
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Get1280;
    // 0x04000622
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-get_Item0;
    // 0x04000623
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Set1280;
    // 0x04000624
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-set_Item0;
    // 0x04000625
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-op_OnesComplement0;
    // 0x04000626
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-op_BitwiseOr0;
    // 0x04000627
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-op_BitwiseAnd0;
    // 0x04000628
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-BitAnd0;
    // 0x04000629
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-BitOr0;
    // 0x0400062A
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-BitNot0;
    // 0x0400062B
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-op_Equality0;
    // 0x0400062C
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-op_Inequality0;
    // 0x0400062D
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-Equals0;
    // 0x0400062E
    IFix.IDMAP0 UnityEngine-Rendering-BitArray128-GetHashCode0;
    // 0x0400062F
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-get_capacity0;
    // 0x04000630
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-get_allFalse0;
    // 0x04000631
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-get_allTrue0;
    // 0x04000632
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-get_humanizedData0;
    // 0x04000633
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Get2560;
    // 0x04000634
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-get_Item0;
    // 0x04000635
    IFix.IDMAP0 UnityEngine-Rendering-BitArrayUtilities-Set2560;
    // 0x04000636
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-set_Item0;
    // 0x04000637
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-op_OnesComplement0;
    // 0x04000638
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-op_BitwiseOr0;
    // 0x04000639
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-op_BitwiseAnd0;
    // 0x0400063A
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-BitAnd0;
    // 0x0400063B
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-BitOr0;
    // 0x0400063C
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-BitNot0;
    // 0x0400063D
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-op_Equality0;
    // 0x0400063E
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-op_Inequality0;
    // 0x0400063F
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-Equals0;
    // 0x04000640
    IFix.IDMAP0 UnityEngine-Rendering-BitArray256-GetHashCode0;
    // 0x04000641
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-CreateEngineMaterial0;
    // 0x04000642
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-Initialize0;
    // 0x04000643
    IFix.IDMAP0 UnityEngine-Rendering-Blitter-Cleanup0;
    // 0x04000644
    IFix.IDMAP0 UnityEngine-Rendering-CameraCaptureBridge-get_enabled0;
    // 0x04000645
    IFix.IDMAP0 UnityEngine-Rendering-CameraCaptureBridge-set_enabled0;
    // 0x04000646
    IFix.IDMAP0 UnityEngine-Rendering-CameraCaptureBridge-GetCaptureActions0;
    // 0x04000647
    IFix.IDMAP0 UnityEngine-Rendering-CameraCaptureBridge-AddCaptureAction0;
    // 0x04000648
    IFix.IDMAP0 UnityEngine-Rendering-CameraCaptureBridge-RemoveCaptureAction0;
    // 0x04000649
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-get_lensImperfectionExposureScale0;
    // 0x0400064A
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-StandardIlluminantY0;
    // 0x0400064B
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-CIExyToLMS0;
    // 0x0400064C
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ColorBalanceToLMSCoeffs0;
    // 0x0400064D
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-PrepareShadowsMidtonesHighlights0;
    // 0x0400064E
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-Luminance0;
    // 0x0400064F
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-PrepareLiftGammaGain0;
    // 0x04000650
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-PrepareSplitToning0;
    // 0x04000651
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ComputeEV1000;
    // 0x04000652
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ConvertEV100ToExposure0;
    // 0x04000653
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ConvertExposureToEV1000;
    // 0x04000654
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ComputeEV100FromAvgLuminance0;
    // 0x04000655
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ComputeISO0;
    // 0x04000656
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ToHex0;
    // 0x04000657
    IFix.IDMAP0 UnityEngine-Rendering-ColorUtils-ToRGBA0;
    // 0x04000658
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-MatrixTimesTranslation0;
    // 0x04000659
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-TranslationTimesMatrix0;
    // 0x0400065A
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-MultiplyPerspectiveMatrix0;
    // 0x0400065B
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-MultiplyOrthoMatrixCentered0;
    // 0x0400065C
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-MultiplyGenericOrthoMatrix0;
    // 0x0400065D
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-MultiplyOrthoMatrix0;
    // 0x0400065E
    IFix.IDMAP0 UnityEngine-Rendering-CoreMatrixUtils-MultiplyProjectionMatrix0;
    // 0x0400065F
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-get_blackCubeTexture0;
    // 0x04000660
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-get_magentaCubeTexture0;
    // 0x04000661
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-get_magentaCubeTextureArray0;
    // 0x04000662
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-get_whiteCubeTexture0;
    // 0x04000663
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-get_emptyUAV0;
    // 0x04000664
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-get_blackVolumeTexture0;
    // 0x04000665
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget8;
    // 0x04000666
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget9;
    // 0x04000667
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget10;
    // 0x04000668
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget11;
    // 0x04000669
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget12;
    // 0x0400066A
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget13;
    // 0x0400066B
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget14;
    // 0x0400066C
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget15;
    // 0x0400066D
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget16;
    // 0x0400066E
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget17;
    // 0x0400066F
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget18;
    // 0x04000670
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget19;
    // 0x04000671
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget20;
    // 0x04000672
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget21;
    // 0x04000673
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget22;
    // 0x04000674
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget23;
    // 0x04000675
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget24;
    // 0x04000676
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetRenderTarget25;
    // 0x04000677
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetRenderTargetAutoName3;
    // 0x04000678
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetTextureAutoName0;
    // 0x04000679
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetTextureAutoName1;
    // 0x0400067A
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetTextureAutoName2;
    // 0x0400067B
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-ClearCubemap0;
    // 0x0400067C
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-DrawFullScreen0;
    // 0x0400067D
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-DrawFullScreen1;
    // 0x0400067E
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-DrawFullScreen2;
    // 0x0400067F
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-DrawFullScreen3;
    // 0x04000680
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-DrawFullScreen4;
    // 0x04000681
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-ConvertSRGBToActiveColorSpace0;
    // 0x04000682
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-ConvertLinearToActiveColorSpace0;
    // 0x04000683
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-CreateEngineMaterial1;
    // 0x04000684
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetKeyword0;
    // 0x04000685
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetKeyword1;
    // 0x04000686
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SetKeyword2;
    // 0x04000687
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-GetAllAssemblyTypes0;
    // 0x04000688
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-SafeRelease0;
    // 0x04000689
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-CreateCubeMesh0;
    // 0x0400068A
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-ArePostProcessesEnabled0;
    // 0x0400068B
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-AreAnimatedMaterialsEnabled0;
    // 0x0400068C
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-IsSceneLightingDisabled0;
    // 0x0400068D
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-IsLightOverlapDebugEnabled0;
    // 0x0400068E
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-IsSceneViewFogEnabled0;
    // 0x0400068F
    IFix.IDMAP0 UnityEngine-Rendering-CoreUtils-DrawRendererList0;
    // 0x04000690
    IFix.IDMAP0 UnityEngine-Rendering-DelegateUtility-Cast0;
    // 0x04000691
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Segment-Eval0;
    // 0x04000692
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Eval0;
    // 0x04000693
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-AsSlopeIntercept0;
    // 0x04000694
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-EvalDerivativeLinearGamma0;
    // 0x04000695
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-SolveAB0;
    // 0x04000696
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-InitSegments0;
    // 0x04000697
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Init0;
    // 0x04000698
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_curve0;
    // 0x04000699
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_toeSegmentA0;
    // 0x0400069A
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_toeSegmentB0;
    // 0x0400069B
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_midSegmentA0;
    // 0x0400069C
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_midSegmentB0;
    // 0x0400069D
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_shoSegmentA0;
    // 0x0400069E
    IFix.IDMAP0 UnityEngine-Rendering-HableCurve-Uniforms-get_shoSegmentB0;
    // 0x0400069F
    IFix.IDMAP0 UnityEngine-Rendering-HaltonSequence-Get0;
    // 0x040006A0
    IFix.IDMAP0 UnityEngine-Rendering-MaterialQualityUtilities-GetHighestQuality0;
    // 0x040006A1
    IFix.IDMAP0 UnityEngine-Rendering-MaterialQualityUtilities-ToFirstIndex0;
    // 0x040006A2
    IFix.IDMAP0 UnityEngine-Rendering-MaterialQualityUtilities-FromIndex0;
    // 0x040006A3
    IFix.IDMAP0 UnityEngine-Rendering-MaterialQualityUtilities-GetClosestQuality0;
    // 0x040006A4
    IFix.IDMAP0 UnityEngine-Rendering-MaterialQualityUtilities-SetGlobalShaderKeywords0;
    // 0x040006A5
    IFix.IDMAP0 UnityEngine-Rendering-MaterialQualityUtilities-SetGlobalShaderKeywords1;
    // 0x040006A6
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-get_Item0;
    // 0x040006A7
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-Dispose0;
    // 0x040006A8
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-Release0;
    // 0x040006A9
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-SetDirty0;
    // 0x040006AA
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-GetTextureFormat0;
    // 0x040006AB
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-Evaluate0;
    // 0x040006AC
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-GetTexture0;
    // 0x040006AD
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-AddKey0;
    // 0x040006AE
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-MoveKey0;
    // 0x040006AF
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-RemoveKey0;
    // 0x040006B0
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurve-SmoothTangents0;
    // 0x040006B1
    IFix.IDMAP0 UnityEngine-Rendering-TextureCurveParameter-Release0;
    // 0x040006B2
    IFix.IDMAP0 UnityEngine-Rendering-TileLayoutUtils-TryLayoutByTiles0;
    // 0x040006B3
    IFix.IDMAP0 UnityEngine-Rendering-TileLayoutUtils-TryLayoutByRow0;
    // 0x040006B4
    IFix.IDMAP0 UnityEngine-Rendering-TileLayoutUtils-TryLayoutByCol0;
    // 0x040006B5
    IFix.IDMAP0 UnityEngine-Rendering-XRUtils-DrawOcclusionMesh0;
    // 0x040006B6
    IFix.IDMAP0 UnityEngine-Rendering-Volume-get_profile0;
    // 0x040006B7
    IFix.IDMAP0 UnityEngine-Rendering-Volume-set_profile0;
    // 0x040006B8
    IFix.IDMAP0 UnityEngine-Rendering-Volume-get_profileRef0;
    // 0x040006B9
    IFix.IDMAP0 UnityEngine-Rendering-Volume-HasInstantiatedProfile0;
    // 0x040006BA
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-EffectMergeLut0;
    // 0x040006BB
    IFix.IDMAP0 UnityEngine-Rendering-Volume-Start0;
    // 0x040006BC
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-get_instance0;
    // 0x040006BD
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-SetLayerDirty0;
    // 0x040006BE
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-Register0;
    // 0x040006BF
    IFix.IDMAP0 UnityEngine-Rendering-Volume-OnEnable0;
    // 0x040006C0
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-Unregister0;
    // 0x040006C1
    IFix.IDMAP0 UnityEngine-Rendering-Volume-OnDisable0;
    // 0x040006C2
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-UpdateVolumeLayer0;
    // 0x040006C3
    IFix.IDMAP0 UnityEngine-Rendering-Volume-UpdateLayer0;
    // 0x040006C4
    IFix.IDMAP0 UnityEngine-Rendering-Volume-Update0;
    // 0x040006C5
    IFix.IDMAP0 UnityEngine-Rendering-VolumeParameter-OnEnable0;
    // 0x040006C6
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-OnEnable0;
    // 0x040006C7
    IFix.IDMAP0 UnityEngine-Rendering-VolumeParameter-OnDisable0;
    // 0x040006C8
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-OnDisable0;
    // 0x040006C9
    IFix.IDMAP0 UnityEngine-Rendering-VolumeParameter-get_overrideState0;
    // 0x040006CA
    IFix.IDMAP0 UnityEngine-Rendering-VolumeParameter-set_overrideState0;
    // 0x040006CB
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-Override0;
    // 0x040006CC
    IFix.IDMAP0 UnityEngine-Rendering-VolumeParameter-IsObjectParameter0;
    // 0x040006CD
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-SetAllOverridesTo0;
    // 0x040006CE
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-SetAllOverridesTo1;
    // 0x040006CF
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-GetHashCode0;
    // 0x040006D0
    IFix.IDMAP0 UnityEngine-Rendering-VolumeParameter-Release0;
    // 0x040006D1
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-Release0;
    // 0x040006D2
    IFix.IDMAP0 UnityEngine-Rendering-VolumeComponent-OnDestroy0;
    // 0x040006D3
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-get_baseComponentTypes0;
    // 0x040006D4
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-set_baseComponentTypes0;
    // 0x040006D5
    IFix.IDMAP0 UnityEngine-Rendering-VolumeStack-Reload0;
    // 0x040006D6
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-CreateStack0;
    // 0x040006D7
    IFix.IDMAP0 UnityEngine-Rendering-VolumeStack-Dispose0;
    // 0x040006D8
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-DestroyStack0;
    // 0x040006D9
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-ReloadBaseTypes0;
    // 0x040006DA
    IFix.IDMAP0 UnityEngine-Rendering-VolumeStack-GetComponent0;
    // 0x040006DB
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-OverrideData0;
    // 0x040006DC
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-ReplaceData0;
    // 0x040006DD
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-CheckBaseTypes0;
    // 0x040006DE
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-CheckStack0;
    // 0x040006DF
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-SortByPriority0;
    // 0x040006E0
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-GrabVolumes0;
    // 0x040006E1
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-Update0;
    // 0x040006E2
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-Update1;
    // 0x040006E3
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-GetVolumes0;
    // 0x040006E4
    IFix.IDMAP0 UnityEngine-Rendering-VolumeManager-IsVolumeRenderedByCamera0;
    // 0x040006E5
    IFix.IDMAP0 UnityEngine-Rendering-VolumeIsolationScope-System.IDisposable.Dispose0;
    // 0x040006E6
    IFix.IDMAP0 UnityEngine-Rendering-IntParameter-Interp0;
    // 0x040006E7
    IFix.IDMAP0 UnityEngine-Rendering-MinIntParameter-get_value0;
    // 0x040006E8
    IFix.IDMAP0 UnityEngine-Rendering-MinIntParameter-set_value0;
    // 0x040006E9
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMinIntParameter-get_value0;
    // 0x040006EA
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMinIntParameter-set_value0;
    // 0x040006EB
    IFix.IDMAP0 UnityEngine-Rendering-MaxIntParameter-get_value0;
    // 0x040006EC
    IFix.IDMAP0 UnityEngine-Rendering-MaxIntParameter-set_value0;
    // 0x040006ED
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMaxIntParameter-get_value0;
    // 0x040006EE
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMaxIntParameter-set_value0;
    // 0x040006EF
    IFix.IDMAP0 UnityEngine-Rendering-ClampedIntParameter-get_value0;
    // 0x040006F0
    IFix.IDMAP0 UnityEngine-Rendering-ClampedIntParameter-set_value0;
    // 0x040006F1
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpClampedIntParameter-get_value0;
    // 0x040006F2
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpClampedIntParameter-set_value0;
    // 0x040006F3
    IFix.IDMAP0 UnityEngine-Rendering-FloatParameter-Interp0;
    // 0x040006F4
    IFix.IDMAP0 UnityEngine-Rendering-MinFloatParameter-get_value0;
    // 0x040006F5
    IFix.IDMAP0 UnityEngine-Rendering-MinFloatParameter-set_value0;
    // 0x040006F6
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMinFloatParameter-get_value0;
    // 0x040006F7
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMinFloatParameter-set_value0;
    // 0x040006F8
    IFix.IDMAP0 UnityEngine-Rendering-MaxFloatParameter-get_value0;
    // 0x040006F9
    IFix.IDMAP0 UnityEngine-Rendering-MaxFloatParameter-set_value0;
    // 0x040006FA
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMaxFloatParameter-get_value0;
    // 0x040006FB
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpMaxFloatParameter-set_value0;
    // 0x040006FC
    IFix.IDMAP0 UnityEngine-Rendering-ClampedFloatParameter-get_value0;
    // 0x040006FD
    IFix.IDMAP0 UnityEngine-Rendering-ClampedFloatParameter-set_value0;
    // 0x040006FE
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpClampedFloatParameter-get_value0;
    // 0x040006FF
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpClampedFloatParameter-set_value0;
    // 0x04000700
    IFix.IDMAP0 UnityEngine-Rendering-FloatRangeParameter-get_value0;
    // 0x04000701
    IFix.IDMAP0 UnityEngine-Rendering-FloatRangeParameter-set_value0;
    // 0x04000702
    IFix.IDMAP0 UnityEngine-Rendering-FloatRangeParameter-Interp0;
    // 0x04000703
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpFloatRangeParameter-get_value0;
    // 0x04000704
    IFix.IDMAP0 UnityEngine-Rendering-NoInterpFloatRangeParameter-set_value0;
    // 0x04000705
    IFix.IDMAP0 UnityEngine-Rendering-ColorParameter-Interp0;
    // 0x04000706
    IFix.IDMAP0 UnityEngine-Rendering-Vector2Parameter-Interp0;
    // 0x04000707
    IFix.IDMAP0 UnityEngine-Rendering-Vector3Parameter-Interp0;
    // 0x04000708
    IFix.IDMAP0 UnityEngine-Rendering-Vector4Parameter-Interp0;
    // 0x04000709
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-OnEnable0;
    // 0x0400070A
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-Reset0;
    // 0x0400070B
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-Has0;
    // 0x0400070C
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-Add0;
    // 0x0400070D
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-Remove0;
    // 0x0400070E
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-HasSubclassOf0;
    // 0x0400070F
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-GetHashCode0;
    // 0x04000710
    IFix.IDMAP0 UnityEngine-Rendering-VolumeProfile-GetComponentListHashCode0;
    // 0x04000711
    IFix.IDMAP0 UnityEngine-Rendering-XRGraphicsAutomatedTests-get_activatedFromCommandLine0;
    // 0x04000712
    IFix.IDMAP0 UnityEngine-Rendering-LookDev-StageRuntimeInterface-AddGameObject0;
    // 0x04000713
    IFix.IDMAP0 UnityEngine-Rendering-LookDev-StageRuntimeInterface-get_camera0;
    // 0x04000714
    IFix.IDMAP0 UnityEngine-Rendering-LookDev-StageRuntimeInterface-get_sunLight0;
    // 0x04000715
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-GetValue0;
    // 0x04000716
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectToggle-UpdateValueLabel0;
    // 0x04000717
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-SetValue0;
    // 0x04000718
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectToggle-Init0;
    // 0x04000719
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-SetWidget0;
    // 0x0400071A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerContainer-IsDirectChild0;
    // 0x0400071B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerContainer-GetLastItem0;
    // 0x0400071C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-OnSelection0;
    // 0x0400071D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-OnDeselection0;
    // 0x0400071E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-OnIncrement0;
    // 0x0400071F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-OnDecrement0;
    // 0x04000720
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-OnAction0;
    // 0x04000721
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerBitField-Next0;
    // 0x04000722
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerButton-SetWidget0;
    // 0x04000723
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerButton-OnSelection0;
    // 0x04000724
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerButton-OnDeselection0;
    // 0x04000725
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerButton-OnAction0;
    // 0x04000726
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-OnEnable0;
    // 0x04000727
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-OnAction0;
    // 0x04000728
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-ActivateSelection0;
    // 0x04000729
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-OnDecrement0;
    // 0x0400072A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-OnIncrement0;
    // 0x0400072B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-ChangeSelectionValue0;
    // 0x0400072C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-HandleInput0;
    // 0x0400072D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPanel-GetYPosInScroll0;
    // 0x0400072E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPanel-ScrollTo0;
    // 0x0400072F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-Update0;
    // 0x04000730
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerCanvas-GetWidgetFromPath0;
    // 0x04000731
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-UpdateColor0;
    // 0x04000732
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-SetValue0;
    // 0x04000733
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-UpdateValueLabel0;
    // 0x04000734
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-Init0;
    // 0x04000735
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-SetupSettings0;
    // 0x04000736
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-SetWidget0;
    // 0x04000737
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-OnSelection0;
    // 0x04000738
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-OnDeselection0;
    // 0x04000739
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-OnIncrement0;
    // 0x0400073A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-OnDecrement0;
    // 0x0400073B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-OnAction0;
    // 0x0400073C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerColor-Next0;
    // 0x0400073D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-UpdateValueLabel0;
    // 0x0400073E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-SetWidget0;
    // 0x0400073F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-OnSelection0;
    // 0x04000740
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-OnDeselection0;
    // 0x04000741
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-OnAction0;
    // 0x04000742
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-OnIncrement0;
    // 0x04000743
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumField-OnDecrement0;
    // 0x04000744
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumHistory-SetWidget0;
    // 0x04000745
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumHistory-RefreshAfterSanitization0;
    // 0x04000746
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerEnumHistory-UpdateValueLabel0;
    // 0x04000747
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-UpdateValueLabel0;
    // 0x04000748
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-SetWidget0;
    // 0x04000749
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-OnSelection0;
    // 0x0400074A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-OnDeselection0;
    // 0x0400074B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-ChangeValue0;
    // 0x0400074C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-OnIncrement0;
    // 0x0400074D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFloatField-OnDecrement0;
    // 0x0400074E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-UpdateValue0;
    // 0x0400074F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-SetWidget0;
    // 0x04000750
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-OnSelection0;
    // 0x04000751
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-OnDeselection0;
    // 0x04000752
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-OnIncrement0;
    // 0x04000753
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-OnDecrement0;
    // 0x04000754
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-OnAction0;
    // 0x04000755
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerFoldout-Next0;
    // 0x04000756
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerGroup-SetWidget0;
    // 0x04000757
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerGroup-OnSelection0;
    // 0x04000758
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerGroup-Next0;
    // 0x04000759
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerHBox-SetWidget0;
    // 0x0400075A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerHBox-OnSelection0;
    // 0x0400075B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerHBox-Next0;
    // 0x0400075C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-OnSelection0;
    // 0x0400075D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-OnDeselection0;
    // 0x0400075E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-ChangeValue0;
    // 0x0400075F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-OnIncrement0;
    // 0x04000760
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectFloatField-OnDecrement0;
    // 0x04000761
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectToggle-OnSelection0;
    // 0x04000762
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectToggle-OnDeselection0;
    // 0x04000763
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIndirectToggle-OnAction0;
    // 0x04000764
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-UpdateValueLabel0;
    // 0x04000765
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-SetWidget0;
    // 0x04000766
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-OnSelection0;
    // 0x04000767
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-OnDeselection0;
    // 0x04000768
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-ChangeValue0;
    // 0x04000769
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-OnIncrement0;
    // 0x0400076A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerIntField-OnDecrement0;
    // 0x0400076B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPanel-OnEnable0;
    // 0x0400076C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPanel-GetPanel0;
    // 0x0400076D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerPersistentCanvas-Clear0;
    // 0x0400076E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerRow-OnEnable0;
    // 0x0400076F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggle-UpdateValueLabel0;
    // 0x04000770
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerRow-Update0;
    // 0x04000771
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggle-SetWidget0;
    // 0x04000772
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggle-OnSelection0;
    // 0x04000773
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggle-OnDeselection0;
    // 0x04000774
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggle-OnAction0;
    // 0x04000775
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggleHistory-SetWidget0;
    // 0x04000776
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggleHistory-RefreshAfterSanitization0;
    // 0x04000777
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerToggleHistory-UpdateValueLabel0;
    // 0x04000778
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-UpdateValueLabel0;
    // 0x04000779
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-SetWidget0;
    // 0x0400077A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-OnSelection0;
    // 0x0400077B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-OnDeselection0;
    // 0x0400077C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-ChangeValue0;
    // 0x0400077D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-OnIncrement0;
    // 0x0400077E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerUIntField-OnDecrement0;
    // 0x0400077F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVBox-SetWidget0;
    // 0x04000780
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVBox-OnSelection0;
    // 0x04000781
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVBox-Next0;
    // 0x04000782
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerValue-OnEnable0;
    // 0x04000783
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerValue-SetWidget0;
    // 0x04000784
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerValue-OnSelection0;
    // 0x04000785
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerValue-OnDeselection0;
    // 0x04000786
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerValue-Update0;
    // 0x04000787
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-SetValue0;
    // 0x04000788
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-SetupSettings0;
    // 0x04000789
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-SetWidget0;
    // 0x0400078A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-OnSelection0;
    // 0x0400078B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-OnDeselection0;
    // 0x0400078C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-OnIncrement0;
    // 0x0400078D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-OnDecrement0;
    // 0x0400078E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-OnAction0;
    // 0x0400078F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector2-Next0;
    // 0x04000790
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-SetValue0;
    // 0x04000791
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-SetupSettings0;
    // 0x04000792
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-SetWidget0;
    // 0x04000793
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-OnSelection0;
    // 0x04000794
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-OnDeselection0;
    // 0x04000795
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-OnIncrement0;
    // 0x04000796
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-OnDecrement0;
    // 0x04000797
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-OnAction0;
    // 0x04000798
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector3-Next0;
    // 0x04000799
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-SetValue0;
    // 0x0400079A
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-SetupSettings0;
    // 0x0400079B
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-SetWidget0;
    // 0x0400079C
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-OnSelection0;
    // 0x0400079D
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-OnDeselection0;
    // 0x0400079E
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-OnIncrement0;
    // 0x0400079F
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-OnDecrement0;
    // 0x040007A0
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-OnAction0;
    // 0x040007A1
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerVector4-Next0;
    // 0x040007A2
    IFix.IDMAP0 UnityEngine-Rendering-UI-DebugUIHandlerWidget-OnEnable0;
    // 0x040007A3
    IFix.IDMAP0 UnityEngine-Rendering-UI-UIFoldout-SetState0;
    // 0x040007A4
    IFix.IDMAP0 UnityEngine-Rendering-UI-UIFoldout-SetState1;
    // 0x040007A5
    IFix.IDMAP0 UnityEngine-Rendering-UI-UIFoldout-Start0;
    // 0x040007A6
    IFix.IDMAP0 UnityEngine-Rendering-UI-UIFoldout-OnValidate0;
  }
}