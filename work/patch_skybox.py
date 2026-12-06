import io, sys

p = r'D:\tools\test\scene\proj\ExportedProject\Assets\Editor\BuildMapScene2.cs'
s = open(p, encoding='utf-8-sig').read()

old = '''    static void ApplySkyAndFog()
    {
        var sky = Shader.Find("ExAstris/Sky");
        if (sky != null)
        {
            var m = new Material(sky) { name = "exastris_sky" };'''

new = '''    const string SkyPanoPath = "Assets/Sky/sky_pano.png";

    static float EnvF(string name, float fallback)
    {
        var v = System.Environment.GetEnvironmentVariable(name);
        float f;
        return float.TryParse(v, System.Globalization.NumberStyles.Float,
                              System.Globalization.CultureInfo.InvariantCulture, out f) ? f : fallback;
    }

    // The panorama is display-referred data (see work/sky_pano.py), so it is imported
    // linear/no-mip/repeat: sRGB sampling would double-gamma it and mip bleeding would
    // soften the clouds for nothing.
    static Material MakeSkybox()
    {
        if (File.Exists(SkyPanoPath))
        {
            var imp = AssetImporter.GetAtPath(SkyPanoPath) as TextureImporter;
            if (imp != null)
            {
                bool dirty = false;
                if (imp.sRGBTexture) { imp.sRGBTexture = false; dirty = true; }
                if (imp.wrapMode != TextureWrapMode.Repeat) { imp.wrapMode = TextureWrapMode.Repeat; dirty = true; }
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; dirty = true; }
                if (imp.maxTextureSize < 4096) { imp.maxTextureSize = 4096; dirty = true; }
                if (imp.textureCompression != TextureImporterCompression.Uncompressed)
                { imp.textureCompression = TextureImporterCompression.Uncompressed; dirty = true; }
                if (dirty) imp.SaveAndReimport();
            }
            var pan = AssetDatabase.LoadAssetAtPath<Texture2D>(SkyPanoPath);
            var psh = Shader.Find("ExAstris/SkyPano");
            if (pan != null && psh != null)
            {
                var pm = new Material(psh) { name = "exastris_sky_pano" };
                pm.SetTexture("_Pano", pan);
                pm.SetFloat("_Yaw", EnvF("EXA_SKYYAW", 0f));
                pm.SetFloat("_Exposure", EnvF("EXA_SKYEXP", 1f));
                pm.SetFloat("_HorizonFog", EnvF("EXA_SKYFOG", 0.25f));
                pm.SetVector("_SunDir", new Vector4(0.35f, 0.55f, 0.75f, 0f));
                Debug.Log("[RT2] skybox=pano " + SkyPanoPath);
                return pm;
            }
        }
        var sky = Shader.Find("ExAstris/Sky");
        if (sky != null)
        {
            var m = new Material(sky) { name = "exastris_sky" };'''

assert old in s
s = s.replace(old, new)

old2 = '''            m.SetVector("_SunDir", new Vector4(0.35f, 0.55f, 0.75f, 0f));
            RenderSettings.skybox = m;'''
new2 = '''            m.SetVector("_SunDir", new Vector4(0.35f, 0.55f, 0.75f, 0f));
            Debug.Log("[RT2] skybox=gradient (no " + SkyPanoPath + ")");
            return m;
        }
        return null;
    }

    static void ApplySkyAndFog()
    {
        var m = MakeSkybox();
        if (m != null)
        {
            RenderSettings.skybox = m;'''
assert old2 in s
s = s.replace(old2, new2)

open(p, 'w', encoding='utf-8-sig').write(s)
print('patched ApplySkyAndFog')
