using NUnit.Framework.Internal;
using UnityEngine;

namespace Final
{
    public class Testing : MonoBehaviour
    {
        public Face faces;
        public VoxelMesh mesh = new VoxelMesh();

        public int size = 6;
        public byte[] data;

        public MeshFilter meshFilter;

        public Textures textures;

        public int padding = 0;
        public bool renderOutsides = true;

        [ContextMenu("Test")]
        public void Test()
        {
            textures.GenerateDictionary();

            if (meshFilter.sharedMesh != null)
                meshFilter.sharedMesh.Clear();
            //mesh.AddCube(Vector3.zero, faces, textures.textureReferences[0]);

            mesh.AddArray(data, size, textures, padding, renderOutsides);
            meshFilter.sharedMesh = mesh.ToMesh(meshFilter.sharedMesh);
        }
    }
}
