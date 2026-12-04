using UnityEngine;

public abstract class MapLayerBase
{
    internal int seed;

    public MapLayerBase(int seed)
    {
        this.seed = seed;
    }



    // Returns 0-1 From Layer
    /// <summary>
    /// Should Return values for chunks, eg. should be called once per chunk column, with x and z being the global position of the starting point in the chunk and xSize and zSize being the chunk size.
    /// The returned values should then be used to calculate later steps, such as terrain height, biomes etc.
    /// This could be used in batch jobs further in the future.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="z"></param>
    /// <param name="xSize"></param>
    /// <param name="zSize"></param>
    /// <returns></returns>
    public abstract float[] GenerateLayer(int xStart, int zStart, int xSize, int zSize);

}
