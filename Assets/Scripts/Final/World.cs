using static UnityEngine.Rendering.DebugUI;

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


        public Chunk[] chunks;

        public World()
        {
            chunks = new Chunk[worldSize * worldHeight * worldSize];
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

            return chunks[chunkIndex].data[LocalIndex(x, y, z)];
        }

        // Not Yet Implemented
        public byte[] GetBlocks(int x, int y, int z, int xSize, int ySize, int zSize)
        {
            // Iterate Through chunks 
            // Start at chunk x, y, z  at position x, y, z
            // If out of bounds we set it to 0 for everything in that chunk (that we would want to iterate through(
            // Otherwise iterate through this entire chunk of what we want to iterate through adding values to the output

            // Steps

            


            return null;
        }

        public void SetBlock(int x, int y, int z, byte id)
        {
            (int chunkX, int chunkY, int chunkZ) = ChunkPositionFromGlobal(x, y, z);

            int chunkIndex = ChunkIndex(chunkX, chunkY, chunkZ);

            if (chunks[chunkIndex] == null)
            {
                chunks[chunkIndex] = new Chunk(chunkIndex, new(chunkX, chunkY, chunkZ));
            }

            chunks[chunkIndex].data[LocalIndex(x, y, z)] = id;
        }

        public void SetBlocks(int x, int y, int z, int xSize, int ySize, int zSize, byte id)
        {

        }



        // Generate Map from procedural generation
        public void Generate()
        {

        }


    }
}