// UnityEngine.UIElementsNativeModule.dll (10 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.Yoga
{
  // token 0x02000002
  internal sealed class BaselineFunction : System.MulticastDelegate
  {
    // 0x06000001  slot 65535  RVA 0x04F44BE4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000002  slot 13  RVA 0x04F44C44
    public virtual float Invoke(UnityEngine.Yoga.YogaNode node, float width, float height);
    // 0x06000003  slot 14  RVA 0x04F45004
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Yoga.YogaNode node, float width, float height, System.AsyncCallback callback, object object);
    // 0x06000004  slot 15  RVA 0x04F450B4
    public virtual float EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Yoga
{
  // token 0x02000003
  internal sealed class MeasureFunction : System.MulticastDelegate
  {
    // 0x06000005  slot 65535  RVA 0x04F450E0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000006  slot 13  RVA 0x04F45140
    public virtual UnityEngine.Yoga.YogaSize Invoke(UnityEngine.Yoga.YogaNode node, float width, UnityEngine.Yoga.YogaMeasureMode widthMode, float height, UnityEngine.Yoga.YogaMeasureMode heightMode);
    // 0x06000007  slot 14  RVA 0x04F45544
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Yoga.YogaNode node, float width, UnityEngine.Yoga.YogaMeasureMode widthMode, float height, UnityEngine.Yoga.YogaMeasureMode heightMode, System.AsyncCallback callback, object object);
    // 0x06000008  slot 15  RVA 0x04F45638
    public virtual UnityEngine.Yoga.YogaSize EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine.Yoga
{
  // token 0x02000004
  internal sealed enum YogaMeasureMode
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.Yoga.YogaMeasureMode Undefined;
    // 0x04000003
    UnityEngine.Yoga.YogaMeasureMode Exactly;
    // 0x04000004
    UnityEngine.Yoga.YogaMeasureMode AtMost;
  }
}

namespace UnityEngine.Yoga
{
  // token 0x02000005
  internal sealed interface Native
  {
    // 0x06000009  slot 65535  RVA 0x04F45664
    public static void YGNodeMeasureInvoke(UnityEngine.Yoga.YogaNode node, float width, UnityEngine.Yoga.YogaMeasureMode widthMode, float height, UnityEngine.Yoga.YogaMeasureMode heightMode, System.IntPtr returnValueAddress);
    // 0x0600000A  slot 65535  RVA 0x04F4573C
    public static void YGNodeBaselineInvoke(UnityEngine.Yoga.YogaNode node, float width, float height, System.IntPtr returnValueAddress);
  }
}

namespace UnityEngine.Yoga
{
  // token 0x02000006
  internal class YogaNode
  {
    // 0x04000005
    System.IntPtr _ygNode;
    // 0x04000006
    UnityEngine.Yoga.MeasureFunction _measureFunction;
    // 0x04000007
    UnityEngine.Yoga.BaselineFunction _baselineFunction;
    // 0x0600000B  slot 65535  RVA 0x04F456CC
    public static UnityEngine.Yoga.YogaSize MeasureInternal(UnityEngine.Yoga.YogaNode node, float width, UnityEngine.Yoga.YogaMeasureMode widthMode, float height, UnityEngine.Yoga.YogaMeasureMode heightMode);
    // 0x0600000C  slot 65535  RVA 0x04F4578C
    public static float BaselineInternal(UnityEngine.Yoga.YogaNode node, float width, float height);
  }
}

namespace UnityEngine.Yoga
{
  // token 0x02000007
  internal sealed struct YogaSize
  {
    // 0x04000008
    float width;
    // 0x04000009
    float height;
  }
}

namespace UnityEngine.UIElements
{
  // token 0x02000008
  internal sealed interface UIElementsRuntimeUtilityNative
  {
    // 0x0400000A
    System.Action RepaintOverlayPanelsCallback;
    // 0x0400000B
    System.Action UpdateRuntimePanelsCallback;
    // 0x0600000D  slot 65535  RVA 0x04F457F4
    public static void RepaintOverlayPanels();
    // 0x0600000E  slot 65535  RVA 0x04F45854
    public static void UpdateRuntimePanels();
  }
}

  // token 0x0200000A
  public class GPUBuffer`1
  {
    // 0x04000014
    System.IntPtr buffer;
  }

namespace UnityEngine.UIElements.UIR
{
  // token 0x02000009
  internal class Utility
  {
    // 0x0400000C
    System.Action<bool> GraphicsResourcesRecreate;
    // 0x0400000D
    System.Action EngineUpdate;
    // 0x0400000E
    System.Action FlushPendingResources;
    // 0x0400000F
    System.Action<UnityEngine.Camera> RegisterIntermediateRenderers;
    // 0x04000010
    System.Action<System.IntPtr> RenderNodeAdd;
    // 0x04000011
    System.Action<System.IntPtr> RenderNodeExecute;
    // 0x04000012
    System.Action<System.IntPtr> RenderNodeCleanup;
    // 0x04000013
    Unity.Profiling.ProfilerMarker s_MarkerRaiseEngineUpdate;
    // 0x0600000F  slot 65535  RVA 0x04F458B4
    internal static void RaiseGraphicsResourcesRecreate(bool recreate);
    // 0x06000010  slot 65535  RVA 0x04F45948
    internal static void RaiseEngineUpdate();
    // 0x06000011  slot 65535  RVA 0x04F459EC
    internal static void RaiseFlushPendingResources();
    // 0x06000012  slot 65535  RVA 0x04F45A64
    internal static void RaiseRegisterIntermediateRenderers(UnityEngine.Camera camera);
    // 0x06000013  slot 65535  RVA 0x04F45AF8
    internal static void RaiseRenderNodeAdd(System.IntPtr userData);
    // 0x06000014  slot 65535  RVA 0x04F45B8C
    internal static void RaiseRenderNodeExecute(System.IntPtr userData);
    // 0x06000015  slot 65535  RVA 0x04F45C20
    internal static void RaiseRenderNodeCleanup(System.IntPtr userData);
    // 0x06000016  slot 65535  RVA 0x04F45CB4
    private static void .cctor();
  }
}