// Sharded batchmode entry for the Ex Astris texture pipeline.
//
// Differs from Batch.Run in three ways, all of them about wall clock:
//   1. every file is copied first and imported in ONE AssetDatabase.Refresh,
//   2. the importer settings are written inside one StartAssetEditing/StopAssetEditing
//      block, so Unity reimports the whole shard in a single pass,
//   3. no per-file AssetDatabase.FindAssets / DeleteAsset sweep.
//
//   Unity.exe -batchmode -quit -projectPath <proj> -executeMethod ExAstris.TexPipe.BatchShard.Run
//
//   EXA_SHARD_SRC   folder whose *.png are this shard's input
//   EXA_TEX_OUT     report path

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ExAstris.TexPipe
{
    public static class BatchShard
    {
        const string Dest = "Assets/TexpipeRun";

        public static void Run()
        {
            string src = Environment.GetEnvironmentVariable("EXA_SHARD_SRC") ?? "";
            string outPath = Environment.GetEnvironmentVariable("EXA_TEX_OUT")
                             ?? Path.Combine(Directory.GetCurrentDirectory(), "texpipe_shard.json");
            if (string.IsNullOrEmpty(src) || !Directory.Exists(src))
            {
                UnityEngine.Debug.LogError("[TEXPIPE] EXA_SHARD_SRC missing: " + src);
                EditorApplication.Exit(2);
                return;
            }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
            }

            string[] files = Directory.GetFiles(src, "*.png", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            UnityEngine.Debug.Log(string.Format("[TEXPIPE] shard={0} files={1}", src, files.Length));

            if (!AssetDatabase.IsValidFolder(Dest)) AssetDatabase.CreateFolder("Assets", "TexpipeRun");
            string root = Path.GetDirectoryName(Application.dataPath);

            var total = Stopwatch.StartNew();
            // ---- phase 1: copy everything, one import pass -------------------------------
            foreach (string f in files)
                File.Copy(f, Path.Combine(root, Dest, Path.GetFileName(f)), true);
            var tCopy = total.ElapsedMilliseconds;
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var tImport = total.ElapsedMilliseconds - tCopy;

            // ---- phase 2: one batched settings write -------------------------------------
            var rows = new List<string>();
            int done = 0, failed = 0;
            var tSet = Stopwatch.StartNew();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string f in files)
                {
                    string name = Path.GetFileName(f);
                    string target = Dest + "/" + name;
                    try
                    {
                        var imp = AssetImporter.GetAtPath(target) as TextureImporter;
                        if (imp == null) { failed++; rows.Add(Row(name, "?", "no TextureImporter", 0)); continue; }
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
                            0, w, h));
                    }
                    catch (Exception e)
                    {
                        failed++;
                        rows.Add(Row(name, "!", e.GetType().Name + ": " + e.Message, 0));
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            var tSettings = tSet.ElapsedMilliseconds;

            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.AppendFormat(" \"shard\": \"{0}\",\n", Escape(src));
            sb.AppendFormat(" \"totalMs\": {0}, \"copyMs\": {1}, \"importMs\": {2}, \"settingsMs\": {3},\n",
                total.ElapsedMilliseconds, tCopy, tImport, tSettings);
            sb.AppendFormat(" \"ok\": {0}, \"failed\": {1},\n", done, failed);
            sb.Append(" \"rows\": [\n  ");
            sb.Append(string.Join(",\n  ", rows));
            sb.Append("\n ]\n}\n");
            File.WriteAllText(outPath, sb.ToString());
            UnityEngine.Debug.LogFormat("[TEXPIPE] shard done ok={0} failed={1} in {2:F1}s (copy {3:F1}s import {4:F1}s settings {5:F1}s)",
                done, failed, total.Elapsed.TotalSeconds, tCopy / 1000.0, tImport / 1000.0, tSettings / 1000.0);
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
