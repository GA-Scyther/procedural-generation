using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.LightTransport;
using static UnityEditor.PlayerSettings;

namespace Final
{
    public class World
    {
        public int seed;
        public const int CHUNK_SIZE = 16;

        // consts for stafing chunk index
        public const int CHUNK_STRAFE_X = CHUNK_SIZE;
        public const int CHUNK_STRAFE_Y = CHUNK_SIZE * CHUNK_SIZE;
        public const int CHUNK_STRAFE_Z = CHUNK_SIZE * CHUNK_SIZE * CHUNK_SIZE;


        // In Chunks
        public int worldSize = 32;
        // In Chunks
        public int worldHeight = 8;

        public int fullWorldSize;
        public int fullWorldHeight;

        public Chunk[] chunks;
        public Queue<int> dirtyChunks;

        public WorldGenerationSettings worldGenerationSettings;

        // Map Layers
        public MapLayerBase mapLayerHeight;
        public MapLayerBase mapLayerHeightMountains;

        //public MapLayerBase mapLayerCheeseCaves;

        public World()
        {
            chunks = new Chunk[worldSize * worldHeight * worldSize];
            dirtyChunks = new Queue<int>();

            fullWorldSize = worldSize * CHUNK_SIZE;
            fullWorldHeight = worldHeight * CHUNK_SIZE;
        }
        public World(int seed, int worldSize, int worldHeight)
        {
            chunks = new Chunk[worldSize * worldHeight * worldSize];
            dirtyChunks = new Queue<int>();

            this.seed = seed;
            this.worldSize = worldSize;
            this.worldHeight = worldHeight;

            fullWorldSize = worldSize * CHUNK_SIZE;
            fullWorldHeight = worldHeight * CHUNK_SIZE;
        }

        public void InitAllChunks(byte value = 1)
        {
            for (int z = 0; z < worldSize; z++)
            {
                for (int y = 0; y < worldHeight; y++)
                {
                    for (int x = 0; x < worldSize; x++)
                    {
                        int index = ChunkIndex(x, y, z);
                        chunks[index] = new Chunk(index, new(x, y, z));
                        chunks[index].Fill(value);
                    }
                }
            }
        }

        // Convert Global Position to position in chunk
        public (int x, int y, int z) ChunkPositionFromGlobal(int x, int y, int z)
        {
            return ((int)(x / CHUNK_SIZE), (int)(y / CHUNK_SIZE), (int)(z / CHUNK_SIZE));
        }

        public (int x, int y, int z) LocalPositionFromGlobal(int x, int y, int z)
        {
            return ((int)(x % CHUNK_SIZE), (int)(y % CHUNK_SIZE), (int)(z % CHUNK_SIZE));
        }

        // Convert Chunk Position into index
        public int ChunkIndex(int x, int y, int z)
        {
            return x + worldSize * (y + worldHeight * z);
        }

        // Convert Local X,Y,Z into chunk index
        public static int LocalIndex(int x, int y, int z)
        {
            return x + CHUNK_SIZE * (y + CHUNK_SIZE * z);
        }

        public byte GetBlock(int x, int y, int z)
        {
            (int chunkX, int chunkY, int chunkZ) = ChunkPositionFromGlobal(x, y, z);

            int chunkIndex = ChunkIndex(chunkX, chunkY, chunkZ);

            if (chunks[chunkIndex] == null) return 0;


            (int lX, int lY, int lZ) = LocalPositionFromGlobal(x, y, z);
            return chunks[chunkIndex].data[LocalIndex(lX, lY, lZ)];
            //return chunks[chunkIndex].data[LocalIndex(x, y, z)];
        }

        public byte[] GetBlocks(int xStart, int yStart, int zStart, int xSize, int ySize, int zSize)
        {
            // Method A
            // Iterate Through chunks 
            // Start at chunk x, y, z  at position x, y, z
            // If out of bounds we set it to 0 for everything in that chunk (that we would want to iterate through(
            // Otherwise iterate through this entire chunk of what we want to iterate through adding values to the output
            // Then move to the next chunk and repeat

            // Method B
            // Or Find every chunk in the range, merge, then find the area from the larger chunk

            // Steps

            // Method C?
            // Create Output
            byte[] output = new byte[xSize * ySize * zSize];

            for (int z = 0; z < zSize; z++)
            {
                for (int y = 0; y < ySize; y++)
                {
                    for (int x = 0; x < xSize; x++)
                    {
                        int index = x + xSize * (y + ySize * z);
                        int worldX = x + xStart;
                        int worldY = y + yStart;
                        int worldZ = z + zStart;
                        if (worldX < 0 || worldX >= worldSize * CHUNK_SIZE || worldY < 0 || worldY >= worldHeight * CHUNK_SIZE || worldZ < 0 || worldZ >= worldSize * CHUNK_SIZE)
                        {
                            output[index] = 0;
                        }
                        else
                        {
                            (int chunkX, int chunkY, int chunkZ) = ChunkPositionFromGlobal(worldX, worldY, worldZ);
                            int chunkIndex = ChunkIndex(chunkX, chunkY, chunkZ);
                            (int localX, int localY, int localZ) = LocalPositionFromGlobal(worldX, worldY, worldZ);
                            output[index] = chunks[chunkIndex].data[LocalIndex(localX, localY, localZ)];
                        }
                    }
                }
            }

            return output;
        }

        public void SetBlock(int x, int y, int z, byte id)
        {
            if (!Inside(x, y, z)) return;

            (int chunkX, int chunkY, int chunkZ) = ChunkPositionFromGlobal(x, y, z);

            int chunkIndex = ChunkIndex(chunkX, chunkY, chunkZ);

            if (chunks[chunkIndex] == null)
            {
                chunks[chunkIndex] = new Chunk(chunkIndex, new(chunkX, chunkY, chunkZ));
            }

            (int lX, int lY, int lZ) = LocalPositionFromGlobal(x, y, z);
            chunks[chunkIndex].data[LocalIndex(lX, lY, lZ)] = id;
            dirtyChunks.Enqueue(chunkIndex);

            int checkIndex = chunkIndex + 1;
            if (checkIndex >= 0 && checkIndex < chunks.Length)
            {
                dirtyChunks.Enqueue(checkIndex);
            }
            checkIndex = chunkIndex - 1;
            if (checkIndex >= 0 && checkIndex < chunks.Length) { dirtyChunks.Enqueue(checkIndex); }

            checkIndex = chunkIndex + worldSize;
            if (checkIndex >= 0 && checkIndex < chunks.Length) { dirtyChunks.Enqueue(checkIndex); }
            checkIndex = chunkIndex - worldSize;
            if (checkIndex >= 0 && checkIndex < chunks.Length) { dirtyChunks.Enqueue(checkIndex); }

            checkIndex = chunkIndex + worldSize * worldHeight;
            if (checkIndex >= 0 && checkIndex < chunks.Length) { dirtyChunks.Enqueue(checkIndex); }
            checkIndex = chunkIndex - worldSize * worldHeight;
            if (checkIndex >= 0 && checkIndex < chunks.Length) { dirtyChunks.Enqueue(checkIndex); }
        }

        public void SetBlocks(int x, int y, int z, int xSize, int ySize, int zSize, byte id)
        {

        }

        public int3 WorldMiddle()
        {
            return new int3(fullWorldSize / 2, fullWorldHeight, fullWorldSize / 2);
        }

        public int3 GetSpawnPoint(int3 start)
        {
            int maxSize = fullWorldHeight;

            Queue<int3> queue = new Queue<int3>();
            List<int3> visited = new List<int3>();

            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int3 pos = queue.Peek();

                // If Block beneath is solid
                if (GetBlock(pos.x, pos.y - 1, pos.z) != 0)
                {
                    return pos;
                }
                else
                {
                    int3 target = new(pos.x + 1, pos.y, pos.z);
                    if (Inside(target) && GetBlock(target.x, target.y, target.z) == 0 && !visited.Contains(target)) { queue.Enqueue(target); visited.Add(target); }
                    target = new(pos.x - 1, pos.y, pos.z);
                    if (Inside(target) && GetBlock(target.x, target.y, target.z) == 0 && !visited.Contains(target)) { queue.Enqueue(target); visited.Add(target); }

                    //target = new(pos.x, pos.y + 1, pos.z);
                    //if (GetBlock(target.x, target.y, target.z) == 0 && !queue.Contains(target)) queue.Enqueue(target);
                    target = new(pos.x, pos.y - 1, pos.z);
                    if (Inside(target) && GetBlock(target.x, target.y, target.z) == 0 && !visited.Contains(target)) { queue.Enqueue(target); visited.Add(target); }

                    target = new(pos.x, pos.y, pos.z + 1);
                    if (Inside(target) && GetBlock(target.x, target.y, target.z) == 0 && !visited.Contains(target)) { queue.Enqueue(target); visited.Add(target); }
                    target = new(pos.x, pos.y, pos.z - 1);
                    if (Inside(target) && GetBlock(target.x, target.y, target.z) == 0 && !visited.Contains(target)) { queue.Enqueue(target); visited.Add(target); }

                    queue.Dequeue();
                }
            }
            return start;
        }

        public bool Inside(int3 pos)
        {
            return pos.x >= 0 && pos.x < fullWorldSize && pos.y >= 0 && pos.y < fullWorldHeight && pos.z >= 0 && pos.z < fullWorldSize;
        }
        public bool Inside(int x, int y, int z)
        {
            return x >= 0 && x < fullWorldSize && y >= 0 && y < fullWorldHeight && z >= 0 && z < fullWorldSize;
        }

        // Generate Map from procedural generation
        public void Generate()
        {
            mapLayerHeight = new MapLayerHeightDetailed(seed + 23, worldGenerationSettings.horizontalScale, worldGenerationSettings.verticalScale, worldGenerationSettings.octaves, worldGenerationSettings.lacunarity, worldGenerationSettings.persistance);
            mapLayerHeightMountains = new MapLayerHeight(seed + 12167, worldGenerationSettings.horizontalScale2, worldGenerationSettings.verticalScale2);
            //mapLayerCheeseCaves = new MapLayerCheese(seed + 6436343, worldGenerationSettings.horizontalCheeseScale, worldGenerationSettings.verticalCheeseScale);
            //mapLayerCellular = new MapLayerCellularAutomata(seed + 6436343, 0, 0.5f, (int)(worldGenerationSettings.minimumCellularHeight * fullWorldHeight), (int)(worldGenerationSettings.maximumCellularHeight * fullWorldHeight));

            // Generate Layers in order`

            // For Every Chunk Column
            for (int z = 0; z < worldSize; z++)
            {
                for (int x = 0; x < worldSize; x++)
                {
                    float[] v = mapLayerHeight.GenerateLayer(x * CHUNK_SIZE, z * CHUNK_SIZE, CHUNK_SIZE, CHUNK_SIZE);
                    float[] vM = mapLayerHeightMountains.GenerateLayer(x * CHUNK_SIZE, z * CHUNK_SIZE, CHUNK_SIZE, CHUNK_SIZE);


                    // For every chunk in column
                    for (int y = 0; y < worldHeight; y++)
                    {
                        Chunk chunk = chunks[ChunkIndex(x, y, z)];
                        // For Every X, Z in chunk
                        for (int cZ = 0; cZ < CHUNK_SIZE; cZ++)
                        {
                            for (int cX = 0; cX < CHUNK_SIZE; cX++)
                            {
                                //int height = (int)(v[cZ * CHUNK_SIZE + cX] * worldHeight * CHUNK_SIZE);
                                //int height = (int)Mathf.Lerp(minimumGenerationHeight, maximumimumGenerationHeight, v[cZ * CHUNK_SIZE + cX]);
                                float lerpV = v[cZ * CHUNK_SIZE + cX] * vM[cZ * CHUNK_SIZE + cX];
                                int height = (int)Mathf.Lerp(worldGenerationSettings.minimumHeight * fullWorldHeight, worldGenerationSettings.maximumHeight * fullWorldHeight, lerpV);
                                chunk.SetHeight(cX, cZ, height, 1);

                                foreach (VoxelLayer layer in worldGenerationSettings.layers)
                                {
                                    chunk.SetLayer(cX, cZ, height + layer.startOffset, layer.size, layer.id);
                                }

                            }
                        }
                    }

                }
            }


            if (worldGenerationSettings.cellularCaves)
            {
                int startHeight = (int)(worldGenerationSettings.minimumCellularHeight * fullWorldHeight);
                int maxHeight = (int)(worldGenerationSettings.maximumCellularHeight * fullWorldHeight);

                Cave3D cave = new Cave3D(fullWorldSize, maxHeight - startHeight, worldGenerationSettings.fillPercentage, seed);
                cave.GenerateMatrix();
                for (int i = 0; i < worldGenerationSettings.passes; i++)
                {
                    cave.Pass();
                }

                int[,,] matrix = cave.GetMatrix();

                for (int z = 0; z < fullWorldSize; z++)
                {
                    for (int y = startHeight; y < maxHeight; y++)
                    {
                        for (int x = 0; x < fullWorldSize; x++)
                        {
                            if (matrix[x, y - startHeight, z] == 0) SetBlock(x, y, z, 0);
                        }
                    }
                }
            }
        }
    }
}