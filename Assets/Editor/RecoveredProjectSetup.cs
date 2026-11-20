#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RecoveredProjectSetup
{
    private const string ScenePath = "Assets/Scenes/RecoveredBootstrap.unity";
    private const string PipelineFolder = "Assets/_RecoveredProject";
    private const string RendererPath = PipelineFolder + "/RecoveredUniversalRenderer.asset";
    private const string PipelinePath = PipelineFolder + "/RecoveredUniversalRenderPipeline.asset";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private static bool importingTmpResources;

    static RecoveredProjectSetup() { EditorApplication.delayCall += Ensure; }

    [MenuItem("Recovered Client/Repair Project Setup")]
    public static void Ensure()
    {
        EnsureTmpResources();
        EnsureRenderPipeline();
        EnsureBootstrapScene();
        AssetDatabase.SaveAssets();
    }

    private static void EnsureTmpResources()
    {
        if (importingTmpResources || AssetDatabase.LoadAssetAtPath<Object>(TmpSettingsPath) != null) return;

        var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
        if (package == null) return;

        string packagePath = Path.Combine(package.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
        if (!File.Exists(packagePath)) return;

        importingTmpResources = true;
        try { AssetDatabase.ImportPackage(packagePath, false); }
        finally { importingTmpResources = false; }
    }

    private static void EnsureRenderPipeline()
    {
        Directory.CreateDirectory(PipelineFolder);
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
        if (renderer == null)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            renderer.name = "Recovered Universal Renderer";
            AssetDatabase.CreateAsset(renderer, RendererPath);
        }

        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
        if (pipeline == null)
        {
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.name = "Recovered Universal Render Pipeline";
            pipeline.renderScale = 1f;
            AssetDatabase.CreateAsset(pipeline, PipelinePath);
        }

        if (GraphicsSettings.defaultRenderPipeline != pipeline) GraphicsSettings.defaultRenderPipeline = pipeline;
        if (QualitySettings.renderPipeline != pipeline) QualitySettings.renderPipeline = pipeline;
        EditorUtility.SetDirty(pipeline);
    }

    private static void EnsureBootstrapScene()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var previous = EditorSceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("RecoveredBootstrapScene");
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (previous.IsValid() && !string.IsNullOrEmpty(previous.path) && previous.path != ScenePath)
                EditorSceneManager.OpenScene(previous.path, OpenSceneMode.Single);
        }

        var scenes = EditorBuildSettings.scenes;
        bool found = false;
        for (int i = 0; i < scenes.Length; i++) if (scenes[i].path == ScenePath) { found = true; break; }
        if (!found) EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }
}
#endif
