#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class RecoveredClientBuild
{
    private const string BootstrapScene = "Assets/Scenes/RecoveredBootstrap.unity";
    private const string OutputDir = "Builds/Linux64";
    private const string OutputName = "BrawlStars";

    public static void BuildLinux64()
    {
        RecoveredProjectSetup.Ensure();

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();
        if (scenes.Length == 0) scenes = new[] { BootstrapScene };

        string output = Path.Combine(OutputDir, OutputName);
        Directory.CreateDirectory(OutputDir);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.StandaloneLinux64,
            options = BuildOptions.None
        });

        BuildSummary summary = report.summary;
        Debug.Log($"[RecoveredClientBuild] result={summary.result} errors={summary.totalErrors} size={summary.totalSize} output={output} time={summary.totalTime}");

        if (summary.result != BuildResult.Succeeded || summary.totalErrors > 0)
        {
            EditorApplication.Exit(1);
        }
    }
}
#endif
