using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;


public class MapLayerNoise : MapLayerBase
{
    System.Random rnd;

    internal float offset;

    public MapLayerNoise(int seed, float offset) : base(seed)
    {
        this.offset = offset;
    }

    public override float[] GenerateLayer(int xStart, int zStart, int xSize, int zSize)
    {
        float[] output = new float[xSize * zSize];

        uint s = math.hash(new int3(xStart, zStart, seed));

        rnd = new System.Random((int)s);

        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                // Calculate Offset
                float v = ((float)rnd.NextDouble() + offset - 0.5f);
                output[x + z * xSize] = v;
            }
        }

        return output;
    }
}
