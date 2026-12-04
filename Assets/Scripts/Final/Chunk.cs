using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering;

namespace Final
{
    public class Chunk
    {
        public byte[] data;

        public int index;
        public Vector3Int position;

        public Chunk(int index, Vector3Int position)
        {
            data = new byte[World.CHUNK_SIZE * World.CHUNK_SIZE * World.CHUNK_SIZE];
            this.index = index;
            this.position = position;

            if (position.y == 0) FillLayer(0, 10);
        }

        public void FillLayer(int y, byte id = 10)
        {
            for (int z = 0; z < World.CHUNK_SIZE; z++)
            {
                for (int x = 0; x < World.CHUNK_SIZE; x++)
                {
                    data[World.LocalIndex(x, y, z)] = id;
                }
            }
        }
        
        public void Fill(byte id)
        {
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = id;
            }
        }

        public void SetHeight(int x, int z, int height, byte id = 1)
        {
            if (height > position.y * World.CHUNK_SIZE)
            {
                for (int y = 0; 
                    y < height - position.y * World.CHUNK_SIZE && y < World.CHUNK_SIZE; 
                    y++)
                {
                    data[World.LocalIndex(x, y, z)] = id;
                }
            }
        }

        public void SetLayer(int x, int z, int height, int size, byte id = 1)
        {
            // Height is start height
            if (height / World.CHUNK_SIZE == position.y || (height - size) / World.CHUNK_SIZE == position.y)
            {
                for (int y = 0; y < World.CHUNK_SIZE; y++)
                {
                    //int localHeight = height % World.CHUNK_SIZE;

                    //// If distance from y to height is 
                    //if (localHeight - y < size && localHeight - y >= 0)
                    //{
                    //    data[World.LocalIndex(x, y, z)] = id;
                    //}

                    int globalY = y + position.y * World.CHUNK_SIZE;

                    // If distance from y to height is 
                    if (height - globalY < size && height - globalY >= 0)
                    {
                        data[World.LocalIndex(x, y, z)] = id;
                    }
                }
            }
        }
    }
}
