// The built player reported "ExAstris/SkyPano found=False": a shader that is only ever
// looked up with Shader.Find at runtime has no asset referencing it, so the build strips
// it.  Keep one material per custom shader under Assets/Resources so every one of them
// survives into the player.
using System.IO;
using UnityEditor;
using UnityEngine;

public static class PinShaders
{
    public static void Run()
    {
        var dir = "Assets/Resources/Shaders";
        Directory.CreateDirectory(dir);
        AssetDatabase.Refresh();
        var names = new[]
        {
            "ExAstris/BakeryLit", "ExAstris/BakeryDecal", "ExAstris/Cloud", "ExAstris/Water",
            "ExAstris/Triplanar", "ExAstris/Terrain4Splat", "ExAstris/SkyPano", "ExAstris/Sky",
            "ExAstris/Post", "LightmapScale"
        };
        int made = 0, missing = 0;
        foreach (var n in names)
        {
            var sh = Shader.Find(n);
            if (sh == null) { Debug.Log("[PIN] missing shader " + n); missing++; continue; }
            var safe = n.Replace('/', '_');
            var path = dir + "/pin_" + safe + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) == null)
            {
                var m = new Material(sh);
                AssetDatabase.CreateAsset(m, path);
                made++;
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[PIN] created=" + made + " missing=" + missing + " dir=" + dir);
    }
}
