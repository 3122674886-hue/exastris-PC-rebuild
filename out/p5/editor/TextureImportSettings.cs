// Ex Astris PC (D3D11) texture import pipeline.
//
// Self-contained editor script: drop into Assets/Editor/ of a scene/prefab project.
// No other project assembly is referenced; only UnityEditor + UnityEngine.
//
// Why: the shipped Android build stores every texture as ASTC 6x6 (98.8% of the set,
// see out/p5/tex/README.md). D3D11 has no ASTC, so the PC build needs a deterministic
// BC mapping instead of hand-clicking the importer:
//
//     normals          -> BC5   (2 channels, no sRGB)
//     colour / UI / vfx-> BC7   (sRGB on, alpha kept)
//     grey / mask      -> BC4   (1 channel; skipped when the name says the alpha matters)
//     VAT              -> RGBAHalf, no mips, point filter (vertex data, must not be block coded)
//     lightmaps        -> RGBAHalf, no sRGB        (HDR, must not be block coded)
//
// Plus: mipmaps on, mip streaming on, maxTextureSize = next power of two >= source size
// (i.e. "keep the original resolution"), crunched compression off (BC7 has no crunch).
//
// Menu: Tools/Ex Astris/Texture Pipeline/*

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ExAstris.TexPipe
{
    public enum TexRole
    {
        Color = 0,
        Normal = 1,
        Mask = 2,
        UI = 3,
        Vfx = 4,
        Vat = 5,
        Lightmap = 6
    }

    public struct TexPlan
    {
        public TexRole role;
        public TextureImporterFormat format;
        public bool sRGB;
        public bool mipmaps;
        public bool streaming;
        public bool normalMap;
        public FilterMode filter;
        public string label;
    }

    public static class TextureImportSettings
    {
        public const string MenuRoot = "Tools/Ex Astris/Texture Pipeline/";
        public const string Platform = "Standalone";
        public const int HardMaxSize = 8192;      // largest source in the game is 4096x2304

        // Master switch used by the postprocessor (menu "Auto Import: ON/OFF").
        const string AutoPrefKey = "ExAstris.TexPipe.AutoImport";

        public static bool AutoImport
        {
            get { return EditorPrefs.GetBool(AutoPrefKey, true); }
            set { EditorPrefs.SetBool(AutoPrefKey, value); }
        }

        // ---------------------------------------------------------------- classify

        static bool EndsWithAny(string s, string[] suffixes)
        {
            for (int i = 0; i < suffixes.Length; i++)
            {
                if (s.EndsWith(suffixes[i], StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        /// <summary>"t_normal" + digit: the VFX distortion family (T_Normal001_00 ...).</summary>
        static bool IsVfxNormalDistortion(string file)
        {
            const string prefix = "t_normal";
            if (!file.StartsWith(prefix, StringComparison.Ordinal) || file.Length <= prefix.Length)
                return false;
            char c = file[prefix.Length];
            return c >= '0' && c <= '9';
        }

        static readonly string[] NormalSuffix = { "_nrm", "_n" };
        static readonly string[] MaskSuffix = { "_mask", "_m", "_control", "_splat0", "_splat1",
                                                "_splat2", "_splat3", "_rm", "_metallic" };

        /// <summary>Role from the asset path, using the same rules as the offline inventory.</summary>
        public static TexRole Classify(string assetPath)
        {
            string p = assetPath.Replace('\\', '/').ToLowerInvariant();
            string file = Path.GetFileNameWithoutExtension(p);

            // HDR / data textures must never be block coded.
            if (p.Contains("/lightmaps/") || file.Contains("_lma"))
                return TexRole.Lightmap;

            // 2026-12-05: the VFX distortion family is literally named "T_NormalNNN_xx"
            // (source lives under artres/vfx/, but the staged path is flat).  The normal
            // test below matched "_normal" inside those names and put them in BC5, which
            // throws the B channel away.
            if (IsVfxNormalDistortion(file))
                return TexRole.Vfx;

            // 2026-12-05: Normal is tested BEFORE Vat on purpose.  The old "vat" substring
            // test also matched Elevator / Cultivating / "Vat" props and turned 14 normal
            // maps into point-sampled RGBAHalf.
            if (EndsWithAny(file, NormalSuffix) || p.Contains("/normal") || file.Contains("_normal"))
                return TexRole.Normal;

            // 2026-12-05: vertex animation textures are matched by name, never by substring
            // ("vat" appears inside Elevator and Cultivating).  The real ones are the
            // _VATTexture slot bitmaps: T_AnimTexture* (10 textures, 76 material slots).
            if (file.EndsWith("_vat", StringComparison.Ordinal) ||
                file.EndsWith("_vattexture", StringComparison.Ordinal) ||
                file.StartsWith("t_animtexture", StringComparison.Ordinal))
                return TexRole.Vat;

            // "_Mask_UC" / "_Mask_alpha" keep their alpha -> handled as colour below.
            if (EndsWithAny(file, MaskSuffix) && !file.Contains("_uc") && !file.Contains("_alpha"))
                return TexRole.Mask;
            if (p.Contains("/t4m/") && !file.Contains("_uc") && !file.Contains("_alpha"))
                return TexRole.Mask;

            if (p.Contains("/ui/") || p.Contains("/s_ui/") || file.StartsWith("t_ui") || file.StartsWith("ui_"))
                return TexRole.UI;
            if (p.Contains("/vfx/"))
                return TexRole.Vfx;

            return TexRole.Color;
        }

        public static TexPlan PlanFor(TexRole role)
        {
            TexPlan plan = new TexPlan();
            plan.role = role;
            plan.sRGB = true;
            plan.mipmaps = true;
            plan.streaming = true;
            plan.normalMap = false;
            plan.filter = FilterMode.Bilinear;
            switch (role)
            {
                case TexRole.Normal:
                    plan.format = TextureImporterFormat.BC5;
                    plan.sRGB = false;
                    plan.normalMap = true;
                    plan.label = "BC5 normal";
                    break;
                case TexRole.Mask:
                    plan.format = TextureImporterFormat.BC4;
                    plan.sRGB = false;
                    plan.label = "BC4 mask";
                    break;
                case TexRole.UI:
                    plan.format = TextureImporterFormat.BC7;
                    plan.label = "BC7 sRGB UI";
                    break;
                case TexRole.Vfx:
                    plan.format = TextureImporterFormat.BC7;
                    plan.label = "BC7 sRGB VFX";
                    break;
                case TexRole.Vat:
                    plan.format = TextureImporterFormat.RGBAHalf;
                    plan.sRGB = false;
                    plan.mipmaps = false;
                    plan.streaming = false;
                    plan.filter = FilterMode.Point;
                    plan.label = "RGBAHalf VAT";
                    break;
                case TexRole.Lightmap:
                    // 2026-12-04: measured _LMA atlases are 1024^2 8-bit RGBA PNGs (not HDR),
                    // so RGBAHalf only cost VRAM (15.5 GB).  BC7 keeps sRGB off and drops mips
                    // (lightmap UVs are 1:1, mips are dead weight).
                    plan.format = TextureImporterFormat.BC7;
                    plan.sRGB = false;
                    plan.mipmaps = false;
                    plan.streaming = false;
                    plan.label = "BC7 lightmap";
                    break;
                default:
                    plan.format = TextureImporterFormat.BC7;
                    plan.label = "BC7 sRGB albedo";
                    break;
            }
            return plan;
        }

        /// <summary>Next power of two >= n, clamped to [32, HardMaxSize].</summary>
        public static int FitSize(int n)
        {
            int s = 32;
            while (s < n && s < HardMaxSize)
                s <<= 1;
            return s;
        }

        // ------------------------------------------------------------------- apply

        /// <summary>
        /// Configure one importer. width/height may be 0 when the source size is unknown;
        /// in that case maxTextureSize is left alone.
        /// </summary>
        public static void Apply(TextureImporter imp, int width, int height)
        {
            if (imp == null)
                return;
            TexRole role = Classify(imp.assetPath);
            TexPlan plan = PlanFor(role);

            imp.textureType = plan.normalMap ? TextureImporterType.NormalMap : imp.textureType;
            if (role == TexRole.Vat || role == TexRole.Lightmap)
                imp.textureType = TextureImporterType.Default;

            imp.sRGBTexture = plan.sRGB;
            imp.mipmapEnabled = plan.mipmaps;
            imp.streamingMipmaps = plan.streaming;
            imp.isReadable = false;
            imp.filterMode = plan.filter;
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.anisoLevel = plan.normalMap ? 4 : 1;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.textureCompression = TextureImporterCompression.Compressed;
            imp.compressionQuality = 100;
            imp.crunchedCompression = false;

            int size;
            if (width > 0 && height > 0)
            {
                size = FitSize(Mathf.Max(width, height));
            }
            else
            {
                // Source size unknown (pre-import pass): keep whatever max size the
                // texture already has, so the delayed post-import pass cannot fight
                // with this one and start a reimport loop.
                size = imp.GetPlatformTextureSettings(Platform).maxTextureSize;
                if (size <= 0)
                    size = HardMaxSize;
            }
            imp.maxTextureSize = size;

            TextureImporterPlatformSettings ps = imp.GetPlatformTextureSettings(Platform);
            ps.name = Platform;
            ps.overridden = true;
            ps.maxTextureSize = size;
            ps.format = plan.format;
            ps.textureCompression = plan.format == TextureImporterFormat.RGBAHalf
                ? TextureImporterCompression.Uncompressed
                : TextureImporterCompression.Compressed;
            ps.crunchedCompression = false;
            ps.compressionQuality = 100;
            ps.resizeAlgorithm = TextureResizeAlgorithm.Mitchell;
            ps.allowsAlphaSplitting = false;
            imp.SetPlatformTextureSettings(ps);

            // The importer-level "Default" fields are set above (textureCompression /
            // maxTextureSize); platform overrides are only written for Standalone so a
            // mobile import of the same project is not silently changed.
        }

        internal static bool NeedsChange(TextureImporter imp, int width, int height)
        {
            TexPlan plan = PlanFor(Classify(imp.assetPath));
            TextureImporterPlatformSettings ps = imp.GetPlatformTextureSettings(Platform);
            int size = width > 0 ? FitSize(Mathf.Max(width, height)) : imp.maxTextureSize;
            if (!ps.overridden || ps.format != plan.format || ps.maxTextureSize != size)
                return true;
            if (imp.sRGBTexture != plan.sRGB || imp.mipmapEnabled != plan.mipmaps ||
                imp.streamingMipmaps != plan.streaming)
                return true;
            return false;
        }

        // ---------------------------------------------------------------- reporting

        public class Report
        {
            public int total;
            public Dictionary<TexRole, int> perRole = new Dictionary<TexRole, int>();
            public long astcBytes;      // original VRAM estimate (ASTC 6x6 unless 4x4 source)
            public long bcBytes;        // BC plan VRAM estimate
            public long pixels;
            public List<string> skipped = new List<string>();

            public void Add(TexRole role, int w, int h)
            {
                int n;
                perRole.TryGetValue(role, out n);
                perRole[role] = n + 1;
                total++;
                pixels += (long)w * h;
                long levels = MipLevels(w, h);
                astcBytes += AstcBytes(w, h, levels);
                bcBytes += BcBytes(w, h, levels, role);
            }

            static long MipLevels(int w, int h)
            {
                int m = Mathf.Max(w, h);
                long n = 1;
                while (m > 1) { m >>= 1; n++; }
                return n;
            }

            static long Blocks(int w, int h, int bw, int bh)
            {
                return (long)((w + bw - 1) / bw) * ((h + bh - 1) / bh);
            }

            // ASTC 6x6 = 16 B / 36 px ; ASTC 4x4 = 16 B / 16 px.
            static long AstcBytes(int w, int h, long levels)
            {
                long total = 0;
                for (int i = 0; i < levels; i++)
                {
                    int ww = Mathf.Max(1, w >> i), hh = Mathf.Max(1, h >> i);
                    int bs = (w >= 2048 || w * h >= 4 * 1024 * 1024) ? 4 : 6;
                    total += Blocks(ww, hh, bs, bs) * 16;
                }
                return total;
            }

            static long BcBytes(int w, int h, long levels, TexRole role)
            {
                int bpp = role == TexRole.Mask ? 8 : 16;  // bytes per 4x4 block (BC4 / BC7)
                if (role == TexRole.Vat || role == TexRole.Lightmap)
                    bpp = 128;                            // RGBAHalf = 8 B/px -> 128 B/block
                long total = 0;
                for (int i = 0; i < levels; i++)
                {
                    int ww = Mathf.Max(1, w >> i), hh = Mathf.Max(1, h >> i);
                    total += Blocks(ww, hh, 4, 4) * bpp;
                }
                return total;
            }

            public string Text()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("[Ex Astris TexPipe] total textures: " + total);
                foreach (KeyValuePair<TexRole, int> kv in perRole)
                    sb.AppendLine("  " + kv.Key + ": " + kv.Value + "  (" + PlanFor(kv.Key).label + ")");
                sb.AppendLine("  source pixels (base level): " + (pixels / 1000000.0).ToString("0.0") + " Mpx");
                sb.AppendLine("  ASTC VRAM estimate (with mips): " + Gb(astcBytes));
                sb.AppendLine("  BC plan VRAM estimate:          " + Gb(bcBytes));
                if (skipped.Count > 0)
                    sb.AppendLine("  skipped: " + skipped.Count);
                return sb.ToString();
            }

            static string Gb(long bytes)
            {
                return (bytes / 1073741824.0).ToString("0.00") + " GB";
            }
        }

        // ------------------------------------------------------------------ batch

        static List<string> CollectPaths(string[] folders)
        {
            List<string> paths = new List<string>();
            if (folders == null || folders.Length == 0)
                return paths;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", folders);
            for (int i = 0; i < guids.Length; i++)
            {
                string p = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (!string.IsNullOrEmpty(p))
                    paths.Add(p);
            }
            return paths;
        }

        static Report ProcessPaths(List<string> paths, bool apply)
        {
            Report report = new Report();
            try
            {
                for (int i = 0; i < paths.Count; i++)
                {
                    string path = paths[i];
                    if (apply)
                        EditorUtility.DisplayProgressBar("Ex Astris TexPipe", path, (float)i / paths.Count);
                    TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
                    Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    if (imp == null || tex == null)
                    {
                        report.skipped.Add(path);
                        continue;
                    }
                    report.Add(Classify(path), tex.width, tex.height);
                    if (apply && NeedsChange(imp, tex.width, tex.height))
                    {
                        Apply(imp, tex.width, tex.height);
                        imp.SaveAndReimport();
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            return report;
        }

        static string SelectedFolder()
        {
            UnityEngine.Object[] sel = Selection.objects;
            if (sel == null || sel.Length == 0)
                return null;
            for (int i = 0; i < sel.Length; i++)
            {
                string p = AssetDatabase.GetAssetPath(sel[i]);
                if (!string.IsNullOrEmpty(p) && AssetDatabase.IsValidFolder(p))
                    return p;
            }
            return null;
        }

        [MenuItem(MenuRoot + "Scan Selection (report only)", false, 1)]
        public static void ScanSelection()
        {
            string folder = SelectedFolder();
            if (folder == null) { Debug.LogError("Select a folder first."); return; }
            Report r = ProcessPaths(CollectPaths(new[] { folder }), false);
            Debug.Log(r.Text());
            WriteReport(r);
        }

        [MenuItem(MenuRoot + "Apply to Selection Folder", false, 2)]
        public static void ApplySelection()
        {
            string folder = SelectedFolder();
            if (folder == null) { Debug.LogError("Select a folder first."); return; }
            List<string> paths = CollectPaths(new[] { folder });
            if (!EditorUtility.DisplayDialog("Ex Astris TexPipe",
                    "Reimport " + paths.Count + " textures under\n" + folder + "\nwith the PC BC settings?", "Apply", "Cancel"))
                return;
            Report r = ProcessPaths(paths, true);
            Debug.Log(r.Text());
            WriteReport(r);
        }

        [MenuItem(MenuRoot + "Auto Import: ON/OFF", false, 20)]
        public static void ToggleAuto()
        {
            AutoImport = !AutoImport;
            Debug.Log("[Ex Astris TexPipe] auto import on new textures = " + AutoImport);
        }

        [MenuItem(MenuRoot + "Auto Import: ON/OFF", true)]
        public static bool ToggleAutoValidate()
        {
            Menu.SetChecked(MenuRoot + "Auto Import: ON/OFF", AutoImport);
            return true;
        }

        static void WriteReport(Report r)
        {
            string dir = Path.Combine(Application.dataPath, "../Logs");
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, "texpipe_report.txt"), r.Text());
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Ex Astris TexPipe] could not write report: " + e.Message);
            }
        }
    }

    /// <summary>
    /// Applies the same rules to newly imported textures. The source size is only known
    /// after the import, so maxTextureSize is corrected on the next editor tick and the
    /// asset reimports once; NeedsChange() makes the second pass a no-op.
    /// </summary>
    public class TexturePipePostprocessor : AssetPostprocessor
    {
        static readonly HashSet<string> Pending = new HashSet<string>();
        static bool flushQueued;

        void OnPreprocessTexture()
        {
            if (!TextureImportSettings.AutoImport)
                return;
            TextureImporter imp = assetImporter as TextureImporter;
            if (imp == null)
                return;
            string p = assetPath.Replace('\\', '/').ToLowerInvariant();
            if (!p.Contains("/artres/") && !p.Contains("/res/"))
                return;
            TextureImportSettings.Apply(imp, 0, 0);
        }

        void OnPostprocessTexture(Texture2D texture)
        {
            if (!TextureImportSettings.AutoImport)
                return;
            Pending.Add(assetPath);
            if (!flushQueued)
            {
                flushQueued = true;
                EditorApplication.delayCall += Flush;
            }
        }

        static void Flush()
        {
            flushQueued = false;
            List<string> paths = new List<string>(Pending);
            Pending.Clear();
            for (int i = 0; i < paths.Count; i++)
            {
                TextureImporter imp = AssetImporter.GetAtPath(paths[i]) as TextureImporter;
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(paths[i]);
                if (imp == null || tex == null)
                    continue;
                if (TextureImportSettings.NeedsChange(imp, tex.width, tex.height))
                {
                    TextureImportSettings.Apply(imp, tex.width, tex.height);
                    imp.SaveAndReimport();
                }
            }
        }
    }
}
