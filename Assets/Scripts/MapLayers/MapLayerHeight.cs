using Final.Noise;

/// <summary>
/// Class for generating basic height of the terrain
/// </summary>
public class MapLayerHeight : MapLayerBase
{
    internal float scale;
    internal float heightScale;
    public MapLayerHeight(int seed, float scale, float heightScale) : base(seed)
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
                output[z * xSize + x] = Noise.PerlinBasic(xStart + x, zStart + z, seed, scale) * heightScale;
            }
        }

        return output;
    }
}
