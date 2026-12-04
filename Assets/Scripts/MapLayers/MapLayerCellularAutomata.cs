using UnityEngine;

public class MapLayerCellularAutomata
{
    internal int seed;
    internal int passes;
    internal float fillOffset;

    private byte[] GenerateArray(int xSize, int ySize, int zSize)
    {
        byte[] output = new byte[xSize * ySize * zSize];



        return output;
    }

    public byte[] GenerateRegion(int xStart, int yStart, int zStart, int xSize, int ySize, int zSize)
    {
        byte[] output = new byte[xSize * ySize * zSize];

        for (int z = 0; z < zSize; z++)
        {
            for (int y = 0; y < ySize; y++)
            {
                for (int x = 0; x < xSize; x++)
                {
                    
                }
            }
        }



        return output;
    }
}
