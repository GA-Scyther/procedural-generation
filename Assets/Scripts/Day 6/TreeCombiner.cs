using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// GAP5502 Week 4 Session 1 PM: performance corner helper (NEW, given to students complete).
// Joins every mesh under 'parts' into ONE mesh on 'target', with one sub-mesh per material
// (so bark and leaves keep their own materials).
//   TreeCombiner.Combine(parts, tree);
public static class TreeCombiner
{
    public static void Combine(Transform parts, MeshFilter target)
    {
        // 1. sort the pieces into groups, one group per material
        Dictionary<Material, List<CombineInstance>> groups = new Dictionary<Material, List<CombineInstance>>();
        List<Material> materials = new List<Material>();
        Matrix4x4 toTarget = target.transform.worldToLocalMatrix;     // world space -> the target's own space

        foreach (MeshFilter filter in parts.GetComponentsInChildren<MeshFilter>())
        {
            MeshRenderer renderer = filter.GetComponent<MeshRenderer>();
            if (renderer == null || filter.sharedMesh == null || renderer.sharedMaterial == null) continue;

            Material material = renderer.sharedMaterial;
            if (!groups.ContainsKey(material))
            {
                groups[material] = new List<CombineInstance>();
                materials.Add(material);
            }

            CombineInstance piece = new CombineInstance();
            piece.mesh = filter.sharedMesh;
            piece.transform = toTarget * filter.transform.localToWorldMatrix;
            groups[material].Add(piece);
        }

        // 2. one temporary mesh per material
        CombineInstance[] subMeshes = new CombineInstance[materials.Count];
        int totalVertices = 0;
        for (int i = 0; i < materials.Count; i++)
        {
            List<CombineInstance> pieces = groups[materials[i]];
            int vertices = 0;
            foreach (CombineInstance p in pieces) vertices += p.mesh.vertexCount;
            totalVertices += vertices;

            Mesh part = new Mesh();
            part.indexFormat = vertices > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;   // reminder: Week 2
            part.CombineMeshes(pieces.ToArray(), true, true);          // merge into one sub-mesh, use the matrices
            subMeshes[i].mesh = part;
            subMeshes[i].transform = Matrix4x4.identity;
        }

        // 3. the final mesh: REUSE the one already on the target, so nothing leaks
        //    and every copy that shares this mesh updates too
        Mesh mesh = target.sharedMesh;
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "L-system tree";
            target.sharedMesh = mesh;
        }
        mesh.Clear();
        mesh.indexFormat = totalVertices > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.CombineMeshes(subMeshes, false, false);                   // keep them as separate sub-meshes
        mesh.RecalculateBounds();

        MeshRenderer targetRenderer = target.GetComponent<MeshRenderer>();
        if (targetRenderer != null) targetRenderer.sharedMaterials = materials.ToArray();

        // 4. the temporary meshes are finished with: destroy them, or they stay in memory
        foreach (CombineInstance s in subMeshes)
        {
            if (Application.isPlaying) Object.Destroy(s.mesh); else Object.DestroyImmediate(s.mesh);
        }

        Debug.Log("Tree combined: " + totalVertices + " vertices, " + materials.Count + " materials");
    }
}
