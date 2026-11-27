using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace BinarySpacePartition
{
    public class BinarySpacePartitionBase
    {
        public int splits;

        public int sizeX; public int sizeY;
        public int minRegionSize;
        public int minRoomSize;

        public int seed;

        // Array is for each iteration
        // Uses more memory, but allows backtracking
        private List<RectInt>[] regions;
        private List<RectInt> rooms;

        private List<RectInt> aRegions, bRegions;
        private List<BSPCorridor> corridors;


        private int[,] tiles;

        private System.Random rng;

        public BinarySpacePartitionBase(int _splits, int _sizeX, int _sizeY, int _minRoomSize, int _minRegionSize, int _seed)
        {
            splits = _splits;
            sizeX = _sizeX;
            sizeY = _sizeY;
            minRoomSize = _minRoomSize;
            minRegionSize = _minRegionSize;
            seed = _seed;
        }

        public List<RectInt> GetRooms() { return rooms; }
        public List<RectInt> GetRegions(int i) { return regions[i]; }
        public List<BSPCorridor> GetCorridors() { return corridors; }
        public int[,] GetTiles() { return tiles; }


        public void Init()
        {
            rng = new System.Random(seed);

            regions = new List<RectInt>[splits+1];
            rooms = new List<RectInt>();
            corridors = new List<BSPCorridor>();

            tiles = new int[sizeX, sizeY];
            tiles = CreateTiles();

            aRegions = new List<RectInt>();
            bRegions = new List<RectInt>();

            if (regions[0] == null) regions[0] = new List<RectInt>();
            regions[0].Add(new RectInt(new Vector2Int(0, 0), new Vector2Int(sizeX, sizeY)));

        }


        public int[,] CreateTiles(int v = 1)
        {
            int[,] tempTiles = new int[sizeX, sizeY];

            for (int x = 0; x < tempTiles.GetLength(0); x++)
            {
                for (int y = 0; y < tempTiles.GetLength(1); y++)
                {
                    tempTiles[x, y] = v;
                }
            }

            return tempTiles;
        }

        public void Generate()
        {
            for (int i = 1; i <= splits; i++)
            {
                if (regions[i] == null) regions[i] = new List<RectInt>();
                regions[i] = SplitLayer(regions[i-1]);
            }
        }


        public List<RectInt> SplitLayer(List<RectInt> layer)
        {
            List<RectInt> newLayer = new List<RectInt>();
            foreach (RectInt region in layer)
            {
                foreach (RectInt newRegion in SplitRegion(region))
                {
                    newLayer.Add(newRegion);
                }
            }
            return newLayer;
        }


        public RectInt[] SplitRegion(RectInt region)
        {

            if (region.width < 2 * minRegionSize && region.height < 2 * minRegionSize)
            {
                RectInt[] output = { region };
                return output;
            }
            else
            {
                int cutPoint = 0;
                RectInt[] output = new RectInt[2];

                if (region.width > region.height)
                {
                    cutPoint = rng.Next(minRegionSize, region.width - minRegionSize);

                    RectInt aRect = new RectInt(new(region.x, region.y), new(cutPoint, region.height));
                    RectInt bRect = new RectInt(new(region.x + cutPoint, region.y), new(region.width - cutPoint, region.height));

                    aRegions.Add(aRect);
                    bRegions.Add(bRect);

                    output[0] = aRect;
                    output[1] = bRect;

                    return output;
                }
                else if (region.width != region.height)
                {
                    cutPoint = rng.Next(minRegionSize, region.height - minRegionSize);

                    RectInt aRect = new RectInt(new(region.x, region.y), new(region.width, cutPoint));
                    RectInt bRect = new RectInt(new(region.x, region.y + cutPoint), new(region.width, region.height - cutPoint));

                    aRegions.Add(aRect);
                    bRegions.Add(bRect);

                    output[0] = aRect;
                    output[1] = bRect;

                    return output;
                }
                else
                {
                    if (rng.Next(0, 2) == 1)
                    {
                        cutPoint = rng.Next(minRegionSize, region.width - minRegionSize);

                        RectInt aRect = new RectInt(new(region.x, region.y), new(cutPoint, region.height));
                        RectInt bRect = new RectInt(new(region.x + cutPoint, region.y), new(region.width - cutPoint, region.height));

                        aRegions.Add(aRect);
                        bRegions.Add(bRect);

                        output[0] = aRect;
                        output[1] = bRect;

                        return output;
                    }
                    else
                    {
                        cutPoint = rng.Next(minRegionSize, region.height - minRegionSize);

                        RectInt aRect = new RectInt(new(region.x, region.y), new(region.width, cutPoint));
                        RectInt bRect = new RectInt(new(region.x, region.y + cutPoint), new(region.width, region.height - cutPoint));

                        aRegions.Add(aRect);
                        bRegions.Add(bRect);

                        output[0] = aRect;
                        output[1] = bRect;

                        return output;
                    }
                }
            }
        }


        public void GenerateRooms()
        {
            foreach (RectInt region in regions[splits])
            {
                int rWidth = rng.Next(minRoomSize, region.width-1);
                int rHeight = rng.Next(minRoomSize, region.height-1);

                int rXPos = rng.Next(1, region.width - rWidth - 1);
                int rYPos = rng.Next(1, region.height - rHeight - 1);

                RectInt newRoom = new(new(region.x + rXPos, region.y + rYPos), new(rWidth, rHeight));
                CarveRoom(newRoom);

                rooms.Add(newRoom);
            }
        }

        public void GenerateCorridors()
        {
            //for (int i = 0; i < aRegions.Count; i++)
            for (int i = aRegions.Count-1; i >= 0; i--)
            {
                List<RectInt> aRooms = new();
                List<RectInt> bRooms = new();

                foreach (RectInt room in rooms)
                {
                    if (aRegions[i].Contains(Vector2Int.RoundToInt(room.center)))
                    {
                        aRooms.Add(room);
                    }
                    if (bRegions[i].Contains(Vector2Int.RoundToInt(room.center)))
                    {
                        bRooms.Add(room);
                    }
                }


                RectInt aRoom = new();
                RectInt bRoom = new();
                float minDistance = float.MaxValue;

                for (int a = 0; a < aRooms.Count; a++)
                {
                    for (int b = 0; b < bRooms.Count; b++)
                    {
                        if (Vector2.Distance(aRooms[a].center, bRooms[b].center) < minDistance)
                        {
                            aRoom = aRooms[a];
                            bRoom = bRooms[b];

                            minDistance = Vector2.Distance(aRooms[a].center, bRooms[b].center);
                        }
                    }
                }

                Vector2Int aStart = Vector2Int.RoundToInt(aRoom.center);
                Vector2Int bEnd = Vector2Int.RoundToInt(bRoom.center);

                corridors.Add(new(aStart, bEnd));
                CarveCorridor(aStart, bEnd);
            }
        }

        public void CarveCorridor(Vector2Int start, Vector2Int end)
        {
            Vector2Int path = end - start;

            Vector2Int position = start;

            tiles[position.x, position.y] = 0;

            for (int x = 0; x < Mathf.Abs(path.x); x++)
            {
                if (path.x >= 0)
                {
                    position.x += 1;
                }
                else
                {
                    position.x += -1;
                }

                tiles[position.x, position.y] = 0;
            }

            for (int y = 0; y < Mathf.Abs(path.y); y++)
            {
                if (path.y >= 0)
                {
                    position.y += 1;
                }
                else
                {
                    position.y += -1;
                }

                tiles[position.x, position.y] = 0;
            }

        }

        public void CarveRoom(RectInt room)
        {
            for (int x = 0; x < room.width; x++)
            {
                for (int y = 0; y < room.height; y++)
                {
                    tiles[room.x + x, room.y + y] = 0;
                }
            }
        }

        public int FindFurtherestRoom(int startingRoomIndex = 0)
        {
            Vector2Int startPoint = Vector2Int.RoundToInt(rooms[startingRoomIndex].center);

            Queue<Vector2Int> queue = new Queue<Vector2Int>();

            queue.Enqueue(startPoint);
            int[,] distanceTiles = CreateTiles(-1);

            int distance = 0;

            while (queue.Count > 0)
            {
                Vector2Int currentPos = queue.Peek();

                distance++;
                Vector2Int checkPos = currentPos + Vector2Int.up;
                if (tiles[checkPos.x, checkPos.y] == 0 && distanceTiles[checkPos.x, checkPos.y] == -1) { queue.Enqueue(checkPos); distanceTiles[checkPos.x, checkPos.y] = distance; }
                checkPos = currentPos + Vector2Int.right;
                if (tiles[checkPos.x, checkPos.y] == 0 && distanceTiles[checkPos.x, checkPos.y] == -1) { queue.Enqueue(checkPos); distanceTiles[checkPos.x, checkPos.y] = distance; }
                checkPos = currentPos + Vector2Int.down;
                if (tiles[checkPos.x, checkPos.y] == 0 && distanceTiles[checkPos.x, checkPos.y] == -1) { queue.Enqueue(checkPos); distanceTiles[checkPos.x, checkPos.y] = distance; }
                checkPos = currentPos + Vector2Int.left;
                if (tiles[checkPos.x, checkPos.y] == 0 && distanceTiles[checkPos.x, checkPos.y] == -1) { queue.Enqueue(checkPos); distanceTiles[checkPos.x, checkPos.y] = distance; }

                queue.Dequeue();
            }

            int highestDistanceIndex = 0;
            for (int i = 0; i < rooms.Count; i++)
            {
                Vector2Int checkPos = Vector2Int.RoundToInt(rooms[i].center);

                Debug.Log(distanceTiles[checkPos.x, checkPos.y]);

                if (distanceTiles[checkPos.x, checkPos.y] > distanceTiles[Vector2Int.RoundToInt(rooms[highestDistanceIndex].center).x, Vector2Int.RoundToInt(rooms[highestDistanceIndex].center).y])
                {
                    highestDistanceIndex = i;
                }
            }

            return highestDistanceIndex;
        }
    }
}
