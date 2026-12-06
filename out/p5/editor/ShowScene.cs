using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Batchmode preview renderer that keeps the scene's own materials.
///
///   Unity.exe -batchmode -quit -projectPath <proj> -executeMethod ShowScene.Run
///
/// Environment knobs:
///   EXA_CHUNK    chunk name (default c01_railwaystation -> Assets/Scenes/RailwayStation.unity)
///   EXA_HIDE     comma separated name fragments to hide (e.g. "Terrain,Rock")
///   EXA_RADIUS   override the automatic framing radius
///   EXA_CAM      "x,y,z"  explicit camera position (interiors); EXA_LOOK "x,y,z" is the target
///   EXA_LMSCALE  scale applied to Unity lightmaps when the scene has them (default 0.42)
///   EXA_LMINT    global multiplier for the Bakery lightmap shader (default 1.0)
///   EXA_BLOOM    bloom strength (default 0.55), EXA_EXPOSURE (default 1.0)
public static class ShowScene
{
    static readonly string Chunk = System.Environment.GetEnvironmentVariable("EXA_CHUNK");
    const int W = 1920, H = 1080;
    static Material postMat;

    public static void Run()
    {
        string chunk = string.IsNullOrEmpty(Chunk) ? "c01_railwaystation" : Chunk;
        // BuildMapScene2 writes the railway station to a fixed path, everything else is
        // Assets/Scenes/<chunk>.unity.
        string sceneName = chunk == "c01_railwaystation" ? "RailwayStation" : chunk;
        string scenePath = "Assets/Scenes/" + sceneName + ".unity";
        if (!File.Exists(scenePath)) { Debug.LogError("[SHOW] missing scene " + scenePath); return; }

        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        bool baked = LightmapSettings.lightmaps.Length > 0;

        float lmInt = EnvFloat("EXA_LMINT", 1f);
        Shader.SetGlobalFloat("_LMGlobal", lmInt);
        // average sky colour for the metallic reflection term in ExAstris/BakeryLit
        var skyTint = new Color(EnvFloat("EXA_SKYR", 0.66f), EnvFloat("EXA_SKYG", 0.73f),
                                EnvFloat("EXA_SKYB", 0.84f), 1f);
        Shader.SetGlobalColor("_SkyTint", skyTint);
        Shader.SetGlobalFloat("_MetalBoost", EnvFloat("EXA_METAL", 1f));
        // the dumped Bakery vector4 may be (x,y,w,h) while the shader wants (sx,sy,ox,oy)
        Shader.SetGlobalFloat("_LMSwap", EnvFloat("EXA_LMSWAP", 0f));

        var hideList = System.Environment.GetEnvironmentVariable("EXA_HIDE");
        bool skyOnly = System.Environment.GetEnvironmentVariable("EXA_SKYONLY") == "1";
        bool showSky = System.Environment.GetEnvironmentVariable("EXA_SHOWSKY") == "1";
        var all = Object.FindObjectsOfType<MeshRenderer>();
        int huge = 0;
        var hugeNames = new System.Collections.Generic.List<string>();
        var keep = new System.Collections.Generic.List<MeshRenderer>();
        foreach (var r in all)
        {
            string n = r.name;
            // the sky dome and the fog cubes are not placed by the builder any more, but hide
            // anything left over; the clouds must stay visible now that they have a shader
            bool skip = skyOnly || (!showSky &&
                     (n.IndexOf("SkyCube", System.StringComparison.OrdinalIgnoreCase) >= 0
                      || n.IndexOf("SkySphere", System.StringComparison.OrdinalIgnoreCase) >= 0));
            if (!string.IsNullOrEmpty(hideList))
                foreach (var h in hideList.Split(','))
                    if (h.Length > 0 && n.IndexOf(h, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    { skip = true; break; }
            // material-level filter: the white plaza slab has to be traced to either its
            // geometry or its material, and hiding by material name is the fastest split
            var hideMat = System.Environment.GetEnvironmentVariable("EXA_HIDEMAT");
            if (!skip && !string.IsNullOrEmpty(hideMat))
            {
                var sh0 = r.sharedMaterial;
                var nm0 = sh0 != null ? sh0.name : "";
                foreach (var hm in hideMat.Split(','))
                    if (hm.Length > 0 && nm0.IndexOf(hm, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    { skip = true; break; }
            }
            if (skip) { r.gameObject.SetActive(false); continue; }
            if (r.bounds.extents.magnitude > 3000f)
            {
                // the cliffs behind the station are kilometres wide; if they are being
                // dropped here the map looks bald for a reason that is not the sky
                huge++;
                if (hugeNames.Count < 24)
                    hugeNames.Add(n + " ext=" + r.bounds.extents.magnitude.ToString("F0",
                        System.Globalization.CultureInfo.InvariantCulture));
                continue;
            }
            keep.Add(r);
        }
        if (keep.Count == 0 && !skyOnly) { Debug.LogError("[SHOW] no renderers"); return; }
        if (huge > 0)
            Debug.Log("[SHOW] huge-culled=" + huge + " :: " + string.Join(" | ", hugeNames));

        Bounds b = default(Bounds);
        float radius;
        int used = 0;
        if (skyOnly)
        {
            // pure sky pass: no geometry, so the framing maths has nothing to work with
            RenderSettings.fog = false;
            b = new Bounds(new Vector3(0f, 1500f, 0f), Vector3.one * 40f);
            radius = 20f;
        }
        else
        {
            // centre on the median renderer: clouds and terrain sit kilometres away
            var xs = new System.Collections.Generic.List<float>();
            var ys = new System.Collections.Generic.List<float>();
            var zs = new System.Collections.Generic.List<float>();
            foreach (var r in keep) { xs.Add(r.bounds.center.x); ys.Add(r.bounds.center.y); zs.Add(r.bounds.center.z); }
            xs.Sort(); ys.Sort(); zs.Sort();
            var med = new Vector3(xs[xs.Count / 2], ys[ys.Count / 2], zs[zs.Count / 2]);
            bool started = false;
            foreach (var r in keep)
            {
                if ((r.bounds.center - med).magnitude > 400f) continue;
                if (!started) { b = r.bounds; started = true; } else b.Encapsulate(r.bounds);
                used++;
            }
            radius = EnvFloat("EXA_RADIUS", Mathf.Max(b.extents.magnitude, 1f));
        }
        Debug.Log("[SHOW] " + sceneName + " renderers=" + keep.Count + " used=" + used +
                  " baked=" + baked + " center=" + b.center + " radius=" + radius.ToString("F1"));

        // Unity lightmaps (only used by chunks that still carry the self-bake)
        if (baked)
        {
            float lm = EnvFloat("EXA_LMSCALE", 0.42f);
            var lms = LightmapSettings.lightmaps;
            for (int i = 0; i < lms.Length; i++)
            {
                var src = lms[i].lightmapColor;
                if (src == null) continue;
                var tmp = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
                var scale = new Material(Shader.Find("Hidden/ExAstris/LightmapScale"));
                scale.SetFloat("_Mul", lm);
                Graphics.Blit(src, tmp, scale);
                var prev0 = RenderTexture.active;
                RenderTexture.active = tmp;
                var dst = new Texture2D(src.width, src.height, TextureFormat.RGBAHalf, false, true);
                dst.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
                dst.Apply();
                RenderTexture.active = prev0;
                RenderTexture.ReleaseTemporary(tmp);
                lms[i].lightmapColor = dst;
            }
            Debug.Log("[SHOW] lightmaps scaled=" + lms.Length + " x" + lm);
        }

        BuildLights(baked);
        ApplySkyPano();

        Probe(keep);
        DumpBounds(keep);
        SurfMap(keep);

        // EXA_FRAME=<substring>: frame every renderer whose name matches, which is the only
        // practical way to aim at a spot the node list only gives in local space
        string frame = System.Environment.GetEnvironmentVariable("EXA_FRAME");
        if (!string.IsNullOrEmpty(frame))
        {
            Bounds fb = default(Bounds); bool has = false;
            foreach (var r in Object.FindObjectsOfType<Renderer>())
            {
                if (r.name.IndexOf(frame, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (!has) { fb = r.bounds; has = true; } else fb.Encapsulate(r.bounds);
            }
            if (has)
            {
                float s2 = Mathf.Max(fb.size.x, fb.size.z, 1f);
                Vector3 eye = fb.center + new Vector3(0f, fb.size.y * 0.5f + s2 * 0.35f, -s2 * 1.1f);
                var CI = System.Globalization.CultureInfo.InvariantCulture;
                System.Environment.SetEnvironmentVariable("EXA_CAMS",
                    eye.x.ToString("F2", CI) + "," + eye.y.ToString("F2", CI) + "," + eye.z.ToString("F2", CI) + ",180,12");
                Debug.Log("[SHOW] frame=" + frame + " center=" + fb.center + " size=" + fb.size);
            }
            else Debug.LogWarning("[SHOW] frame=" + frame + " matched no renderer");
        }
        var camGo = new GameObject("ShowCam");
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = EnvFloat("EXA_FOV", 55f);
        cam.nearClipPlane = EnvFloat("EXA_NEAR", 0.3f);
        cam.farClipPlane = EnvFloat("EXA_FAR", 5000f);
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.allowHDR = true;

        var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);

        var c = b.center;
        var jobFile = System.Environment.GetEnvironmentVariable("EXA_JOBFILE");
        if (!string.IsNullOrEmpty(jobFile) && File.Exists(jobFile))
        {
            // One scene load, N shots.  Each line: from|look|fov|out
            // The scene load dominates a single run (~40 s) while one extra frame costs
            // about a second, so batching is what makes the compare loop bearable.
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            int jidx = 1;
            foreach (var line in File.ReadAllLines(jobFile))
            {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#")) continue;
                var parts = line.Split('|');
                if (parts.Length < 3) continue;
                var from = ParseVec(parts[0], c);
                var at = ParseVec(parts[1], from + Vector3.forward);
                float fov;
                if (!float.TryParse(parts[2], System.Globalization.NumberStyles.Float, ci, out fov)) fov = 55f;
                string outPath = parts.Length >= 4 ? parts[3].Trim() : null;
                cam.fieldOfView = fov;
                Shot(cam, rt, from, at, jidx++, outPath);
            }
            Debug.Log("[SHOW] jobfile shots=" + (jidx - 1) + " from " + jobFile);
            return;
        }

        var camEnv = System.Environment.GetEnvironmentVariable("EXA_CAM");
        var yawsEnv = System.Environment.GetEnvironmentVariable("EXA_YAWS");
        var camsEnv = System.Environment.GetEnvironmentVariable("EXA_CAMS");
        if (!string.IsNullOrEmpty(camsEnv))
        {
            // Explicit camera list "x,y,z,yaw,pitch;x,y,z,yaw,pitch;..." - one shot per entry.
            // Used to fit the reference camera: several candidate poses in a single run.
            var CI = System.Globalization.CultureInfo.InvariantCulture;
            int idx = 1;
            foreach (var one in camsEnv.Split(';'))
            {
                if (string.IsNullOrEmpty(one.Trim())) continue;
                var p = one.Trim().Split(',');
                if (p.Length < 5) continue;
                var from = new Vector3(float.Parse(p[0], CI), float.Parse(p[1], CI), float.Parse(p[2], CI));
                float yawDeg = float.Parse(p[3], CI), pitchDeg = float.Parse(p[4], CI);
                var dir = Quaternion.Euler(pitchDeg, yawDeg, 0f) * Vector3.forward;
                Shot(cam, rt, from, from + dir * 10f, idx++);
            }
            Debug.Log("[SHOW] cams shots=" + (idx - 1));
        }
        else if (!string.IsNullOrEmpty(yawsEnv))
        {
            // Panoramic sweep: fixed camera position, one shot per yaw.
            // Yaw convention is Unity's: 0 looks along +Z, 90 along +X.
            var from0 = ParseVec(camEnv, c);
            float pitch = EnvFloat("EXA_PITCH", 0f);
            int idx = 1;
            foreach (var p in yawsEnv.Split(','))
            {
                if (!float.TryParse(p, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out var yawDeg)) continue;
                var dir = Quaternion.Euler(pitch, yawDeg, 0f) * Vector3.forward;
                Shot(cam, rt, from0, from0 + dir * 10f, idx++);
            }
            Debug.Log("[SHOW] sweep from=" + from0 + " pitch=" + pitch + " shots=" + (idx - 1));
        }
        else if (!string.IsNullOrEmpty(camEnv))
        {
            var from = ParseVec(camEnv, c);
            var at = ParseVec(System.Environment.GetEnvironmentVariable("EXA_LOOK"), c);
            Shot(cam, rt, from, at, 1);
            Debug.Log("[SHOW] manual cam from=" + from + " at=" + at);
        }
        else
        {
            Shot(cam, rt, c + new Vector3(1f, 0.55f, -0.95f).normalized * radius * 1.15f, c, 1);
            Shot(cam, rt, c + new Vector3(-0.9f, 0.38f, 1.0f).normalized * radius * 1.20f, c, 2);
            Shot(cam, rt, c + new Vector3(0.55f, 0.10f, -1f).normalized * radius * 0.55f, c + Vector3.up * radius * 0.08f, 3);
            Shot(cam, rt, c + new Vector3(0.02f, 1f, 0.03f).normalized * radius * 1.5f, c, 4);
        }

        Object.DestroyImmediate(camGo);
        rt.Release();
        Debug.Log("[SHOW] done -> " + Prefix(chunk));
    }

    // Swap the scene's skybox for the probe-derived equirect panorama at render time so
    // the sky can be iterated without a 15 minute BuildMapScene2 rebuild.
    //   EXA_SKYGRADIENT=1  keep the old ExAstris/Sky gradient
    //   EXA_SKYYAW         panorama yaw in degrees
    //   EXA_SKYEXP         sky exposure multiplier
    //   EXA_SKYFOG         how much the horizon pulls towards the fog colour
    static void ApplySkyPano()
    {
        // the custom shaders don't use Unity's fog multi_compile, so hand them the values
        Shader.SetGlobalFloat("_ExaFogDensity", EnvFloat("EXA_FOG", 0.00028f));
        {
            var fc0 = RenderSettings.fogColor;
            string fcs = System.Environment.GetEnvironmentVariable("EXA_FOGC");
            if (!string.IsNullOrEmpty(fcs))
            {
                var pp0 = fcs.Split(',');
                if (pp0.Length >= 3)
                    fc0 = new Color(float.Parse(pp0[0]), float.Parse(pp0[1]), float.Parse(pp0[2]));
            }
            Shader.SetGlobalVector("_ExaFogColor", new Vector4(fc0.r, fc0.g, fc0.b, 1f));
        }
        if (System.Environment.GetEnvironmentVariable("EXA_SKYGRADIENT") == "1") return;
        const string pathDefault = "Assets/Sky/sky_pano.png";
        string path = System.Environment.GetEnvironmentVariable("EXA_SKYPANO");
        if (string.IsNullOrEmpty(path)) path = pathDefault;
        if (!File.Exists(path)) return;
        // the env probe samples mips for roughness; without them a rough floor reflected
        // the sharp zenith instead of a blurred dome
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null && !imp.mipmapEnabled)
            {
                imp.mipmapEnabled = true;
                imp.SaveAndReimport();
                Debug.Log("[SHOW] sky pano mipmaps enabled");
            }
        }
        var pan = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        var sh = Shader.Find("ExAstris/SkyPano");
        if (pan == null || sh == null)
        {
            Debug.LogWarning("[SHOW] sky pano missing (" + (pan == null ? "texture" : "shader") + ")");
            return;
        }
        var m = new Material(sh) { name = "exastris_sky_pano" };
        m.SetTexture("_Pano", pan);
        m.SetFloat("_SkySat", EnvFloat("EXA_SKYSAT", 1f));
        {
            string cm = System.Environment.GetEnvironmentVariable("EXA_CLOUDMASK");
            if (!string.IsNullOrEmpty(cm) && File.Exists(cm))
            {
                var t = AssetDatabase.LoadAssetAtPath<Texture2D>(cm);
                if (t == null) { var raw = File.ReadAllBytes(cm); t = new Texture2D(2,2,TextureFormat.RGBA32,true,false); t.LoadImage(raw); }
                if (t != null) { m.SetTexture("_CloudMask", t); Debug.Log("[SHOW] cloud mask=" + cm); }
            }
            m.SetFloat("_CloudAmt", EnvFloat("EXA_CLOUDAMT", 0f));
            m.SetFloat("_CloudThr", EnvFloat("EXA_CLOUDTHR", 0.35f));
        }
        m.SetFloat("_Yaw", EnvFloat("EXA_SKYYAW", 0f));
        // runtime fog knobs: the block ships ExponentialSquared at 0.0009, which is
        // invisible past ~300 m, while the original shows real aerial perspective
        {
            float dens = EnvFloat("EXA_FOG", -1f);
            if (dens >= 0f)
            {
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogDensity = dens;
            }
            string fc = System.Environment.GetEnvironmentVariable("EXA_FOGC");
            if (!string.IsNullOrEmpty(fc))
            {
                var pp = fc.Split(',');
                if (pp.Length >= 3)
                    RenderSettings.fogColor = new Color(float.Parse(pp[0]), float.Parse(pp[1]), float.Parse(pp[2]));
            }
        }
        // sky panorama doubles as the environment probe for the metal path, unless a
        // separate baked environment (e.g. a station reflection probe turned into an
        // equirect) is supplied: the sky alone is far too blue for floor reflections
        Texture envTex = pan;
        string envPath = System.Environment.GetEnvironmentVariable("EXA_ENVPANO");
        if (!string.IsNullOrEmpty(envPath) && File.Exists(envPath))
        {
            var imp = AssetImporter.GetAtPath(envPath) as TextureImporter;
            if (imp != null && !imp.mipmapEnabled) { imp.mipmapEnabled = true; imp.SaveAndReimport(); }
            Texture2D t2 = AssetDatabase.LoadAssetAtPath<Texture2D>(envPath);
            if (t2 == null)
            {
                byte[] raw = File.ReadAllBytes(envPath);
                t2 = new Texture2D(2, 2, TextureFormat.RGBA32, true, false);
                t2.LoadImage(raw);
            }
            if (t2 != null) { envTex = t2; Debug.Log("[SHOW] env pano=" + envPath); }
        }
        Shader.SetGlobalTexture("_EnvPano", envTex);
        Shader.SetGlobalFloat("_EnvMip", EnvFloat("EXA_ENVMIP", 3.5f));
        Shader.SetGlobalFloat("_EnvMix", EnvFloat("EXA_ENVMIX", 1f));
        Shader.SetGlobalFloat("_MetalDiffuse", EnvFloat("EXA_METALDIFF", 0.55f));
        Shader.SetGlobalFloat("_Fill", EnvFloat("EXA_FILL", 0.35f));
        Shader.SetGlobalFloat("_MetalAdd", EnvFloat("EXA_METALADD", 0f));
        Shader.SetGlobalFloat("_EnvDesat", EnvFloat("EXA_ENVDESAT", 0f));
        Shader.SetGlobalFloat("_LMGain", EnvFloat("EXA_LMGAIN", 1f));
        {
            var lt = System.Environment.GetEnvironmentVariable("EXA_LMTINT");
            Color c = Color.white;
            if (!string.IsNullOrEmpty(lt))
            {
                var q = lt.Split(',');
                if (q.Length >= 3) c = new Color(float.Parse(q[0]), float.Parse(q[1]), float.Parse(q[2]));
            }
            Shader.SetGlobalVector("_LMTint", c);
        }
        m.SetFloat("_Yaw", EnvFloat("EXA_SKYYAW", 0f));
        m.SetFloat("_Exposure", EnvFloat("EXA_SKYEXP", 1f));
        m.SetFloat("_HorizonFog", EnvFloat("EXA_SKYFOG", 0.25f));
        m.SetFloat("_SunDisc", EnvFloat("EXA_SUNDISC", 2f));
        m.SetVector("_SunDir", new Vector4(EnvFloat("EXA_SUNX", 0.35f), EnvFloat("EXA_SUNY", 0.55f),
                                           EnvFloat("EXA_SUNZ", 0.75f), 0f));
        RenderSettings.skybox = m;
        Debug.Log("[SHOW] skybox=pano yaw=" + EnvFloat("EXA_SKYYAW", 0f).ToString("F1") +
                  " exp=" + EnvFloat("EXA_SKYEXP", 1f).ToString("F2"));
        TuneClouds();
        DumpMats();
        DumpRay();
        DumpSub();
    }

    // Is a multi-material mesh actually carrying more than one sub-mesh at render time?
    static void DumpSub()
    {
        var f = System.Environment.GetEnvironmentVariable("EXA_SUB");
        if (string.IsNullOrEmpty(f)) return;
        int n = 0;
        foreach (var mf in UnityEngine.Object.FindObjectsOfType<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            if (mf.sharedMesh.name.IndexOf(f, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
            var mr = mf.GetComponent<MeshRenderer>();
            var mats = mr != null ? mr.sharedMaterials : null;
            Debug.Log("[SUB] " + mf.sharedMesh.name + " sub=" + mf.sharedMesh.subMeshCount +
                      " mats=" + (mats == null ? -1 : mats.Length) +
                      " mat0=" + (mats != null && mats.Length > 0 && mats[0] ? mats[0].name : "-") +
                      " mat1=" + (mats != null && mats.Length > 1 && mats[1] ? mats[1].name : "-") +
                      " pos=" + mf.transform.position.ToString("F1"));
            if (++n >= 12) break;
        }
        Debug.Log("[SUB] matches=" + n);
    }

    // Quick self-check: is the albedo texture actually bound to the slot the shader samples?
    static void DumpMats()
    {
        if (System.Environment.GetEnvironmentVariable("EXA_DUMPMATS") != "1") return;
        int total = 0, nullTex = 0, shown = 0;
        var seen = new System.Collections.Generic.HashSet<string>();
        foreach (var r in Object.FindObjectsOfType<Renderer>())
        {
            foreach (var mat in r.sharedMaterials)
            {
                if (mat == null || !seen.Add(mat.name)) continue;
                total++;
                var t = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                if (t == null) nullTex++;
                if (shown < 25)
                {
                    shown++;
                    Debug.Log("[MAT] " + mat.name + " shader=" + (mat.shader ? mat.shader.name : "null") +
                              " mainTex=" + (t ? t.name : "NULL") +
                              " color=" + (mat.HasProperty("_Color") ? mat.GetColor("_Color").ToString() : "-"));
                }
            }
        }
        Debug.Log("[MAT] total=" + total + " nullMainTex=" + nullTex);
    }

    // Which renderer is under a given world point?  Bounds-based, no colliders needed.
    static void DumpRay()
    {
        var p = System.Environment.GetEnvironmentVariable("EXA_RAY");
        if (string.IsNullOrEmpty(p)) return;
        var v = p.Split(',');
        if (v.Length < 3) return;
        var o = new Vector3(EnvFloat("EXA_RAYY", 0f), 0f, 0f);
        var origin = new Vector3(float.Parse(v[0], System.Globalization.CultureInfo.InvariantCulture),
                                 float.Parse(v[1], System.Globalization.CultureInfo.InvariantCulture),
                                 float.Parse(v[2], System.Globalization.CultureInfo.InvariantCulture));
        var ray = new Ray(origin, Vector3.down);
        var hits = new System.Collections.Generic.List<(float d, string s)>();
        foreach (var r in Object.FindObjectsOfType<Renderer>())
        {
            if (!r.bounds.IntersectRay(ray, out float d)) continue;
            var mats = new System.Text.StringBuilder();
            foreach (var mat in r.sharedMaterials) mats.Append(mat ? mat.name + "(tex=" +
                (mat.HasProperty("_MainTex") && mat.GetTexture("_MainTex") ? "y" : "n") + ")" : "null").Append(' ');
            hits.Add((d, r.name + " " + mats));
        }
        hits.Sort((a, b) => a.d.CompareTo(b.d));
        for (int i = 0; i < Mathf.Min(6, hits.Count); i++)
            Debug.Log("[RAY] " + hits[i].d.ToString("F1") + " " + hits[i].s);
        Debug.Log("[RAY] hits=" + hits.Count + " from " + origin);
    }

    // The station's clouds are 10 big unlit alpha meshes.  Their shader default opacity
    // makes them read as opaque white slabs; EXA_CLOUDOP scales that and EXA_CLOUDTINT
    // tints them towards the sky so they read as haze instead of paper cut-outs.
    static void TuneClouds()
    {
        float op = EnvFloat("EXA_CLOUDOP", 0.35f);
        var tint = new Color(EnvFloat("EXA_CLOUDTR", 1f), EnvFloat("EXA_CLOUDTG", 1f),
                             EnvFloat("EXA_CLOUDSB", 1f), 1f);
        int n = 0;
        foreach (var r in Object.FindObjectsOfType<Renderer>())
        {
            foreach (var mat in r.sharedMaterials)
            {
                if (mat == null || mat.shader == null || mat.shader.name != "ExAstris/Cloud") continue;
                mat.SetFloat("_Opacity", op);
                mat.SetColor("_Color", tint);
                n++;
            }
        }
        Debug.Log("[SHOW] clouds tuned n=" + n + " opacity=" + op.ToString("F2"));
    }

    static void BuildLights(bool baked)
    {
        if (!baked)
        {
            var fillGo = new GameObject("Fill");
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.72f, 0.80f, 0.90f);
            fill.intensity = 0.35f;
            fill.shadows = LightShadows.None;
            fillGo.transform.rotation = Quaternion.Euler(38f, 210f, 0f);
        }
        var sunGo = new GameObject("Sun");
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.96f, 0.90f);
        sun.intensity = baked ? 0.18f : 0.85f;
        sun.shadows = LightShadows.Soft;
        sunGo.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        if (!baked) RenderSettings.ambientLight = new Color(0.26f, 0.27f, 0.30f);
    }

    static float EnvFloat(string name, float fallback)
    {
        var v = System.Environment.GetEnvironmentVariable(name);
        if (!string.IsNullOrEmpty(v) && float.TryParse(v, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var f))
            return f;
        return fallback;
    }

    /// <summary>
    /// EXA_PROBE "x,y,z": report every renderer whose world bounds contain the point,
    /// plus the exact height where a vertical ray through the point crosses its mesh.
    /// Used to find out what the floor under a given spot really is.
    /// </summary>
    /// <summary>
    /// EXA_DUMPBOUNDS=1 (EXA_BOUNDSMIN metres, default 20): log every renderer whose
    /// world bounds are larger than the threshold, so we can see where the big
    /// merged meshes (ground, floors, terrain) actually sit.
    /// </summary>
    static void DumpBounds(System.Collections.Generic.List<MeshRenderer> keep)
    {
        if (string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("EXA_DUMPBOUNDS"))) return;
        float min = EnvFloat("EXA_BOUNDSMIN", 20f);
        var rows = new System.Collections.Generic.List<string>();
        foreach (var r in keep)
        {
            if (!r.enabled) continue;
            if (r.bounds.size.magnitude < min) continue;
            var mf = r.GetComponent<MeshFilter>();
            var meshName = mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "(no mesh)";
            rows.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[BOUNDS] {0} | go={1} | min=({2:F1},{3:F1},{4:F1}) max=({5:F1},{6:F1},{7:F1}) | size=({8:F1},{9:F1},{10:F1})",
                meshName, r.name,
                r.bounds.min.x, r.bounds.min.y, r.bounds.min.z,
                r.bounds.max.x, r.bounds.max.y, r.bounds.max.z,
                r.bounds.size.x, r.bounds.size.y, r.bounds.size.z));
        }
        rows.Sort();
        foreach (var s in rows) Debug.Log(s);
        Debug.Log("[BOUNDS] rows=" + rows.Count + " min=" + min);
    }

    static void Probe(System.Collections.Generic.List<MeshRenderer> keep)
    {
        var env = System.Environment.GetEnvironmentVariable("EXA_PROBE");
        if (string.IsNullOrEmpty(env)) return;
        foreach (var one in env.Split(';'))
        {
            if (string.IsNullOrEmpty(one.Trim())) continue;
            ProbeOne(keep, ParseVec(one.Trim(), Vector3.zero));
        }
    }

    static void ProbeOne(System.Collections.Generic.List<MeshRenderer> keep, Vector3 p)
    {
        var rows = new System.Collections.Generic.List<string>();
        foreach (var r in keep)
        {
            if (!r.enabled) continue;
            if (!r.bounds.Contains(p)) continue;
            var mf = r.GetComponent<MeshFilter>();
            var mesh = mf != null ? mf.sharedMesh : null;
            var meshName = mesh != null ? mesh.name : "(no mesh)";
            float hitY = 0f;
            bool hit = mesh != null && RayDown(r, mesh, p, out hitY);
            var mats = "";
            foreach (var m in r.sharedMaterials)
                mats += (m != null ? m.name : "null") + " ";
            rows.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[PROBE] {0} | go={1} | hitY={2} | boundsY=[{3:F2},{4:F2}] | size=({5:F1},{6:F1},{7:F1}) | mats={8}",
                meshName, r.name, hit ? hitY.ToString("F3") : "none",
                r.bounds.min.y, r.bounds.max.y,
                r.bounds.size.x, r.bounds.size.y, r.bounds.size.z, mats.TrimEnd()));
        }
        rows.Sort();
        foreach (var s in rows) Debug.Log(s);
        Debug.Log("[PROBE] point=" + p + " candidates=" + rows.Count);
    }

    static bool RayDown(Renderer r, Mesh mesh, Vector3 origin, out float hitY)
    {
        hitY = 0f;
        var tris = mesh.triangles;
        var verts = mesh.vertices;
        var m = r.transform.localToWorldMatrix;
        var d = Vector3.down;
        float best = float.MaxValue;
        bool found = false;
        for (int i = 0; i + 2 < tris.Length; i += 3)
        {
            var a = m.MultiplyPoint3x4(verts[tris[i]]);
            var b = m.MultiplyPoint3x4(verts[tris[i + 1]]);
            var c = m.MultiplyPoint3x4(verts[tris[i + 2]]);
            var e1 = b - a;
            var e2 = c - a;
            var pv = Vector3.Cross(d, e2);
            float det = Vector3.Dot(e1, pv);
            if (Mathf.Abs(det) < 1e-9f) continue;
            float inv = 1f / det;
            var tv = origin - a;
            float u = Vector3.Dot(tv, pv) * inv;
            if (u < 0f || u > 1f) continue;
            var qv = Vector3.Cross(tv, e1);
            float v = Vector3.Dot(d, qv) * inv;
            if (v < 0f || u + v > 1f) continue;
            float t = Vector3.Dot(e2, qv) * inv;
            if (t > 0f && t < best) { best = t; found = true; }
        }
        if (found) hitY = origin.y - best;
        return found;
    }

    static bool RayDownCached(int[] tris, Vector3[] verts, Matrix4x4 m, Vector3 origin, out float hitY)
    {
        hitY = 0f;
        var d = Vector3.down;
        float best = float.MaxValue;
        bool found = false;
        for (int i = 0; i + 2 < tris.Length; i += 3)
        {
            var a = m.MultiplyPoint3x4(verts[tris[i]]);
            var b = m.MultiplyPoint3x4(verts[tris[i + 1]]);
            var c = m.MultiplyPoint3x4(verts[tris[i + 2]]);
            var e1 = b - a;
            var e2 = c - a;
            var pv = Vector3.Cross(d, e2);
            float det = Vector3.Dot(e1, pv);
            if (Mathf.Abs(det) < 1e-9f) continue;
            float inv = 1f / det;
            var tv = origin - a;
            float u = Vector3.Dot(tv, pv) * inv;
            if (u < 0f || u > 1f) continue;
            var qv = Vector3.Cross(tv, e1);
            float v = Vector3.Dot(d, qv) * inv;
            if (v < 0f || u + v > 1f) continue;
            float t = Vector3.Dot(e2, qv) * inv;
            if (t > 0f && t < best) { best = t; found = true; }
        }
        if (found) hitY = origin.y - best;
        return found;
    }

    /// <summary>
    /// EXA_SURFMAP "x0,z0,x1,z1,step": cast a vertical ray down from EXA_SURFTOP (default -61)
    /// at every grid point and write the top-most surface (y, mesh, go, first material) to
    /// EXA_SURFOUT.  This maps which mesh really is the visible surface of an area, which a
    /// single probe point cannot show.
    /// </summary>
    static void SurfMap(System.Collections.Generic.List<MeshRenderer> keep)
    {
        var spec = System.Environment.GetEnvironmentVariable("EXA_SURFMAP");
        if (string.IsNullOrEmpty(spec)) return;
        var CI = System.Globalization.CultureInfo.InvariantCulture;
        var p = spec.Split(',');
        if (p.Length < 5) { Debug.Log("[SURF] bad spec " + spec); return; }
        float x0 = float.Parse(p[0], CI), z0 = float.Parse(p[1], CI);
        float x1 = float.Parse(p[2], CI), z1 = float.Parse(p[3], CI), step = float.Parse(p[4], CI);
        float top = EnvFloat("EXA_SURFTOP", -61f);
        var outPath = System.Environment.GetEnvironmentVariable("EXA_SURFOUT");
        if (string.IsNullOrEmpty(outPath)) outPath = @"D:\harnessworking\exastris\tmp\cmp\surfmap.txt";
        int nx = (int)Mathf.Round((x1 - x0) / step) + 1;
        int nz = (int)Mathf.Round((z1 - z0) / step) + 1;
        var cache = new System.Collections.Generic.Dictionary<Mesh, int[]>();
        var vcache = new System.Collections.Generic.Dictionary<Mesh, Vector3[]>();
        var sb = new System.Text.StringBuilder();
        for (int iz = 0; iz < nz; iz++)
        {
            for (int ix = 0; ix < nx; ix++)
            {
                var q = new Vector3(x0 + ix * step, top, z0 + iz * step);
                float bestY = float.NegativeInfinity;
                string bm = "-", bg = "-", bmat = "-";
                foreach (var r in keep)
                {
                    if (!r.enabled) continue;
                    var b = r.bounds;
                    if (q.x < b.min.x || q.x > b.max.x || q.z < b.min.z || q.z > b.max.z) continue;
                    if (b.min.y > top) continue;   // mesh entirely above the ray start
                    var mf = r.GetComponent<MeshFilter>();
                    var mesh = mf != null ? mf.sharedMesh : null;
                    if (mesh == null) continue;
                    int[] tris;
                    Vector3[] verts;
                    if (!cache.TryGetValue(mesh, out tris)) { tris = mesh.triangles; cache[mesh] = tris; }
                    if (!vcache.TryGetValue(mesh, out verts)) { verts = mesh.vertices; vcache[mesh] = verts; }
                    float hy;
                    if (!RayDownCached(tris, verts, r.transform.localToWorldMatrix, q, out hy)) continue;
                    if (hy > bestY)
                    {
                        bestY = hy;
                        bm = mesh.name;
                        bg = r.name;
                        bmat = r.sharedMaterials.Length > 0 && r.sharedMaterials[0] != null ? r.sharedMaterials[0].name : "-";
                    }
                }
                sb.AppendFormat(CI, "{0:F2} {1:F2} {2:F3} {3} {4} {5}\n", q.x, q.z, bestY, bm, bg, bmat);
            }
        }
        System.IO.File.WriteAllText(outPath, sb.ToString());
        Debug.Log("[SURF] wrote " + outPath + " grid=" + nx + "x" + nz);
    }

    static Vector3 ParseVec(string s, Vector3 fallback)
    {
        if (string.IsNullOrEmpty(s)) return fallback;
        var p = s.Split(',');
        if (p.Length < 3) return fallback;
        float x, y, z;
        if (float.TryParse(p[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out x) &&
            float.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out y) &&
            float.TryParse(p[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out z))
            return new Vector3(x, y, z);
        return fallback;
    }

    static string Prefix(string chunk) { return @"D:\tools\test\" + chunk + "_show"; }

    static Material PostMat()
    {
        if (postMat != null) return postMat;
        var sh = Shader.Find("ExAstris/Post");
        if (sh == null) { Debug.LogWarning("[SHOW] post shader missing"); return null; }
        postMat = new Material(sh) { name = "show_post" };
        return postMat;
    }

    static void Shot(Camera cam, RenderTexture rt, Vector3 from, Vector3 at, int index, string outPath = null)
    {
        cam.transform.position = from;
        cam.transform.LookAt(at, Vector3.up);

        // HDR target -> bright pass -> separable blur -> ACES composite, so the preview is not
        // a raw linear dump of albedo*lightmap
        var q = cam.transform.rotation;
        Debug.Log("[SHOW] shot " + index + " q=" + q.x.ToString("F6") + "," + q.y.ToString("F6") + "," +
                  q.z.ToString("F6") + "," + q.w.ToString("F6") + " fov=" + cam.fieldOfView.ToString("F3"));
        var hdr = RenderTexture.GetTemporary(rt.width, rt.height, 24,
                                             RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear);
        cam.targetTexture = hdr;
        cam.Render();
        cam.targetTexture = null;

        var mat = PostMat();
        if (mat != null)
        {
            var bright = RenderTexture.GetTemporary(rt.width / 4, rt.height / 4, 0,
                                                    RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear);
            var blur = RenderTexture.GetTemporary(rt.width / 4, rt.height / 4, 0,
                                                  RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear);
            Graphics.Blit(hdr, bright, mat, 0);
            Graphics.Blit(bright, blur, mat, 1);
            Graphics.Blit(blur, bright, mat, 2);
            mat.SetTexture("_BloomTex", bright);
            mat.SetFloat("_Bloom", EnvFloat("EXA_BLOOM", 0.55f));
            // 0.62 was measured against a reference screenshot: it puts the median luminance
            // at 0.43 and the 25th percentile at 0.30, which is where the original sits.
            mat.SetFloat("_Exposure", EnvFloat("EXA_EXPOSURE", 0.55f));
            mat.SetFloat("_Lift", EnvFloat("EXA_LIFT", 0.0f));
            mat.SetFloat("_HighScale", EnvFloat("EXA_HIGAIN", 0.86f));
            // ACES eats chroma; the reference sits near 0.14 mean HSV saturation while the
            // bare chain lands near 0.08, so put it back after the tonemap.
            mat.SetFloat("_Saturation", EnvFloat("EXA_SAT", 1.2f));
            // the reference keeps shadows airy (p25 0.307 vs our 0.25) and rolls the top of
            // the range off below white (p95 0.706 vs our 0.75); one knob each
            mat.SetFloat("_Shadows", EnvFloat("EXA_SHADOWS", 0f));
            mat.SetFloat("_TopComp", EnvFloat("EXA_TOPCOMP", 0f));
            Graphics.Blit(hdr, rt, mat, 3);
            RenderTexture.ReleaseTemporary(bright);
            RenderTexture.ReleaseTemporary(blur);
        }
        else
        {
            Graphics.Blit(hdr, rt);
        }
        RenderTexture.ReleaseTemporary(hdr);

        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        string path = string.IsNullOrEmpty(outPath)
            ? Prefix(Chunk ?? "c01_railwaystation") + "_" + index + ".png"
            : outPath;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Debug.Log("[SHOW] wrote " + path);
    }
}
