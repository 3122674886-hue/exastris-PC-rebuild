// Native-import path, round 7: bind our own meshes AND our own materials + Bakery lightmaps onto
// the AssetRipper-exported prefab, then render the same camera pose the JSON-built scene uses.
//
// Round 6 bound 1017/1143 renderers by world position alone and gave every submesh one grey
// Standard material.  Two things change here:
//   * binding keys on the whole transform (position + rotation + world scale) and on the
//     GameObject name first, because 174 of our 1140 mesh nodes share a position with another
//     node (LOD pairs and duplicated props) and a position-only key silently bound the wrong mesh;
//   * materials/lightmaps come from D:/tools/test/native_matmap.json (built by work/native_matmap.py
//     from materials_array.json + bakery.json), using the same ExAstris/BakeryLit + MPB lightmap
//     rect scheme as BuildMapScene2.cs.
//
// Everything is data driven off that one JSON so the probe can be re-run after any dump change
// without touching C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class NativeProbe
{
    const uint Magic = 0x45584D53;

    [Serializable]
    public class MatRec
    {
        public string name, albedo, nrm, kind, control;
        public string[] splat;
        public float r, g, b, metallic, smooth, scale;
        public bool alpha;
    }

    [Serializable]
    public class NodeRec
    {
        public string name;
        public float[] p, q, s;
        public string mesh;
        public int[] mats;
        public string atlas;
        public float[] rect;
        // lightmap decision from work/native_lmfb.py: "rect" (own bake), "const" (measured
        // material/kind mean), "none" (with a reason).  lmColor is the constant RGB.
        public string lm, lmReason;
        public float[] lmColor;
    }

    [Serializable]
    public class AtlasRec
    {
        public string name, final, dirmask;
    }

    [Serializable]
    public class MapData
    {
        public string meshDir, texDir, lmDir, skyPano, envPano;
        public MatRec[] materials;
        public NodeRec[] nodes;
        public AtlasRec[] atlases;
    }

    static MapData M;
    static readonly Dictionary<string, Mesh> meshCache = new Dictionary<string, Mesh>(StringComparer.OrdinalIgnoreCase);
    static readonly Dictionary<string, Texture2D> texCache = new Dictionary<string, Texture2D>();
    static readonly Dictionary<string, Texture2D> lmCache = new Dictionary<string, Texture2D>();
    static Material[] materials;
    static Material postMat;
    static readonly StringBuilder csv = new StringBuilder();

    public static void Run()
    {
        var prefabPath = "Assets/Res/Maps/C01/Chunks/C01_RailwayStation.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) { Debug.LogError("[NP] prefab missing: " + prefabPath); EditorApplication.Exit(1); }

        var mapPath = Env("EXA_MAPMAP", @"D:\tools\test\native_matmap.json");
        if (!File.Exists(mapPath)) { Debug.LogError("[NP] map missing: " + mapPath); EditorApplication.Exit(1); }
        M = JsonUtility.FromJson<MapData>(File.ReadAllText(mapPath));
        Debug.Log("[NP] map: materials=" + M.materials.Length + " nodes=" + M.nodes.Length +
                  " atlases=" + M.atlases.Length);

        bool useMats = Env("EXA_NOMAT", "0") != "1";

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // materials and the sky/lightmap textures are non-asset objects: they must be created
        // AFTER the scene swap, otherwise NewScene destroys them and every renderer ends up with
        // a null material (which Unity draws as magenta -- it cost one debugging round)
        BuildMaterials(useMats);
        SetGlobals();
        var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

        // ---- lookup tables -------------------------------------------------
        var byName = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        var byXf = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        var byPos = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        for (int i = 0; i < M.nodes.Length; i++)
        {
            var n = M.nodes[i];
            Add(byName, n.name, i);
            Add(byXf, XfKey(n.p, n.q, n.s), i);
            Add(byPos, PosKey(n.p), i);
        }
        var used = new bool[M.nodes.Length];
        Debug.Log("[NP] tables: names=" + byName.Count + " xform=" + byXf.Count + " pos=" + byPos.Count);

        int renderers = 0, bound = 0, byNameHit = 0, byXfHit = 0, byPosHit = 0, byNear = 0, unbound = 0, skySkipped = 0;
        int nameAgree = 0, nameDiffer = 0, noMeshFile = 0, noLm = 0, multiMat = 0;
        int lmRect = 0, lmConst = 0;
        // EXA_LMCONST=0 isolates the measured-constant fallback (the 4 no-bake billboards) so its
        // contribution can be measured against the same shot.
        bool lmConstOn = EnvF("EXA_LMCONST", 1f) > 0.5f;
        var lmNone = new Dictionary<string, int>();
        var kindRend = new Dictionary<string, int>();
        var kindShader = new Dictionary<string, int>();

        csv.AppendLine("gameobject,node,method,mesh,mats,atlas");

        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
        {
            var goName = mf.gameObject.name;
            // sky shells (SkySphere / SkyCube_Fog / ..._Sky_001) are 200000-unit boxes; the shot
            // gets its sky from the panorama, so these must never be bound or they cover the frame
            if (goName.IndexOf("sky", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                mf.gameObject.SetActive(false);
                skySkipped++;
                continue;
            }
            renderers++;
            var t = mf.transform;
            int idx = -1;
            string how = "";

            // 1) exact name, disambiguated by transform when the dump has several goes with it
            List<int> cand;
            if (byName.TryGetValue(goName, out cand))
            {
                idx = Pick(cand, used, t, true);
                if (idx >= 0) { how = "name"; byNameHit++; }
            }
            // 2) full transform (position + rotation + lossy scale, 3 decimals)
            if (idx < 0 && byXf.TryGetValue(XfKey(t.position, t.rotation, t.lossyScale), out cand))
            {
                idx = Pick(cand, used, t, false);
                if (idx >= 0) { how = "xform"; byXfHit++; }
            }
            // 3) position only, 2 decimals (round-6 behaviour, kept as the safety net)
            if (idx < 0 && byPos.TryGetValue(PosKey(t.position), out cand))
            {
                idx = Pick(cand, used, t, false);
                if (idx >= 0) { how = "pos"; byPosHit++; }
            }
            // 4) nearest unused node within 5 cm
            if (idx < 0)
            {
                idx = Nearest(t.position, used, 0.05f);
                if (idx >= 0) { how = "near"; byNear++; }
            }
            if (idx < 0)
            {
                unbound++;
                // AssetRipper exported the renderers but not their shaders, so an unbound
                // renderer keeps a material whose shader is missing and Unity draws it with
                // the magenta error shader.  A single giant backdrop plane among them paints
                // the entire frame magenta (that is exactly what happened on the first run),
                // so unbound renderers are hidden instead of left to destroy the shot.
                var mr0 = mf.GetComponent<MeshRenderer>();
                if (mr0 != null) mr0.enabled = false;
                Debug.Log("[NP] unbound (hidden): " + goName);
                csv.AppendLine(Esc(goName) + ",,,,," + "UNBOUND");
                continue;
            }
            used[idx] = true;
            var node = M.nodes[idx];
            if (string.Equals(node.name, goName, StringComparison.Ordinal)) nameAgree++; else nameDiffer++;

            var mesh = MeshFor(node.mesh);
            if (mesh == null) { noMeshFile++; csv.AppendLine(Esc(goName) + "," + Esc(node.name) + "," + how + ",,MISSING,"); continue; }

            var mr = mf.GetComponent<MeshRenderer>();
            if (mr == null) mr = mf.gameObject.AddComponent<MeshRenderer>();
            int subs = mesh.subMeshCount > 0 ? mesh.subMeshCount : 1;
            var list = new Material[subs];
            if (node.mats != null && node.mats.Length > 0)
            {
                if (subs > 1 && node.mats.Length > 1) multiMat++;
                for (int i = 0; i < subs; i++) list[i] = materials[node.mats[i % node.mats.Length]];
            }
            else list[0] = Fallback();
            mr.sharedMaterials = list;
            mf.sharedMesh = mesh;

            // EXA_HUGECULL>0 drops renderers whose bounds are kilometres wide, the same rule
            // ShowScene.Run applies (huge-culled=1 :: ..._Sky_001 ext=346410).  The native
            // scene still contains those cliff slabs, so leaving this off is what makes the
            // horizon band differ; the knob exists to show how much of the delta they own.
            float hugeM = EnvF("EXA_HUGECULL", 0f);
            if (hugeM > 0f)
            {
                var b = mesh.bounds;
                var sc = mr.transform.lossyScale;
                var ext = new Vector3(b.extents.x * Mathf.Abs(sc.x), b.extents.y * Mathf.Abs(sc.y),
                                      b.extents.z * Mathf.Abs(sc.z));
                if (ext.magnitude > hugeM) { mr.enabled = false; hugeCulled++; }
            }

            string atlasName = "";
            // Lightmaps.  native_matmap.json carries a per-node decision from work/native_lmfb.py
            // instead of the old "skip terrain/water/cloud/light" heuristic:
            //   rect  - the node has its own Bakery atlas + rect (all normal props)
            //   const - no bake of its own, but other renderers of the same material (or kind)
            //           WERE baked: use the measured mean of their rect tiles as _LMColor
            //   none  - nothing measurable exists; the reason is counted and logged below
            // Terrain keeps the old verdict: its bakery rect does not line up with the terrain
            // uv2 (every axis order yields a 1%-wide strip or a page wrap, mean 0.049), so a
            // per-object rect paints the island black.  It stays lightmap-free and gets its
            // variation from the four splat layers instead.
            string kind = (node.mats != null && node.mats.Length > 0 && M.materials[node.mats[0]] != null)
                ? M.materials[node.mats[0]].kind : "plain";
            string lmode = string.IsNullOrEmpty(node.lm) ? "none" : node.lm;
            if (lmode == "rect" && (kind != "terrain" || EnvF("EXA_TERRAINLM", 1f) > 0.5f) && !string.IsNullOrEmpty(node.atlas))
            {
                var a = AtlasOf(node.atlas);
                if (a != null)
                {
                    atlasName = a.name;
                    var mpb = new MaterialPropertyBlock();
                    mr.GetPropertyBlock(mpb);
                    mpb.SetTexture("_LMAtlas", LmTex(a.final));
                    mpb.SetTexture("_LMDir", LmTex(a.dirmask));
                    var rc = node.rect != null && node.rect.Length >= 4 ? node.rect : new float[] { 0, 0, 1, 1 };
                    // BuildMapScene2 hands the raw dump vector4 straight to _LMRect; the shader
                    // does uvLM = lmr.zw + uv2 * lmr.xy after the optional _LMSwap.  Same here so
                    // this probe matches the JSON-built scene exactly.
                    if (EnvF("EXA_LMIDENT", 0f) > 0.5f) { /* diagnostic: leave _LMRect at its 1,1,0,0 default */ }
                    else mpb.SetVector("_LMRect", new Vector4(rc[0], rc[1], rc[2], rc[3]));
                    mr.SetPropertyBlock(mpb);
                    lmRect++;
                }
                else { noLm++; lmNone[kind] = (lmNone.TryGetValue(kind, out var q1) ? q1 : 0) + 1; }
            }
            else if (lmode == "const" && node.lmColor != null && node.lmColor.Length >= 3 && lmConstOn)
            {
                // A 1x1 white atlas makes uvLM irrelevant, so the whole material is a flat
                // _LMColor.  _LMDirStrength = 0 removes the direction-map term (the default
                // "grey" texture would otherwise shave 16% off the constant).
                var mpb = new MaterialPropertyBlock();
                mr.GetPropertyBlock(mpb);
                mpb.SetTexture("_LMAtlas", Texture2D.whiteTexture);
                mpb.SetTexture("_LMDir", Texture2D.whiteTexture);
                mpb.SetFloat("_LMDirStrength", 0f);
                mpb.SetColor("_LMColor", new Color(node.lmColor[0], node.lmColor[1], node.lmColor[2], 1f));
                mr.SetPropertyBlock(mpb);
                atlasName = "const:" + node.lmColor[0].ToString("F3", CultureInfo.InvariantCulture) + "/" +
                            node.lmColor[1].ToString("F3", CultureInfo.InvariantCulture) + "/" +
                            node.lmColor[2].ToString("F3", CultureInfo.InvariantCulture);
                lmConst++;
            }
            else
            {
                noLm++;
                lmNone[kind] = (lmNone.TryGetValue(kind, out var q2) ? q2 : 0) + 1;
                if (lmNone[kind] <= 2) Debug.Log("[NP] lm=none " + goName + " kind=" + kind + " : " + node.lmReason);
            }
            bound++;
            kindRend[kind] = (kindRend.TryGetValue(kind, out var kr) ? kr : 0) + 1;
            {
                var m0 = list.Length > 0 ? list[0] : null;
                string sn = m0 == null || m0.shader == null ? "null" : m0.shader.name;
                string key = kind + "->" + sn;
                kindShader[key] = (kindShader.TryGetValue(key, out var ks) ? ks : 0) + 1;
            }
            var matNames = new string[list.Length];
            for (int i = 0; i < list.Length; i++) matNames[i] = list[i] != null ? list[i].name : "";
            csv.AppendLine(Esc(goName) + "," + Esc(node.name) + "," + how + "," + node.mesh + "," +
                           string.Join("|", matNames) + "," + atlasName);
        }

        Debug.Log("[NP] renderers=" + renderers + " sky=" + skySkipped + " bound=" + bound + " (" + Pct(bound, renderers) + ")" +
                  " byName=" + byNameHit + " byXform=" + byXfHit + " byPos=" + byPosHit + " byNear=" + byNear +
                  " unbound=" + unbound);

        // one block per material kind: how many materials it has, how many renderers got it and
        // which shader they actually ended up on (this is the check for the water/cloud/terrain
        // branches, because a later assignment silently overwriting the pick would show up here)
        foreach (var kv in kindRend)
        {
            var sb = new StringBuilder();
            sb.Append("[NP] kind=").Append(kv.Key)
              .Append(" materials=").Append(matKind.TryGetValue(kv.Key, out var mk) ? mk : 0)
              .Append(" renderers=").Append(kv.Value).Append(" shaders=");
            foreach (var sk in kindShader)
            {
                string pre = kv.Key + "->";
                if (sk.Key.StartsWith(pre, StringComparison.Ordinal))
                    sb.Append(sk.Key.Substring(pre.Length)).Append('=').Append(sk.Value).Append(' ');
            }
            if (kv.Key == "terrain") sb.Append("(EXA_T4M ").Append(terrainT4M).Append(" mats)");
            Debug.Log(sb.ToString());
        }
        {
            var sb = new StringBuilder();
            foreach (var kv in lmNone) sb.Append(kv.Key).Append('=').Append(kv.Value).Append(' ');
            Debug.Log("[NP] lightmap: rect=" + lmRect + " const=" + lmConst + " none=" + noLm +
                      " | none by kind: " + sb.ToString().Trim());
        }

        // Anything that is not a MeshRenderer we bound can only hurt: AssetRipper did not export
        // the shaders, so those renderers point at a missing shader and Unity draws them with the
        // magenta error shader.  One such full-screen object invalidates the whole shot.
        var hist = new Dictionary<string, int>();
        int killed = 0;
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
        {
            var tn = r.GetType().Name;
            hist[tn] = (hist.TryGetValue(tn, out var c) ? c : 0) + 1;
            if (r is MeshRenderer) continue;
            var sh = r.sharedMaterial != null ? r.sharedMaterial.shader : null;
            bool broken = sh == null || sh.name == "Hidden/InternalErrorShader";
            if (broken) { r.enabled = false; killed++; }
        }
        var hs = new StringBuilder();
        foreach (var kv in hist) hs.Append(kv.Key).Append('=').Append(kv.Value).Append(' ');
        Debug.Log("[NP] renderer types: " + hs.ToString().Trim() + " | disabled(non-mesh, broken shader)=" + killed);

        {
            var shaders = new Dictionary<string, int>();
            var big = new List<MeshRenderer>();
            foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!mr.enabled) continue;
                foreach (var m in mr.sharedMaterials)
                {
                    string n = m == null ? "null-material" : (m.shader == null ? "null-shader" : m.shader.name);
                    shaders[n] = (shaders.TryGetValue(n, out var cc) ? cc : 0) + 1;
                }
                big.Add(mr);
            }
            var ss = new StringBuilder();
            foreach (var kv in shaders) ss.Append(kv.Key).Append('=').Append(kv.Value).Append(' ');
            Debug.Log("[NP] shaders: " + ss.ToString().Trim());
            big.Sort((a, b) => b.bounds.extents.sqrMagnitude.CompareTo(a.bounds.extents.sqrMagnitude));
            for (int i = 0; i < Math.Min(5, big.Count); i++)
                Debug.Log("[NP] big[" + i + "] " + big[i].name + " ext=" + big[i].bounds.extents +
                          " center=" + big[i].bounds.center + " mat=" +
                          (big[i].sharedMaterial != null ? big[i].sharedMaterial.name : "null"));
        }
        Debug.Log("[NP] bound-name==go-name: " + nameAgree + ", differ: " + nameDiffer +
                  ", missing mesh file: " + noMeshFile + ", no lightmap: " + noLm + ", multi-material: " + multiMat);
        var statsPath = Env("EXA_STATS", @"D:\tools\test\native_bind.csv");
        File.WriteAllText(statsPath, csv.ToString());

        // ShowScene.BuildLights(baked=false) adds a sun (0.85, 1/.96/.90, Euler 48,-30,0) and a
        // fill (0.35, .72/.80/.90, Euler 38,210,0); BakeryLit has no ForwardBase pass so they do
        // not touch the lightmapped props, but the water surface shader is lit by them and that
        // was one more avoidable difference.  Ambient is the Trilight set by BuildMapScene2.
        var lightGo = new GameObject("np_sun");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = EnvF("EXA_SUN", 0.85f);
        light.color = new Color(1f, 0.96f, 0.90f);
        light.shadows = LightShadows.Soft;
        light.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        var fillGo = new GameObject("np_fill");
        var fill = fillGo.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = EnvF("EXA_FILLLIGHT", 0.35f);
        fill.color = new Color(0.72f, 0.80f, 0.90f);
        fill.shadows = LightShadows.None;
        fill.transform.rotation = Quaternion.Euler(38f, 210f, 0f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.42f, 0.47f, 0.55f);
        RenderSettings.ambientEquatorColor = new Color(0.30f, 0.32f, 0.34f);
        RenderSettings.ambientGroundColor = new Color(0.16f, 0.16f, 0.15f);

        var camGo = new GameObject("np_cam");
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = float.Parse(Env("EXA_FOV", "55"), CultureInfo.InvariantCulture);
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 5000f;
        var from = ParseVec(Env("EXA_CAM", "-1089.189,-63.980,111.890"));
        var at = ParseVec(Env("EXA_LOOK", "-1089.189,-65.430,111.890"));
        camGo.transform.position = from;
        camGo.transform.LookAt(at, Vector3.up);

        SetupSky(cam);
        // ShowScene.cs renders into a DefaultHDR target and runs the post stack on that; the
        // camera must be HDR here too or the bloom bright-pass sees an already clipped frame.
        cam.allowHDR = true;

        if (Env("EXA_DIAG", "0") == "1") Diag(cam);

        const int W = 1920, H = 1080;
        var hdr = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear);
        cam.targetTexture = hdr;
        cam.Render();
        cam.targetTexture = null;

        var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        // EXA_POST=0 reproduces the pre-round-8 output (raw HDR blit, no tonemap) so the two
        // versions can be compared pixel by pixel at the same camera pose.
        bool usePost = EnvF("EXA_POST", 1f) > 0.5f;
        if (usePost) Post(hdr, rt); else Graphics.Blit(hdr, rt);
        RenderTexture.ReleaseTemporary(hdr);

        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        Debug.Log("[NP] post=" + (usePost ? "on" : "off") + " bloom=" + EnvF("EXA_BLOOM", 0.55f).ToString("F2") +
                  " threshold=" + EnvF("EXA_THRESHOLD", 0.85f).ToString("F2") +
                  " exposure=" + EnvF("EXA_EXPOSURE", 0.55f).ToString("F2") +
                  " sat=" + EnvF("EXA_SAT", 1.2f).ToString("F2") +
                  " lift=" + EnvF("EXA_LIFT", 0f).ToString("F2") +
                  " high=" + EnvF("EXA_HIGAIN", 0.86f).ToString("F2") +
                  " sky=" + Env("EXA_SKY", "mainsky") + " hdr=" + cam.allowHDR);
        Debug.Log("[NP] device=" + SystemInfo.graphicsDeviceType + " '" + SystemInfo.graphicsDeviceVersion +
                  "' cs=" + QualitySettings.activeColorSpace + " cam=" + cam.pixelWidth + "x" + cam.pixelHeight +
                  " cull=" + cam.cullingMask + " active=" + root.activeInHierarchy +
                  " px(960,540)=" + tex.GetPixel(960, 540) + " px(5,5)=" + tex.GetPixel(5, 5));
        var outPath = Env("EXA_OUT", @"D:\tools\test\native_probe.png");
        File.WriteAllBytes(outPath, tex.EncodeToPNG());
        Debug.Log("[NP] wrote " + outPath);
        EditorApplication.Exit(0);
    }

    // ---------------------------------------------------------------- materials

    static void BuildMaterials(bool useMats)
    {
        materials = new Material[M.materials.Length];
        var lit = useMats ? Shader.Find("ExAstris/BakeryLit") : null;
        var decal = useMats ? Shader.Find("ExAstris/BakeryDecal") : null;
        // water and clouds need their own shaders; terrain keeps BakeryLit + the EXA_T4M
        // keyword so it does not lose the lightmap (same rule the main scene uses)
        // EXA_KINDS=0 reproduces the round-7 behaviour (all three kinds on the generic BakeryLit
        // branch) so the before/after panel pair differs in exactly one switch.
        bool useKinds = EnvF("EXA_KINDS", 1f) > 0.5f;
        var waterSh = useMats && useKinds ? Shader.Find("ExAstris/Water") : null;
        var cloudSh = useMats && useKinds ? Shader.Find("ExAstris/Cloud") : null;
        if (lit == null)
        {
            Debug.LogWarning("[NP] ExAstris/BakeryLit not found, falling back to Standard");
            lit = Shader.Find("Standard");
            decal = null;
        }
        var fb = new Material(lit) { name = "np_fallback" };
        fb.SetColor("_Color", new Color(0.72f, 0.73f, 0.76f));
        if (fb.HasProperty("_Metallic")) fb.SetFloat("_Metallic", 0f);
        if (fb.HasProperty("_Glossiness")) fb.SetFloat("_Glossiness", 0.2f);
        materialsFallback = fb;

        int withTex = 0, withNrm = 0, alphaDecal = 0, missingTex = 0, cloudN = 0, waterN = 0, terrainN = 0;
        int splatTex = 0, splatMissing = 0;
        matKind.Clear();
        terrainT4M = 0;
        for (int i = 0; i < M.materials.Length; i++)
        {
            var rec = M.materials[i];
            var kind = rec.kind == null ? "" : rec.kind;
            matKind[kind] = (matKind.TryGetValue(kind, out var mkc) ? mkc : 0) + 1;
            Shader sh = lit;
            if (kind == "cloud" && cloudSh != null) sh = cloudSh;
            else if (kind == "water" && waterSh != null) sh = waterSh;
            else if (rec.alpha && decal != null) sh = decal;
            var m = new Material(sh) { name = rec.name };
            if (sh == cloudSh) cloudN++;
            else if (sh == waterSh) waterN++;
            else if (sh == decal) alphaDecal++;
            if (!string.IsNullOrEmpty(rec.albedo))
            {
                var t = Tex(rec.albedo);
                if (t != null) { m.SetTexture("_MainTex", t); withTex++; }
                else missingTex++;
            }
            if (!string.IsNullOrEmpty(rec.nrm))
            {
                var t = Tex(rec.nrm);
                if (t != null) { m.SetTexture("_BumpMap", t); withNrm++; }
            }
            m.SetColor("_Color", new Color(rec.r, rec.g, rec.b, 1f));
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", rec.metallic);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", rec.smooth);
            if (m.HasProperty("_Scale")) m.SetFloat("_Scale", rec.scale > 0f ? rec.scale : 1f);
            if (m.HasProperty("_LMIntensity")) m.SetFloat("_LMIntensity", 1f);
            if (m.HasProperty("_LMColor")) m.SetColor("_LMColor", Color.white);
            if (m.HasProperty("_LMDirStrength")) m.SetFloat("_LMDirStrength", EnvF("EXA_LMDIRSTR", 0.75f));
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            if (sh == cloudSh)
            {
                m.SetColor("_Color", Color.white);
                m.SetFloat("_Opacity", 1.5f);
            }
            else if (sh == waterSh)
            {
                m.SetColor("_Color", new Color(rec.r, rec.g, rec.b, 1f));
                m.SetColor("_Shallow", new Color(Mathf.Min(rec.r * 1.7f + 0.10f, 0.9f),
                                                 Mathf.Min(rec.g * 1.6f + 0.12f, 0.9f),
                                                 Mathf.Min(rec.b * 1.5f + 0.10f, 0.9f), 1f));
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", Mathf.Max(rec.smooth, 0.8f));
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.05f);
                if (m.HasProperty("_Alpha")) m.SetFloat("_Alpha", 0.74f);
            }
            // Terrain: BakeryLit stays the shader (it still samples the bake when one exists), but
            // EXA_T4M swaps the albedo for four splat layers weighted by _Control.  Binding the
            // albedo alone is what made the island grey in the round-7 run: T4M without splats
            // has nothing to sample.  Same values as BuildMapScene2 (splatScale 200, control 0.0016).
            if (kind == "terrain" && sh == lit && useKinds)
            {
                m.EnableKeyword("EXA_T4M");
                terrainT4M++;
                if (m.HasProperty("_SplatScale")) m.SetFloat("_SplatScale", 200f);
                if (m.HasProperty("_ControlScale")) m.SetFloat("_ControlScale", 0.0016f);
                Texture first = null;
                if (rec.splat != null)
                {
                    for (int s = 0; s < rec.splat.Length && s < 4; s++)
                    {
                        if (string.IsNullOrEmpty(rec.splat[s])) continue;
                        var t = Tex(rec.splat[s]);
                        if (t == null) { splatMissing++; continue; }
                        m.SetTexture("_Splat" + s, t);
                        splatTex++;
                        if (first == null) first = t;
                    }
                }
                else splatMissing += 4;
                if (first != null)
                    for (int s = 0; s < 4; s++)
                        if (m.GetTexture("_Splat" + s) == null) { m.SetTexture("_Splat" + s, first); splatTex++; }
                if (!string.IsNullOrEmpty(rec.control))
                {
                    var c = Tex(rec.control);
                    if (c != null) m.SetTexture("_Control", c);
                    else { Debug.LogWarning("[NP] terrain control missing: " + rec.control); splatMissing++; }
                }
                else Debug.LogWarning("[NP] terrain material without control: " + rec.name);
            }
            materials[i] = m;
        }
        Debug.Log("[NP] materials=" + materials.Length + " albedo ok=" + withTex + " normal ok=" + withNrm +
                  " decal=" + alphaDecal + " cloud=" + cloudN + " water=" + waterN + " terrain(T4M)=" + terrainT4M +
                  " splatTex=" + splatTex + " splatMissing=" + splatMissing +
                  " missing albedo=" + missingTex);
        if (materials.Length > 0 && materials[0] != null)
            Debug.Log("[NP] first material shader=" + materials[0].shader.name + " supported=" +
                      materials[0].shader.isSupported + " passes=" + materials[0].passCount);
    }

    static Material materialsFallback;
    static readonly Dictionary<string, int> matKind = new Dictionary<string, int>();
    static int terrainT4M;
    static int hugeCulled;
    static Material Fallback() { return materialsFallback; }

    static void SetGlobals()
    {
        // ShowScene.cs owns these in the JSON-built scene; this project has no such script, so
        // without them every BakeryLit surface renders black (metal term multiplies by 0).
        Shader.SetGlobalFloat("_LMGlobal", EnvF("EXA_LMINT", 1f));
        Shader.SetGlobalFloat("_LMGain", EnvF("EXA_LMGAIN", 1f));
        // every one of the 1305 material instances in the JSON-built scene serialises
        // _LMDirStrength: 0.75; the shader default is 0.35 and the probe used to force 1.0,
        // which shaves ~25% off the baked term wherever the direction mask points away from
        // the sun.  Per-material now (a global cannot override a material property).
        Shader.SetGlobalFloat("_LMDirStrength", EnvF("EXA_LMDIRSTR", 0.75f));
        Shader.SetGlobalVector("_LMTint", Color.white);
        Shader.SetGlobalColor("_SkyTint", new Color(EnvF("EXA_SKYR", 0.66f), EnvF("EXA_SKYG", 0.73f),
                                                    EnvF("EXA_SKYB", 0.84f), 1f));
        Shader.SetGlobalFloat("_MetalBoost", EnvF("EXA_METAL", 1f));
        Shader.SetGlobalFloat("_LMSwap", EnvF("EXA_LMSWAP", 0f));
        Shader.SetGlobalFloat("_MetalDiffuse", EnvF("EXA_METALDIFF", 0.55f));
        Shader.SetGlobalFloat("_MetalAdd", EnvF("EXA_METALADD", 0f));
        Shader.SetGlobalFloat("_Fill", EnvF("EXA_FILL", 0.35f));
        Shader.SetGlobalFloat("_EnvDesat", EnvF("EXA_ENVDESAT", 0f));
        Shader.SetGlobalFloat("_EnvMix", EnvF("EXA_ENVMIX", 1f));
        Shader.SetGlobalFloat("_EnvMip", EnvF("EXA_ENVMIP", 3.5f));
        Shader.SetGlobalFloat("_ExaFogDensity", EnvF("EXA_FOG", 0.00028f));
        // BuildMapScene2.ApplySkyAndFog sets RenderSettings.fog (exp², 0.0009, colour .66/.71/.76)
        // and ShowScene hands the same colour to the shader global.  The old probe only set the
        // hand-rolled global, so the surface-shader water never saw Unity's fog.  Both now match.
        var fogCol = new Color(EnvF("EXA_FOGC_R", 0.66f), EnvF("EXA_FOGC_G", 0.71f), EnvF("EXA_FOGC_B", 0.76f), 1f);
        Shader.SetGlobalVector("_ExaFogColor", new Vector4(fogCol.r, fogCol.g, fogCol.b, 1f));
        RenderSettings.fog = EnvF("EXA_RTFOG", 1f) > 0.5f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = EnvF("EXA_RTFOGD", 0.0009f);
        RenderSettings.fogColor = fogCol;
        // ShowScene.cs defaults the reflection probe to the sky panorama and only swaps in a baked
        // environment when EXA_ENVPANO is set; mirror that so this shot is comparable.
        var envPath = Env("EXA_ENVPANO", M.skyPano);
        var pano = string.IsNullOrEmpty(envPath) ? null : LoadPng(envPath, true, false);
        if (pano != null) Shader.SetGlobalTexture("_EnvPano", pano);
        else Shader.SetGlobalTexture("_EnvPano", Texture2D.whiteTexture);
        Debug.Log("[NP] globals set, envPano=" + (pano != null ? Path.GetFileName(envPath) : "white"));
    }

    // Isolate "the render target readback is broken" from "the scene renders broken": render a
    // clear-only frame and a geometry frame into the same kind of RT and report the pixels.
    static void Diag(Camera cam)
    {
        var rt = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        var tex = new Texture2D(256, 256, TextureFormat.RGB24, false);
        var savedMask = cam.cullingMask;
        var savedFlags = cam.clearFlags;
        var savedBg = cam.backgroundColor;

        cam.cullingMask = 0;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.red;
        cam.targetTexture = rt;
        cam.Render();
        cam.targetTexture = null;
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        Debug.Log("[NP] diag clear-only px=" + tex.GetPixel(128, 128));

        cam.cullingMask = savedMask;
        cam.backgroundColor = Color.green;
        cam.targetTexture = rt;
        cam.Render();
        cam.targetTexture = null;
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        Debug.Log("[NP] diag with-geometry px=" + tex.GetPixel(128, 128) + " px(8,248)=" + tex.GetPixel(8, 248));

        cam.clearFlags = savedFlags;
        cam.backgroundColor = savedBg;
        RenderTexture.active = prev;
    }

    static void SetupSky(Camera cam)
    {
        // Round 8: the main scene does not use a stock skybox.  BuildMapScene2 builds an
        // ExAstris/SkyPano material from Assets/Sky/sky_pano.png and ShowScene re-creates the
        // same material at shot time (yaw 0, exposure 1, horizon fog .25, sun disc 2).
        // Both the shader and the pano are COPIES inside this AR project -- the probe never
        // reads the scene project at render time.
        var mode = Env("EXA_SKY", "mainsky");
        if (mode == "solid")
        {
            RenderSettings.skybox = null;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.60f, 0.67f, 0.76f);
            Debug.Log("[NP] sky=solid");
            return;
        }
        var pano = string.IsNullOrEmpty(M.skyPano) ? null : LoadPng(M.skyPano, true, false);
        if (mode == "pano")
        {
            // Round-7 behaviour: stock Skybox/Panoramic.  Kept only so the two sky paths can
            // be switched without touching anything else.
            var shSun = Shader.Find("Skybox/Panoramic");
            if (pano != null && shSun != null)
            {
                var m = new Material(shSun) { name = "np_sky" };
                m.SetTexture("_MainTex", pano);
                m.SetFloat("_Mapping", 1f);
                m.SetFloat("_ImageType", 0f);
                m.SetFloat("_Exposure", 1f);
                RenderSettings.skybox = m;
                cam.clearFlags = CameraClearFlags.Skybox;
                Debug.Log("[NP] sky=panoramic " + pano.width + "x" + pano.height + " shaderSupported=" + shSun.isSupported);
                return;
            }
            Debug.LogWarning("[NP] sky=pano requested but texture/shader missing, falling through");
        }
        var sh = Shader.Find("ExAstris/SkyPano");
        if (pano != null && sh != null)
        {
            var m = new Material(sh) { name = "np_sky_pano" };
            m.SetTexture("_Pano", pano);
            m.SetFloat("_SkySat", EnvF("EXA_SKYSAT", 1f));
            m.SetFloat("_Exposure", EnvF("EXA_SKYEXP", 1f));
            m.SetFloat("_Yaw", EnvF("EXA_SKYYAW", 0f));
            m.SetFloat("_HorizonFog", EnvF("EXA_SKYFOG", 0.25f));
            m.SetFloat("_SunDisc", EnvF("EXA_SUNDISC", 2f));
            m.SetFloat("_SunGlow", EnvF("EXA_SUNGLOW", 0.10f));
            m.SetVector("_SunDir", new Vector4(0.35f, 0.55f, 0.75f, 0f));
            m.SetColor("_Tint", Color.white);
            m.SetColor("_SunColor", new Color(1.0f, 0.96f, 0.90f, 1f));
            m.SetColor("_FogColor", new Color(0.72f, 0.79f, 0.87f, 1f));
            m.SetFloat("_CloudAmt", 0f);
            RenderSettings.skybox = m;
            cam.clearFlags = CameraClearFlags.Skybox;
            Debug.Log("[NP] sky=ExAstris/SkyPano " + pano.width + "x" + pano.height +
                      " yaw=" + EnvF("EXA_SKYYAW", 0f).ToString("F1") +
                      " exp=" + EnvF("EXA_SKYEXP", 1f).ToString("F2") +
                      " shaderSupported=" + sh.isSupported);
            return;
        }
        RenderSettings.skybox = null;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.60f, 0.67f, 0.76f);
        Debug.Log("[NP] sky=solid (pano=" + (pano != null) + " shader=" + (sh != null) + ")");
    }

    // Same stack as ShowScene.Shot: HDR frame -> quarter-res bright pass -> separable blur ->
    // ACES composite, with the scene project's measured defaults (bloom .55, exposure .55,
    // saturation 1.2, highlight scale .86).  The shader is a copy inside this project, so the
    // main scene and the native path can be compared with no shared file.
    static void Post(RenderTexture hdr, RenderTexture dst)
    {
        if (postMat == null)
        {
            var sh = Shader.Find("ExAstris/Post");
            if (sh == null)
            {
                Debug.LogWarning("[NP] ExAstris/Post missing, raw blit");
                Graphics.Blit(hdr, dst);
                return;
            }
            postMat = new Material(sh) { name = "np_post" };
        }
        int w = hdr.width, h = hdr.height;
        var bright = RenderTexture.GetTemporary(w / 4, h / 4, 0, RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear);
        var blur = RenderTexture.GetTemporary(w / 4, h / 4, 0, RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear);
        Graphics.Blit(hdr, bright, postMat, 0);
        Graphics.Blit(bright, blur, postMat, 1);
        Graphics.Blit(blur, bright, postMat, 2);
        postMat.SetTexture("_BloomTex", bright);
        postMat.SetFloat("_Threshold", EnvF("EXA_THRESHOLD", 0.85f));
        postMat.SetFloat("_Bloom", EnvF("EXA_BLOOM", 0.55f));
        postMat.SetFloat("_Exposure", EnvF("EXA_EXPOSURE", 0.55f));
        postMat.SetFloat("_Lift", EnvF("EXA_LIFT", 0f));
        postMat.SetFloat("_HighScale", EnvF("EXA_HIGAIN", 0.86f));
        postMat.SetFloat("_Saturation", EnvF("EXA_SAT", 1.2f));
        postMat.SetFloat("_Shadows", EnvF("EXA_SHADOWS", 0f));
        postMat.SetFloat("_TopComp", EnvF("EXA_TOPCOMP", 0f));
        Graphics.Blit(hdr, dst, postMat, 3);
        RenderTexture.ReleaseTemporary(bright);
        RenderTexture.ReleaseTemporary(blur);
        if (Env("EXA_POSTDIAG", "0") == "1")
            Debug.Log("[NP] postmat shader=" + postMat.shader.name + " supported=" + postMat.shader.isSupported +
                      " passes=" + postMat.passCount + " exposure=" + postMat.GetFloat("_Exposure") +
                      " bloomTex=" + (postMat.GetTexture("_BloomTex") != null));
    }

    // ---------------------------------------------------------------- assets

    static Texture2D Tex(string file)
    {
        Texture2D t;
        if (texCache.TryGetValue(file, out t)) return t;
        t = LoadPng(Path.Combine(M.texDir.Replace('/', Path.DirectorySeparatorChar), file), true, true);
        texCache[file] = t;
        return t;
    }

    static Texture2D LmTex(string file)
    {
        Texture2D t;
        if (lmCache.TryGetValue(file, out t)) return t;
        t = LoadPng(Path.Combine(M.lmDir.Replace('/', Path.DirectorySeparatorChar), file), false, false);
        lmCache[file] = t;
        return t;
    }

    static Texture2D LoadPng(string path, bool mips, bool srgb)
    {
        if (!File.Exists(path)) { Debug.LogWarning("[NP] missing texture " + path); return null; }
        var t = new Texture2D(2, 2, TextureFormat.RGBA32, mips, !srgb);
        if (!t.LoadImage(File.ReadAllBytes(path))) { Debug.LogWarning("[NP] bad png " + path); return null; }
        t.wrapMode = TextureWrapMode.Clamp;
        t.anisoLevel = 4;
        t.name = Path.GetFileNameWithoutExtension(path);
        return t;
    }

    static readonly Dictionary<string, AtlasRec> atlasCache = new Dictionary<string, AtlasRec>(StringComparer.Ordinal);
    static bool atlasInit;

    static AtlasRec AtlasOf(string name)
    {
        if (!atlasInit)
        {
            foreach (var a in M.atlases) atlasCache[a.name] = a;
            atlasInit = true;
        }
        AtlasRec r;
        return atlasCache.TryGetValue(name, out r) ? r : null;
    }

    static Mesh MeshFor(string name)
    {
        Mesh m;
        if (meshCache.TryGetValue(name, out m) && m != null) return m;
        var path = Path.Combine(M.meshDir.Replace('/', Path.DirectorySeparatorChar), name + ".bin");
        m = ReadBin(path, name);
        meshCache[name] = m;
        return m;
    }

    // ---------------------------------------------------------------- keys

    static void Add(Dictionary<string, List<int>> d, string k, int v)
    {
        List<int> l;
        if (!d.TryGetValue(k, out l)) { l = new List<int>(2); d[k] = l; }
        l.Add(v);
    }

    static string F(float v) { return v.ToString("F3", CultureInfo.InvariantCulture); }

    static string XfKey(float[] p, float[] q, float[] s)
    {
        return F(p[0]) + "|" + F(p[1]) + "|" + F(p[2]) + "|" + F(q[0]) + "|" + F(q[1]) + "|" + F(q[2]) +
               "|" + F(q[3]) + "|" + F(s[0]) + "|" + F(s[1]) + "|" + F(s[2]);
    }

    static string XfKey(Vector3 p, Quaternion q, Vector3 s)
    {
        return F(p.x) + "|" + F(p.y) + "|" + F(p.z) + "|" + F(q.x) + "|" + F(q.y) + "|" + F(q.z) + "|" + F(q.w) +
               "|" + F(s.x) + "|" + F(s.y) + "|" + F(s.z);
    }

    static string PosKey(float[] p) { return F(p[0]) + "|" + F(p[1]) + "|" + F(p[2]); }
    static string PosKey(Vector3 p) { return F(p.x) + "|" + F(p.y) + "|" + F(p.z); }

    static int Pick(List<int> cand, bool[] used, Transform t, bool preferTransform)
    {
        if (cand == null) return -1;
        int free = -1;
        foreach (int i in cand)
        {
            if (used[i]) continue;
            if (free < 0) free = i;
            if (preferTransform)
            {
                var n = M.nodes[i];
                if (XfKey(n.p, n.q, n.s) == XfKey(t.position, t.rotation, t.lossyScale)) return i;
            }
            else return i;
        }
        return free;
    }

    static int Nearest(Vector3 p, bool[] used, float tol)
    {
        int best = -1;
        float bd = tol * tol;
        for (int i = 0; i < M.nodes.Length; i++)
        {
            if (used[i]) continue;
            var n = M.nodes[i];
            float dx = n.p[0] - p.x, dy = n.p[1] - p.y, dz = n.p[2] - p.z;
            float d = dx * dx + dy * dy + dz * dz;
            if (d < bd) { bd = d; best = i; }
        }
        return best;
    }

    // ---------------------------------------------------------------- misc

    static string Pct(int a, int b) { return b == 0 ? "0%" : (100.0 * a / b).ToString("F1", CultureInfo.InvariantCulture) + "%"; }

    static string Esc(string s) { return s == null ? "" : s.Replace(',', ';'); }

    static float EnvF(string k, float dflt)
    {
        var v = Environment.GetEnvironmentVariable(k);
        return string.IsNullOrEmpty(v) ? dflt : float.Parse(v, CultureInfo.InvariantCulture);
    }

    static string Env(string k, string dflt)
    {
        var v = Environment.GetEnvironmentVariable(k);
        return string.IsNullOrEmpty(v) ? dflt : v;
    }

    static Vector3 ParseVec(string s)
    {
        var p = s.Split(',');
        return new Vector3(float.Parse(p[0], CultureInfo.InvariantCulture), float.Parse(p[1], CultureInfo.InvariantCulture),
                           float.Parse(p[2], CultureInfo.InvariantCulture));
    }

    static Mesh ReadBin(string path, string name)
    {
        if (!File.Exists(path)) return null;
        var b = File.ReadAllBytes(path);
        if (b.Length < 16) return null;
        if (BitConverter.ToUInt32(b, 0) != Magic) return null;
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
                var t = new int[subs[i].y];
                Array.Copy(tris, subs[i].x, t, 0, subs[i].y);
                m.SetTriangles(t, i, false);
            }
        }
        else m.triangles = tris;
        if (norms != null) m.normals = norms;
        if (uvs != null) m.uv = uvs;
        if (uvs1 != null) m.uv2 = uvs1;
        m.RecalculateBounds();
        return m;
    }
}
