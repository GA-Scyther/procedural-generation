using Unity.Mathematics;
using UnityEngine;

namespace Final.Noise
{
    public static class Noise
    { 
        public static float PerlinBasic(int x, int y, int seed, float size)
        {
            float v;

            int offset = (short)math.hash(new int3(seed, seed, seed));
            //int offset = seed;

            v = Mathf.PerlinNoise((float)(x + offset) / size, (float)(y + offset) / size);

            v = Mathf.Clamp01(v);

            return v;
        }
        public static float PerlinAdvanced(int x, int y, int seed, float size, int octaves, float lacunarity, float persistance)
        {
            float v = 0;

            float minValue = 0;
            float maxValue = 1;


            float amplitude = 1, frequency = 1;

            for (int i = 0; i < octaves; i++)
            {
                float min = 0 * 2 - 1;
                float max = 1 * 2 - 1;

                int offset = (short)math.hash(new int3(seed * octaves, seed * octaves, seed * octaves));

                v += Mathf.PerlinNoise((float)(x + offset) / size, (float)(y + offset) / size) * amplitude;

                minValue += min * amplitude;
                maxValue += max * amplitude;

                amplitude *= persistance;
                frequency *= lacunarity;
            }

            v = Mathf.Clamp(v, minValue, maxValue);

            return v;
        }
        public static float Perlin3D(int x, int y, int z, int seed, float size)
        {
            // Add a large positive offset to prevent mirroring artifacts around 0
            int offset = (short)math.hash(new int3(seed, seed, seed));

            x += offset;
            y += offset;
            z += offset;

            float xy = Mathf.PerlinNoise(x / size, y / size);
            float yz = Mathf.PerlinNoise(y / size, z / size);
            float xz = Mathf.PerlinNoise(x / size, z / size);

            float yx = Mathf.PerlinNoise(y / size, x / size);
            float zy = Mathf.PerlinNoise(z / size, y / size);
            float zx = Mathf.PerlinNoise(z / size, x / size);

            return (xy + yz + xz + yx + zy + zx) / 6f;
        }
    }
}
