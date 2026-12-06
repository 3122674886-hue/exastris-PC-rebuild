import re

p = r'D:\tools\test\scene\proj\ExportedProject\Assets\Editor\ShowScene.cs'
s = open(p, encoding='utf-8-sig').read()

old = '''        BuildLights(baked);'''
new = '''        BuildLights(baked);
        ApplySkyPano();'''

assert s.count(old) == 1
s = s.replace(old, new)

anchor = '''    static void BuildLights(bool baked)'''
helper = '''    // Swap the scene's skybox for the probe-derived equirect panorama at render time so
    // the sky can be iterated without a 15 minute BuildMapScene2 rebuild.
    //   EXA_SKYGRADIENT=1  keep the old ExAstris/Sky gradient
    //   EXA_SKYYAW         panorama yaw in degrees
    //   EXA_SKYEXP         sky exposure multiplier
    //   EXA_SKYFOG         how much the horizon pulls towards the fog colour
    static void ApplySkyPano()
    {
        if (System.Environment.GetEnvironmentVariable("EXA_SKYGRADIENT") == "1") return;
        const string path = "Assets/Sky/sky_pano.png";
        if (!File.Exists(path)) return;
        var pan = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        var sh = Shader.Find("ExAstris/SkyPano");
        if (pan == null || sh == null)
        {
            Debug.LogWarning("[SHOW] sky pano missing (" + (pan == null ? "texture" : "shader") + ")");
            return;
        }
        var m = new Material(sh) { name = "exastris_sky_pano" };
        m.SetTexture("_Pano", pan);
        m.SetFloat("_Yaw", EnvFloat("EXA_SKYYAW", 0f));
        m.SetFloat("_Exposure", EnvFloat("EXA_SKYEXP", 1f));
        m.SetFloat("_HorizonFog", EnvFloat("EXA_SKYFOG", 0.25f));
        m.SetFloat("_SunDisc", EnvFloat("EXA_SUNDISC", 2f));
        m.SetVector("_SunDir", new Vector4(EnvFloat("EXA_SUNX", 0.35f), EnvFloat("EXA_SUNY", 0.55f),
                                           EnvFloat("EXA_SUNZ", 0.75f), 0f));
        RenderSettings.skybox = m;
        Debug.Log("[SHOW] skybox=pano yaw=" + EnvFloat("EXA_SKYYAW", 0f).ToString("F1") +
                  " exp=" + EnvFloat("EXA_SKYEXP", 1f).ToString("F2"));
    }

    static float EnvFloat(string name, float fallback)
    {
        var v = System.Environment.GetEnvironmentVariable(name);
        float f;
        return float.TryParse(v, System.Globalization.NumberStyles.Float,
                              System.Globalization.CultureInfo.InvariantCulture, out f) ? f : fallback;
    }

    static void BuildLights(bool baked)'''

assert s.count(anchor) == 1
s = s.replace(anchor, helper)
open(p, 'w', encoding='utf-8-sig').write(s)
print('patched ShowScene')
