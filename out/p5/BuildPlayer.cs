// P5 platform build: produce a standalone Windows player of the reconstructed
// RailwayStation scene, so the "does it actually run outside the editor" question has
// an answer instead of an assumption.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildPlayer
{
    public static void Run()
    {
        var outDir = System.Environment.GetEnvironmentVariable("EXA_BUILD_DIR");
        if (string.IsNullOrEmpty(outDir)) outDir = @"D:\tools\test\Build";
        Directory.CreateDirectory(outDir);

        var scenes = new[] { "Assets/Scenes/RailwayStation.unity" };
        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(outDir, "ExAstrisStation.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        Debug.Log("[BUILD] player -> " + opts.locationPathName);
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("[BUILD] result=" + report.summary.result +
                  " bytes=" + report.summary.totalSize +
                  " errors=" + report.summary.totalErrors +
                  " warnings=" + report.summary.totalWarnings +
                  " time=" + report.summary.totalTime);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
