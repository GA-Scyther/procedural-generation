using Unity.Mathematics;

public class MapLayerCellularAutomata : MapLayerBase
{
    internal int passes;
    internal float fillOffset;
    internal int yStart;
    internal int ySize;

    public MapLayerCellularAutomata(int seed, int passes, float fillOffset, int yStart, int yEnd) : base(seed)
    {
        this.passes = passes;
        this.fillOffset = fillOffset;
        this.yStart = yStart;
        this.ySize = yEnd - yStart;
    }

    public override float[] GenerateLayer(int xStart, int zStart, int xSize, int zSize)
    {
        float[] output = new float[checked(xSize * ySize * zSize)];

        for (int z = 0; z < zSize; z++)
        {
            for (int y = 0; y < ySize; y++)
            {
                for (int x = 0; x < xSize; x++)
                {
                    // Use global coordinates to prevent repeating patterns.
                    uint hash = math.hash(new int4(
                        xStart + x,
                        yStart + y,
                        zStart + z,
                        seed
                    ));

                    float noise = hash / (float)uint.MaxValue;

                    bool filled = noise > 1f - fillOffset;

                    int index = x + xSize * (y + ySize * z);

                    output[index] = filled ? 1f : 0f;
                }
            }
        }

        return output;
    }
}