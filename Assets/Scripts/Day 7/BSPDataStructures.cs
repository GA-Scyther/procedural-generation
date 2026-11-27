using UnityEngine;

namespace BinarySpacePartition
{

    public struct BSPRegion
    {
        public int x; public int y;
        public int sizeX; public int sizeY;



        public BSPRegion(int _x, int _y, int _sizeX, int _sizeY)
        {
            x = _x; y = _y; 
            sizeX = _sizeX; sizeY = _sizeY;
        }

        public bool Contains(int _x, int _y)
        {
            return ((_x > x && _x < x + sizeX) && (_y > y && _y < y + sizeY));
        }
    }

    public struct BSPRoom
    {

    }

    public struct BSPCorridor
    {
        public Vector2Int start;
        public Vector2Int end;

        public BSPCorridor(Vector2Int _start, Vector2Int _end)
        {
            start = _start; end = _end;
        }
    }
}
