// Apply the P5 texture plan (BC7 / BC5 / BC4) to the textures this scene project
// actually uses, so the PC build reads compressed textures instead of the raw PNGs.
//
// The pipeline that validated the plan lives in a separate throwaway project
// (D:/tools/test/texpipe_run) and its .meta files cannot be copied over: GUIDs are
// per-project.  What travels is the rule, so the rule is re-applied here by path.
//
//   Unity.exe -batchmode -quit -projectPath <scene proj> \
//     -executeMethod ExAstris.Scene.ApplyTexCompression.Run

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ExAstris.TexPipe;

namespace ExAstris.Scene
{
    public static class ApplyTexCompression
    {
        public static void Run()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Textures" });
            var done = new Dictionary<string, int>();
            int changed = 0, already = 0, failed = 0;
            var rows = new List<string>();

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var g in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(g);
                    var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (imp == null) { failed++; continue; }
                    var role = TextureImportSettings.Classify(path);
                    var want = TextureImportSettings.PlanFor(role);
                    var cur = imp.GetPlatformTextureSettings("Standalone");
                    if (cur.overridden && cur.format == want.format &&
                        imp.sRGBTexture == want.sRGB && imp.mipmapEnabled == want.mipmaps)
                    {
                        already++;
                    }
                    else
                    {
                        TextureImportSettings.Apply(imp, imp.maxTextureSize, imp.maxTextureSize);
                        imp.SaveAndReimport();
                        changed++;
                    }
                    var after = imp.GetPlatformTextureSettings("Standalone");
                    var key = role.ToString() + ":" + after.format;
                    done[key] = done.TryGetValue(key, out var n) ? n + 1 : 1;
                    if (rows.Count < 8)
                        rows.Add(path + " role=" + role + " fmt=" + after.format);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            Debug.Log("[TEXC] textures=" + guids.Length + " changed=" + changed + " already=" + already + " failed=" + failed);
            foreach (var kv in done.OrderByDescending(k => k.Value))
                Debug.Log("[TEXC]   " + kv.Key + " x" + kv.Value);
            foreach (var r in rows) Debug.Log("[TEXC] sample " + r);
        }
    }
}
