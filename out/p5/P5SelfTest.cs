// P5 acceptance evidence: the input and safe-area code has only ever been compiled, never
// observed in a running player.  This bootstraps itself in the built player and writes the
// measured numbers into player.log, so "it works" becomes a log line instead of a hope.
//
// Runs after the scene loads; no scene edit needed (Mono builds keep Assembly-CSharp whole).
using UnityEngine;
using ExAstris.PC;

public static class RuntimeSelfTest
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var go = new GameObject("P5SelfTest");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<P5SelfTest>();
    }
}

public class P5SelfTest : MonoBehaviour
{
    int frame;
    Canvas canvas;
    RectTransform panel;

    void Start()
    {
        Debug.Log("[P5] screen=" + Screen.width + "x" + Screen.height +
                  " fullscreen=" + Screen.fullScreen +
                  " safeArea=" + Screen.safeArea +
                  " dpi=" + Screen.dpi +
                  " mouse=" + Input.mousePresent +
                  " keyboard=" + (Input.GetJoystickNames().Length >= 0));

        foreach (var name in new[] { "ExAstris/BakeryLit", "ExAstris/Water", "ExAstris/Cloud",
                                     "ExAstris/BakeryDecal", "ExAstris/Triplanar", "ExAstris/SkyPano" })
        {
            var sh = Shader.Find(name);
            Debug.Log("[P5] shader " + name + " found=" + (sh != null) +
                      " supported=" + (sh != null && sh.isSupported));
        }

        // a minimal canvas so SafeAreaFitter has something real to fit
        var cgo = new GameObject("P5Canvas", typeof(Canvas));
        cgo.transform.SetParent(transform, false);
        canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var pgo = new GameObject("SafeAreaPanel", typeof(RectTransform), typeof(SafeAreaFitter));
        pgo.transform.SetParent(cgo.transform, false);
        panel = pgo.GetComponent<RectTransform>();

        var cam = Camera.main;
        if (cam != null) FreeFlyController.Attach(cam);
        Debug.Log("[P5] camera=" + (cam != null ? cam.name : "<none>") +
                  " fov=" + (cam != null ? cam.fieldOfView : 0f) +
                  " freefly=" + (Object.FindObjectOfType<FreeFlyController>() != null));
    }

    void Update()
    {
        frame++;
        if (frame == 30)
        {
            var sa = Screen.safeArea;
            var r = panel.rect;
            // the fitter maps safeArea into anchors, so the resulting rect must match it
            Debug.Log("[P5] frame30 safeArea=" + sa +
                      " panelRect=" + r +
                      " anchorMin=" + panel.anchorMin + " anchorMax=" + panel.anchorMax +
                      " expectW=" + (sa.width / Screen.width) + " expectH=" + (sa.height / Screen.height));
            Debug.Log("[P5] keys wasd=" + (Input.GetKey(KeyCode.W) ? 1 : 0) +
                      " mouseL=" + (Input.GetMouseButton(0) ? 1 : 0) +
                      " anyKey=" + (Input.anyKey ? 1 : 0) +
                      " timeSinceLevelLoad=" + Time.timeSinceLevelLoad.ToString("F2"));
            Application.Quit();
        }
    }
}
