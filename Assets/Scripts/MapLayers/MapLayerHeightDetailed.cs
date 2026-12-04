using Final.Noise;

/// <summary>
/// Class for generating basic height of the terrain
/// </summary>
public class MapLayerHeightDetailed : MapLayerBase
{
    internal float scale;
    internal float heightScale;

    internal int octaves;
    internal float lacunarity;
    internal float persistance;
    public MapLayerHeightDetailed(int seed, float scale, float heightScale, int octaves, float lacunarity, float persistance) : base(seed)
    {
        this.scale = scale;
        this.heightScale = heightScale;

        this.octaves = octaves;
        this.lacunarity = lacunarity;
        this.persistance = persistance;
    }

    public override float[] GenerateLayer(int xStart, int zStart, int xSize, int zSize)
    {
        float[] output = new float[xSize * zSize];

        for (int z = 0; z < zSize; z++)
        {
            for (int x = 0; x < xSize; x++)
            {
                output[z * xSize + x] = Noise.PerlinAdvanced(xStart + x, zStart + z, seed, scale, octaves, lacunarity, persistance) * heightScale;
            }
        }

        return output;
    }
}
