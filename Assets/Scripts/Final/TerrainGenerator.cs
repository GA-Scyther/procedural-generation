using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;


namespace Final
{
    public class TerrainGenerator : MonoBehaviour
    {
        public GameObject chunkPrefab;

        public Game game;

        //public Dictionary<int2, Transform> instancedChunks;
        public GameObject[] instantiatedChunks;

        public VoxelMesh voxelMesh = new VoxelMesh();

        public void ClearChildren()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }

        public void InstantiateWorld(World world)
        {
            ClearChildren();
            instantiatedChunks = new GameObject[world.worldSize * world.worldHeight * world.worldSize];

            foreach (Chunk chunk in world.chunks)
            {
                InstantiateChunk(chunk);
            }
        }
        
        public void InstantiateChunk(Chunk chunk)
        {
            GameObject iChunk = GameObject.Instantiate(chunkPrefab);
            instantiatedChunks[chunk.index] = iChunk;

            // Clear voxelMesh for current chunk
            voxelMesh.Clear();
            voxelMesh.AddArray(chunk.data, World.CHUNK_SIZE, game.textures);

            iChunk.GetComponent<MeshFilter>().sharedMesh = voxelMesh.ToMesh();

            iChunk.transform.parent = transform;
            iChunk.name = $"Chunk : {chunk.position.x}, {chunk.position.y}, {chunk.position.z}";
            iChunk.transform.localPosition = chunk.position * World.CHUNK_SIZE;
        }

    }
}