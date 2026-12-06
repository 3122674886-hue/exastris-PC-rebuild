// Rebuilds RailwayStation with the material/texture pass:
//   * meshes come from the binary vertex dumps (positions + indices) instead of OBJ text
//   * every node gets the material it references in the chunk bundle
//   * materials use ExAstris/Triplanar (see Assets/Shaders) because the extracted
//     meshes have no usable UV channel yet
// Run: Unity.exe -batchmode -quit -projectPath <proj> -executeMethod BuildMapScene2.Run
using System;
using System.Collections.Generic;
using Stopwatch = System.Diagnostics.Stopwatch;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildMapScene2
{
    [Serializable] public class Node { public long go; public string name; public string mesh; public float[] w; public float[] rot; public float[] scale; public float[] wrot; public float[] wscale; public string[] mats; }
    [Serializable] public class Doc { public string bundle; public int total; public Node[] nodes; }
    [Serializable] public class MatInfo { public string name; public string albedo; public float r; public float g; public float b; public float metallic; public float smooth; public float scale; public float sx = 1f; public float sy = 1f; public float ox; public float oy; public string[] splat; public string control; public string nrm; public string kind; public bool alpha; }
    [Serializable] public class MatDoc { public MatInfo[] items; }

    [Serializable] public class LmEntry { public string go; public string atlas; public float[] rect; }
    [Serializable] public class LmDoc { public LmEntry[] items; }

    [Serializable] public class LightEntry { public string name; public int type; public float[] color; public float intensity; public float range; public float spot; public int shadows; public float[] pos; public float[] rot; public float[] scale; }
    [Serializable] public class LightDoc { public LightEntry[] lights; }
    [Serializable]
    public class ProbeEntry
    {
        public string name; public float[] pos; public float[] size; public float[] offset;
        public int resolution; public int type; public int mode; public bool hdr;
        public bool boxProjection; public float near; public float far;
    }
    [Serializable] public class ProbeDoc { public ProbeEntry[] probes; }
    [Serializable] public class ParticleEntry { public string name; public float[] pos; }
    [Serializable] public class ParticleDoc { public ParticleEntry[] particles; }

    // Set EXA_CHUNK=plaza to build D:\tools\test\plaza instead of the railway station:
    // everything that differs per chunk is derived from that one name.
    static readonly string Chunk = Environment.GetEnvironmentVariable("EXA_CHUNK");
    static readonly bool IsRail = string.IsNullOrEmpty(Chunk);
    static readonly string BinDir = IsRail ? @"D:\tools\test\meshes" : @"D:\tools\test\" + Chunk + @"\meshes";
    const string TexSrc = @"D:\tools\test\tex";
    static readonly string DataDir = IsRail ? @"D:\tools\test" : @"D:\tools\test\" + Chunk;
    const string TexDir = "Assets/Textures";
    static readonly string MeshDir = IsRail ? "Assets/GenMeshes2" : "Assets/GenMeshes_" + Chunk;
    static readonly string MatDir = IsRail ? "Assets/GenMats" : "Assets/GenMats_" + Chunk;
    static readonly string NodeFile = IsRail ? "rail_nodes2.json" : "nodes.json";
    static readonly string ScenePath = IsRail ? "Assets/Scenes/RailwayStation.unity"
                                              : "Assets/Scenes/" + Chunk + ".unity";
    static int probe;

    const uint Magic = 0x45584D53; // 'EXMS'

    // EXA_BAKERY=1 lights the scene with the game's own Bakery atlases instead of the
    // Unity bake.  Mapping comes from work/bakery_dump.py: GameObject pathID -> atlas+rect.
    static readonly bool UseBakery = System.Environment.GetEnvironmentVariable("EXA_BAKERY") == "1";
    static readonly string LmSrc = @"D:\tools\test\lma_rail";
    static readonly string LmDirSrc = @"D:\tools\test\lma_dir";
    const string LmDir = "Assets/LMA";
    const string BakeryShader = "ExAstris/BakeryLit";

    public static void Run()
    {
        Directory.CreateDirectory(TexDir);
        Directory.CreateDirectory(MeshDir);
        Directory.CreateDirectory(MatDir);

        // phase timings: the whole run used to take six minutes and nobody knew which part
        var watch = Stopwatch.StartNew();
        long t0 = 0;
        int texOk = ImportTextures();
        t0 = watch.ElapsedMilliseconds;
        var lightmaps = UseBakery ? ImportLightmaps() : new Dictionary<string, LmEntry>();
        long t1 = watch.ElapsedMilliseconds;
        var mats = BuildMaterials();
        long t2 = watch.ElapsedMilliseconds;
        var meshes = BuildMeshes();
        long t3 = watch.ElapsedMilliseconds;

        ApplySkyAndFog();
        long t4 = watch.ElapsedMilliseconds;
        Debug.Log("[RT2] phase tex=" + t0 + "ms lm=" + (t1 - t0) + "ms mats=" + (t2 - t1) +
                  "ms meshes=" + (t3 - t2) + "ms sky=" + (t4 - t3) + "ms");

        var doc = JsonUtility.FromJson<Doc>(File.ReadAllText(Path.Combine(DataDir, NodeFile)));
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("RailwayStation");
        int placed = 0, missing = 0, noMat = 0, lit = 0, looked = 0;
        var fallback = new Material(Shader.Find(UseBakery ? BakeryShader : "Standard")) { name = "fallback_grey", color = new Color(0.55f, 0.54f, 0.52f) };

        foreach (var n in doc.nodes)
        {
            Mesh mesh;
            if (string.IsNullOrEmpty(n.mesh) || !meshes.TryGetValue(n.mesh, out mesh)) { missing++; continue; }
            // volumetric fog boxes render as solid slabs without their shader; skip them.
            // The sky dome and the fog-cube shells also need their own shaders, so they are
            // skipped too: the gradient skybox stands in for the dome and the clouds stay.
            if (!string.IsNullOrEmpty(n.name) &&
                (n.name.IndexOf("VolumetricFog", StringComparison.OrdinalIgnoreCase) >= 0
                 || n.name.IndexOf("SkyCube", StringComparison.OrdinalIgnoreCase) >= 0
                 || n.name.IndexOf("SkySphere", StringComparison.OrdinalIgnoreCase) >= 0)) { continue; }
            var go = new GameObject(string.IsNullOrEmpty(n.name) ? n.mesh : n.name);
            go.transform.SetParent(root.transform, false);
            go.transform.position = new Vector3(n.w[0], n.w[1], n.w[2]);
            // wrot/wscale are the accumulated world rotation/scale.  rot/scale are the node's
            // own local values and are only a fallback for dumps written before the world
            // fields existed: the chunk root alone carries a 135 degree yaw, so using local
            // rotations rendered every prop turned away from where the level put it.
            var qr = (n.wrot != null && n.wrot.Length >= 4) ? n.wrot : n.rot;
            go.transform.rotation = new Quaternion(qr[0], qr[1], qr[2], qr[3]);
            var sc = (n.wscale != null && n.wscale.Length >= 3) ? n.wscale : n.scale;
            go.transform.localScale = new Vector3(sc[0], sc[1], sc[2]);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            // one material per sub-mesh: slot i drives sub-mesh i, so a floor mesh that
            // carries [wall, blue tile] stops rendering as a wall-only slab
            int slots = Mathf.Max(1, mesh.subMeshCount);
            var assign = new Material[slots];
            for (int s = 0; s < slots; s++)
            {
                Material ms = null;
                if (n.mats != null && n.mats.Length > 0)
                    mats.TryGetValue(n.mats[Mathf.Min(s, n.mats.Length - 1)], out ms);
                if (ms == null) { ms = fallback; if (s == 0) noMat++; }
                assign[s] = ms;
            }
            mr.sharedMaterials = assign;
            Material m = assign[0];
            if (placed < 3) Debug.Log("[RT2] material asset path: " + (m == null ? "<null>" : AssetDatabase.GetAssetPath(m)) +
                                      " shader=" + (m == null ? "-" : m.shader.name));
            if (UseBakery) looked++;
            if (UseBakery && lightmaps.TryGetValue(n.go.ToString(), out var lm) && lm.rect != null && lm.rect.Length == 4)
            {
                var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Path.Combine(LmDir, lm.atlas + ".png"));
                if (atlas != null)
                {
                    var mpb = new MaterialPropertyBlock();
                    mpb.SetTexture("_LMAtlas", atlas);
                    // Bakery names the direction page after the colour page, and the same
                    // atlas index plus UV rect apply to both.
                    var dirName = lm.atlas.Replace("_final", "_dirmask");
                    var dirTex = AssetDatabase.LoadAssetAtPath<Texture2D>(Path.Combine(LmDir, dirName + ".png"));
                    if (dirTex != null) mpb.SetTexture("_LMDir", dirTex);
                    var r = lm.rect;
                    // stored as (x, y, w, h) inside the atlas page
                    mpb.SetVector("_LMRect", new Vector4(r[0], r[1], r[2], r[3]));
                    mr.SetPropertyBlock(mpb);
                    lit++;
                    if (lit == 1) Debug.Log("[RT2] first lm " + lm.atlas + " rect=" + r[0] + "," + r[1] + "," + r[2] + "," + r[3] + " tex=" + (atlas != null));
                }
            }
            placed++;
        }

        var camGo = new GameObject("Main Camera"); camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.farClipPlane = 5000f;
        cam.transform.position = new Vector3(-1100f + 200f, 120f, 60f - 240f);
        cam.transform.LookAt(new Vector3(-1101f, 0f, 76f));
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        RenderSettings.ambientLight = new Color(0.28f, 0.30f, 0.33f);

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[RT2] total=" + watch.ElapsedMilliseconds + "ms");
        Debug.Log("[RT2] lmLooked=" + looked + " lmApplied=" + lit);
        Debug.Log("[RT2] textures=" + texOk + " materials=" + mats.Count + " meshes=" + meshes.Count +
                  " placed=" + placed + " missing=" + missing + " noMat=" + noMat);
    }

    static Dictionary<string, LmEntry> ImportLightmaps()
    {
        Directory.CreateDirectory(LmDir);
        int copied = 0;
        foreach (var dir0 in new[] { LmSrc, LmDirSrc })
        {
            if (!Directory.Exists(dir0)) continue;
            foreach (var src in Directory.GetFiles(dir0, "*.png"))
            {
                var dst = Path.Combine(LmDir, Path.GetFileName(src));
                if (!File.Exists(dst)) { File.Copy(src, dst); copied++; }
            }
        }
        AssetDatabase.Refresh();
        // 98 atlas pages at ~1.3 s each was 129 s of a 156 s build: most of it is the
        // per-asset SaveAndReimport, and on a rerun nothing changed at all.  Skip the
        // pages that already carry the settings and batch whatever is left.
        int touched = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var f in Directory.GetFiles(LmSrc, "*.png"))
            {
                var path = Path.Combine(LmDir, Path.GetFileName(f));
                var ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;
                if (!ti.isReadable && ti.textureType == TextureImporterType.Default && !ti.sRGBTexture &&
                    !ti.mipmapEnabled && ti.wrapMode == TextureWrapMode.Clamp && ti.maxTextureSize == 1024 &&
                    ti.textureCompression == TextureImporterCompression.Uncompressed)
                    continue;
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = false;          // Bakery pages are linear light (earlier test was on a stale scene)
                ti.mipmapEnabled = false;        // atlases are sampled 1:1
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.maxTextureSize = 1024;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
                touched++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        if (touched > 0) Debug.Log("[RT2] lightmap pages reimported=" + touched);
        var map = new Dictionary<string, LmEntry>();
        var file = Path.Combine(DataDir, "bakery.json");
        if (File.Exists(file))
        {
            var doc = JsonUtility.FromJson<LmDoc>(File.ReadAllText(file));
            if (doc != null && doc.items != null)
                foreach (var e in doc.items) map[e.go] = e;
        }
        Debug.Log("[RT2] lightmaps copied=" + copied + " entries=" + map.Count);
        return map;
    }

    static int ImportTextures()
    {
        int n = 0;
        foreach (var src in Directory.GetFiles(TexSrc, "*.png"))
        {
            var dst = Path.Combine(TexDir, Path.GetFileName(src));
            if (File.Exists(dst)) { n++; continue; }   // already imported on an earlier pass
            File.Copy(src, dst);
            var ti = AssetImporter.GetAtPath(dst) as TextureImporter;
            if (ti != null && Path.GetFileNameWithoutExtension(dst).EndsWith("_NRM", StringComparison.OrdinalIgnoreCase))
            {
                ti.textureType = TextureImporterType.NormalMap;
                ti.sRGBTexture = false;
                ti.SaveAndReimport();
                n++;
                continue;
            }
            if (ti == null) { AssetDatabase.ImportAsset(dst); ti = AssetImporter.GetAtPath(dst) as TextureImporter; }
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = true;
                ti.wrapMode = TextureWrapMode.Repeat;
                ti.maxTextureSize = 1024;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            n++;
        }
        AssetDatabase.Refresh();
        return n;
    }

    const string SkyPanoPath = "Assets/Sky/sky_pano.png";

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
            var m = new Material(sky) { name = "exastris_sky" };
            m.SetColor("_Zenith", new Color(0.30f, 0.45f, 0.66f, 1f));
            m.SetColor("_Horizon", new Color(0.74f, 0.79f, 0.84f, 1f));
            m.SetColor("_Ground", new Color(0.20f, 0.20f, 0.19f, 1f));
            m.SetVector("_SunDir", new Vector4(0.35f, 0.55f, 0.75f, 0f));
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
            RenderSettings.skybox = m;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.42f, 0.47f, 0.55f);
            RenderSettings.ambientEquatorColor = new Color(0.30f, 0.32f, 0.34f);
            RenderSettings.ambientGroundColor = new Color(0.16f, 0.16f, 0.15f);
        }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0009f;
        RenderSettings.fogColor = new Color(0.66f, 0.71f, 0.76f);
        if (UseBakery) AddLights();
        if (UseBakery) AddProbes();
        if (UseBakery) AddParticles();
        Debug.Log("[RT2] sky+fog applied");
    }

    static void AddLights()
    {
        var path = Path.Combine(DataDir, "lights.json");
        if (!File.Exists(path)) return;
        var doc = JsonUtility.FromJson<LightDoc>(File.ReadAllText(path));
        if (doc == null || doc.lights == null) return;
        int made = 0;
        foreach (var l in doc.lights)
        {
            if (l.pos == null || l.pos.Length < 3) continue;
            var go = new GameObject(string.IsNullOrEmpty(l.name) ? "light" : l.name);
            go.transform.position = new Vector3(l.pos[0], l.pos[1], l.pos[2]);
            if (l.rot != null && l.rot.Length >= 4)
                go.transform.rotation = new Quaternion(l.rot[0], l.rot[1], l.rot[2], l.rot[3]);
            var lt = go.AddComponent<Light>();
            lt.type = l.type == 1 ? LightType.Directional : (l.type == 0 ? LightType.Spot : LightType.Point);
            lt.color = (l.color != null && l.color.Length >= 3)
                ? new Color(l.color[0], l.color[1], l.color[2]) : Color.white;
            // The lamps are BAKED into the atlas, so adding them again double counts: at 12%
            // and even 3% the interior washes out.  They stay in the scene for inspection but
            // contribute nothing unless EXA_LIGHTSCALE says otherwise.
            float scale = 0f;
            var envScale = System.Environment.GetEnvironmentVariable("EXA_LIGHTSCALE");
            if (!string.IsNullOrEmpty(envScale)) float.TryParse(envScale, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out scale);
            lt.intensity = l.intensity * scale;
            lt.range = Mathf.Max(l.range, 0.5f);
            if (lt.type == LightType.Spot) lt.spotAngle = l.spot;
            lt.shadows = l.shadows > 0 ? LightShadows.Soft : LightShadows.None;
            made++;
        }
        Debug.Log("[RT2] lights=" + made);
    }

    static void AddParticles()
    {
        var path = Path.Combine(DataDir, "particles.json");
        if (!File.Exists(path)) return;
        var doc = JsonUtility.FromJson<ParticleDoc>(File.ReadAllText(path));
        if (doc == null || doc.particles == null) return;
        int made = 0;
        foreach (var pe in doc.particles)
        {
            if (pe.pos == null || pe.pos.Length < 3) continue;
            var go = new GameObject(string.IsNullOrEmpty(pe.name) ? "ps" : pe.name);
            go.transform.position = new Vector3(pe.pos[0], pe.pos[1], pe.pos[2]);
            var ps = go.AddComponent<ParticleSystem>();
            var em = ps.emission; em.enabled = false;   // placement only: module data not decoded yet
            made++;
        }
        Debug.Log("[RT2] particleEmitters=" + made);
    }

    static void AddProbes()
    {
        var path = Path.Combine(DataDir, "probes.json");
        if (!File.Exists(path)) return;
        var doc = JsonUtility.FromJson<ProbeDoc>(File.ReadAllText(path));
        if (doc == null || doc.probes == null) return;
        int made = 0;
        foreach (var p in doc.probes)
        {
            if (p.pos == null || p.pos.Length < 3) continue;
            var go = new GameObject(string.IsNullOrEmpty(p.name) ? "probe" : p.name);
            go.transform.position = new Vector3(p.pos[0], p.pos[1], p.pos[2]);
            var pr = go.AddComponent<ReflectionProbe>();
            pr.size = (p.size != null && p.size.Length >= 3)
                ? new Vector3(p.size[0], p.size[1], p.size[2]) : new Vector3(20f, 10f, 20f);
            pr.resolution = p.resolution > 0 ? Mathf.NextPowerOfTwo(p.resolution) : 128;
            if (p.offset != null && p.offset.Length >= 3)
                pr.center = new Vector3(p.offset[0], p.offset[1], p.offset[2]);
            // Mode 2 in the serialized data is BlendCubemap; those probes are meant to be baked,
            // so a realtime stand-in is the closest we can get without the bake.
            pr.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime;
            pr.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            pr.hdr = p.hdr;
            pr.boxProjection = p.boxProjection;
            if (p.near > 0f) pr.nearClipPlane = p.near;
            if (p.far > 0f) pr.farClipPlane = p.far;
            pr.cullingMask = -1;
            made++;
        }
        Debug.Log("[RT2] probes=" + made);
    }

    static Dictionary<string, Material> BuildMaterials()
    {
        var shader = UseBakery ? Shader.Find(BakeryShader) : Shader.Find("Standard");
        var tri = Shader.Find("ExAstris/Triplanar");
        var waterShader = Shader.Find("ExAstris/Water");
        if (shader == null) { Debug.LogError("[RT2] standard shader missing"); return new Dictionary<string, Material>(); }
        var doc = JsonUtility.FromJson<MatDoc>(File.ReadAllText(Path.Combine(DataDir, "materials_array.json")));
        var map = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);
        int alphaN = 0; foreach (var x0 in doc.items) if (x0.alpha) alphaN++;
        Debug.Log("[RT2] mats dir=" + DataDir + " items=" + doc.items.Length + " alpha=" + alphaN);
        foreach (var it in doc.items)
        {
            var path = MatDir + "/" + Sanitize(it.name) + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(shader) { name = it.name };
                AssetDatabase.CreateAsset(m, path);
            }
            // existing .mat assets were created with Standard on an earlier run, so the
            // bakery switch has to be applied to the asset, not only to fresh materials
            if (UseBakery && it.alpha)
            {
                // decals / leaking walls: their mask lives in the albedo alpha, so they need
                // the transparent variant instead of the opaque Bakery-lit shader
                var decal = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shaders/ExAstrisBakeryDecal.shader");
                if (decal == null) decal = Shader.Find("ExAstris/BakeryDecal");
                if (decal == null) Debug.LogWarning("[RT2] decal shader missing for " + it.name);
                else if (m.shader != decal) m.shader = decal;
            }
            else if (UseBakery && it.kind != "water" && it.kind != "cloud" && m.shader != shader) m.shader = shader;
            // clouds are alpha-blended planes high above the station; a lit opaque shader
            // turns them into grey slabs
            if (it.kind == "cloud")
            {
                var csh = Shader.Find("ExAstris/Cloud");
                if (csh != null)
                {
                    m.shader = csh;
                    m.SetColor("_Color", new Color(it.r, it.g, it.b, 1f));
                    m.SetFloat("_Opacity", 1.5f);
                    var ct = string.IsNullOrEmpty(it.albedo) ? null
                           : AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + it.albedo);
                    if (ct != null) m.SetTexture("_MainTex", ct);
                    EditorUtility.SetDirty(m);
                    map[it.name] = m;
                    continue;
                }
            }
            // water needs its own shader whether the asset is new or reused
            if (it.kind == "water" && waterShader != null && m.shader != waterShader)
            {
                m.shader = waterShader;
            }
            if (it.kind == "water")
            {
                m.SetColor("_Color", new Color(it.r, it.g, it.b, 1f));
                m.SetColor("_Shallow", new Color(Mathf.Min(it.r * 1.7f + 0.10f, 0.9f),
                                                Mathf.Min(it.g * 1.6f + 0.12f, 0.9f),
                                                Mathf.Min(it.b * 1.5f + 0.10f, 0.9f), 1f));
                m.SetFloat("_Glossiness", Mathf.Max(it.smooth, 0.8f));
                m.SetFloat("_Metallic", 0.05f);
                m.SetFloat("_Alpha", 0.74f);
                m.renderQueue = 3000;
            }
            if (it.splat != null && it.splat.Length >= 4 && !string.IsNullOrEmpty(it.control))
            {
                // Four-layer terrain on the *Bakery-lit* shader.  Switching to the stock
                // Standard surface shader (what ExAstris/Terrain4Splat uses) drops the baked
                // lightmap, and the hills then render as one flat bright green.  EXA_T4M
                // blends the four splat layers inside the same lit pass instead.
                var tsh = shader;
                if (tsh != null)
                {
                    m.shader = tsh;
                    m.EnableKeyword("EXA_T4M");
                    m.SetColor("_Color", new Color(it.r, it.g, it.b, 1f));
                    m.SetFloat("_Glossiness", it.smooth);
                    m.SetFloat("_Metallic", it.metallic);
                    m.SetFloat("_SplatScale", 200f);
                    // a material may only declare one layer (the station's 002 terrain has just
                    // _Splat2); leave the rest null and let the first real layer act as the base
                    Texture2D firstSplat = null;
                    for (int s = 0; s < 4; s++)
                    {
                        var t = string.IsNullOrEmpty(it.splat[s]) ? null
                              : AssetDatabase.LoadAssetAtPath<Texture2D>(TexFile(it.splat[s]));
                        if (t != null)
                        {
                            m.SetTexture("_Splat" + s, t);
                            if (firstSplat == null) firstSplat = t;
                        }
                    }
                    if (firstSplat != null)
                    {
                        for (int s = 0; s < 4; s++)
                            if (m.GetTexture("_Splat" + s) == null) m.SetTexture("_Splat" + s, firstSplat);
                    }
                    var ctl = AssetDatabase.LoadAssetAtPath<Texture2D>(TexFile(it.control));
                    if (ctl != null) m.SetTexture("_Control", ctl);
                    m.SetFloat("_ControlScale", 0.0016f);   // ~one control tile per 600 m
                    EditorUtility.SetDirty(m);
                    map[it.name] = m;
                    continue;
                }
            }

            Texture2D tex = null;
            if (!string.IsNullOrEmpty(it.albedo))
                tex = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + it.albedo);
            // the decal choice above must survive: this line used to overwrite every shader
            if (!(UseBakery && it.alpha)) m.shader = tex != null || tri == null ? shader : tri;
            if (UseBakery && !string.IsNullOrEmpty(it.nrm))
            {
                var nt0 = AssetDatabase.LoadAssetAtPath<Texture2D>(TexFile(it.nrm));
                if (nt0 != null) m.SetTexture("_BumpMap", nt0);
            }
            m.SetColor("_Color", new Color(it.r, it.g, it.b, 1f));
            m.SetFloat("_Metallic", it.metallic);
            m.SetFloat("_Glossiness", it.smooth);
            m.SetFloat("_Scale", it.scale <= 0f ? 0.3f : it.scale);
            m.renderQueue = it.alpha ? 3000 : -1;
            if (tex != null)
            {
                m.SetTexture("_MainTex", tex);
                m.mainTextureScale = new Vector2(it.sx == 0f ? 1f : it.sx, it.sy == 0f ? 1f : it.sy);
                m.mainTextureOffset = new Vector2(it.ox, it.oy);
            }
            EditorUtility.SetDirty(m);
            map[it.name] = m;
        }
        AssetDatabase.SaveAssets();
        var byShader = new Dictionary<string, int>();
        foreach (var m0 in map.Values)
        {
            var n0 = m0.shader == null ? "<null>" : m0.shader.name;
            byShader[n0] = byShader.TryGetValue(n0, out var c0) ? c0 + 1 : 1;
        }
        var sb0 = new System.Text.StringBuilder("[RT2] shaders:");
        foreach (var kv in byShader) sb0.Append(" " + kv.Key + "=" + kv.Value);
        Debug.Log(sb0.ToString());
        return map;
    }

    static Dictionary<string, Mesh> BuildMeshes()
    {
        var map = new Dictionary<string, Mesh>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Directory.GetFiles(BinDir, "*.bin"))
        {
            var name = Path.GetFileNameWithoutExtension(f);
            var assetPath = MeshDir + "/" + Sanitize(name) + ".asset";
            var known = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (known != null)
            {
                if (probe++ < 3)
                    Debug.Log("[RT2] mesh probe " + name + " verts=" + known.vertexCount +
                              " uv=" + (known.uv == null ? 0 : known.uv.Length) +
                              " uv2=" + (known.uv2 == null ? 0 : known.uv2.Length) +
                              " uv2first=" + (known.uv2 == null || known.uv2.Length == 0 ? "-" :
                                  known.uv2[0].x.ToString("F3") + "," + known.uv2[0].y.ToString("F3")));
                map[name] = known; continue;
            }
            Mesh m;
            try { m = ReadBin(f, name); }
            catch (Exception e) { Debug.LogWarning("[RT2] bad bin " + name + ": " + e.Message); continue; }
            if (m == null) continue;
            AssetDatabase.CreateAsset(m, assetPath);
            map[name] = m;
        }
        AssetDatabase.SaveAssets();
        return map;
    }

    static Mesh ReadBin(string path, string name)
    {
        var b = File.ReadAllBytes(path);
        if (b.Length < 16) return null;
        uint magic = BitConverter.ToUInt32(b, 0);
        if (magic != Magic) return null;
        int vcount = BitConverter.ToInt32(b, 4);
        int icount = BitConverter.ToInt32(b, 8);
        int flags = BitConverter.ToInt32(b, 12);
        int p = 16;
        var verts = new Vector3[vcount];
        for (int i = 0; i < vcount; i++, p += 12)
            verts[i] = new Vector3(BitConverter.ToSingle(b, p), BitConverter.ToSingle(b, p + 4), BitConverter.ToSingle(b, p + 8));
        Vector3[] norms = null;
        if ((flags & 1) != 0)
        {
            norms = new Vector3[vcount];
            for (int i = 0; i < vcount; i++, p += 12)
                norms[i] = new Vector3(BitConverter.ToSingle(b, p), BitConverter.ToSingle(b, p + 4), BitConverter.ToSingle(b, p + 8));
        }
        Vector2[] uvs = null;
        if ((flags & 2) != 0)
        {
            uvs = new Vector2[vcount];
            for (int i = 0; i < vcount; i++, p += 8)
                uvs[i] = new Vector2(BitConverter.ToSingle(b, p), BitConverter.ToSingle(b, p + 4));
        }
        Vector2[] uvs1 = null;
        if ((flags & 4) != 0)
        {
            uvs1 = new Vector2[vcount];
            for (int i = 0; i < vcount; i++, p += 8)
                uvs1[i] = new Vector2(BitConverter.ToSingle(b, p), BitConverter.ToSingle(b, p + 4));
        }
        if (p + icount * 4 > b.Length) return null;
        var tris = new int[icount];
        for (int i = 0; i < icount; i++, p += 4) tris[i] = (int)BitConverter.ToUInt32(b, p);

        // optional trailing sub-mesh table: uint32 count, then (start, count) pairs
        var subs = new List<Vector2Int>();
        if (p + 4 <= b.Length)
        {
            int ns = BitConverter.ToInt32(b, p); p += 4;
            if (ns > 0 && ns <= 16 && p + ns * 8 <= b.Length)
                for (int i = 0; i < ns; i++, p += 8)
                    subs.Add(new Vector2Int(BitConverter.ToInt32(b, p), BitConverter.ToInt32(b, p + 4)));
        }
        int subTotal = 0;
        foreach (var sv in subs) subTotal += sv.y;
        if (subs.Count < 2 || subTotal != icount) subs.Clear();

        var m = new Mesh { name = name };
        if (vcount > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        m.vertices = verts;
        if (subs.Count > 1)
        {
            m.subMeshCount = subs.Count;
            for (int i = 0; i < subs.Count; i++)
            {
                var slice = new int[subs[i].y];
                Array.Copy(tris, subs[i].x, slice, 0, subs[i].y);
                m.SetTriangles(slice, i, false);
            }
        }
        else
        {
            m.triangles = tris;
        }
        if (norms != null) m.normals = norms; else m.RecalculateNormals();
        if (uvs != null) m.uv = uvs;
        if (uvs1 != null) m.uv2 = uvs1;
        if (probe++ < 3)
            Debug.Log("[RT2] uv probe " + name + " flags=" + flags + " uv0=" + (uvs == null ? 0 : uvs.Length) +
                      " uv2=" + (uvs1 == null ? 0 : uvs1.Length) +
                      " first=" + (uvs1 == null || uvs1.Length == 0 ? "-" :
                          uvs1[0].x.ToString("F3") + "," + uvs1[0].y.ToString("F3")));
        m.RecalculateBounds();
        m.UploadMeshData(false);
        return m;
    }

    static string TexFile(string name)
    {
        return name.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
             ? TexDir + "/" + name : TexDir + "/" + name + ".png";
    }

    static string Sanitize(string s)
    {
        foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
        return s;
    }
}
