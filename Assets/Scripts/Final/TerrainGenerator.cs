using Unity.VisualScripting;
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


        [ContextMenu("Clear Children")]
        public void ClearChildren()
        {
            for (int i = transform.childCount-1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }

        public void InstantiateWorld(World world)
        {
            ClearChildren();
            voxelMesh = new VoxelMesh();
            instantiatedChunks = new GameObject[world.worldSize * world.worldHeight * world.worldSize];

            foreach (Chunk chunk in world.chunks)
            {
                InstantiateChunk(chunk, world);
            }
        }

        public void InstantiateChunk(Chunk chunk, World world)
        {
            GameObject iChunk = GameObject.Instantiate(chunkPrefab);
            instantiatedChunks[chunk.index] = iChunk;

            // Clear voxelMesh for current chunk
            voxelMesh.Clear();
            //voxelMesh.AddArray(chunk.data, World.CHUNK_SIZE, game.textures);
            // Hopefully works with padding
            voxelMesh.AddArray(world.GetBlocks(chunk.position.x * World.CHUNK_SIZE - 1, chunk.position.y * World.CHUNK_SIZE - 1, chunk.position.z * World.CHUNK_SIZE - 1, World.CHUNK_SIZE + 2, World.CHUNK_SIZE + 2, World.CHUNK_SIZE + 2), 18, game.textures, padding: 1);
            
            Mesh mesh = voxelMesh.ToMesh();

            iChunk.GetComponent<MeshFilter>().sharedMesh = mesh;

            iChunk.AddComponent<MeshCollider>().sharedMesh = mesh;

            iChunk.transform.parent = transform;
            iChunk.name = $"Chunk : {chunk.position.x}, {chunk.position.y}, {chunk.position.z}";
            iChunk.transform.localPosition = chunk.position * World.CHUNK_SIZE;
        }

        public void Update()
        {
            if (game.world == null) return;

            //if (game.world.dirtyChunks.Count > 0)
            while (game.world.dirtyChunks.Count > 0)
            {
                int index = game.world.dirtyChunks.Dequeue();

                DestroyImmediate(instantiatedChunks[index]);

                InstantiateChunk(game.world.chunks[index], game.world);
            }
        }
    }
}