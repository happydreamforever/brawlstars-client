// FUNCTIONAL RECONSTRUCTION PHASE-7
// Metadata contract recovered from Assembly-CSharp; scene TypeTree confirms meshFiltersToSkip is MeshFilter[].
// Implementation is a conservative runtime reimplementation for the reconstructed project.

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class MeshCombiner : MonoBehaviour
{
    public const int Mesh16BitBufferVertexLimit = 65535;
    public bool createMultiMaterialMesh;
    public bool combineInactiveChildren;
    public bool deactivateCombinedChildren;
    public bool deactivateCombinedChildrenMeshRenderers;
    public bool generateUVMap;
    public bool destroyCombinedChildren;
    public string folderPath;
    public MeshFilter[] meshFiltersToSkip;

    public bool CreateMultiMaterialMesh { get => createMultiMaterialMesh; set => createMultiMaterialMesh = value; }
    public bool CombineInactiveChildren { get => combineInactiveChildren; set => combineInactiveChildren = value; }
    public bool DeactivateCombinedChildren { get => deactivateCombinedChildren; set => deactivateCombinedChildren = value; }
    public bool DeactivateCombinedChildrenMeshRenderers { get => deactivateCombinedChildrenMeshRenderers; set => deactivateCombinedChildrenMeshRenderers = value; }
    public bool GenerateUVMap { get => generateUVMap; set => generateUVMap = value; }
    public bool DestroyCombinedChildren { get => destroyCombinedChildren; set => destroyCombinedChildren = value; }
    public string FolderPath { get => folderPath; set => folderPath = value; }

    private void CheckDeactivateCombinedChildren() { if (!deactivateCombinedChildren && !deactivateCombinedChildrenMeshRenderers) return; DeactivateCombinedGameObjects(GetMeshFiltersToCombine()); }
    private void CheckDestroyCombinedChildren() { if (!destroyCombinedChildren) return; var fs=GetMeshFiltersToCombine(); for(int i=0;i<fs.Length;i++){ if(fs[i]==null)continue; var mr=fs[i].GetComponent<MeshRenderer>(); if(mr!=null)mr.enabled=false; } }

    public void CombineMeshes(bool showCreatedMeshInfo)
    {
        MeshFilter[] source = GetMeshFiltersToCombine();
        if (source.Length == 0) return;
        if (createMultiMaterialMesh) CombineMeshesWithMutliMaterial(showCreatedMeshInfo);
        else CombineMeshesWithSingleMaterial(showCreatedMeshInfo);
    }

    private MeshFilter[] GetMeshFiltersToCombine()
    {
        MeshFilter[] all = GetComponentsInChildren<MeshFilter>(combineInactiveChildren);
        var skip = new HashSet<MeshFilter>(meshFiltersToSkip ?? Array.Empty<MeshFilter>());
        var result = new List<MeshFilter>(all.Length);
        MeshFilter own = GetComponent<MeshFilter>();
        for (int i = 0; i < all.Length; i++)
        {
            MeshFilter mf = all[i];
            if (mf == null || mf == own || mf.sharedMesh == null || skip.Contains(mf)) continue;
            MeshRenderer mr = mf.GetComponent<MeshRenderer>();
            if (mr == null || (!combineInactiveChildren && !mr.enabled)) continue;
            result.Add(mf);
        }
        return result.ToArray();
    }

    private void CombineMeshesWithSingleMaterial(bool showCreatedMeshInfo)
    {
        MeshFilter[] filters = GetMeshFiltersToCombine();
        if (filters.Length == 0) return;
        var combine = new List<CombineInstance>(filters.Length);
        Material material = null;
        int vertexCount = 0;
        for (int i = 0; i < filters.Length; i++)
        {
            MeshFilter mf = filters[i];
            MeshRenderer mr = mf.GetComponent<MeshRenderer>();
            if (mr == null) continue;
            if (material == null) material = mr.sharedMaterial;
            combine.Add(new CombineInstance { mesh = mf.sharedMesh, subMeshIndex = 0, transform = transform.worldToLocalMatrix * mf.transform.localToWorldMatrix });
            vertexCount += mf.sharedMesh.vertexCount;
        }
        if (combine.Count == 0) return;
        Mesh combined = NewCombinedMesh(vertexCount);
        combined.CombineMeshes(combine.ToArray(), true, true, false);
        ApplyCombinedMesh(combined, material != null ? new[] { material } : Array.Empty<Material>());
        DeactivateCombinedGameObjects(filters);
        if (showCreatedMeshInfo) Debug.Log("MeshCombiner: combined " + combine.Count + " filters / " + combined.vertexCount + " vertices.");
    }

    private void CombineMeshesWithMutliMaterial(bool showCreatedMeshInfo)
    {
        MeshFilter[] filters = GetMeshFiltersToCombine();
        if (filters.Length == 0) return;

        var groups = new Dictionary<Material, List<CombineInstance>>();
        int vertexCount = 0;
        for (int i = 0; i < filters.Length; i++)
        {
            MeshFilter mf = filters[i];
            MeshRenderer mr = mf.GetComponent<MeshRenderer>();
            if (mr == null) continue;
            Material[] materials = mr.sharedMaterials;
            int subCount = Mathf.Min(mf.sharedMesh.subMeshCount, materials != null ? materials.Length : 0);
            for (int sub = 0; sub < subCount; sub++)
            {
                Material mat = materials[sub];
                if (mat == null) continue;
                if (!groups.TryGetValue(mat, out var list)) groups[mat] = list = new List<CombineInstance>();
                list.Add(new CombineInstance { mesh = mf.sharedMesh, subMeshIndex = sub, transform = transform.worldToLocalMatrix * mf.transform.localToWorldMatrix });
            }
            vertexCount += mf.sharedMesh.vertexCount;
        }
        if (groups.Count == 0) { CombineMeshesWithSingleMaterial(showCreatedMeshInfo); return; }

        var subMeshes = new List<CombineInstance>(groups.Count);
        var materialsOut = new List<Material>(groups.Count);
        var temporary = new List<Mesh>(groups.Count);
        foreach (var pair in groups)
        {
            Mesh subMesh = NewCombinedMesh(vertexCount);
            subMesh.CombineMeshes(pair.Value.ToArray(), true, true, false);
            temporary.Add(subMesh);
            subMeshes.Add(new CombineInstance { mesh = subMesh, subMeshIndex = 0, transform = Matrix4x4.identity });
            materialsOut.Add(pair.Key);
        }

        Mesh combined = NewCombinedMesh(vertexCount);
        combined.CombineMeshes(subMeshes.ToArray(), false, false, false);
        for (int i = 0; i < temporary.Count; i++) Destroy(temporary[i]);
        ApplyCombinedMesh(combined, materialsOut.ToArray());
        DeactivateCombinedGameObjects(filters);
        if (showCreatedMeshInfo) Debug.Log("MeshCombiner: combined " + filters.Length + " filters into " + groups.Count + " material submeshes.");
    }

    private Mesh NewCombinedMesh(int vertexCount)
    {
        var mesh = new Mesh { name = gameObject.name + "_Combined" };
        if (vertexCount > Mesh16BitBufferVertexLimit) mesh.indexFormat = IndexFormat.UInt32;
        return mesh;
    }

    private void ApplyCombinedMesh(Mesh mesh, Material[] materials)
    {
        MeshFilter targetFilter = GetComponent<MeshFilter>();
        if (targetFilter == null) targetFilter = gameObject.AddComponent<MeshFilter>();
        MeshRenderer targetRenderer = GetComponent<MeshRenderer>();
        if (targetRenderer == null) targetRenderer = gameObject.AddComponent<MeshRenderer>();
        if (targetFilter.sharedMesh != null && targetFilter.sharedMesh.name.EndsWith("_Combined", StringComparison.Ordinal)) Destroy(targetFilter.sharedMesh);
        targetFilter.sharedMesh = mesh;
        targetRenderer.sharedMaterials = materials;
    }

    private void DeactivateCombinedGameObjects(MeshFilter[] meshFilters)
    {
        if (meshFilters == null) return;
        for (int i = 0; i < meshFilters.Length; i++)
        {
            MeshFilter mf = meshFilters[i];
            if (mf == null) continue;
            MeshRenderer mr = mf.GetComponent<MeshRenderer>();
            // Keep colliders/scripts alive. The reconstructed build only suppresses duplicate rendering;
            // destroying/disabling entire map objects would change gameplay collision semantics.
            if ((deactivateCombinedChildren || deactivateCombinedChildrenMeshRenderers) && mr != null) mr.enabled = false;
        }
    }

    private void GenerateUV(Mesh combinedMesh)
    {
        if (combinedMesh == null || combinedMesh.vertexCount == 0) return;
        var current = combinedMesh.uv;
        if (current != null && current.Length == combinedMesh.vertexCount) return;

        // Preserve recovered UVs when present. For generated/legacy meshes without UV0,
        // create a deterministic X/Z planar projection so materials remain renderable.
        var vertices = combinedMesh.vertices;
        var bounds = combinedMesh.bounds;
        float sx = Mathf.Max(0.0001f, bounds.size.x);
        float sz = Mathf.Max(0.0001f, bounds.size.z);
        var uv = new Vector2[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
            uv[i] = new Vector2((vertices[i].x - bounds.min.x) / sx, (vertices[i].z - bounds.min.z) / sz);
        combinedMesh.uv = uv;
    }
}
