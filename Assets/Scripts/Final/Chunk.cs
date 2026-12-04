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
        }

        
        public void Fill(byte id)
        {
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = id;
            }
        }

    }
}
