using Final.Noise;
using UnityEngine;
using UnityEngine.UIElements;

public class MapLayerCheese : MapLayerBase
{
    internal float scale;
    internal float heightScale;
    public MapLayerCheese(int seed, float scale, float heightScale) : base(seed)
    {
        this.scale = scale;
        this.heightScale = heightScale;
    }



    public override float[] GenerateLayer(int xStart, int zStart, int xSize, int zSize)
    {
        float[] output = new float[xSize * zSize];

        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                float a = Noise.PerlinBasic(xStart + x, zStart + z, seed, scale) * heightScale;
                float b = Noise.PerlinBasic(xStart + x, zStart + z, seed + 279841, scale) * heightScale;
                output[z * xSize + x] = (a + b) / 2;
            }
        }

        return output;
    }
}
