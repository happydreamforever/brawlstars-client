using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The recovered bundles were built for WebGL and contain GLES-only shader blobs.
/// On the Windows Editor those blobs are unsupported, so their materials render pink.
/// Keep references to the Editor/player's native shaders before any bundle is opened,
/// then swap only unsupported bundle shaders while preserving material properties.
/// </summary>
public static class RecoveredShaderRuntime
{
    private static readonly Dictionary<string, Shader> nativeShaders =
        new Dictionary<string, Shader>(StringComparer.OrdinalIgnoreCase);
    private static Shader nativeLit;
    private static Shader nativeUnlit;
    private static Shader nativeParticleUnlit;
    private static Shader nativeTmpDistanceField;
    private static Shader nativeUi;
    private static bool captured;

    public static void ResetSession()
    {
        nativeShaders.Clear();
        nativeLit = null;
        nativeUnlit = null;
        nativeParticleUnlit = null;
        nativeTmpDistanceField = null;
        nativeUi = null;
        captured = false;
    }

    public static void CaptureLocalShaders()
    {
        if (captured) return;
        captured = true;

        nativeLit = Shader.Find("Universal Render Pipeline/Lit");
        nativeUnlit = Shader.Find("Universal Render Pipeline/Unlit");
        nativeParticleUnlit = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        nativeTmpDistanceField = Shader.Find("TextMeshPro/Distance Field");
        nativeUi = Shader.Find("UI/Default");

        Add("Universal Render Pipeline/Lit", nativeLit);
        Add("Universal Render Pipeline/Unlit", nativeUnlit);
        Add("Universal Render Pipeline/Particles/Unlit", nativeParticleUnlit);
        Add("TextMeshPro/Distance Field", nativeTmpDistanceField);
        Add("TextMeshPro/Mobile/Distance Field", Shader.Find("TextMeshPro/Mobile/Distance Field") ?? nativeTmpDistanceField);

        // These custom shaders only exist as WebGL bytecode in the recovered data.
        // Their important texture/color properties match these native replacements.
        Add("Toony Colors Pro 2/Hybrid Shader", nativeLit);
        Add("Custom/TMP Rainbow Distance Field", nativeTmpDistanceField);
        Add("BrawlStars/SectorAimAlwaysOnTopURP", nativeUnlit);
        Add("Standard", nativeLit);
        Add("Legacy Shaders/VertexLit", nativeLit);
    }

    public static void RepairBundle(AssetBundle bundle)
    {
        if (bundle == null || Application.platform == RuntimePlatform.WebGLPlayer) return;
        CaptureLocalShaders();

        Material[] materials;
        try { materials = bundle.LoadAllAssets<Material>(); }
        catch { return; }

        for (int i = 0; i < materials.Length; i++) RepairMaterial(materials[i]);
    }

    public static void RepairScene(Scene scene)
    {
        if (!scene.IsValid() || Application.platform == RuntimePlatform.WebGLPlayer) return;
        CaptureLocalShaders();

        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++) RepairHierarchy(roots[i]);
    }

    public static void RepairHierarchy(GameObject root)
    {
        if (root == null || Application.platform == RuntimePlatform.WebGLPlayer) return;

        var renderers = root.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            var materials = renderers[i].sharedMaterials;
            for (int m = 0; m < materials.Length; m++) RepairMaterial(materials[m]);
            if (IsTransparentGroundMarker(renderers[i].gameObject.name))
                for (int m = 0; m < materials.Length; m++) ConfigureTransparentSurface(materials[m]);
        }

        var graphics = root.GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < graphics.Length; i++)
            if (!(graphics[i] is TMP_Text)) RepairMaterial(graphics[i].material, nativeUi);

        var texts = root.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            RepairMaterial(texts[i].fontSharedMaterial, nativeTmpDistanceField);
            RepairMaterial(texts[i].fontMaterial, nativeTmpDistanceField);
            texts[i].SetMaterialDirty();
        }
    }

    private static void RepairMaterial(Material material, Shader forced = null)
    {
        if (material == null || material.shader == null) return;
        var current = material.shader;
        string shaderName = current.name ?? string.Empty;
        Shader replacement;
        if (forced != null && forced.isSupported)
            replacement = forced;
        else if (!nativeShaders.TryGetValue(shaderName, out replacement) || replacement == null)
        {
            if (current.isSupported) return;
            if (shaderName.IndexOf("TextMeshPro", StringComparison.OrdinalIgnoreCase) >= 0 ||
                shaderName.IndexOf("TMP", StringComparison.OrdinalIgnoreCase) >= 0)
                replacement = nativeTmpDistanceField;
            else if (shaderName.IndexOf("Particle", StringComparison.OrdinalIgnoreCase) >= 0)
                replacement = nativeParticleUnlit ?? nativeUnlit;
            else
                replacement = nativeLit ?? nativeUnlit;
        }

        if (replacement != null && replacement.isSupported && !ReferenceEquals(current, replacement))
            material.shader = replacement;
    }

    private static bool IsTransparentGroundMarker(string objectName)
    {
        return string.Equals(objectName, "Floor Ring", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(objectName, "Shadow", StringComparison.OrdinalIgnoreCase);
    }

    private static void ConfigureTransparentSurface(Material material)
    {
        if (material == null || material.shader == null) return;

        // The WebGL materials keep their texture alpha, but swapping their unsupported
        // shader to URP Lit leaves the surface in opaque mode.  That turns the original
        // circular ring/shadow texture into the large team-coloured square seen in-game.
        if (material.HasProperty("_BaseMap") && material.GetTexture("_BaseMap") == null &&
            material.HasProperty("_MainTex") && material.GetTexture("_MainTex") != null)
            material.SetTexture("_BaseMap", material.GetTexture("_MainTex"));
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
        if (material.HasProperty("_SrcBlend"))
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (material.HasProperty("_DstBlend"))
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }

    private static void Add(string name, Shader shader)
    {
        if (!string.IsNullOrEmpty(name) && shader != null && shader.isSupported)
            nativeShaders[name] = shader;
    }
}
