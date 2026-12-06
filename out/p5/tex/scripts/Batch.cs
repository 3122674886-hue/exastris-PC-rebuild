// Batchmode entry for the Ex Astris texture pipeline.
//
// Unity has no reliable command line import, so the whole run lives here:
//
//   Unity.exe -batchmode -quit -projectPath <proj> -executeMethod ExAstris.TexPipe.Batch.Run
//
// Inputs come from the environment so the script stays argument-free:
//   EXA_TEX_SRC     folder of PNG files to import and configure
//   EXA_TEX_LIMIT   only the first N files (0 = all); deterministic order
//   EXA_TEX_OUT     report path (default <proj>/texpipe_report.json)
//
// The report is what the "provenance" gate needs: per texture the role the name
// implies, the resolved format, sRGB flag, mip settings, max size, the on-disk
// resolution and the import duration.  Nothing is asserted in prose - the numbers
// come from TextureImporter after AssetDatabase.ImportAsset has run.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ExAstris.TexPipe
{
    public static class Batch
    {
        public static void Run()
        {
            string src = Environment.GetEnvironmentVariable("EXA_TEX_SRC") ?? "";
            string outPath = Environment.GetEnvironmentVariable("EXA_TEX_OUT")
                             ?? Path.Combine(Directory.GetCurrentDirectory(), "texpipe_report.json");
            int limit = 0;
            int.TryParse(Environment.GetEnvironmentVariable("EXA_TEX_LIMIT"), out limit);

            if (string.IsNullOrEmpty(src) || !Directory.Exists(src))
            {
                UnityEngine.Debug.LogError("[TEXPIPE] EXA_TEX_SRC missing or not a folder: " + src);
                EditorApplication.Exit(2);
                return;
            }

            // BC7/BC5 need a D3D11-class target; the project usually starts on the
            // desktop default, but set it explicitly so the run is reproducible.
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
                UnityEngine.Debug.Log("[TEXPIPE] switched build target to StandaloneWindows64");
            }

            string[] files = Directory.GetFiles(src, "*.png", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            if (limit > 0 && files.Length > limit)
            {
                Array.Resize(ref files, limit);
            }
            UnityEngine.Debug.Log(string.Format("[TEXPIPE] source={0} files={1}", src, files.Length));

            string dest = "Assets/TexpipeRun";
            if (!AssetDatabase.IsValidFolder(dest))
            {
                AssetDatabase.CreateFolder("Assets", "TexpipeRun");
            }
            // start from an empty folder so a rerun is not measured against stale metas
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { dest }))
            {
                AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));
            }
            AssetDatabase.Refresh();

            var rows = new List<string>();
            var total = Stopwatch.StartNew();
            int done = 0, failed = 0;
            foreach (string f in files)
            {
                string name = Path.GetFileName(f);
                string target = dest + "/" + name;
                var sw = Stopwatch.StartNew();
                try
                {
                    File.Copy(f, Path.Combine(Path.GetDirectoryName(Application.dataPath), target), true);
                    AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceSynchronousImport);
                    var imp = AssetImporter.GetAtPath(target) as TextureImporter;
                    if (imp == null)
                    {
                        failed++;
                        rows.Add(Row(name, "?", "no TextureImporter", sw.ElapsedMilliseconds));
                        continue;
                    }
                    int w = 0, h = 0;
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(target);
                    if (tex != null) { w = tex.width; h = tex.height; }

                    TexRole role = TextureImportSettings.Classify(target);
                    TextureImportSettings.Apply(imp, w, h);
                    imp.SaveAndReimport();
                    done++;

                    var meta = imp.GetPlatformTextureSettings("Standalone");
                    rows.Add(Row(name, role.ToString(),
                        string.Format("{0}|srgb={1}|mips={2}|stream={3}|max={4}|override={5}",
                            meta.format, imp.sRGBTexture, imp.mipmapEnabled,
                            imp.streamingMipmaps, meta.maxTextureSize, meta.overridden),
                        sw.ElapsedMilliseconds, w, h));
                }
                catch (Exception e)
                {
                    failed++;
                    rows.Add(Row(name, "!", e.GetType().Name + ": " + e.Message, sw.ElapsedMilliseconds));
                }
            }

            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.AppendFormat(" \"source\": \"{0}\",\n", Escape(src));
            sb.AppendFormat(" \"buildTarget\": \"{0}\",\n", EditorUserBuildSettings.activeBuildTarget);
            sb.AppendFormat(" \"totalMs\": {0},\n", total.ElapsedMilliseconds);
            sb.AppendFormat(" \"ok\": {0}, \"failed\": {1},\n", done, failed);
            sb.Append(" \"rows\": [\n  ");
            sb.Append(string.Join(",\n  ", rows));
            sb.Append("\n ]\n}\n");
            File.WriteAllText(outPath, sb.ToString());
            UnityEngine.Debug.LogFormat("[TEXPIPE] done ok={0} failed={1} in {2:F1}s -> {3}",
                done, failed, total.Elapsed.TotalSeconds, outPath);
        }

        static string Row(string name, string role, string detail, long ms, int w = 0, int h = 0)
        {
            return string.Format("{{\"name\": \"{0}\", \"role\": \"{1}\", \"detail\": \"{2}\", \"ms\": {3}, \"w\": {4}, \"h\": {5}}}",
                Escape(name), role, Escape(detail), ms, w, h);
        }

        static string Escape(string s)
        {
            return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
